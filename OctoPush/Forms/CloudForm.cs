using System;
using System.Collections;
using System.Collections.Generic;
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
    public partial class CloudForm : Form
    {
        private readonly ConfigService _config;
        private readonly WebDavService _webdav;
        private readonly ShareService _share;

        private string _currentRelPath = string.Empty;   // "" = root (relative ke RootPath config)
        private readonly Dictionary<string, bool> _linkCache = new Dictionary<string, bool>();
        private readonly Dictionary<string, DateTimeOffset?> _linkExpiryCache = new Dictionary<string, DateTimeOffset?>();

        // Kolom
        private const int COL_NAME = 0;
        private const int COL_SIZE = 1;
        private const int COL_MODI = 2;
        private const int COL_EXPIRE = 3;

        private int _sortColumn = -1;
        private SortOrder _sortOrder = SortOrder.None;

        private CancellationTokenSource _opCts;

        // Track free space cloud untuk validasi upload
        private long? _cloudFreeBytes;

        // === CANCEL MODE ===
        private bool _inCancelMode = false;
        private Button _cancelBtn = null;
        private string _cancelBtnOriginalText = null;

        public CloudForm()
        {
            InitializeComponent();
            EnsureImageListIcons();

            _config = new ConfigService();
            _webdav = new WebDavService(_config);
            _share = new ShareService(_config);
        }

        private void EnsureImageListIcons()
        {
            try
            {
                if (imageListSmall == null) return;
                imageListSmall.Images.Clear();
                imageListSmall.Images.Add("folder", global::OctoPush.Properties.Resources.folder);
                imageListSmall.Images.Add("file", global::OctoPush.Properties.Resources.file);
                lvItems.SmallImageList = imageListSmall;
            }
            catch { }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            try { refreshTimer?.Stop(); } catch { }
            try { _opCts?.Dispose(); } catch { }
            _share?.Dispose();
            _webdav?.Dispose();
            base.OnFormClosed(e);
        }

        // ===== Lifecycle =====
        private async void CloudForm_Shown(object sender, EventArgs e)
        {
            await SafeRun(async () =>
            {
                RebuildBreadcrumb();         // build awal
                await LoadList();
                await RefreshFreeSpaceAsync();
                refreshTimer?.Start();
            });
        }

        private async void RefreshTimer_Tick(object sender, EventArgs e)
        {
            if (_inCancelMode) return;
            await SafeRun(async () =>
            {
                await RefreshFreeSpaceAsync();
                await LoadList(); // optional refresh list juga
            });
        }

        // ===== Status helpers =====
        private void SetStatus(string text)
        {
            if (IsDisposed) return;
            if (InvokeRequired) { BeginInvoke((Action)(() => SetStatus(text))); return; }
            lblStatus.Text = text ?? "";
        }

        /// <summary>
        /// Tampilkan status dengan persen + byte (kalau totalBytes diketahui).
        /// </summary>
        private void UpdateStatusPercent(string phase, string name, double fraction, long? doneBytes = null, long? totalBytes = null)
        {
            if (double.IsNaN(fraction)) fraction = 0;
            if (fraction < 0) fraction = 0;
            if (fraction > 1) fraction = 1;

            int percent = (int)Math.Round(fraction * 100.0);
            string bytesPart = (doneBytes.HasValue && totalBytes.HasValue && totalBytes.Value > 0)
                ? $" ({doneBytes.Value} / {totalBytes.Value} bytes)"
                : "";

            SetStatus($"{phase} \"{name}\" {percent}%{bytesPart}");
        }

        // ===== Quota (Free Space label kanan atas) =====
        private async Task RefreshFreeSpaceAsync()
        {
            try
            {
                var t = await _webdav.GetDiskStatsSmartAsync(); // (Used, Free, Total)
                long free = t.Item2;
                _cloudFreeBytes = free > 0 ? (long?)free : null;

                string freeStr = (free <= 0) ? "Unknown" : (SizeFormatter.Humanize(free) ?? "0 B");
                lblCloudFree.Text = "Free Space: " + freeStr;
            }
            catch
            {
                _cloudFreeBytes = null;
                lblCloudFree.Text = "Free Space: Unknown";
            }
        }

        private void SetUiBusy(bool busy)
        {
            if (InvokeRequired) { BeginInvoke((Action)(() => SetUiBusy(busy))); return; }

            if (_inCancelMode)
            {
                ApplyCancelUiState();
                return;
            }

            btnUpload.Enabled = !busy;
            btnUploadFolder.Enabled = !busy;
            btnDownload.Enabled = !busy;
            btnNewFolder.Enabled = !busy;
            btnRefresh.Enabled = !busy;
            flowBreadcrumb.Enabled = !busy;

            lvItems.Enabled = !busy;
            ctxMenu.Enabled = !busy;
        }

        // ===== Cancel-mode plumbing =====
        private void BeginCancelMode(Button trigger)
        {
            _opCts?.Dispose();
            _opCts = new CancellationTokenSource();

            _inCancelMode = true;
            _cancelBtn = trigger;
            _cancelBtnOriginalText = trigger.Text;

            // lepaskan handler lama tombol trigger & ganti Cancel
            _cancelBtn.Click -= BtnCancel_Click;
            if (_cancelBtn == btnUpload) _cancelBtn.Click -= btnUpload_Click;
            if (_cancelBtn == btnUploadFolder) _cancelBtn.Click -= btnUploadFolder_Click;
            if (_cancelBtn == btnDownload) _cancelBtn.Click -= btnDownload_Click;

            _cancelBtn.Text = "Cancel";
            _cancelBtn.Click += BtnCancel_Click;

            ApplyCancelUiState();
        }

        private void ApplyCancelUiState()
        {
            btnUpload.Enabled = false;
            btnUploadFolder.Enabled = false;
            btnDownload.Enabled = false;
            btnNewFolder.Enabled = false;
            btnRefresh.Enabled = false;

            flowBreadcrumb.Enabled = false;
            lvItems.Enabled = false;
            ctxMenu.Enabled = false;

            if (_cancelBtn != null) _cancelBtn.Enabled = true;
        }

        private void EndCancelMode()
        {
            // restore tombol
            if (_cancelBtn != null)
            {
                _cancelBtn.Click -= BtnCancel_Click;
                _cancelBtn.Text = _cancelBtnOriginalText ?? _cancelBtn.Text;

                if (_cancelBtn == btnUpload) _cancelBtn.Click += btnUpload_Click;
                if (_cancelBtn == btnUploadFolder) _cancelBtn.Click += btnUploadFolder_Click;
                if (_cancelBtn == btnDownload) _cancelBtn.Click += btnDownload_Click;
            }

            _cancelBtn = null;
            _cancelBtnOriginalText = null;
            _inCancelMode = false;

            // enable normal kembali
            btnUpload.Enabled = true;
            btnUploadFolder.Enabled = true;
            btnDownload.Enabled = true;
            btnNewFolder.Enabled = true;
            btnRefresh.Enabled = true;
            flowBreadcrumb.Enabled = true;
            lvItems.Enabled = true;
            ctxMenu.Enabled = true;
        }

        private void CancelOp()
        {
            try { _opCts?.Cancel(); } catch { }
        }

        private void BtnCancel_Click(object s, EventArgs e) => CancelOp();

        // ===== Breadcrumb =====
        private void RebuildBreadcrumb()
        {
            flowBreadcrumb.SuspendLayout();
            try
            {
                flowBreadcrumb.Controls.Clear();
                AddCrumb("Home", "");
                var segments = (_currentRelPath ?? string.Empty)
                               .Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);

                string running = "";
                foreach (var seg in segments)
                {
                    running += seg + "/";
                    AddCrumb(seg, running);
                }
            }
            finally { flowBreadcrumb.ResumeLayout(); }
        }

        private void AddCrumb(string text, string relPath)
        {
            var b = new Button
            {
                Text = text,
                Tag = relPath,
                AutoSize = true,
                Margin = new Padding(0, 0, 6, 0)
            };
            b.Click += async (s, e) =>
            {
                if (_inCancelMode) return;
                _currentRelPath = EnsureFolderPath((string)((Button)s).Tag ?? "");
                RebuildBreadcrumb();
                await SafeRun(LoadList);
            };
            flowBreadcrumb.Controls.Add(b);
        }

        private static string EnsureFolderPath(string input)
        {
            var t = (input ?? string.Empty).Replace("\\", "/").Trim('/');
            if (string.IsNullOrEmpty(t)) return string.Empty;
            return t + "/";
        }

        // ===== List / Load =====
        private async Task LoadList()
        {
            SetStatus("Loading…");
            lvItems.BeginUpdate();
            try
            {
                lvItems.Items.Clear();
                _linkCache.Clear();
                _linkExpiryCache.Clear();

                var items = await _webdav.ListAsync(_currentRelPath);
                // folder dulu lalu terbaru di atas (pola sama Ftp)
                var sorted = items
                    .OrderByDescending(i => i.IsDirectory)
                    .ThenByDescending(i => i.LastModified ?? DateTimeOffset.MinValue)
                    .ToList();

                foreach (var it in sorted)
                {
                    var lvi = new ListViewItem(it.Name);
                    lvi.ImageKey = it.IsDirectory ? "folder" : "file";
                    lvi.SubItems.Add(it.IsDirectory ? "…" : SizeFormatter.Humanize(it.Size));
                    lvi.SubItems.Add(it.LastModified?.ToString("yyyy-MM-dd HH:mm:ss") ?? "-");
                    lvi.SubItems.Add("");
                    lvi.Tag = it;
                    lvItems.Items.Add(lvi);
                }
            }
            finally
            {
                lvItems.EndUpdate();
            }

            _ = PrefetchLinkInfoForVisibleItems();
            _ = ComputeFolderSizesForVisible();

            lvItems.ListViewItemSorter = null;
            _sortColumn = -1;
            _sortOrder = SortOrder.None;

            SetStatus("Loaded.");
        }

        private async Task ComputeFolderSizesForVisible()
        {
            var display = lvItems.Items.Cast<ListViewItem>().Take(200).ToList();
            int total = display.Count(i => ((CloudItem)i.Tag)?.IsDirectory == true);
            int done = 0;

            foreach (var lvi in display)
            {
                var it = lvi.Tag as CloudItem;
                if (it == null || !it.IsDirectory) continue;

                try
                {
                    var rel = _currentRelPath + it.Name + "/";
                    var size = await _webdav.GetFolderSizeAsync(rel);

                    if (size.HasValue)
                    {
                        it.Size = size.Value;
                        if (!IsDisposed)
                        {
                            if (InvokeRequired)
                                BeginInvoke((Action)(() => lvi.SubItems[COL_SIZE].Text = SizeFormatter.Humanize(size)));
                            else
                                lvi.SubItems[COL_SIZE].Text = SizeFormatter.Humanize(size);
                        }
                    }
                    else
                    {
                        if (!IsDisposed)
                        {
                            if (InvokeRequired)
                                BeginInvoke((Action)(() => lvi.SubItems[COL_SIZE].Text = "-"));
                            else
                                lvi.SubItems[COL_SIZE].Text = "-";
                        }
                    }
                }
                catch
                {
                    if (!IsDisposed)
                    {
                        if (InvokeRequired)
                            BeginInvoke((Action)(() => lvi.SubItems[COL_SIZE].Text = "-"));
                        else
                            lvi.SubItems[COL_SIZE].Text = "-";
                    }
                }
                finally
                {
                    done++;
                    if (total > 0)
                        UpdateStatusPercent("Computing folder sizes", it?.Name ?? "", (double)done / total);
                }
            }
            if (total == 0) SetStatus("Ready.");
        }

        private async void lvItems_DoubleClick(object sender, EventArgs e)
        {
            if (_inCancelMode) return;
            if (lvItems.SelectedItems.Count == 0) return;
            var it = lvItems.SelectedItems[0].Tag as CloudItem;
            if (it == null || !it.IsDirectory) return;

            _currentRelPath = EnsureFolderPath(_currentRelPath + it.Name);
            RebuildBreadcrumb();
            await SafeRun(LoadList);
        }

        // ===== Upload FILE (dengan cek free space + Cancel mode) =====
        private async void btnUpload_Click(object sender, EventArgs e)
        {
            if (_inCancelMode) { CancelOp(); return; }

            using (var ofd = new OpenFileDialog { Title = "Select files to upload", Multiselect = true })
            {
                if (ofd.ShowDialog(this) != DialogResult.OK) return;

                BeginCancelMode(btnUpload);
                try
                {
                    // ambil free space terbaru
                    await RefreshFreeSpaceAsync();
                    long? free = _cloudFreeBytes;

                    foreach (var file in ofd.FileNames)
                    {
                        _opCts?.Token.ThrowIfCancellationRequested();

                        var name = Path.GetFileName(file);
                        var destRel = _currentRelPath + name;

                        // CEK ukuran vs free space
                        long size = 0; try { size = new FileInfo(file).Length; } catch { size = 0; }
                        if (free.HasValue && size > free.Value)
                        {
                            MessageBox.Show(
                                $"Upload dibatalkan untuk \"{name}\".\n" +
                                $"Ukuran file: {SizeFormatter.Humanize(size)} lebih besar dari sisa Cloud: {SizeFormatter.Humanize(free.Value)}.",
                                "Storage Almost Full",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            continue; // skip file ini
                        }

                        var exists = await _webdav.ExistsAsync(destRel);
                        if (exists)
                        {
                            var ans = MessageBox.Show(
                                $"File \"{name}\" sudah ada.\nOverwrite?",
                                "Upload",
                                MessageBoxButtons.YesNoCancel,
                                MessageBoxIcon.Question);

                            if (ans == DialogResult.Cancel) break;
                            if (ans == DialogResult.No) continue;
                        }

                        long totalLen = size;

                        var prog = new Progress<double>(p =>
                        {
                            long sent = totalLen > 0 ? (long)Math.Round(p * totalLen) : 0;
                            UpdateStatusPercent("Uploading", name, p, sent, totalLen > 0 ? totalLen : (long?)null);
                        });

                        try
                        {
                            var token = _opCts.Token;

                            SetStatus($"Uploading \"{name}\"…");
                            await _webdav.UploadFileAsync(destRel, file, prog, token);
                            UpdateStatusPercent("Uploading", name, 1, totalLen, totalLen);

                            if (free.HasValue && size > 0) free = Math.Max(0, free.Value - size);
                        }
                        catch (OperationCanceledException)
                        {
                            SetStatus("Upload dibatalkan.");
                            break;
                        }
                    }
                }
                finally
                {
                    EndCancelMode();
                }

                await LoadList();
                await RefreshFreeSpaceAsync();
            }
        }

        // ===== Upload FOLDER → zip → upload (dengan cek free space + Cancel mode) =====
        private async void btnUploadFolder_Click(object sender, EventArgs e)
        {
            if (_inCancelMode) { CancelOp(); return; }

            using (var fbd = new FolderBrowserDialog { Description = "Pilih folder untuk di-zip dan upload" })
            {
                if (fbd.ShowDialog(this) != DialogResult.OK) return;

                var folderPath = fbd.SelectedPath;
                if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath)) return;

                var baseName = Path.GetFileName(folderPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
                var zipName = baseName + ".zip";
                var destRel = _currentRelPath + zipName;

                BeginCancelMode(btnUploadFolder);
                string tempZip = Path.Combine(Path.GetTempPath(), "OctoPushFolder_" + Guid.NewGuid().ToString("N") + ".zip");

                try
                {
                    // zipping
                    SetStatus($"Zipping \"{baseName}\"…");
                    CreateZipFromDirectory(folderPath, tempZip);

                    // Muat free space terbaru lalu CEK ukuran zip vs free
                    await RefreshFreeSpaceAsync();
                    long? free = _cloudFreeBytes;
                    long totalLen = 0; try { totalLen = new FileInfo(tempZip).Length; } catch { totalLen = 0; }

                    if (free.HasValue && totalLen > free.Value)
                    {
                        MessageBox.Show(
                            $"Upload dibatalkan untuk \"{zipName}\".\n" +
                            $"Ukuran ZIP: {SizeFormatter.Humanize(totalLen)} lebih besar dari sisa Cloud: {SizeFormatter.Humanize(free.Value)}.",
                            "Storage Almost Full",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    // overwrite prompt
                    if (await _webdav.ExistsAsync(destRel))
                    {
                        var ans = MessageBox.Show(
                            $"File \"{zipName}\" sudah ada di cloud.\nOverwrite?",
                            "Upload Folder",
                            MessageBoxButtons.YesNoCancel,
                            MessageBoxIcon.Question);

                        if (ans == DialogResult.Cancel) return;
                        if (ans == DialogResult.No) return;
                    }

                    var prog = new Progress<double>(p =>
                    {
                        long sent = totalLen > 0 ? (long)Math.Round(p * totalLen) : 0;
                        UpdateStatusPercent("Uploading", zipName, p, sent, totalLen > 0 ? totalLen : (long?)null);
                    });

                    try
                    {
                        var token = _opCts.Token;
                        SetStatus($"Uploading \"{zipName}\"…");
                        await _webdav.UploadFileAsync(destRel, tempZip, prog, token);
                        UpdateStatusPercent("Uploading", zipName, 1, totalLen, totalLen);
                    }
                    catch (OperationCanceledException)
                    {
                        SetStatus("Upload dibatalkan.");
                        return;
                    }
                }
                finally
                {
                    try { if (File.Exists(tempZip)) File.Delete(tempZip); } catch { }
                    EndCancelMode();
                }

                await LoadList();
                await RefreshFreeSpaceAsync();
            }
        }

        // ===== Download (Cloud → Local) — tombol sendiri + Cancel mode =====
        private async void btnDownload_Click(object sender, EventArgs e)
        {
            if (_inCancelMode) { CancelOp(); return; }

            var targets = lvItems.CheckedItems.Cast<ListViewItem>()
                           .Select(i => i.Tag as CloudItem)
                           .Where(i => i != null)
                           .ToList();

            if (targets.Count == 0 && lvItems.SelectedItems.Count > 0)
            {
                var s = lvItems.SelectedItems[0].Tag as CloudItem;
                if (s != null) targets.Add(s);
            }

            if (targets.Count == 0)
            {
                MessageBox.Show("Pilih (check) atau select item untuk diunduh.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string targetDir = _config.LocalDownloadCloud;  // D:\OctoPush Data\Cloud\
            try { if (!Directory.Exists(targetDir)) Directory.CreateDirectory(targetDir); } catch { }

            BeginCancelMode(btnDownload);
            try
            {
                int idx = 0;
                foreach (var it in targets)
                {
                    _opCts?.Token.ThrowIfCancellationRequested();
                    idx++;
                    if (it.IsDirectory)
                    {
                        var tempRoot = Path.Combine(Path.GetTempPath(), "OctoPushZip_" + Guid.NewGuid().ToString("N"));
                        Directory.CreateDirectory(tempRoot);
                        var localFolder = Path.Combine(tempRoot, it.Name);

                        // untuk folder, total byte tidak diketahui; tampilkan persen saja
                        var prog = new Progress<double>(p =>
                        {
                            UpdateStatusPercent($"Downloading ({idx}/{targets.Count})", it.Name + "/", p);
                        });

                        try
                        {
                            var token = _opCts.Token;

                            SetStatus($"Downloading \"{it.Name}/\"…");
                            await _webdav.DownloadDirectoryAsync(_currentRelPath + it.Name + "/", localFolder, prog, token);
                            UpdateStatusPercent("Downloading", it.Name + "/", 1);
                        }
                        catch (OperationCanceledException)
                        {
                            SetStatus("Download dibatalkan.");
                            return;
                        }

                        // ZIP ke target dir
                        var zipPath = Path.Combine(targetDir, it.Name + ".zip");
                        try { if (File.Exists(zipPath)) File.Delete(zipPath); } catch { }
                        SetStatus($"Zipping \"{it.Name}\"…");
                        CreateZipFromDirectory(localFolder, zipPath);

                        try { Directory.Delete(tempRoot, true); } catch { }
                    }
                    else
                    {
                        var localFile = Path.Combine(targetDir, it.Name);

                        long totalLen = it.Size ?? 0; // kalau null, 0 → persen saja
                        var prog = new Progress<double>(p =>
                        {
                            long got = totalLen > 0 ? (long)Math.Round(p * totalLen) : 0;
                            UpdateStatusPercent($"Downloading ({idx}/{targets.Count})", it.Name, p,
                                totalLen > 0 ? got : (long?)null,
                                totalLen > 0 ? totalLen : (long?)null);
                        });

                        try
                        {
                            var token = _opCts.Token;

                            SetStatus($"Downloading \"{it.Name}\"…");
                            await _webdav.DownloadFileAsync(_currentRelPath + it.Name, localFile, prog, token);
                            if (totalLen > 0) UpdateStatusPercent("Downloading", it.Name, 1, totalLen, totalLen);
                            else UpdateStatusPercent("Downloading", it.Name, 1);
                        }
                        catch (OperationCanceledException)
                        {
                            SetStatus("Download dibatalkan.");
                            return;
                        }
                    }
                }

                MessageBox.Show($"Selesai mengunduh {targets.Count} item ke:\n{targetDir}",
                    "Download", MessageBoxButtons.OK, MessageBoxIcon.Information);

                try { Process.Start("explorer.exe", $"\"{targetDir}\""); } catch { }
            }
            finally
            {
                EndCancelMode();
                SetStatus("Ready.");
            }
        }

        // ===== Rename (jaga ekstensi) =====
        private async void btnRename_Click(object sender, EventArgs e)
        {
            if (_inCancelMode) return;

            var it = GetSelectedCloudItem();
            if (it == null)
            {
                MessageBox.Show("Pilih file atau folder untuk di-rename.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string newName;
            if (it.IsDirectory)
            {
                newName = ShowInputDialog("Rename", "Nama baru:", it.Name);
            }
            else
            {
                var ext = Path.GetExtension(it.Name);
                var baseName = Path.GetFileNameWithoutExtension(it.Name);
                var input = ShowInputDialog("Rename", "Nama baru:", baseName);
                if (string.IsNullOrWhiteSpace(input)) return;
                newName = input + ext; // extension dipertahankan
            }

            if (string.IsNullOrWhiteSpace(newName) || string.Equals(newName, it.Name, StringComparison.Ordinal))
                return;

            await SafeRun(async () =>
            {
                SetStatus($"Renaming \"{it.Name}\" → \"{newName}\"…");
                await _webdav.RenameAsync(_currentRelPath + it.Name + (it.IsDirectory ? "/" : ""), newName, it.IsDirectory);
                await LoadList();
                await RefreshFreeSpaceAsync();
                SetStatus("Ready.");
            });
        }

        // ===== Delete — CheckedItems + popup list =====
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (_inCancelMode) return;
            await SafeRun(DeleteSelected);
        }

        private async Task DeleteSelected()
        {
            var targets = lvItems.CheckedItems.Cast<ListViewItem>()
                           .Select(i => i.Tag as CloudItem)
                           .Where(i => i != null)
                           .ToList();

            if (targets.Count == 0 && lvItems.SelectedItems.Count > 0)
            {
                var s = lvItems.SelectedItems[0].Tag as CloudItem;
                if (s != null) targets.Add(s);
            }

            if (targets.Count == 0)
            {
                MessageBox.Show("Pilih (check) atau select file/folder yang akan dihapus.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var lines = string.Join(Environment.NewLine, targets.Select(t => "• " + t.Name + (t.IsDirectory ? "/" : "")));
            var confirm = MessageBox.Show(
                "Hapus item berikut?\n\n" + lines + "\n\nTindakan ini tidak bisa dibatalkan.",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            int idx = 0;
            foreach (var it in targets)
            {
                idx++;
                var name = it.Name + (it.IsDirectory ? "/" : "");
                var prog = new Progress<double>(p =>
                {
                    UpdateStatusPercent($"Deleting ({idx}/{targets.Count})", name, p);
                });

                try
                {
                    // delete cepat; tidak perlu cancel token bersama UI
                    using (var cts = new CancellationTokenSource())
                    {
                        SetStatus($"Deleting \"{name}\"…");
                        await _webdav.DeleteAsync(_currentRelPath + name, prog, cts.Token);
                        UpdateStatusPercent("Deleting", name, 1);
                    }
                }
                catch (OperationCanceledException)
                {
                    SetStatus("Delete dibatalkan.");
                    return;
                }
            }

            await LoadList();
            await RefreshFreeSpaceAsync();
            SetStatus("Delete complete.");
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            if (_inCancelMode) return;

            await SafeRun(async () =>
            {
                await LoadList();
                await RefreshFreeSpaceAsync();
                RebuildBreadcrumb();
            });
        }

        // ===== Context Menu (tanpa Download) =====
        private async void ctxMenu_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (_inCancelMode) { e.Cancel = true; return; }

            var hasChecked = lvItems.CheckedItems.Count > 0;
            var it = GetSelectedCloudItem();
            if (!hasChecked && it == null) { e.Cancel = true; return; }

            var rel = it != null ? BuildPathForSelected(it, false) : null;
            bool hasLink = false;
            if (rel != null) hasLink = await HasPublicLinkAsync(rel);

            miCreateLink.Visible = (rel != null) && !hasLink;
            miCopyLink.Visible = (rel != null) && hasLink;
            miRemoveLinks.Visible = (rel != null) && hasLink;
            miSep.Visible = true;

            // Tidak ada tombol Download di context menu
            miRename.Enabled = (it != null);
            miDelete.Enabled = true;
        }

        private async void miCreateLink_Click(object sender, EventArgs e) => await SafeRun(CreatePublicLink);
        private async void miCopyLink_Click(object sender, EventArgs e) => await SafeRun(CopyPublicLink);
        private async void miRemoveLinks_Click(object sender, EventArgs e) => await SafeRun(RemovePublicLinks);
        private void miRename_Click(object sender, EventArgs e) => btnRename_Click(sender, e);

        private async Task CreatePublicLink()
        {
            var it = GetSelectedCloudItem();
            if (it == null) { MessageBox.Show("Pilih file atau folder dulu."); return; }

            var rel = BuildPathForSelected(it, false);
            var link = await _share.CreatePublicLinkAsync(rel);

            var shares = await _share.ListSharesAsync(rel);
            var pub = shares.FirstOrDefault(s => s.IsPublic && !string.IsNullOrEmpty(s.Url));

            var key = NormalizeRel(rel);
            _linkCache[key] = pub != null;
            _linkExpiryCache[key] = pub != null ? pub.ExpireDate : (DateTimeOffset?)null;

            SetLinkIndicatorForItem(it, pub != null);
            SetExpiryForItem(it, _linkExpiryCache[key]);

            try { Clipboard.SetText(link); } catch { }
            MessageBox.Show("Public link dibuat dan disalin ke clipboard:\n\n" + link,
                "Share", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async Task CopyPublicLink()
        {
            var it = GetSelectedCloudItem();
            if (it == null) { MessageBox.Show("Pilih file atau folder dulu."); return; }

            var rel = BuildPathForSelected(it, false);
            var shares = await _share.ListSharesAsync(rel);
            var pub = shares.FirstOrDefault(s => s.IsPublic && !string.IsNullOrEmpty(s.Url));
            if (pub == null)
            {
                MessageBox.Show("Belum ada public link. Buat dulu via 'Create Public Link'.",
                    "Share", MessageBoxButtons.OK, MessageBoxIcon.Information);
                var key0 = NormalizeRel(rel);
                _linkCache[key0] = false;
                _linkExpiryCache[key0] = null;
                SetLinkIndicatorForItem(it, false);
                SetExpiryForItem(it, null);
                return;
            }

            var key = NormalizeRel(rel);
            _linkCache[key] = true;
            _linkExpiryCache[key] = pub.ExpireDate;
            SetLinkIndicatorForItem(it, true);
            SetExpiryForItem(it, pub.ExpireDate);

            try { Clipboard.SetText(pub.Url); } catch { }
            MessageBox.Show("Public link disalin ke clipboard:\n\n" + pub.Url,
                "Share", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async Task RemovePublicLinks()
        {
            var it = GetSelectedCloudItem();
            if (it == null) { MessageBox.Show("Pilih file atau folder dulu."); return; }

            var rel = BuildPathForSelected(it, false);
            var shares = await _share.ListSharesAsync(rel);
            var pubs = shares.Where(s => s.IsPublic).ToList();
            if (pubs.Count == 0)
            {
                MessageBox.Show("Tidak ada public link untuk item ini.", "Share",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                var key0 = NormalizeRel(rel);
                _linkCache[key0] = false;
                _linkExpiryCache[key0] = null;
                SetLinkIndicatorForItem(it, false);
                SetExpiryForItem(it, null);
                return;
            }

            if (MessageBox.Show($"Hapus {pubs.Count} public link untuk '{it.Name}'?",
                "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            foreach (var s in pubs) await _share.RemoveShareAsync(s.Id);

            var key = NormalizeRel(rel);
            _linkCache[key] = false;
            _linkExpiryCache[key] = null;
            SetLinkIndicatorForItem(it, false);
            SetExpiryForItem(it, null);

            MessageBox.Show("Public link dihapus.", "Share", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ===== New Folder =====
        private async void btnNewFolder_Click(object sender, EventArgs e)
        {
            var name = ShowInputDialog("New Folder", "Nama folder:", "Folder Baru");
            if (string.IsNullOrWhiteSpace(name)) return;

            name = name.Trim();

            if (name.IndexOfAny(new[] { '/', '\\' }) >= 0)
            {
                MessageBox.Show("Nama folder tidak boleh mengandung '/' atau '\\'.",
                    "Invalid Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var rel = _currentRelPath + name + "/";

            if (await _webdav.ExistsAsync(rel))
            {
                MessageBox.Show("Folder dengan nama tersebut sudah ada.",
                    "New Folder", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            await SafeRun(async () =>
            {
                SetUiBusy(true);
                SetStatus($"Creating folder \"{name}\"…");
                try { await _webdav.CreateDirectoryAsync(rel); }
                finally { SetUiBusy(false); }

                await LoadList();
            });
        }

        // ===== Sorting (klik judul kolom) =====
        private void lvItems_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            if (_inCancelMode) return;

            if (_sortColumn == e.Column)
                _sortOrder = _sortOrder == SortOrder.Ascending ? SortOrder.Descending : SortOrder.Ascending;
            else { _sortColumn = e.Column; _sortOrder = SortOrder.Ascending; }

            lvItems.ListViewItemSorter = new ListViewCloudComparer(_sortColumn, _sortOrder, _currentRelPath, _linkExpiryCache);
            lvItems.Sort();
        }

        private sealed class ListViewCloudComparer : IComparer
        {
            private readonly int _col;
            private readonly SortOrder _order;
            private readonly string _baseRel;
            private readonly Dictionary<string, DateTimeOffset?> _expiry;

            public ListViewCloudComparer(int col, SortOrder order, string baseRel,
                                         Dictionary<string, DateTimeOffset?> expiry)
            {
                _col = col;
                _order = order;
                _baseRel = baseRel ?? string.Empty;
                _expiry = expiry ?? new Dictionary<string, DateTimeOffset?>();
            }

            public int Compare(object x, object y)
            {
                if (_col < 0) return 0;

                var ix = x as ListViewItem; var iy = y as ListViewItem;
                if (ix == null || iy == null) return 0;

                if (_col >= ix.SubItems.Count || _col >= iy.SubItems.Count) return 0;

                var ax = ix.Tag as CloudItem; var ay = iy.Tag as CloudItem;
                if (ax == null || ay == null) return 0;

                // Folder dulu
                if (ax.IsDirectory != ay.IsDirectory)
                    return ax.IsDirectory ? -1 : 1;

                int result;
                switch (_col)
                {
                    case COL_NAME:
                        result = string.Compare(ax.Name, ay.Name, StringComparison.OrdinalIgnoreCase);
                        break;
                    case COL_SIZE:
                        result = CompareNullableLong(ax.Size, ay.Size);
                        break;
                    case COL_MODI:
                        result = CompareNullableDate(ax.LastModified, ay.LastModified);
                        break;
                    case COL_EXPIRE:
                        {
                            var ex = GetExpiry(ax.Name);
                            var ey = GetExpiry(ay.Name);
                            result = CompareNullableDate(ex, ey);
                            break;
                        }
                    default:
                        {
                            string sx = ix.SubItems[_col].Text;
                            string sy = iy.SubItems[_col].Text;
                            result = string.Compare(sx, sy, StringComparison.OrdinalIgnoreCase);
                            break;
                        }
                }
                if (_order == SortOrder.Descending) result = -result;
                return result;
            }

            private DateTimeOffset? GetExpiry(string name)
            {
                var key = Normalize((_baseRel + name));
                DateTimeOffset? val;
                _expiry.TryGetValue(key, out val);
                return val;
            }

            private static string Normalize(string rel)
            { var t = (rel ?? string.Empty).Replace("\\", "/"); return t.TrimEnd('/'); }

            private static int CompareNullableLong(long? a, long? b)
            { long ax = a ?? long.MaxValue, ay = b ?? long.MaxValue; if (ax == ay) return 0; return ax < ay ? -1 : 1; }
            private static int CompareNullableDate(DateTimeOffset? a, DateTimeOffset? b)
            { var ax = a ?? DateTimeOffset.MaxValue; var ay = b ?? DateTimeOffset.MaxValue; return ax.CompareTo(ay); }
        }

        // ===== Helpers =====
        private CloudItem GetSelectedCloudItem()
        {
            if (lvItems.SelectedItems.Count == 0) return null;
            return lvItems.SelectedItems[0].Tag as CloudItem;
        }

        private string BuildPathForSelected(CloudItem it, bool keepTrailingSlashForFolder)
        {
            if (it == null) return null;
            var p = _currentRelPath + it.Name;
            if (it.IsDirectory && keepTrailingSlashForFolder) p += "/";
            return p;
        }

        private string NormalizeRel(string rel)
        {
            var t = (rel ?? string.Empty).Replace("\\", "/");
            return t.TrimEnd('/');
        }

        private async Task<bool> HasPublicLinkAsync(string relativePath)
        {
            var key = NormalizeRel(relativePath);
            if (_linkCache.TryGetValue(key, out var cached))
                return cached;

            var shares = await _share.ListSharesAsync(relativePath);
            var pub = shares.FirstOrDefault(s => s.IsPublic && !string.IsNullOrEmpty(s.Url));
            var hasLink = pub != null;

            _linkCache[key] = hasLink;
            _linkExpiryCache[key] = pub != null ? pub.ExpireDate : (DateTimeOffset?)null;
            return hasLink;
        }

        private async Task PrefetchLinkInfoForVisibleItems()
        {
            var items = lvItems.Items.Cast<ListViewItem>().Take(200).ToList();
            foreach (var lvi in items)
            {
                var it = lvi.Tag as CloudItem;
                if (it == null) continue;

                var rel = _currentRelPath + it.Name;
                var key = NormalizeRel(rel);

                var shares = await _share.ListSharesAsync(rel);
                var pub = shares.FirstOrDefault(s => s.IsPublic && !string.IsNullOrEmpty(s.Url));
                bool has = pub != null;
                DateTimeOffset? exp = pub != null ? pub.ExpireDate : (DateTimeOffset?)null;

                _linkCache[key] = has;
                _linkExpiryCache[key] = exp;

                if (!IsDisposed)
                {
                    try
                    {
                        if (InvokeRequired) BeginInvoke((Action)(() =>
                        {
                            SetLinkIndicator(lvi, has, it.Name);
                            SetExpiryText(lvi, exp);
                        }));
                        else
                        {
                            SetLinkIndicator(lvi, has, it.Name);
                            SetExpiryText(lvi, exp);
                        }
                    }
                    catch { }
                }
            }
        }

        private void SetLinkIndicatorForItem(CloudItem it, bool hasLink)
        {
            foreach (ListViewItem lvi in lvItems.Items)
            {
                if (ReferenceEquals(lvi.Tag, it)) { SetLinkIndicator(lvi, hasLink, it.Name); break; }
            }
        }

        private void SetExpiryForItem(CloudItem it, DateTimeOffset? exp)
        {
            foreach (ListViewItem lvi in lvItems.Items)
            {
                if (ReferenceEquals(lvi.Tag, it)) { SetExpiryText(lvi, exp); break; }
            }
        }

        private void SetLinkIndicator(ListViewItem lvi, bool hasLink, string originalName)
        {
            if (lvi == null) return;
            lvi.Text = hasLink ? ("🔗 " + (originalName ?? "")) : (originalName ?? "");
        }

        private void SetExpiryText(ListViewItem lvi, DateTimeOffset? exp)
        {
            if (lvi == null || lvi.SubItems.Count <= COL_EXPIRE) return;
            lvi.SubItems[COL_EXPIRE].Text = exp.HasValue ? exp.Value.ToString("yyyy-MM-dd") : "";
        }

        private static async Task SafeRun(Func<Task> action)
        {
            try { await action(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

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
    }
}
