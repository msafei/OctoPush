// Forms/FtpForm.cs
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using OctoPush.Helpers;
using OctoPush.Models;
using OctoPush.Services;

namespace OctoPush.Forms
{
    public partial class FtpForm : Form
    {
        private readonly ConfigService _config;
        private readonly FtpService _ftp;
        private readonly WebDavService _webdav;

        private string _currentPath = "/";
        private CancellationTokenSource _opCts;
        private long? _cloudFreeBytes;

        // status/refresh & quota
        private System.Windows.Forms.Timer _tmrStatus;
        private bool _connected = false;
        private long _freeBytes = -1;
        private int _refreshSec;
        private long _lowFreeThreshold;
        private bool _lowFreePopupEnabled;

        // sorting
        private int _sortColumn = -1;
        private SortOrder _sortOrder = SortOrder.None;

        // ====== CANCEL MODE ======
        private Button _cancelBtn;                 // tombol yang berubah jadi Cancel
        private string _cancelBtnOriginalText;     // label asli tombol
        private bool _inCancelMode = false;

        public FtpForm()
        {
            InitializeComponent();

            imageListIcons.Images.Clear();
            imageListIcons.Images.Add("folder", global::OctoPush.Properties.Resources.folder);
            imageListIcons.Images.Add("file", global::OctoPush.Properties.Resources.file);

            _config = new ConfigService();
            _ftp = new FtpService(_config);
            _webdav = new WebDavService(_config);

            _refreshSec = ReadInt("StatusRefreshIntervalSeconds", 60);
            _lowFreeThreshold = ReadLong("LowFreeSpaceThresholdBytes", 10L * 1024 * 1024);
            _lowFreePopupEnabled = ReadBool("LowFreeSpacePopupEnabled", true);

            BuildStatusTimer();
        }

        private static int ReadInt(string key, int def) =>
            int.TryParse(ConfigurationManager.AppSettings[key], out var v) ? v : def;
        private static long ReadLong(string key, long def) =>
            long.TryParse(ConfigurationManager.AppSettings[key], out var v) ? v : def;
        private static bool ReadBool(string key, bool def)
        {
            var s = ConfigurationManager.AppSettings[key];
            if (string.IsNullOrWhiteSpace(s)) return def;
            return s.Equals("true", StringComparison.OrdinalIgnoreCase) ||
                   s.Equals("1") || s.Equals("yes", StringComparison.OrdinalIgnoreCase);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            try { _opCts?.Cancel(); _opCts?.Dispose(); } catch { }
            try { _tmrStatus?.Stop(); } catch { }
            _webdav?.Dispose();
            _ftp?.Dispose();
            base.OnFormClosed(e);
        }

        private void ThrowIfCanceled() => _opCts?.Token.ThrowIfCancellationRequested();

        // ===== Load =====
        private async void FtpForm_Load(object sender, EventArgs e)
        {
            await Safe(async () =>
            {
                await PopulateCloudFoldersAsync();
                await RefreshConnectionAndQuotaAsync();
                await NavigateToAsync("/");
                _tmrStatus?.Start();
                UpdateUploadButtonEnabled();
            });
        }

        private void BuildStatusTimer()
        {
            _tmrStatus = new System.Windows.Forms.Timer();
            _tmrStatus.Interval = Math.Max(5, _refreshSec) * 1000;
            _tmrStatus.Tick += async (s, e) =>
            {
                if (_inCancelMode) return; // jangan ganggu saat operasi berjalan
                await RefreshConnectionAndQuotaAsync();
                UpdateUploadButtonEnabled();
            };
        }

        private async Task PopulateCloudFoldersAsync()
        {
            cbFolderTarget.Items.Clear();
            try
            {
                var nodes = await _webdav.ListAsync("");
                var folders = nodes.Where(n => n.IsDirectory)
                                   .Select(n => n.Name.TrimEnd('/'))
                                   .OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
                                   .ToList();
                cbFolderTarget.Items.Add(""); // root (blank)
                foreach (var f in folders) cbFolderTarget.Items.Add(f);

                if (cbFolderTarget.Items.Count > 0)
                    cbFolderTarget.SelectedIndex = 0;

                UpdateUploadButtonEnabled();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to read Cloud folders: " + ex.Message, "Cloud",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                UpdateUploadButtonEnabled();
            }
        }

