using System.Drawing;
using System.Windows.Forms;

namespace OctoPush.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private TableLayoutPanel layoutRoot;

        private Panel cardCloud;
        private Panel cardFtp;

        private TableLayoutPanel gridCloud;
        private TableLayoutPanel gridFtp;

        private Label lblCloudTitle;
        private Label lblCloudStatus;
        private Button btnOpenCloud;
        private Panel spacerCloud;

        private Label lblFtpTitle;
        private Label lblFtpStatus;
        private Button btnOpenFtp;
        private Panel spacerFtp;

        private Button btnRefreshNow;
        private Timer tmrAuto;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                tmrAuto?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.layoutRoot = new System.Windows.Forms.TableLayoutPanel();
            this.cardCloud = new System.Windows.Forms.Panel();
            this.gridCloud = new System.Windows.Forms.TableLayoutPanel();
            this.lblCloudTitle = new System.Windows.Forms.Label();
            this.btnOpenCloud = new System.Windows.Forms.Button();
            this.lblCloudStatus = new System.Windows.Forms.Label();
            this.spacerCloud = new System.Windows.Forms.Panel();
            this.cardFtp = new System.Windows.Forms.Panel();
            this.gridFtp = new System.Windows.Forms.TableLayoutPanel();
            this.lblFtpTitle = new System.Windows.Forms.Label();
            this.btnOpenFtp = new System.Windows.Forms.Button();
            this.lblFtpStatus = new System.Windows.Forms.Label();
            this.spacerFtp = new System.Windows.Forms.Panel();
            this.btnRefreshNow = new System.Windows.Forms.Button();
            this.tmrAuto = new System.Windows.Forms.Timer(this.components);
            this.layoutRoot.SuspendLayout();
            this.cardCloud.SuspendLayout();
            this.gridCloud.SuspendLayout();
            this.cardFtp.SuspendLayout();
            this.gridFtp.SuspendLayout();
            this.SuspendLayout();
            // 
            // layoutRoot
            // 
            this.layoutRoot.BackColor = System.Drawing.Color.Transparent;
            this.layoutRoot.ColumnCount = 1;
            this.layoutRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutRoot.Controls.Add(this.cardCloud, 0, 0);
            this.layoutRoot.Controls.Add(this.cardFtp, 0, 1);
            this.layoutRoot.Controls.Add(this.btnRefreshNow, 0, 2);
            this.layoutRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutRoot.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.layoutRoot.Location = new System.Drawing.Point(0, 0);
            this.layoutRoot.Name = "layoutRoot";
            this.layoutRoot.Padding = new System.Windows.Forms.Padding(18, 17, 18, 17);
            this.layoutRoot.RowCount = 3;
            this.layoutRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 107F));
            this.layoutRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 107F));
            this.layoutRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutRoot.Size = new System.Drawing.Size(480, 299);
            this.layoutRoot.TabIndex = 0;
            // 
            // cardCloud
            // 
            this.cardCloud.BackColor = System.Drawing.Color.White;
            this.cardCloud.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardCloud.Controls.Add(this.gridCloud);
            this.cardCloud.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardCloud.Location = new System.Drawing.Point(18, 17);
            this.cardCloud.Margin = new System.Windows.Forms.Padding(0, 0, 0, 15);
            this.cardCloud.Name = "cardCloud";
            this.cardCloud.Padding = new System.Windows.Forms.Padding(16, 15, 16, 15);
            this.cardCloud.Size = new System.Drawing.Size(444, 92);
            this.cardCloud.TabIndex = 0;
            // 
            // gridCloud
            // 
            this.gridCloud.BackColor = System.Drawing.Color.White;
            this.gridCloud.ColumnCount = 2;
            this.gridCloud.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.gridCloud.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 149F));
            this.gridCloud.Controls.Add(this.lblCloudTitle, 0, 0);
            this.gridCloud.Controls.Add(this.btnOpenCloud, 1, 0);
            this.gridCloud.Controls.Add(this.lblCloudStatus, 0, 1);
            this.gridCloud.Controls.Add(this.spacerCloud, 1, 1);
            this.gridCloud.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCloud.Location = new System.Drawing.Point(16, 15);
            this.gridCloud.Name = "gridCloud";
            this.gridCloud.RowCount = 2;
            this.gridCloud.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.gridCloud.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.gridCloud.Size = new System.Drawing.Size(410, 60);
            this.gridCloud.TabIndex = 0;
            // 
            // lblCloudTitle
            // 
            this.lblCloudTitle.AutoSize = true;
            this.lblCloudTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCloudTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblCloudTitle.Location = new System.Drawing.Point(0, 0);
            this.lblCloudTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblCloudTitle.Name = "lblCloudTitle";
            this.lblCloudTitle.Size = new System.Drawing.Size(261, 30);
            this.lblCloudTitle.TabIndex = 0;
            this.lblCloudTitle.Text = "☁  Cloud";
            // 
            // btnOpenCloud
            // 
            this.btnOpenCloud.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnOpenCloud.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnOpenCloud.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnOpenCloud.Location = new System.Drawing.Point(273, 0);
            this.btnOpenCloud.Margin = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.btnOpenCloud.Name = "btnOpenCloud";
            this.btnOpenCloud.Size = new System.Drawing.Size(137, 30);
            this.btnOpenCloud.TabIndex = 1;
            this.btnOpenCloud.Text = "Open Cloud";
            this.btnOpenCloud.Click += new System.EventHandler(this.btnOpenCloud_Click);
            // 
            // lblCloudStatus
            // 
            this.lblCloudStatus.AutoSize = true;
            this.lblCloudStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCloudStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCloudStatus.Location = new System.Drawing.Point(0, 39);
            this.lblCloudStatus.Margin = new System.Windows.Forms.Padding(0, 9, 0, 0);
            this.lblCloudStatus.Name = "lblCloudStatus";
            this.lblCloudStatus.Size = new System.Drawing.Size(261, 21);
            this.lblCloudStatus.TabIndex = 2;
            this.lblCloudStatus.Text = "Status: Checking…";
            // 
            // spacerCloud
            // 
            this.spacerCloud.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spacerCloud.Location = new System.Drawing.Point(261, 30);
            this.spacerCloud.Margin = new System.Windows.Forms.Padding(0);
            this.spacerCloud.Name = "spacerCloud";
            this.spacerCloud.Size = new System.Drawing.Size(149, 30);
            this.spacerCloud.TabIndex = 3;
            // 
            // cardFtp
            // 
            this.cardFtp.BackColor = System.Drawing.Color.White;
            this.cardFtp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardFtp.Controls.Add(this.gridFtp);
            this.cardFtp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardFtp.Location = new System.Drawing.Point(18, 124);
            this.cardFtp.Margin = new System.Windows.Forms.Padding(0, 0, 0, 15);
            this.cardFtp.Name = "cardFtp";
            this.cardFtp.Padding = new System.Windows.Forms.Padding(16, 15, 16, 15);
            this.cardFtp.Size = new System.Drawing.Size(444, 92);
            this.cardFtp.TabIndex = 1;
            // 
            // gridFtp
            // 
            this.gridFtp.BackColor = System.Drawing.Color.White;
            this.gridFtp.ColumnCount = 2;
            this.gridFtp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.gridFtp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 149F));
            this.gridFtp.Controls.Add(this.lblFtpTitle, 0, 0);
            this.gridFtp.Controls.Add(this.btnOpenFtp, 1, 0);
            this.gridFtp.Controls.Add(this.lblFtpStatus, 0, 1);
            this.gridFtp.Controls.Add(this.spacerFtp, 1, 1);
            this.gridFtp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridFtp.Location = new System.Drawing.Point(16, 15);
            this.gridFtp.Name = "gridFtp";
            this.gridFtp.RowCount = 2;
            this.gridFtp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.gridFtp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.gridFtp.Size = new System.Drawing.Size(410, 60);
            this.gridFtp.TabIndex = 0;
            // 
            // lblFtpTitle
            // 
            this.lblFtpTitle.AutoSize = true;
            this.lblFtpTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFtpTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblFtpTitle.Location = new System.Drawing.Point(0, 0);
            this.lblFtpTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblFtpTitle.Name = "lblFtpTitle";
            this.lblFtpTitle.Size = new System.Drawing.Size(261, 30);
            this.lblFtpTitle.TabIndex = 0;
            this.lblFtpTitle.Text = "📁  FTP";
            // 
            // btnOpenFtp
            // 
            this.btnOpenFtp.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnOpenFtp.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnOpenFtp.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnOpenFtp.Location = new System.Drawing.Point(273, 0);
            this.btnOpenFtp.Margin = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.btnOpenFtp.Name = "btnOpenFtp";
            this.btnOpenFtp.Size = new System.Drawing.Size(137, 30);
            this.btnOpenFtp.TabIndex = 1;
            this.btnOpenFtp.Text = "Open FTP";
            this.btnOpenFtp.Click += new System.EventHandler(this.btnOpenFtp_Click);
            // 
            // lblFtpStatus
            // 
            this.lblFtpStatus.AutoSize = true;
            this.lblFtpStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFtpStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFtpStatus.Location = new System.Drawing.Point(0, 39);
            this.lblFtpStatus.Margin = new System.Windows.Forms.Padding(0, 9, 0, 0);
            this.lblFtpStatus.Name = "lblFtpStatus";
            this.lblFtpStatus.Size = new System.Drawing.Size(261, 21);
            this.lblFtpStatus.TabIndex = 2;
            this.lblFtpStatus.Text = "Status: Checking…";
            // 
            // spacerFtp
            // 
            this.spacerFtp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spacerFtp.Location = new System.Drawing.Point(261, 30);
            this.spacerFtp.Margin = new System.Windows.Forms.Padding(0);
            this.spacerFtp.Name = "spacerFtp";
            this.spacerFtp.Size = new System.Drawing.Size(149, 30);
            this.spacerFtp.TabIndex = 3;
            // 
            // btnRefreshNow
            // 
            this.btnRefreshNow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRefreshNow.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRefreshNow.Location = new System.Drawing.Point(21, 234);
            this.btnRefreshNow.Name = "btnRefreshNow";
            this.btnRefreshNow.Size = new System.Drawing.Size(438, 45);
            this.btnRefreshNow.TabIndex = 2;
            this.btnRefreshNow.Text = "Refresh";
            this.btnRefreshNow.Click += new System.EventHandler(this.btnRefreshNow_Click);
            // 
            // tmrAuto
            // 
            this.tmrAuto.Interval = 60000;
            this.tmrAuto.Tick += new System.EventHandler(this.tmrAuto_Tick);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(480, 299);
            this.Controls.Add(this.layoutRoot);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OctoPush — Dashboard";
            this.Shown += new System.EventHandler(this.MainForm_Shown);
            this.layoutRoot.ResumeLayout(false);
            this.cardCloud.ResumeLayout(false);
            this.gridCloud.ResumeLayout(false);
            this.gridCloud.PerformLayout();
            this.cardFtp.ResumeLayout(false);
            this.gridFtp.ResumeLayout(false);
            this.gridFtp.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
