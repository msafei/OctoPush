// Forms/FtpForm.Designer.cs
using System;
using System.Windows.Forms;

namespace OctoPush.Forms
{
    partial class FtpForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.ListView lvFiles;
        private System.Windows.Forms.ColumnHeader columnHeaderName;
        private System.Windows.Forms.ColumnHeader columnHeaderSize;
        private System.Windows.Forms.ColumnHeader columnHeaderDate;
        private System.Windows.Forms.ImageList imageListIcons;

        private System.Windows.Forms.Button btnUpload;          // "FTP to Cloud" (jadi Cancel saat upload cloud)
        private System.Windows.Forms.Button btnDownload;        // "FTP to Local" (jadi Cancel saat download local)
        private System.Windows.Forms.Button btnRefresh;         // Refresh list FTP & status
        private System.Windows.Forms.Button btnUploadFileFtp;   // NEW: Upload File -> FTP
        private System.Windows.Forms.Button btnUploadFolderFtp; // NEW: Upload Folder -> FTP (zip dulu)

        private System.Windows.Forms.ComboBox cbFolderTarget;   // dropdown target cloud (blank untuk root)
        private System.Windows.Forms.FlowLayoutPanel flowBreadcrumb;

        private System.Windows.Forms.GroupBox groupBoxList;
        private System.Windows.Forms.GroupBox groupBoxStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label labelCloud;