        private async Task RefreshConnectionAndQuotaAsync()
        {
            try
            {
                SetConn("Checking…", null);

                bool ok = false;
                try { ok = await _webdav.ExistsAsync(""); } catch { ok = false; }
                _connected = ok;

                if (!ok)
                {
                    _cloudFreeBytes = null;
                    _freeBytes = -1;
                    lblCloudFree.Text = "Cloud Free: Unknown";
                    SetConn("Not Connected", false);
                    SetButtonsEnabled(false);
                    return;
                }

                SetConn("Connected", true);
                try
                {
                    var t = await _webdav.GetDiskStatsSmartAsync();
                    _cloudFreeBytes = t.Item2 > 0 ? (long?)t.Item2 : null;
                    _freeBytes = t.Item2;
                    lblCloudFree.Text = "Cloud Free: " + (t.Item2 > 0 ? (SizeFormatter.Humanize(t.Item2) ?? "Unknown") : "Unknown");
                }
                catch
                {
                    _cloudFreeBytes = null;
                    _freeBytes = -1;
                    lblCloudFree.Text = "Cloud Free: Unknown";
                }

                SetButtonsEnabled(true);
            }
            catch
            {
                _connected = false;
                _cloudFreeBytes = null;
                _freeBytes = -1;
                lblCloudFree.Text = "Cloud Free: Unknown";
                SetConn("Not Connected", false);
                SetButtonsEnabled(false);
            }
        }

        private void SetButtonsEnabled(bool connected)
        {
            if (InvokeRequired) { BeginInvoke((Action)(() => SetButtonsEnabled(connected))); return; }

            if (_inCancelMode)
            {
                // Saat cancel mode, semua kontrol selain tombol Cancel dimatikan.
                ApplyCancelUiState();
                return;
            }

            btnDownload.Enabled = connected;
            btnRefresh.Enabled = true;

            cbFolderTarget.Enabled = connected;
            lvFiles.Enabled = connected;
            ctxList.Enabled = connected;
            flowBreadcrumb.Enabled = connected;

            btnUpload.Enabled = connected;           // FTP → Cloud (akan divalidasi lagi di UpdateUploadButtonEnabled)
            btnUploadFileFtp.Enabled = connected;    // Upload File to FTP
            btnUploadFolderFtp.Enabled = connected;  // Upload Folder to FTP

            UpdateUploadButtonEnabled();
        }

        private void UpdateUploadButtonEnabled()
        {
            if (InvokeRequired) { BeginInvoke((Action)UpdateUploadButtonEnabled); return; }
            if (_inCancelMode) return;

            bool hasSel = cbFolderTarget.SelectedItem != null && !string.IsNullOrWhiteSpace(cbFolderTarget.SelectedItem.ToString());
            // Harus pilih folder selain root (blank) untuk FTP to Cloud
            btnUpload.Enabled = _connected && hasSel;
        }

        private void SetConn(string text, bool? isOk)
        {
            if (InvokeRequired) { BeginInvoke((Action)(() => SetConn(text, isOk))); return; }
            if (lblConn != null)
            {
                lblConn.Text = "Connection: " + text;
                if (isOk == true) lblConn.ForeColor = System.Drawing.Color.ForestGreen;
                else if (isOk == false) lblConn.ForeColor = System.Drawing.Color.Firebrick;
                else lblConn.ForeColor = System.Drawing.SystemColors.ControlText;
            }
        }

        private string GetSelectedCloudRelOrNull()
        {
            if (cbFolderTarget.SelectedItem == null) return null;
            var txt = cbFolderTarget.SelectedItem.ToString();
            if (txt == null) return null;
            if (string.IsNullOrWhiteSpace(txt)) return null; // root TIDAK diizinkan
            return txt.Replace("\\", "/").Trim('/') + "/";
        }

        private async Task NavigateToAsync(string path)
        {
            _currentPath = path;
            await LoadFtpFilesAsync(path);
            UpdateBreadcrumb(path);
        }

        private void UpdateBreadcrumb(string path)
        {
            flowBreadcrumb.SuspendLayout();
            try
            {
                flowBreadcrumb.Controls.Clear();
                AddCrumb("Home", "/");
                var parts = path.Trim('/').Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
                string build = "/";
                foreach (var p in parts)
                {
                    build += p + "/";
                    AddCrumb(p, build);
                }
            }
            finally { flowBreadcrumb.ResumeLayout(); }
        }

        private void AddCrumb(string text, string path)
        {
            var b = new Button { Text = text, Tag = path, AutoSize = true, Margin = new Padding(0, 0, 6, 0) };
            b.Click += async (s, e) =>
            {
                if (_inCancelMode) return; // blok saat operasi
                await NavigateToAsync((string)((Button)s).Tag);
            };
            flowBreadcrumb.Controls.Add(b);
        }

