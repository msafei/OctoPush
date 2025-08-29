using System;
using System.Windows.Forms;

namespace OctoPush.Forms
{
    partial class CloudForm
    {
        private System.ComponentModel.IContainer components = null;

        // Top bar
        private Button btnUpload;
        private Button btnUploadFolder;
        private Button btnDownload;   // NEW: tombol Download
        private Button btnNewFolder;
        private Button btnRefresh;
        private Label lblCloudFree;

        // Group List
        private GroupBox groupBoxList;
        private FlowLayoutPanel flowBreadcrumb;
        private ListView lvItems;
        private ColumnHeader colName;      // 0
        private ColumnHeader colSize;      // 1
        private ColumnHeader colModified;  // 2
        private ColumnHeader colExpire;    // 3
        private ImageList imageListSmall;

        // Context menu (tanpa Download)
        private ContextMenuStrip ctxMenu;
        private ToolStripMenuItem miCreateLink;
        private ToolStripMenuItem miCopyLink;
        private ToolStripMenuItem miRemoveLinks;
        private ToolStripSeparator miSep;
        private ToolStripMenuItem miRename;
        private ToolStripMenuItem miDelete;

        // Status group
        private GroupBox groupBoxStatus;

        // Auto refresh
        private Timer refreshTimer;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (refreshTimer != null)
                {
                    try { refreshTimer.Stop(); } catch { }
                    refreshTimer.Dispose();
                    refreshTimer = null;
                }
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CloudForm));
            this.btnUpload = new System.Windows.Forms.Button();
            this.btnUploadFolder = new System.Windows.Forms.Button();
            this.btnDownload = new System.Windows.Forms.Button();
            this.btnNewFolder = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblCloudFree = new System.Windows.Forms.Label();
            this.groupBoxList = new System.Windows.Forms.GroupBox();
            this.flowBreadcrumb = new System.Windows.Forms.FlowLayoutPanel();
            this.lvItems = new System.Windows.Forms.ListView();
            this.colName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colSize = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colModified = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colExpire = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ctxMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miCreateLink = new System.Windows.Forms.ToolStripMenuItem();
            this.miCopyLink = new System.Windows.Forms.ToolStripMenuItem();
            this.miRemoveLinks = new System.Windows.Forms.ToolStripMenuItem();
            this.miSep = new System.Windows.Forms.ToolStripSeparator();
            this.miRename = new System.Windows.Forms.ToolStripMenuItem();
            this.miDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.imageListSmall = new System.Windows.Forms.ImageList(this.components);
            this.groupBoxStatus = new System.Windows.Forms.GroupBox();
            this.refreshTimer = new System.Windows.Forms.Timer(this.components);
            this.lblStatus = new System.Windows.Forms.Label();
            this.groupBoxList.SuspendLayout();
            this.ctxMenu.SuspendLayout();
            this.groupBoxStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnUpload
            // 
            this.btnUpload.Location = new System.Drawing.Point(12, 8);
            this.btnUpload.Name = "btnUpload";
            this.btnUpload.Size = new System.Drawing.Size(120, 34);
            this.btnUpload.TabIndex = 0;
            this.btnUpload.Text = "Upload File";
            this.btnUpload.UseVisualStyleBackColor = true;
            this.btnUpload.Click += new System.EventHandler(this.btnUpload_Click);
            // 
            // btnUploadFolder
            // 
            this.btnUploadFolder.Location = new System.Drawing.Point(138, 8);
            this.btnUploadFolder.Name = "btnUploadFolder";
            this.btnUploadFolder.Size = new System.Drawing.Size(140, 34);
            this.btnUploadFolder.TabIndex = 1;
            this.btnUploadFolder.Text = "Upload Folder";
            this.btnUploadFolder.UseVisualStyleBackColor = true;
            this.btnUploadFolder.Click += new System.EventHandler(this.btnUploadFolder_Click);
            // 
            // btnDownload
            // 
            this.btnDownload.Location = new System.Drawing.Point(284, 8);
            this.btnDownload.Name = "btnDownload";
            this.btnDownload.Size = new System.Drawing.Size(140, 34);
            this.btnDownload.TabIndex = 2;
            this.btnDownload.Text = "Download";
            this.btnDownload.UseVisualStyleBackColor = true;
            this.btnDownload.Click += new System.EventHandler(this.btnDownload_Click);
            // 
            // btnNewFolder
            // 
            this.btnNewFolder.Location = new System.Drawing.Point(430, 8);
            this.btnNewFolder.Name = "btnNewFolder";
            this.btnNewFolder.Size = new System.Drawing.Size(120, 34);
            this.btnNewFolder.TabIndex = 3;
            this.btnNewFolder.Text = "New Folder";
            this.btnNewFolder.UseVisualStyleBackColor = true;
            this.btnNewFolder.Click += new System.EventHandler(this.btnNewFolder_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(556, 8);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 34);
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblCloudFree
            // 
            this.lblCloudFree.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCloudFree.Location = new System.Drawing.Point(690, 8);
            this.lblCloudFree.Name = "lblCloudFree";
            this.lblCloudFree.Size = new System.Drawing.Size(177, 34);
            this.lblCloudFree.TabIndex = 5;
            this.lblCloudFree.Text = "Free Space: Loading…";
            this.lblCloudFree.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // groupBoxList
            // 
            this.groupBoxList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxList.Controls.Add(this.flowBreadcrumb);
            this.groupBoxList.Controls.Add(this.lvItems);
            this.groupBoxList.Location = new System.Drawing.Point(12, 48);
            this.groupBoxList.Name = "groupBoxList";
            this.groupBoxList.Size = new System.Drawing.Size(858, 428);
            this.groupBoxList.TabIndex = 10;
            this.groupBoxList.TabStop = false;
            // 
            // flowBreadcrumb
            // 
            this.flowBreadcrumb.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowBreadcrumb.AutoSize = true;
            this.flowBreadcrumb.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.flowBreadcrumb.Location = new System.Drawing.Point(10, 14);
            this.flowBreadcrumb.Name = "flowBreadcrumb";
            this.flowBreadcrumb.Size = new System.Drawing.Size(838, 24);
            this.flowBreadcrumb.TabIndex = 6;
            // 
            // lvItems
            // 
            this.lvItems.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvItems.CheckBoxes = true;
            this.lvItems.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colName,
            this.colSize,
            this.colModified,
            this.colExpire});
            this.lvItems.ContextMenuStrip = this.ctxMenu;
            this.lvItems.FullRowSelect = true;
            this.lvItems.GridLines = true;
            this.lvItems.HideSelection = false;
            this.lvItems.Location = new System.Drawing.Point(10, 44);
            this.lvItems.MultiSelect = false;
            this.lvItems.Name = "lvItems";
            this.lvItems.Size = new System.Drawing.Size(838, 376);
            this.lvItems.SmallImageList = this.imageListSmall;
            this.lvItems.TabIndex = 7;
            this.lvItems.UseCompatibleStateImageBehavior = false;
            this.lvItems.View = System.Windows.Forms.View.Details;
            this.lvItems.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.lvItems_ColumnClick);
            this.lvItems.DoubleClick += new System.EventHandler(this.lvItems_DoubleClick);
            // 
            // colName
            // 
            this.colName.Text = "Name";
            this.colName.Width = 420;
            // 
            // colSize
            // 
            this.colSize.Text = "Size";
            this.colSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colSize.Width = 120;
            // 
            // colModified
            // 
            this.colModified.Text = "Modified";
            this.colModified.Width = 160;
            // 
            // colExpire
            // 
            this.colExpire.Text = "Link Exp.";
            this.colExpire.Width = 130;
            // 
            // ctxMenu
            // 
            this.ctxMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.ctxMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miCreateLink,
            this.miCopyLink,
            this.miRemoveLinks,
            this.miSep,
            this.miRename,
            this.miDelete});
            this.ctxMenu.Name = "ctxMenu";
            this.ctxMenu.Size = new System.Drawing.Size(196, 130);
            this.ctxMenu.Opening += new System.ComponentModel.CancelEventHandler(this.ctxMenu_Opening);
            // 
            // miCreateLink
            // 
            this.miCreateLink.Name = "miCreateLink";
            this.miCreateLink.Size = new System.Drawing.Size(195, 24);
            this.miCreateLink.Text = "Create Public Link";
            this.miCreateLink.Click += new System.EventHandler(this.miCreateLink_Click);
            // 
            // miCopyLink
            // 
            this.miCopyLink.Name = "miCopyLink";
            this.miCopyLink.Size = new System.Drawing.Size(195, 24);
            this.miCopyLink.Text = "Copy Link";
            this.miCopyLink.Click += new System.EventHandler(this.miCopyLink_Click);
            // 
            // miRemoveLinks
            // 
            this.miRemoveLinks.Name = "miRemoveLinks";
            this.miRemoveLinks.Size = new System.Drawing.Size(195, 24);
            this.miRemoveLinks.Text = "Delete Link(s)";
            this.miRemoveLinks.Click += new System.EventHandler(this.miRemoveLinks_Click);
            // 
            // miSep
            // 
            this.miSep.Name = "miSep";
            this.miSep.Size = new System.Drawing.Size(192, 6);
            // 
            // miRename
            // 
            this.miRename.Name = "miRename";
            this.miRename.Size = new System.Drawing.Size(195, 24);
            this.miRename.Text = "Rename";
            this.miRename.Click += new System.EventHandler(this.miRename_Click);
            // 
            // miDelete
            // 
            this.miDelete.Name = "miDelete";
            this.miDelete.Size = new System.Drawing.Size(195, 24);
            this.miDelete.Text = "Delete";
            this.miDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // imageListSmall
            // 
            this.imageListSmall.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            this.imageListSmall.ImageSize = new System.Drawing.Size(16, 16);
            this.imageListSmall.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // groupBoxStatus
            // 
            this.groupBoxStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxStatus.Controls.Add(this.lblStatus);
            this.groupBoxStatus.Location = new System.Drawing.Point(12, 482);
            this.groupBoxStatus.Name = "groupBoxStatus";
            this.groupBoxStatus.Size = new System.Drawing.Size(858, 59);
            this.groupBoxStatus.TabIndex = 11;
            this.groupBoxStatus.TabStop = false;
            this.groupBoxStatus.Text = "Status";
            // 
            // refreshTimer
            // 
            this.refreshTimer.Interval = 60000;
            this.refreshTimer.Tick += new System.EventHandler(this.RefreshTimer_Tick);
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatus.Location = new System.Drawing.Point(7, 24);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(841, 23);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "Ready.";
            // 
            // CloudForm
            // 
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(882, 553);
            this.Controls.Add(this.btnUpload);
            this.Controls.Add(this.btnUploadFolder);
            this.Controls.Add(this.btnDownload);
            this.Controls.Add(this.btnNewFolder);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lblCloudFree);
            this.Controls.Add(this.groupBoxList);
            this.Controls.Add(this.groupBoxStatus);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "CloudForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OctoPush — Cloud";
            this.Shown += new System.EventHandler(this.CloudForm_Shown);
            this.groupBoxList.ResumeLayout(false);
            this.groupBoxList.PerformLayout();
            this.ctxMenu.ResumeLayout(false);
            this.groupBoxStatus.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        #endregion

        private Label lblStatus;
    }
}