        private System.Windows.Forms.ContextMenuStrip ctxList;
        private System.Windows.Forms.ToolStripMenuItem miNewFolder;
        private System.Windows.Forms.ToolStripMenuItem miRename;
        private System.Windows.Forms.ToolStripMenuItem miDelete; // moved back into context menu
        private System.Windows.Forms.ToolStripSeparator miSep1;
        private System.Windows.Forms.ToolStripMenuItem miDownload;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FtpForm));
            this.lvFiles = new System.Windows.Forms.ListView();
            this.columnHeaderName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderSize = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderDate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.imageListIcons = new System.Windows.Forms.ImageList(this.components);
            this.ctxList = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miNewFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.miRename = new System.Windows.Forms.ToolStripMenuItem();
            this.miDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.miSep1 = new System.Windows.Forms.ToolStripSeparator();
            this.miDownload = new System.Windows.Forms.ToolStripMenuItem();
            this.btnUpload = new System.Windows.Forms.Button();
            this.btnDownload = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnUploadFileFtp = new System.Windows.Forms.Button();
            this.btnUploadFolderFtp = new System.Windows.Forms.Button();
            this.cbFolderTarget = new System.Windows.Forms.ComboBox();
            this.flowBreadcrumb = new System.Windows.Forms.FlowLayoutPanel();
            this.groupBoxList = new System.Windows.Forms.GroupBox();
            this.groupBoxStatus = new System.Windows.Forms.GroupBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.labelCloud = new System.Windows.Forms.Label();
            this.lblCloudFree = new System.Windows.Forms.Label();
            this.lblConn = new System.Windows.Forms.Label();
            this.ctxList.SuspendLayout();
            this.groupBoxList.SuspendLayout();
            this.groupBoxStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // lvFiles
            // 
            this.lvFiles.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvFiles.CheckBoxes = true;
            this.lvFiles.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderName,
            this.columnHeaderSize,
            this.columnHeaderDate});
            this.lvFiles.ContextMenuStrip = this.ctxList;
            this.lvFiles.FullRowSelect = true;
            this.lvFiles.GridLines = true;
            this.lvFiles.HideSelection = false;
            this.lvFiles.Location = new System.Drawing.Point(6, 39);
            this.lvFiles.Name = "lvFiles";
            this.lvFiles.Size = new System.Drawing.Size(795, 345);
            this.lvFiles.SmallImageList = this.imageListIcons;
            this.lvFiles.TabIndex = 7;
            this.lvFiles.UseCompatibleStateImageBehavior = false;
            this.lvFiles.View = System.Windows.Forms.View.Details;
            this.lvFiles.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.lvFiles_ColumnClick);
            this.lvFiles.ItemActivate += new System.EventHandler(this.lvFiles_ItemActivate);
            // 
            // columnHeaderName
            // 
            this.columnHeaderName.Text = "Name";
            this.columnHeaderName.Width = 520;
            // 
            // columnHeaderSize
            // 
            this.columnHeaderSize.Text = "Size";
            this.columnHeaderSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnHeaderSize.Width = 140;
            // 
            // columnHeaderDate
            // 
            this.columnHeaderDate.Text = "Date Modified";
            this.columnHeaderDate.Width = 220;
            // 
            // imageListIcons
            // 
            this.imageListIcons.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            this.imageListIcons.ImageSize = new System.Drawing.Size(16, 16);
            this.imageListIcons.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // ctxList
            // 
            this.ctxList.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.ctxList.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miNewFolder,
            this.miRename,
            this.miDelete,
            this.miSep1,
            this.miDownload});
            this.ctxList.Name = "ctxList";
            this.ctxList.Size = new System.Drawing.Size(155, 106);
            // 
            // miNewFolder
            // 
            this.miNewFolder.Name = "miNewFolder";
            this.miNewFolder.Size = new System.Drawing.Size(154, 24);
            this.miNewFolder.Text = "New Folder";
            this.miNewFolder.Click += new System.EventHandler(this.miNewFolder_Click);
            // 
            // miRename
            // 
            this.miRename.Name = "miRename";
            this.miRename.Size = new System.Drawing.Size(154, 24);
            this.miRename.Text = "Rename";
            this.miRename.Click += new System.EventHandler(this.miRename_Click);
            // 
            // miDelete
            // 
            this.miDelete.Name = "miDelete";
            this.miDelete.Size = new System.Drawing.Size(154, 24);
            this.miDelete.Text = "Delete";
            this.miDelete.Click += new System.EventHandler(this.miDelete_Click);
            // 
            // miSep1
            // 
            this.miSep1.Name = "miSep1";
            this.miSep1.Size = new System.Drawing.Size(151, 6);
            // 
            // miDownload
            // 
            this.miDownload.Name = "miDownload";
            this.miDownload.Size = new System.Drawing.Size(154, 24);
            this.miDownload.Text = "Download";
            this.miDownload.Click += new System.EventHandler(this.miDownload_Click);
            // 
            // btnUpload
            // 
            this.btnUpload.Location = new System.Drawing.Point(230, 67);
            this.btnUpload.Name = "btnUpload";
            this.btnUpload.Size = new System.Drawing.Size(188, 44);
            this.btnUpload.TabIndex = 4;
            this.btnUpload.Text = "FTP to Cloud";
            this.btnUpload.UseVisualStyleBackColor = true;
            this.btnUpload.Click += new System.EventHandler(this.btnUpload_Click);
            // 
            // btnDownload
            // 
            this.btnDownload.Location = new System.Drawing.Point(12, 67);
            this.btnDownload.Name = "btnDownload";
            this.btnDownload.Size = new System.Drawing.Size(199, 44);
            this.btnDownload.TabIndex = 3;
            this.btnDownload.Text = "FTP to Local";
            this.btnDownload.UseVisualStyleBackColor = true;
            this.btnDownload.Click += new System.EventHandler(this.btnDownload_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(729, 21);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(90, 26);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnUploadFileFtp
            // 
            this.btnUploadFileFtp.Location = new System.Drawing.Point(427, 67);
            this.btnUploadFileFtp.Name = "btnUploadFileFtp";
            this.btnUploadFileFtp.Size = new System.Drawing.Size(188, 44);
            this.btnUploadFileFtp.TabIndex = 6;
            this.btnUploadFileFtp.Text = "Upload File to FTP";
            this.btnUploadFileFtp.UseVisualStyleBackColor = true;
            this.btnUploadFileFtp.Click += new System.EventHandler(this.btnUploadFileFtp_Click);
            // 
            // btnUploadFolderFtp
            // 
            this.btnUploadFolderFtp.Location = new System.Drawing.Point(621, 67);
            this.btnUploadFolderFtp.Name = "btnUploadFolderFtp";
            this.btnUploadFolderFtp.Size = new System.Drawing.Size(198, 44);
            this.btnUploadFolderFtp.TabIndex = 7;
            this.btnUploadFolderFtp.Text = "Upload Folder to FTP";
            this.btnUploadFolderFtp.UseVisualStyleBackColor = true;
            this.btnUploadFolderFtp.Click += new System.EventHandler(this.btnUploadFolderFtp_Click);
            // 
            // cbFolderTarget
            // 
            this.cbFolderTarget.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFolderTarget.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cbFolderTarget.Location = new System.Drawing.Point(110, 21);
            this.cbFolderTarget.Name = "cbFolderTarget";
            this.cbFolderTarget.Size = new System.Drawing.Size(613, 26);
            this.cbFolderTarget.TabIndex = 5;
            this.cbFolderTarget.SelectedIndexChanged += new System.EventHandler(this.cbFolderTarget_SelectedIndexChanged);
            // 
            // flowBreadcrumb
            // 
            this.flowBreadcrumb.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowBreadcrumb.AutoSize = true;
            this.flowBreadcrumb.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.flowBreadcrumb.Location = new System.Drawing.Point(6, 13);
            this.flowBreadcrumb.Name = "flowBreadcrumb";
            this.flowBreadcrumb.Size = new System.Drawing.Size(791, 24);
            this.flowBreadcrumb.TabIndex = 6;
            // 
            // groupBoxList
            // 
            this.groupBoxList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxList.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBoxList.Controls.Add(this.flowBreadcrumb);
            this.groupBoxList.Controls.Add(this.lvFiles);
            this.groupBoxList.Location = new System.Drawing.Point(12, 117);
            this.groupBoxList.Name = "groupBoxList";
            this.groupBoxList.Size = new System.Drawing.Size(807, 390);
            this.groupBoxList.TabIndex = 8;
            this.groupBoxList.TabStop = false;
            // 
            // groupBoxStatus
            // 
            this.groupBoxStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxStatus.Controls.Add(this.lblConn);
            this.groupBoxStatus.Controls.Add(this.lblCloudFree);
            this.groupBoxStatus.Controls.Add(this.lblStatus);
            this.groupBoxStatus.Location = new System.Drawing.Point(12, 513);
            this.groupBoxStatus.Name = "groupBoxStatus";
            this.groupBoxStatus.Size = new System.Drawing.Size(807, 68);
            this.groupBoxStatus.TabIndex = 1;
            this.groupBoxStatus.TabStop = false;
            this.groupBoxStatus.Text = "Status";
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatus.Location = new System.Drawing.Point(10, 21);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(787, 23);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "Ready.";
            // 
            // labelCloud
            // 
            this.labelCloud.AutoSize = true;
            this.labelCloud.Location = new System.Drawing.Point(12, 26);
            this.labelCloud.Name = "labelCloud";
            this.labelCloud.Size = new System.Drawing.Size(84, 16);
            this.labelCloud.TabIndex = 2;
            this.labelCloud.Text = "Cloud Folder";
            // 
            // lblCloudFree
            // 
            this.lblCloudFree.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCloudFree.Location = new System.Drawing.Point(130, 37);
            this.lblCloudFree.Name = "lblCloudFree";
            this.lblCloudFree.Size = new System.Drawing.Size(162, 26);
            this.lblCloudFree.TabIndex = 11;
            this.lblCloudFree.Text = "Cloud Free: Loading…";
            this.lblCloudFree.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblConn
            // 
            this.lblConn.Location = new System.Drawing.Point(10, 37);
            this.lblConn.Name = "lblConn";
            this.lblConn.Size = new System.Drawing.Size(150, 26);
            this.lblConn.TabIndex = 12;
            this.lblConn.Text = "Connection: Checking…";
            this.lblConn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FtpForm
            // 
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(831, 593);
            this.Controls.Add(this.groupBoxStatus);
            this.Controls.Add(this.labelCloud);
            this.Controls.Add(this.groupBoxList);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnDownload);
            this.Controls.Add(this.btnUpload);
            this.Controls.Add(this.btnUploadFileFtp);
            this.Controls.Add(this.btnUploadFolderFtp);
            this.Controls.Add(this.cbFolderTarget);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(820, 640);
            this.Name = "FtpForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OctoPush — FTP";
            this.Load += new System.EventHandler(this.FtpForm_Load);
            this.ctxList.ResumeLayout(false);
            this.groupBoxList.ResumeLayout(false);
            this.groupBoxList.PerformLayout();
            this.groupBoxStatus.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private Label lblCloudFree;
        private Label lblConn;
    }
}