        // ===== List FTP =====
        private async Task LoadFtpFilesAsync(string path)
        {
            try
            {
                lvFiles.BeginUpdate();
                lvFiles.Items.Clear();
                lblStatus.Text = "Loading: " + path;

                var items = await _ftp.ListAsync(ToRel(path));
                var sorted = items
                    .OrderByDescending(i => i.IsDirectory)
                    .ThenByDescending(i => i.LastModified ?? DateTimeOffset.MinValue)
                    .ToList();

                foreach (var it in sorted)
                {
                    var lvi = new ListViewItem(it.Name);
                    lvi.ImageKey = it.IsDirectory ? "folder" : "file";
                    lvi.SubItems.Add(it.IsDirectory ? "…" : (SizeFormatter.Humanize(it.Size) ?? "-"));
                    lvi.SubItems.Add(it.LastModified?.ToLocalTime().ToString("dd-MMM-yy HH:mm") ?? "-");
                    lvi.Tag = it;
                    lvFiles.Items.Add(lvi);
                }

                _ = PrefetchSizeForVisibleAsync();
                _ = ComputeFolderSizesForVisibleAsync();

                lblStatus.Text = "Loaded: " + path;

                // reset sorter
                _sortColumn = -1; _sortOrder = SortOrder.None;
                lvFiles.ListViewItemSorter = null;
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Error: " + ex.Message;
            }
            finally { lvFiles.EndUpdate(); }
        }

        private async Task PrefetchSizeForVisibleAsync()
        {
            var list = lvFiles.Items.Cast<ListViewItem>().Take(200).ToList();
            foreach (var lvi in list)
            {
                var it = lvi.Tag as FtpItem;
                if (it == null || it.IsDirectory || it.Size.HasValue) continue;
                try
                {
                    var s = await _ftp.GetFileSizeAsync(ToRel(_currentPath + it.Name));
                    it.Size = s;
                    if (!IsDisposed)
                    {
                        if (InvokeRequired)
                            BeginInvoke((Action)(() => lvi.SubItems[1].Text = SizeFormatter.Humanize(s) ?? "-"));
                        else
                            lvi.SubItems[1].Text = SizeFormatter.Humanize(s) ?? "-";
                    }
                }
                catch { }
            }
        }

        private async Task ComputeFolderSizesForVisibleAsync()
        {
            var list = lvFiles.Items.Cast<ListViewItem>().Take(100).ToList();
            foreach (var lvi in list)
            {
                var it = lvi.Tag as FtpItem;
                if (it == null || !it.IsDirectory) continue;

                try
                {
                    long size = await SumFolderAsync(ToRel(_currentPath + it.Name + "/"));
                    it.Size = size;

                    if (!IsDisposed)
                    {
                        if (InvokeRequired)
                            BeginInvoke((Action)(() => lvi.SubItems[1].Text = SizeFormatter.Humanize(size) ?? "-"));
                        else
                            lvi.SubItems[1].Text = SizeFormatter.Humanize(size) ?? "-";
                    }
                }
                catch { }
            }
        }

        private static string ToRel(string path)
        {
            var t = (path ?? "/").Replace("\\", "/");
            if (t == "/") return "";
            return t.TrimStart('/');
        }

        private async void lvFiles_ItemActivate(object sender, EventArgs e)
        {
            if (_inCancelMode) return;
            if (lvFiles.SelectedItems.Count == 0) return;
            var it = lvFiles.SelectedItems[0].Tag as FtpItem;
            if (it == null) return;
            if (it.IsDirectory)
            {
                string np = _currentPath.TrimEnd('/') + "/" + it.Name + "/";
                await NavigateToAsync(np);
            }
        }

        // ===== Sorting handler =====
        private void lvFiles_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            if (_inCancelMode) return;

            if (_sortColumn == e.Column)
                _sortOrder = (_sortOrder == SortOrder.Ascending) ? SortOrder.Descending : SortOrder.Ascending;
            else { _sortColumn = e.Column; _sortOrder = SortOrder.Ascending; }

            lvFiles.ListViewItemSorter = new FtpListComparer(_sortColumn, _sortOrder);
            lvFiles.Sort();
        }

        private sealed class FtpListComparer : IComparer
        {
            private readonly int _col;
            private readonly SortOrder _order;

            public FtpListComparer(int col, SortOrder order)
            { _col = col; _order = order; }

            public int Compare(object x, object y)
            {
                var ix = x as ListViewItem; var iy = y as ListViewItem;
                if (ix == null || iy == null) return 0;

                var ax = ix.Tag as FtpItem; var ay = iy.Tag as FtpItem;
                if (ax == null || ay == null) return 0;

                // Folder first always
                if (ax.IsDirectory != ay.IsDirectory)
                    return ax.IsDirectory ? -1 : 1;

                int result = 0;
                switch (_col)
                {
                    case 0: // Name
                        result = string.Compare(ax.Name, ay.Name, StringComparison.OrdinalIgnoreCase);
                        break;
                    case 1: // Size
                        long sx = ax.Size ?? long.MaxValue;
                        long sy = ay.Size ?? long.MaxValue;
                        result = sx.CompareTo(sy);
                        break;
                    case 2: // Date
                        var dx = ax.LastModified ?? DateTimeOffset.MinValue;
                        var dy = ay.LastModified ?? DateTimeOffset.MinValue;
                        result = dx.CompareTo(dy);
                        break;
                    default:
                        result = 0;
                        break;
                }
                if (_order == SortOrder.Descending) result = -result;
                return result;
            }
        }

