using System;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;
using OctoPush.Services;

namespace OctoPush.Forms
{
    public partial class MainForm : Form
    {
        private ConfigService _cfg;
        private WebDavService _webdav;

        // Popup About hanya sekali per proses aplikasi (setiap kali app dibuka)
        private bool _aboutShown = false;

        public MainForm()
        {
            InitializeComponent();
            _cfg = new ConfigService();
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            // Tampilkan popup About saat pertama kali form ditampilkan (per proses)
            ShowAboutPopupOnce();

            _webdav = new WebDavService(_cfg);

            // interval auto refresh dari App.config (opsional)
            int autoSec = ReadInt("MainAutoRefreshSeconds", 60);
            tmrAuto.Interval = Math.Max(5, autoSec) * 1000;

            _ = RefreshStatusesAsync();
            tmrAuto.Start();
        }

        private void ShowAboutPopupOnce()
        {
            if (_aboutShown) return;
            _aboutShown = true;

            using (var dlg = new Form())
            using (var header = new Panel())
            using (var pic = new PictureBox())
            using (var title = new Label())
            using (var subtitle = new Label())
            using (var bodyPanel = new TableLayoutPanel())
            using (var line = new Panel())
            using (var credit1 = new Label())
            using (var linkFauji = new LinkLabel())
            using (var credit2 = new Label())
            using (var linkSafei = new LinkLabel())
            using (var bullets = new Label())
            using (var footer = new Panel())
            using (var version = new Label())
            using (var ok = new Button())
            {
                // ===== Dialog =====
                dlg.Text = "About OctoPush";
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MinimizeBox = false; dlg.MaximizeBox = false; dlg.ShowInTaskbar = false;
                dlg.BackColor = Color.White;
                dlg.ClientSize = new Size(560, 380);

                // ===== Header (accent background) =====
                header.Dock = DockStyle.Top;
                header.Height = 110;
                header.Padding = new Padding(16);
                header.BackColor = Color.FromArgb(18, 32, 47); // deep blue

                // Logo
                pic.Size = new Size(78, 78);
                pic.Location = new Point(16, 16);
                pic.SizeMode = PictureBoxSizeMode.Zoom;
                try { pic.Image = global::OctoPush.Properties.Resources.OctoPush; } catch { /* ignore if missing */ }

                // Title
                title.AutoSize = true;
                title.Location = new Point(110, 20);
                title.ForeColor = Color.White;
                title.Font = new Font("Segoe UI Semibold", 18f, FontStyle.Bold);
                title.Text = "OctoPush";

                // Subtitle
                subtitle.AutoSize = true;
                subtitle.Location = new Point(112, 56);
                subtitle.ForeColor = Color.Gainsboro;
                subtitle.Font = new Font("Segoe UI", 10.5f, FontStyle.Regular);
                subtitle.Text = "Fast, simple, and reliable file operations across Cloud and FTP.";

                header.Controls.Add(pic);
                header.Controls.Add(title);
                header.Controls.Add(subtitle);

                // ===== Body =====
                bodyPanel.Dock = DockStyle.Fill;
                bodyPanel.Padding = new Padding(18, 12, 18, 0);
                bodyPanel.ColumnCount = 1;
                bodyPanel.RowCount = 6;
                bodyPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 8));   // top spacer
                bodyPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 2));   // line
                bodyPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 16));  // spacer
                bodyPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // credit1 + link
                bodyPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // credit2 + link
                bodyPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // bullets

                // Divider line
                line.Height = 2;
                line.Dock = DockStyle.Top;
                line.BackColor = Color.FromArgb(230, 235, 240);

                // Credits
                credit1.AutoSize = true;
                credit1.Font = new Font("Segoe UI", 10f);
                credit1.Text = "Previously known as MartinFTP, created by ";
                // Link Fauji
                linkFauji.AutoSize = true;
                linkFauji.Font = new Font("Segoe UI", 10f, FontStyle.Underline);
                linkFauji.LinkBehavior = LinkBehavior.HoverUnderline;
                linkFauji.Text = "Muhammad Fauji";
                linkFauji.Links.Clear();
                linkFauji.Links.Add(0, linkFauji.Text.Length, "https://www.linkedin.com/in/mfauji/");
                linkFauji.LinkClicked += (s, e) =>
                {
                    try
                    {
                        var target = e.Link.LinkData?.ToString();
                        if (!string.IsNullOrWhiteSpace(target))
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(target) { UseShellExecute = true });
                    }
                    catch { }
                };

                var credit1Panel = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoSize = true,
                    FlowDirection = FlowDirection.LeftToRight,
                    WrapContents = true,
                    Margin = new Padding(0)
                };
                credit1Panel.Controls.Add(credit1);
                credit1Panel.Controls.Add(linkFauji);

                credit2.AutoSize = true;
                credit2.Font = new Font("Segoe UI", 10f);
                credit2.Text = "OctoPush is an upgraded evolution of MartinFTP by ";
                // Link Safei
                linkSafei.AutoSize = true;
                linkSafei.Font = new Font("Segoe UI", 10f, FontStyle.Underline);
                linkSafei.LinkBehavior = LinkBehavior.HoverUnderline;
                linkSafei.Text = "Muhamad Safei";
                linkSafei.Links.Clear();
                linkSafei.Links.Add(0, linkSafei.Text.Length, "https://www.linkedin.com/in/msafei/");
                linkSafei.LinkClicked += (s, e) =>
                {
                    try
                    {
                        var target = e.Link.LinkData?.ToString();
                        if (!string.IsNullOrWhiteSpace(target))
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(target) { UseShellExecute = true });
                    }
                    catch { }
                };

                var credit2Panel = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoSize = true,
                    FlowDirection = FlowDirection.LeftToRight,
                    WrapContents = true,
                    Margin = new Padding(0, 0, 0, 6)
                };
                credit2Panel.Controls.Add(credit2);
                credit2Panel.Controls.Add(linkSafei);

                // Bullets / highlights
                bullets.AutoSize = false;
                bullets.Dock = DockStyle.Fill;
                bullets.Font = new Font("Segoe UI", 10f);
                bullets.Padding = new Padding(0, 8, 0, 0);
                bullets.Text =
                    "Key highlights:\n" +
                    "• One-click access to Cloud and FTP workspaces\n" +
                    "• Smart size checks before upload (prevents out-of-space errors)\n" +
                    "• Batch operations with clear progress & cancel anytime\n" +
                    "• Clean UI with quick sorting, breadcrumbs, and link sharing";

                // Add to body panel
                bodyPanel.Controls.Add(new Panel());          // spacer
                bodyPanel.Controls.Add(line);                 // divider
                bodyPanel.Controls.Add(new Panel());          // spacer
                bodyPanel.Controls.Add(credit1Panel);
                bodyPanel.Controls.Add(credit2Panel);
                bodyPanel.Controls.Add(bullets);

                // ===== Footer =====
                footer.Dock = DockStyle.Bottom;
                footer.Height = 56;
                footer.Padding = new Padding(18, 8, 18, 12);
                footer.BackColor = Color.FromArgb(248, 250, 252);

                version.AutoSize = true;
                version.Font = new Font("Segoe UI", 9f);
                version.ForeColor = Color.DimGray;
                version.Text = $"Version {Application.ProductVersion}";
                version.Location = new Point(18, 18);

                ok.Text = "OK";
                ok.Width = 110; ok.Height = 34;
                ok.Anchor = AnchorStyles.Right | AnchorStyles.Top;
                ok.Location = new Point(dlg.ClientSize.Width - ok.Width - 18, 10);
                ok.BackColor = Color.FromArgb(33, 150, 243);
                ok.ForeColor = Color.White;
                ok.FlatStyle = FlatStyle.Flat;
                ok.FlatAppearance.BorderSize = 0;
                ok.DialogResult = DialogResult.OK;

                footer.Controls.Add(version);
                footer.Controls.Add(ok);

                // Layout anchoring for OK button on resize safety
                footer.Resize += (s, e) =>
                {
                    ok.Left = footer.Width - ok.Width - 18;
                    ok.Top = (footer.Height - ok.Height) / 2;
                };

                // ===== Compose dialog =====
                dlg.Controls.Add(bodyPanel);
                dlg.Controls.Add(footer);
                dlg.Controls.Add(header);
                dlg.AcceptButton = ok;

                dlg.ShowDialog(this);
            }
        }

        private async Task RefreshStatusesAsync()
        {
            SetChecking(lblCloudStatus, btnOpenCloud);
            SetChecking(lblFtpStatus, btnOpenFtp);

            int timeoutMs = ReadInt("MainCheckTimeoutMs", 10000);

            var cloudTask = CheckCloudWithTimeoutAsync(timeoutMs);
            var ftpTask = CheckFtpWithTimeoutAsync(timeoutMs);

            bool cloudOk = await cloudTask;
            bool ftpOk = await ftpTask;

            // Update status dasar + enable tombol
            SetStatus(lblCloudStatus, btnOpenCloud, cloudOk);
            SetStatus(lblFtpStatus, btnOpenFtp, ftpOk);

            // Tampilkan free space Cloud + ALWAYS trigger alert jika di bawah threshold (tiap refresh)
            if (cloudOk)
            {
                try
                {
                    var quota = await _webdav.GetDiskStatsSmartAsync(); // (Used, Free, Total)
                    long free = quota.Item2;  // <=0 = unknown
                    string freeTxt = (free > 0)
                        ? OctoPush.Helpers.SizeFormatter.Humanize(free)
                        : "Unknown";

                    lblCloudStatus.Text = $"Status: Connected — Free {freeTxt}";
                    lblCloudStatus.ForeColor = Color.ForestGreen;

                    // Ambang dari ConfigService (dibaca dari CloudFreeAlertKB → bytes)
                    long threshold = _cfg.CloudFreeAlertBytes > 0
                        ? _cfg.CloudFreeAlertBytes
                        : 100L * 1024 * 1024; // fallback 100MB

                    if (free > 0 && free < threshold)
                    {
                        var thTxt = OctoPush.Helpers.SizeFormatter.Humanize(threshold) ?? "threshold";
                        MessageBox.Show(
                            "Storage Almost Full\n\n" +
                            $"Cloud free space ({freeTxt}) is below the alert threshold ({thTxt}).",
                            "Storage Almost Full",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                }
                catch
                {
                    // jika gagal baca kuota, biarkan teks default “Connected”
                }
            }

            // Jika FTP tidak connected & credential kosong → tawarkan input
            if (!ftpOk && MissingFtpCredentials())
            {
                bool allowShare = _cfg.AllowShareFtpCredentials;

                var ask = MessageBox.Show(
                    "FTP is not connected and credentials are missing.\nDo you want to add FTP credentials now?",
                    "FTP Credentials",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (ask == DialogResult.Yes)
                {
                    if (ShowFtpCredentialDialog(out var baseUrl, out var user, out var pass, out var passive))
                    {
                        if (allowShare)
                        {
                            TrySaveAppSetting("FtpBaseUrl", baseUrl);
                            TrySaveAppSetting("FtpUsername", user);
                            TrySaveAppSetting("FtpPassword", pass);
                            TrySaveAppSetting("FtpPassive", passive ? "true" : "false");
                            ConfigurationManager.RefreshSection("appSettings");
                        }

                        // Reload config & service
                        _cfg = new ConfigService();
                        _webdav?.Dispose();
                        _webdav = new WebDavService(_cfg);

                        // Coba refresh lagi
                        await RefreshStatusesAsync();
                    }
                }
            }
        }

        private static void SetChecking(Label lbl, Button btn)
        {
            if (lbl != null)
            {
                lbl.Text = "Status: Checking…";
                lbl.ForeColor = SystemColors.ControlText;
            }
            if (btn != null) btn.Enabled = false;
        }

        private static void SetStatus(Label lbl, Button btn, bool ok)
        {
            if (lbl != null)
            {
                lbl.Text = ok ? "Status: Connected" : "Status: Not connected";
                lbl.ForeColor = ok ? Color.ForestGreen : Color.Firebrick;
            }
            if (btn != null) btn.Enabled = ok;
        }

        private async Task<bool> CheckCloudWithTimeoutAsync(int timeoutMs)
        {
            try
            {
                var op = _webdav.ListAsync(""); // ping cloud
                var done = await Task.WhenAny(op, Task.Delay(timeoutMs));
                if (done != op) return false;
                await op; // propagate exceptions
                return true;
            }
            catch { return false; }
        }

        private async Task<bool> CheckFtpWithTimeoutAsync(int timeoutMs)
        {
            try
            {
                var baseUrl = _cfg.FtpBaseUrl;
                if (string.IsNullOrWhiteSpace(baseUrl)) return false;

                var req = (FtpWebRequest)WebRequest.Create(baseUrl.TrimEnd('/') + "/");
                req.Method = WebRequestMethods.Ftp.ListDirectory;
                req.Credentials = new NetworkCredential(_cfg.FtpUsername, _cfg.FtpPassword);
                req.UsePassive = _cfg.FtpPassive;
                int t = Math.Max(5, _cfg.FtpConnectTimeoutSec) * 1000;
                req.Timeout = t;
                req.ReadWriteTimeout = t;

                var op = req.GetResponseAsync();
                var done = await Task.WhenAny(op, Task.Delay(timeoutMs));
                if (done != op) return false;
                using (var resp = (FtpWebResponse)await op) { }
                return true;
            }
            catch { return false; }
        }

        private bool MissingFtpCredentials()
        {
            return string.IsNullOrWhiteSpace(_cfg.FtpBaseUrl)
                || string.IsNullOrWhiteSpace(_cfg.FtpUsername)
                || string.IsNullOrWhiteSpace(_cfg.FtpPassword);
        }

        private bool ShowFtpCredentialDialog(out string baseUrl, out string username, out string password, out bool passive)
        {
            baseUrl = username = password = string.Empty; passive = true;

            using (var f = new Form())
            using (var lb1 = new Label())
            using (var lb2 = new Label())
            using (var lb3 = new Label())
            using (var tb1 = new TextBox())
            using (var tb2 = new TextBox())
            using (var tb3 = new TextBox())
            using (var chk = new CheckBox())
            using (var ok = new Button())
            using (var cancel = new Button())
            {
                f.Text = "FTP Credentials";
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.StartPosition = FormStartPosition.CenterParent;
                f.MinimizeBox = false; f.MaximizeBox = false; f.ShowInTaskbar = false;
                f.ClientSize = new Size(420, 210);

                lb1.Text = "FTP Base URL:";
                lb1.Left = 12; lb1.Top = 16; lb1.Width = 120;

                tb1.Left = 140; tb1.Top = 12; tb1.Width = 260;
                tb1.Text = _cfg.FtpBaseUrl ?? "";

                lb2.Text = "Username:";
                lb2.Left = 12; lb2.Top = 50; lb2.Width = 120;

                tb2.Left = 140; tb2.Top = 46; tb2.Width = 260;
                tb2.Text = _cfg.FtpUsername ?? "";

                lb3.Text = "Password:";
                lb3.Left = 12; lb3.Top = 84; lb3.Width = 120;

                tb3.Left = 140; tb3.Top = 80; tb3.Width = 260;
                tb3.UseSystemPasswordChar = true;
                tb3.Text = _cfg.FtpPassword ?? "";

                chk.Text = "Use Passive";
                chk.Left = 140; chk.Top = 114; chk.Width = 120;
                chk.Checked = _cfg.FtpPassive;

                ok.Text = "Save";
                ok.Left = 220; ok.Top = 150; ok.Width = 80;
                ok.DialogResult = DialogResult.OK;

                cancel.Text = "Cancel";
                cancel.Left = 310; cancel.Top = 150; cancel.Width = 90;
                cancel.DialogResult = DialogResult.Cancel;

                f.Controls.AddRange(new Control[] { lb1, tb1, lb2, tb2, lb3, tb3, chk, ok, cancel });
                f.AcceptButton = ok; f.CancelButton = cancel;

                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    baseUrl = tb1.Text?.Trim();
                    username = tb2.Text?.Trim();
                    password = tb3.Text ?? "";
                    passive = chk.Checked;

                    if (string.IsNullOrWhiteSpace(baseUrl) ||
                        string.IsNullOrWhiteSpace(username) ||
                        string.IsNullOrWhiteSpace(password))
                    {
                        MessageBox.Show("All fields are required.", "FTP Credentials",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    return true;
                }
                return false;
            }
        }

        private static void TrySaveAppSetting(string key, string value)
        {
            try
            {
                var cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                var s = cfg.AppSettings.Settings[key];
                if (s == null) cfg.AppSettings.Settings.Add(key, value ?? "");
                else s.Value = value ?? "";
                cfg.Save(ConfigurationSaveMode.Modified);
            }
            catch
            {
                // abaikan jika lokasi tidak bisa ditulis
            }
        }

        private static int ReadInt(string key, int def)
            => int.TryParse(ConfigurationManager.AppSettings[key], out var v) ? v : def;

        private void btnOpenCloud_Click(object sender, EventArgs e)
        {
            try { new CloudForm().Show(this); }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Open Cloud", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOpenFtp_Click(object sender, EventArgs e)
        {
            try { new FtpForm().Show(this); }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Open FTP", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnRefreshNow_Click(object sender, EventArgs e)
            => await RefreshStatusesAsync();

        private async void tmrAuto_Tick(object sender, EventArgs e)
            => await RefreshStatusesAsync();
    }
}