        // ====== Buttons / Context menu ======
        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            if (_inCancelMode) return;
            await Safe(async () =>
            {
                await RefreshConnectionAndQuotaAsync();
                await NavigateToAsync(_currentPath);
                UpdateUploadButtonEnabled();
            });
        }

        private void cbFolderTarget_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_inCancelMode) return;
            UpdateUploadButtonEnabled();
        }

        private async void miNewFolder_Click(object sender, EventArgs e)
        {
            if (_inCancelMode) return;

            var name = ShowInputDialog("New FTP Folder", "Folder name:", "New Folder");
            if (string.IsNullOrWhiteSpace(name)) return;

            await Safe(async () =>
            {
                await _ftp.CreateDirectoryAsync(ToRel(_currentPath + name + "/"));
                await NavigateToAsync(_currentPath);
            });
        }

        private async void miRename_Click(object sender, EventArgs e)
        {
            if (_inCancelMode) return;

            if (lvFiles.SelectedItems.Count == 0) return;
            var it = lvFiles.SelectedItems[0].Tag as FtpItem;
            if (it == null) return;

            string newName;
            if (it.IsDirectory)
            {
                newName = ShowInputDialog("Rename", "New name:", it.Name);
            }
            else
            {
                var ext = Path.GetExtension(it.Name);
                var baseName = Path.GetFileNameWithoutExtension(it.Name);
                var input = ShowInputDialog("Rename", "New name:", baseName);
                if (string.IsNullOrWhiteSpace(input)) return;
                newName = input + ext; // pertahankan ekstensi
            }

            if (string.IsNullOrWhiteSpace(newName) || string.Equals(newName, it.Name, StringComparison.Ordinal)) return;

            await Safe(async () =>
            {
                await _ftp.RenameAsync(ToRel(_currentPath + it.Name + (it.IsDirectory ? "/" : "")), newName, it.IsDirectory);
                await NavigateToAsync(_currentPath);
            });
        }

        private async void miDelete_Click(object sender, EventArgs e)
        {
            if (_inCancelMode) return;
            await DeleteSelectedAsync();
        }

        private async Task DeleteSelectedAsync()
        {
            var targets = lvFiles.CheckedItems.Cast<ListViewItem>()
                               .Select(i => i.Tag as FtpItem)
                               .Where(i => i != null)
                               .ToList();

            // juga ambil semua selected (multi-select)
            foreach (ListViewItem sel in lvFiles.SelectedItems)
            {
                var it = sel.Tag as FtpItem;
                if (it != null && !targets.Contains(it)) targets.Add(it);
            }

            if (targets.Count == 0)
            {
                MessageBox.Show("Please check or select item(s) to delete.", "Delete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var lines = string.Join(Environment.NewLine, targets.Select(t => "• " + t.Name + (t.IsDirectory ? "/" : "")));
            var confirm = MessageBox.Show(
                "Are you sure you want to delete these item(s)?\n\n" + lines,
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            await Safe(async () =>
            {
                foreach (var it in targets)
                {
                    var rel = ToRel(_currentPath + it.Name + (it.IsDirectory ? "/" : ""));
                    await _ftp.DeleteAsync(rel, null, CancellationToken.None);
                }
                await NavigateToAsync(_currentPath);
                lblStatus.Text = "Delete complete.";
            });
        }

        private void miDownload_Click(object sender, EventArgs e) => btnDownload_Click(sender, e);

        // ====== FTP → Cloud ======
        private async void btnUpload_Click(object sender, EventArgs e)
        {
            if (_inCancelMode) { CancelOp(); return; }
            if (!_connected)
            {
                MessageBox.Show("Cloud not connected.", "FTP to Cloud", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var destRel = GetSelectedCloudRelOrNull();
            if (destRel == null)
            {
                MessageBox.Show("Please select a Cloud folder (not root).", "Cloud", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_lowFreePopupEnabled && _freeBytes >= 0 && _freeBytes < _lowFreeThreshold)
            {
                MessageBox.Show("Cloud free space is low. Please delete some files or clean the trash in the cloud first.",
                    "Low Free Space", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var picked = GetPickedItems();
            if (picked.Count == 0)
            {
                MessageBox.Show("Please select or check at least one item.", "FTP to Cloud", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            await RefreshConnectionAndQuotaAsync();
            long? free = _cloudFreeBytes;

            BeginCancelMode(btnUpload);
            try
            {
                foreach (var it in picked)
                {
                    ThrowIfCanceled();

                    long need = await CalcTotalSizeAsync(it);
                    if (free.HasValue && need > free.Value)
                    {
                        MessageBox.Show(
                            $"Cloud storage is full. Not enough free space for \"{it.Name}\".\n" +
                            $"Needed: {SizeFormatter.Humanize(need)}, Free: {SizeFormatter.Humanize(free.Value)}",
                            "Cloud",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        continue;
                    }

                    if (it.IsDirectory)
                    {
                        string tempRoot = Path.Combine(Path.GetTempPath(), "OctoPush_FTP_" + Guid.NewGuid().ToString("N"));
                        string localFolder = Path.Combine(tempRoot, it.Name);
                        string tempZip = Path.Combine(Path.GetTempPath(), "OctoPush_Zip_" + Guid.NewGuid().ToString("N") + ".zip");
                        Directory.CreateDirectory(localFolder);

                        await DownloadDirWithStatusAsync(ToRel(_currentPath + it.Name + "/"), localFolder, it.Name);

                        UpdateStatus("Zipping", it.Name + ".zip", 0, null);
                        CreateZipFromDirectory(localFolder, tempZip);

                        long zipSize = 0; try { zipSize = new FileInfo(tempZip).Length; } catch { }

                        if (free.HasValue && zipSize > free.Value)
                        {
                            MessageBox.Show(
                                $"Cloud storage is full. Not enough free space for \"{it.Name}.zip\".\n" +
                                $"ZIP: {SizeFormatter.Humanize(zipSize)}, Free: {SizeFormatter.Humanize(free.Value)}",
                                "Cloud",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            try { if (Directory.Exists(tempRoot)) Directory.Delete(tempRoot, true); } catch { }
                            try { if (File.Exists(tempZip)) File.Delete(tempZip); } catch { }
                            continue;
                        }

                        await UploadFileWithStatusAsync(tempZip, destRel + it.Name + ".zip", it.Name + ".zip", zipSize);

                        if (free.HasValue && zipSize > 0) free = Math.Max(0, free.Value - zipSize);

                        try { if (Directory.Exists(tempRoot)) Directory.Delete(tempRoot, true); } catch { }
                        try { if (File.Exists(tempZip)) File.Delete(tempZip); } catch { }
                    }
                    else
                    {
                        string tmp = Path.Combine(Path.GetTempPath(), "OctoPush_File_" + Guid.NewGuid().ToString("N") + "_" + it.Name);
                        long total = (it.Size ?? await _ftp.GetFileSizeAsync(ToRel(_currentPath + it.Name))) ?? 0;

                        if (free.HasValue && total > free.Value)
                        {
                            MessageBox.Show(
                                $"Cloud storage is full. Not enough free space for \"{it.Name}\".\n" +
                                $"Needed: {SizeFormatter.Humanize(total)}, Free: {SizeFormatter.Humanize(free.Value)}",
                                "Cloud",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            continue;
                        }

                        await DownloadFileWithStatusAsync(ToRel(_currentPath + it.Name), tmp, it.Name, total);
                        await UploadFileWithStatusAsync(tmp, destRel + it.Name, it.Name, total);
                        try { if (File.Exists(tmp)) File.Delete(tmp); } catch { }

                        if (free.HasValue && total > 0) free = Math.Max(0, free.Value - total);
                    }
                }

                lblStatus.Text = "Upload complete.";
            }
            catch (OperationCanceledException) { lblStatus.Text = "Canceled."; }
            catch (Exception ex) { lblStatus.Text = "Upload error: " + ex.Message; }
            finally
            {
                await RefreshConnectionAndQuotaAsync();
                EndCancelMode();
            }
        }

        // ===== Upload File → FTP =====
        private async void btnUploadFileFtp_Click(object sender, EventArgs e)
        {
            if (_inCancelMode) { CancelOp(); return; }

            using (var ofd = new OpenFileDialog { Title = "Select file(s) to upload to FTP", Multiselect = true })
            {
                if (ofd.ShowDialog(this) != DialogResult.OK) return;

                BeginCancelMode(btnUploadFileFtp);
                try
                {
                    foreach (var path in ofd.FileNames)
                    {
                        ThrowIfCanceled();

                        var name = Path.GetFileName(path);
                        var destRel = ToRel(_currentPath + name);

                        long total = 0; try { total = new FileInfo(path).Length; } catch { }

                        long last = 0;
                        var prog = new Progress<long>(sent =>
                        {
                            last = sent;
                            UpdateStatus("Uploading to FTP", name, sent, total);
                        });

                        _opCts?.Token.ThrowIfCancellationRequested();
                        await _ftp.UploadFileAsync(destRel, path, prog, _opCts.Token, total);
                        UpdateStatus("Uploading to FTP", name, last == 0 ? total : last, total);
                    }

                    await NavigateToAsync(_currentPath);
                    lblStatus.Text = "FTP upload complete.";
                }
                catch (OperationCanceledException) { lblStatus.Text = "FTP upload canceled."; }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Upload to FTP", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                finally
                {
                    EndCancelMode();
                }
            }
        }

        // ===== Upload Folder → FTP (zip dulu) =====
        private async void btnUploadFolderFtp_Click(object sender, EventArgs e)
        {
            if (_inCancelMode) { CancelOp(); return; }

            using (var fbd = new FolderBrowserDialog { Description = "Pick a folder to zip and upload to FTP" })
            {
                if (fbd.ShowDialog(this) != DialogResult.OK) return;

                var folder = fbd.SelectedPath;
                if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder)) return;

                var baseName = Path.GetFileName(folder.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
                var zipTemp = Path.Combine(Path.GetTempPath(), "OctoPush_FTP_Zip_" + Guid.NewGuid().ToString("N") + ".zip");

                BeginCancelMode(btnUploadFolderFtp);
                try
                {
                    lblStatus.Text = $"Zipping \"{baseName}\"…";
                    CreateZipFromDirectory(folder, zipTemp);

                    var destRel = ToRel(_currentPath + baseName + ".zip");
                    long total = 0; try { total = new FileInfo(zipTemp).Length; } catch { }

                    long last = 0;
                    var prog = new Progress<long>(sent =>
                    {
                        last = sent;
                        UpdateStatus("Uploading to FTP", baseName + ".zip", sent, total);
                    });

                    _opCts?.Token.ThrowIfCancellationRequested();
                    await _ftp.UploadFileAsync(destRel, zipTemp, prog, _opCts.Token, total);
                    UpdateStatus("Uploading to FTP", baseName + ".zip", last == 0 ? total : last, total);

                    await NavigateToAsync(_currentPath);
                    lblStatus.Text = "FTP folder upload complete.";
                }
                catch (OperationCanceledException) { lblStatus.Text = "FTP upload canceled."; }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Upload Folder to FTP", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                finally
                {
                    try { if (File.Exists(zipTemp)) File.Delete(zipTemp); } catch { }
                    EndCancelMode();
                }
            }
        }

        // ===== FTP → Local =====
        private async void btnDownload_Click(object sender, EventArgs e)
        {
            if (_inCancelMode) { CancelOp(); return; }

            var picked = GetPickedItems();
            if (picked.Count == 0)
            {
                MessageBox.Show("Please select or check at least one item.", "FTP to Local",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string targetDir = _config.LocalDownloadFtp;
            try { if (!Directory.Exists(targetDir)) Directory.CreateDirectory(targetDir); } catch { }

            BeginCancelMode(btnDownload);
            try
            {
                foreach (var it in picked)
                {
                    ThrowIfCanceled();

                    if (it.IsDirectory)
                    {
                        string tempRoot = Path.Combine(Path.GetTempPath(), "OctoPush_Dir_" + Guid.NewGuid().ToString("N"));
                        string localFolder = Path.Combine(tempRoot, it.Name);
                        Directory.CreateDirectory(localFolder);

                        await DownloadDirWithStatusAsync(ToRel(_currentPath + it.Name + "/"), localFolder, it.Name);

                        UpdateStatus("Zipping", it.Name + ".zip", 0, null);

                        string zipPath = Path.Combine(targetDir, it.Name + ".zip");
                        try { if (File.Exists(zipPath)) File.Delete(zipPath); } catch { }
                        CreateZipFromDirectory(localFolder, zipPath);

                        try { if (Directory.Exists(tempRoot)) Directory.Delete(tempRoot, true); } catch { }
                    }
                    else
                    {
                        string localPath = Path.Combine(targetDir, it.Name);
                        long total = (it.Size ?? await _ftp.GetFileSizeAsync(ToRel(_currentPath + it.Name))) ?? 0;

                        try { if (File.Exists(localPath)) File.Delete(localPath); } catch { }
                        await DownloadFileWithStatusAsync(ToRel(_currentPath + it.Name), localPath, it.Name, total);
                    }
                }

                try { Process.Start("explorer.exe", $"\"{targetDir}\""); } catch { }
                lblStatus.Text = "Download complete.";
            }
            catch (OperationCanceledException) { lblStatus.Text = "Canceled."; }
            catch (Exception ex) { lblStatus.Text = "Download error: " + ex.Message; }
            finally { EndCancelMode(); }
        }

        // ===== Helpers operasi =====
        private List<FtpItem> GetPickedItems()
        {
            var set = new HashSet<FtpItem>();
            foreach (ListViewItem i in lvFiles.CheckedItems)
            {
                var it = i.Tag as FtpItem; if (it != null) set.Add(it);
            }
            foreach (ListViewItem i in lvFiles.SelectedItems)
            {
                var it = i.Tag as FtpItem; if (it != null) set.Add(it);
            }
            return set.ToList();
        }

        private async Task<long> CalcTotalSizeAsync(FtpItem it)
        {
            if (!it.IsDirectory)
            {
                if (it.Size.HasValue) return it.Size.Value;
                return (await _ftp.GetFileSizeAsync(ToRel(_currentPath + it.Name))) ?? 0;
            }
            return await SumFolderAsync(ToRel(_currentPath + it.Name + "/"));
        }

        private async Task<long> SumFolderAsync(string relFolder)
        {
            long total = 0;
            var items = await _ftp.ListAsync(relFolder);
            foreach (var it in items)
            {
                if (it.IsDirectory)
                    total += await SumFolderAsync(relFolder + it.Name + "/");
                else
                    total += (it.Size ?? await _ftp.GetFileSizeAsync(relFolder + it.Name)) ?? 0;
            }
            return total;
        }

        private async Task DownloadFileWithStatusAsync(string rel, string localPath, string name, long totalBytes)
        {
            _opCts?.Token.ThrowIfCancellationRequested();
            long lastBytes = 0;

            var prog = new Progress<(long done, long total)>(v =>
            {
                lastBytes = v.done;
                UpdateStatus("Reading from FTP", name, v.done, v.total);
            });

            await _ftp.DownloadFileAsync(rel, localPath, prog, _opCts.Token, totalBytes);
            UpdateStatus("Reading from FTP", name, lastBytes == 0 ? totalBytes : lastBytes, totalBytes);
        }

        private async Task DownloadDirWithStatusAsync(string relFolder, string localFolder, string display)
        {
            Directory.CreateDirectory(localFolder);
            var items = await _ftp.ListAsync(relFolder);
            int total = Math.Max(1, items.Count);
            int done = 0;

            foreach (var it in items)
            {
                ThrowIfCanceled();

                if (it.IsDirectory)
                {
                    await DownloadDirWithStatusAsync(relFolder + it.Name + "/", Path.Combine(localFolder, it.Name), it.Name);
                }
                else
                {
                    long fileTotal = (it.Size ?? await _ftp.GetFileSizeAsync(relFolder + it.Name)) ?? 0;
                    await DownloadFileWithStatusAsync(relFolder + it.Name, Path.Combine(localFolder, it.Name), it.Name, fileTotal);
                }

                done++;
                UpdateStatus("Reading from FTP", display, done, total);
            }
        }

        private async Task UploadFileWithStatusAsync(string localPath, string destRel, string name, long totalBytes)
        {
            long lastBytes = 0;
            var prog = new Progress<long>(sent =>
            {
                lastBytes = sent;
                UpdateStatus("Uploading to Cloud", name, sent, totalBytes);
            });

            await _webdav.UploadFileAsync(destRel, localPath, prog, _opCts.Token);
            UpdateStatus("Uploading to Cloud", name, lastBytes == 0 ? totalBytes : lastBytes, totalBytes);
        }

        private void UpdateStatus(string phase, string name, long doneBytes, long? totalBytes)
        {
            double percent = 0;
            if (totalBytes.HasValue && totalBytes.Value > 0)
                percent = (double)doneBytes * 100.0 / (double)totalBytes.Value;

            lblStatus.Text = $"{phase} \"{name}\" ({doneBytes} / {totalBytes ?? 0} bytes) {percent:F1}%";
            Application.DoEvents();
        }

        // ===== Cancel mode plumbing =====
        private void BeginCancelMode(Button triggerButton)
        {
            _opCts?.Dispose();
            _opCts = new CancellationTokenSource();

            _inCancelMode = true;
            _cancelBtn = triggerButton;
            _cancelBtnOriginalText = triggerButton.Text;

            // ganti handler tombol yang memulai operasi → Cancel
            if (_cancelBtn == btnUpload) _cancelBtn.Click -= btnUpload_Click;
            if (_cancelBtn == btnDownload) _cancelBtn.Click -= btnDownload_Click;
            if (_cancelBtn == btnUploadFileFtp) _cancelBtn.Click -= btnUploadFileFtp_Click;
            if (_cancelBtn == btnUploadFolderFtp) _cancelBtn.Click -= btnUploadFolderFtp_Click;
            _cancelBtn.Text = "Cancel";
            _cancelBtn.Click += BtnCancel_Click;

            ApplyCancelUiState();
        }

        private void ApplyCancelUiState()
        {
            // Disable semua kontrol kecuali tombol cancel
            btnRefresh.Enabled = false;
            cbFolderTarget.Enabled = false;
            lvFiles.Enabled = false;
            ctxList.Enabled = false;
            flowBreadcrumb.Enabled = false;

            btnUpload.Enabled = false;
            btnDownload.Enabled = false;
            btnUploadFileFtp.Enabled = false;
            btnUploadFolderFtp.Enabled = false;

            if (_cancelBtn != null) _cancelBtn.Enabled = true; // hanya cancel yang hidup
        }

        private void EndCancelMode()
        {
            // restore tombol
            if (_cancelBtn != null)
            {
                _cancelBtn.Click -= BtnCancel_Click;
                _cancelBtn.Text = _cancelBtnOriginalText ?? _cancelBtn.Text;

                // kembalikan handler asli
                if (_cancelBtn == btnUpload) _cancelBtn.Click += btnUpload_Click;
                if (_cancelBtn == btnDownload) _cancelBtn.Click += btnDownload_Click;
                if (_cancelBtn == btnUploadFileFtp) _cancelBtn.Click += btnUploadFileFtp_Click;
                if (_cancelBtn == btnUploadFolderFtp) _cancelBtn.Click += btnUploadFolderFtp_Click;
            }

            _cancelBtn = null;
            _cancelBtnOriginalText = null;
            _inCancelMode = false;

            // enable kembali kontrol normal
            btnRefresh.Enabled = true;
            cbFolderTarget.Enabled = true;
            lvFiles.Enabled = true;
            ctxList.Enabled = true;
            flowBreadcrumb.Enabled = true;

            btnUpload.Enabled = _connected && cbFolderTarget.SelectedItem != null && !string.IsNullOrWhiteSpace(cbFolderTarget.SelectedItem.ToString());
            btnDownload.Enabled = _connected;
            btnUploadFileFtp.Enabled = _connected;
            btnUploadFolderFtp.Enabled = _connected;
        }

        private void CancelOp()
        {
            try { _opCts?.Cancel(); } catch { }
        }

        private void BtnCancel_Click(object s, EventArgs e) => CancelOp();

        // Zip helper
        private static void CreateZipFromDirectory(string sourceDirectory, string destinationZipPath)
        {
            var basePath = Path.GetFullPath(sourceDirectory)
                               .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            int baseLen = basePath.Length + 1;

            using (var fs = new FileStream(destinationZipPath, FileMode.Create, FileAccess.Write, FileShare.None))
            using (var archive = new ZipArchive(fs, ZipArchiveMode.Create))
            {
                foreach (var file in Directory.EnumerateFiles(basePath, "*", SearchOption.AllDirectories))
                {
                    var full = Path.GetFullPath(file);
                    var rel = full.Substring(baseLen).Replace('\\', '/');
                    var entry = archive.CreateEntry(rel, CompressionLevel.Optimal);
                    using (var entryStream = entry.Open())
                    using (var src = File.OpenRead(full))
                        src.CopyTo(entryStream);
                }
            }
        }

        // Dialog helper
        private static string ShowInputDialog(string title, string label, string initial)
        {
            using (var f = new Form())
            using (var txt = new TextBox())
            using (var lb = new Label())
            using (var ok = new Button())
            using (var cancel = new Button())
            {
                f.Text = title;
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.StartPosition = FormStartPosition.CenterParent;
                f.MinimizeBox = false; f.MaximizeBox = false; f.ShowInTaskbar = false;
                f.Width = 380; f.Height = 150;

                lb.Text = label; lb.Left = 12; lb.Top = 12; lb.Width = 340;
                txt.Left = 12; txt.Top = 36; txt.Width = 340; txt.Text = initial ?? "";
                ok.Text = "OK"; ok.Left = 188; ok.Top = 72; ok.Width = 80; ok.DialogResult = DialogResult.OK;
                cancel.Text = "Cancel"; cancel.Left = 272; cancel.Top = 72; cancel.Width = 80; cancel.DialogResult = DialogResult.Cancel;

                f.Controls.Add(lb); f.Controls.Add(txt); f.Controls.Add(ok); f.Controls.Add(cancel);
                f.AcceptButton = ok; f.CancelButton = cancel;

                return f.ShowDialog() == DialogResult.OK ? txt.Text : null;
            }
        }

        private static async Task Safe(Func<Task> run)
        {
            try { await run(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
