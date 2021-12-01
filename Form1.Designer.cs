namespace Quantium
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.clsNeoBuxTheme1 = new CS_ClassLibraryTester.clsNeoBuxTheme();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.apis = new System.Windows.Forms.ListBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.copyURLToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.breakpointToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mapLocalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mapRemoteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clearToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.vitalityTabControl1 = new VitalityTabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.reqJson = new System.Windows.Forms.RichTextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.req = new System.Windows.Forms.TreeView();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.reqRaw = new System.Windows.Forms.RichTextBox();
            this.vitalityTabControl2 = new VitalityTabControl();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.resJson = new System.Windows.Forms.RichTextBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.res = new System.Windows.Forms.TreeView();
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.resRaw = new System.Windows.Forms.RichTextBox();
            this.clsControlMenu1 = new CS_ClassLibraryTester.clsControlMenu();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addonsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.colorConverterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.checkForUpdatesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sSLProxyingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.installCertificatesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.uninstallCertificatesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.howToUseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.creditsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.changeLogToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.removeLimitationsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.backgroundWorker2 = new System.ComponentModel.BackgroundWorker();
            this.backgroundWorker3 = new System.ComponentModel.BackgroundWorker();
            this.clsNeoBuxTheme1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.vitalityTabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.vitalityTabControl2.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage6.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolTip1
            // 
            this.toolTip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.toolTip1.ForeColor = System.Drawing.Color.White;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.button3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Image = global::Quantium.Properties.Resources.breakpointsOff;
            this.button3.Location = new System.Drawing.Point(114, 42);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(53, 51);
            this.button3.TabIndex = 6;
            this.button3.Tag = "off";
            this.toolTip1.SetToolTip(this.button3, "Breakpoints On");
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.Button3_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Image = global::Quantium.Properties.Resources.RecordonNew;
            this.button2.Location = new System.Drawing.Point(64, 44);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(46, 46);
            this.button2.TabIndex = 5;
            this.button2.Tag = "on";
            this.toolTip1.SetToolTip(this.button2, "Recording Off");
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.Button2_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Image = global::Quantium.Properties.Resources.ClearNew;
            this.button1.Location = new System.Drawing.Point(12, 44);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(46, 46);
            this.button1.TabIndex = 4;
            this.toolTip1.SetToolTip(this.button1, "Clear");
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.Button1_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button4.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Image = global::Quantium.Properties.Resources.Pen;
            this.button4.Location = new System.Drawing.Point(173, 42);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(53, 51);
            this.button4.TabIndex = 7;
            this.button4.Tag = "off";
            this.toolTip1.SetToolTip(this.button4, "Compose a new request based on the selection");
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.Button4_Click);
            // 
            // clsNeoBuxTheme1
            // 
            this.clsNeoBuxTheme1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.clsNeoBuxTheme1.BorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.clsNeoBuxTheme1.Controls.Add(this.button4);
            this.clsNeoBuxTheme1.Controls.Add(this.button3);
            this.clsNeoBuxTheme1.Controls.Add(this.button2);
            this.clsNeoBuxTheme1.Controls.Add(this.button1);
            this.clsNeoBuxTheme1.Controls.Add(this.splitContainer1);
            this.clsNeoBuxTheme1.Controls.Add(this.clsControlMenu1);
            this.clsNeoBuxTheme1.Controls.Add(this.menuStrip1);
            this.clsNeoBuxTheme1.Customization = "/////w==";
            this.clsNeoBuxTheme1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clsNeoBuxTheme1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.clsNeoBuxTheme1.Image = ((System.Drawing.Image)(resources.GetObject("clsNeoBuxTheme1.Image")));
            this.clsNeoBuxTheme1.Location = new System.Drawing.Point(0, 0);
            this.clsNeoBuxTheme1.Movable = true;
            this.clsNeoBuxTheme1.Name = "clsNeoBuxTheme1";
            this.clsNeoBuxTheme1.NoRounding = false;
            this.clsNeoBuxTheme1.Sizable = true;
            this.clsNeoBuxTheme1.Size = new System.Drawing.Size(1079, 742);
            this.clsNeoBuxTheme1.SmartBounds = true;
            this.clsNeoBuxTheme1.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.clsNeoBuxTheme1.TabIndex = 0;
            this.clsNeoBuxTheme1.Text = "Quantium Debugger";
            this.clsNeoBuxTheme1.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.clsNeoBuxTheme1.Transparent = false;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.splitContainer1.Location = new System.Drawing.Point(3, 96);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.apis);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
            this.splitContainer1.Size = new System.Drawing.Size(1073, 619);
            this.splitContainer1.SplitterDistance = 301;
            this.splitContainer1.SplitterWidth = 2;
            this.splitContainer1.TabIndex = 2;
            // 
            // apis
            // 
            this.apis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.apis.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.apis.ContextMenuStrip = this.contextMenuStrip1;
            this.apis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.apis.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.apis.ForeColor = System.Drawing.Color.White;
            this.apis.FormattingEnabled = true;
            this.apis.ItemHeight = 17;
            this.apis.Location = new System.Drawing.Point(0, 0);
            this.apis.Name = "apis";
            this.apis.Size = new System.Drawing.Size(299, 617);
            this.apis.TabIndex = 0;
            this.apis.SelectedIndexChanged += new System.EventHandler(this.Apis_SelectedIndexChanged);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.copyURLToolStripMenuItem,
            this.breakpointToolStripMenuItem,
            this.mapLocalToolStripMenuItem,
            this.mapRemoteToolStripMenuItem,
            this.clearToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(143, 114);
            // 
            // copyURLToolStripMenuItem
            // 
            this.copyURLToolStripMenuItem.Name = "copyURLToolStripMenuItem";
            this.copyURLToolStripMenuItem.Size = new System.Drawing.Size(142, 22);
            this.copyURLToolStripMenuItem.Text = "Copy URL";
            this.copyURLToolStripMenuItem.Click += new System.EventHandler(this.CopyURLToolStripMenuItem_Click);
            // 
            // breakpointToolStripMenuItem
            // 
            this.breakpointToolStripMenuItem.Name = "breakpointToolStripMenuItem";
            this.breakpointToolStripMenuItem.Size = new System.Drawing.Size(142, 22);
            this.breakpointToolStripMenuItem.Text = "Breakpoint";
            this.breakpointToolStripMenuItem.Click += new System.EventHandler(this.BreakpointToolStripMenuItem_Click);
            // 
            // mapLocalToolStripMenuItem
            // 
            this.mapLocalToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.mapLocalToolStripMenuItem.Name = "mapLocalToolStripMenuItem";
            this.mapLocalToolStripMenuItem.Size = new System.Drawing.Size(142, 22);
            this.mapLocalToolStripMenuItem.Text = "Map Local";
            this.mapLocalToolStripMenuItem.Click += new System.EventHandler(this.mapLocalToolStripMenuItem_Click);
            // 
            // mapRemoteToolStripMenuItem
            // 
            this.mapRemoteToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.mapRemoteToolStripMenuItem.Name = "mapRemoteToolStripMenuItem";
            this.mapRemoteToolStripMenuItem.Size = new System.Drawing.Size(142, 22);
            this.mapRemoteToolStripMenuItem.Text = "Map Remote";
            this.mapRemoteToolStripMenuItem.Click += new System.EventHandler(this.MapRemoteToolStripMenuItem_Click);
            // 
            // clearToolStripMenuItem
            // 
            this.clearToolStripMenuItem.Name = "clearToolStripMenuItem";
            this.clearToolStripMenuItem.Size = new System.Drawing.Size(142, 22);
            this.clearToolStripMenuItem.Text = "Clear";
            this.clearToolStripMenuItem.Click += new System.EventHandler(this.ClearToolStripMenuItem_Click);
            // 
            // splitContainer2
            // 
            this.splitContainer2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.vitalityTabControl1);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.vitalityTabControl2);
            this.splitContainer2.Size = new System.Drawing.Size(770, 619);
            this.splitContainer2.SplitterDistance = 308;
            this.splitContainer2.SplitterWidth = 2;
            this.splitContainer2.TabIndex = 3;
            // 
            // vitalityTabControl1
            // 
            this.vitalityTabControl1.Controls.Add(this.tabPage1);
            this.vitalityTabControl1.Controls.Add(this.tabPage2);
            this.vitalityTabControl1.Controls.Add(this.tabPage5);
            this.vitalityTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.vitalityTabControl1.Location = new System.Drawing.Point(0, 0);
            this.vitalityTabControl1.Name = "vitalityTabControl1";
            this.vitalityTabControl1.SelectedIndex = 0;
            this.vitalityTabControl1.Size = new System.Drawing.Size(768, 306);
            this.vitalityTabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.tabPage1.Controls.Add(this.reqJson);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(760, 277);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "JSON";
            // 
            // reqJson
            // 
            this.reqJson.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.reqJson.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.reqJson.DetectUrls = false;
            this.reqJson.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reqJson.ForeColor = System.Drawing.Color.White;
            this.reqJson.Location = new System.Drawing.Point(3, 3);
            this.reqJson.Name = "reqJson";
            this.reqJson.ReadOnly = true;
            this.reqJson.Size = new System.Drawing.Size(754, 271);
            this.reqJson.TabIndex = 0;
            this.reqJson.Text = "";
            this.reqJson.WordWrap = false;
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.tabPage2.Controls.Add(this.req);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(758, 276);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "AMF";
            // 
            // req
            // 
            this.req.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.req.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.req.Dock = System.Windows.Forms.DockStyle.Fill;
            this.req.ForeColor = System.Drawing.Color.White;
            this.req.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(181)))));
            this.req.Location = new System.Drawing.Point(3, 3);
            this.req.Name = "req";
            this.req.Size = new System.Drawing.Size(752, 270);
            this.req.TabIndex = 1;
            // 
            // tabPage5
            // 
            this.tabPage5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.tabPage5.Controls.Add(this.reqRaw);
            this.tabPage5.Location = new System.Drawing.Point(4, 25);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage5.Size = new System.Drawing.Size(758, 276);
            this.tabPage5.TabIndex = 2;
            this.tabPage5.Text = "RAW";
            // 
            // reqRaw
            // 
            this.reqRaw.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.reqRaw.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.reqRaw.DetectUrls = false;
            this.reqRaw.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reqRaw.ForeColor = System.Drawing.Color.White;
            this.reqRaw.Location = new System.Drawing.Point(3, 3);
            this.reqRaw.Name = "reqRaw";
            this.reqRaw.ReadOnly = true;
            this.reqRaw.Size = new System.Drawing.Size(752, 270);
            this.reqRaw.TabIndex = 2;
            this.reqRaw.Text = "";
            this.reqRaw.WordWrap = false;
            // 
            // vitalityTabControl2
            // 
            this.vitalityTabControl2.Controls.Add(this.tabPage4);
            this.vitalityTabControl2.Controls.Add(this.tabPage3);
            this.vitalityTabControl2.Controls.Add(this.tabPage6);
            this.vitalityTabControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.vitalityTabControl2.Location = new System.Drawing.Point(0, 0);
            this.vitalityTabControl2.Name = "vitalityTabControl2";
            this.vitalityTabControl2.SelectedIndex = 0;
            this.vitalityTabControl2.Size = new System.Drawing.Size(768, 307);
            this.vitalityTabControl2.TabIndex = 1;
            // 
            // tabPage4
            // 
            this.tabPage4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.tabPage4.Controls.Add(this.resJson);
            this.tabPage4.Location = new System.Drawing.Point(4, 25);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(760, 278);
            this.tabPage4.TabIndex = 1;
            this.tabPage4.Text = "JSON Response";
            // 
            // resJson
            // 
            this.resJson.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.resJson.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.resJson.DetectUrls = false;
            this.resJson.Dock = System.Windows.Forms.DockStyle.Fill;
            this.resJson.ForeColor = System.Drawing.Color.White;
            this.resJson.Location = new System.Drawing.Point(0, 0);
            this.resJson.Name = "resJson";
            this.resJson.ReadOnly = true;
            this.resJson.Size = new System.Drawing.Size(760, 278);
            this.resJson.TabIndex = 1;
            this.resJson.Text = "";
            this.resJson.WordWrap = false;
            // 
            // tabPage3
            // 
            this.tabPage3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.tabPage3.Controls.Add(this.res);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(758, 277);
            this.tabPage3.TabIndex = 0;
            this.tabPage3.Text = "AMF Response";
            // 
            // res
            // 
            this.res.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.res.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.res.Dock = System.Windows.Forms.DockStyle.Fill;
            this.res.ForeColor = System.Drawing.Color.White;
            this.res.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(181)))));
            this.res.Location = new System.Drawing.Point(3, 3);
            this.res.Name = "res";
            this.res.Size = new System.Drawing.Size(752, 271);
            this.res.TabIndex = 2;
            // 
            // tabPage6
            // 
            this.tabPage6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.tabPage6.Controls.Add(this.resRaw);
            this.tabPage6.Location = new System.Drawing.Point(4, 25);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage6.Size = new System.Drawing.Size(758, 277);
            this.tabPage6.TabIndex = 2;
            this.tabPage6.Text = "RAW Response";
            // 
            // resRaw
            // 
            this.resRaw.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.resRaw.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.resRaw.DetectUrls = false;
            this.resRaw.Dock = System.Windows.Forms.DockStyle.Fill;
            this.resRaw.ForeColor = System.Drawing.Color.White;
            this.resRaw.Location = new System.Drawing.Point(3, 3);
            this.resRaw.Name = "resRaw";
            this.resRaw.ReadOnly = true;
            this.resRaw.Size = new System.Drawing.Size(752, 271);
            this.resRaw.TabIndex = 2;
            this.resRaw.Text = "";
            this.resRaw.WordWrap = false;
            // 
            // clsControlMenu1
            // 
            this.clsControlMenu1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.clsControlMenu1.Customization = "GRkZ/////wD///8A";
            this.clsControlMenu1.Font = new System.Drawing.Font("Verdana", 8F);
            this.clsControlMenu1.Image = null;
            this.clsControlMenu1.Location = new System.Drawing.Point(1005, 3);
            this.clsControlMenu1.Name = "clsControlMenu1";
            this.clsControlMenu1.NoRounding = false;
            this.clsControlMenu1.Size = new System.Drawing.Size(71, 19);
            this.clsControlMenu1.TabIndex = 0;
            this.clsControlMenu1.Text = "clsControlMenu1";
            this.clsControlMenu1.Transparent = false;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolsToolStripMenuItem,
            this.helpToolStripMenuItem,
            this.creditsToolStripMenuItem,
            this.changeLogToolStripMenuItem,
            this.removeLimitationsToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 718);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1079, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // toolsToolStripMenuItem
            // 
            this.toolsToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addonsToolStripMenuItem,
            this.toolStripMenuItem1,
            this.toolStripMenuItem2,
            this.toolStripMenuItem3,
            this.checkForUpdatesToolStripMenuItem});
            this.toolsToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            this.toolsToolStripMenuItem.Size = new System.Drawing.Size(46, 20);
            this.toolsToolStripMenuItem.Text = "&Tools";
            // 
            // addonsToolStripMenuItem
            // 
            this.addonsToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.addonsToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.addonsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.colorConverterToolStripMenuItem});
            this.addonsToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.addonsToolStripMenuItem.Name = "addonsToolStripMenuItem";
            this.addonsToolStripMenuItem.Size = new System.Drawing.Size(173, 22);
            this.addonsToolStripMenuItem.Text = "Add-ons";
            // 
            // colorConverterToolStripMenuItem
            // 
            this.colorConverterToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.colorConverterToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.colorConverterToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.colorConverterToolStripMenuItem.Name = "colorConverterToolStripMenuItem";
            this.colorConverterToolStripMenuItem.Size = new System.Drawing.Size(158, 22);
            this.colorConverterToolStripMenuItem.Text = "Color Converter";
            this.colorConverterToolStripMenuItem.Click += new System.EventHandler(this.ColorConverterToolStripMenuItem_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.toolStripMenuItem1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripMenuItem1.ForeColor = System.Drawing.Color.White;
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(173, 22);
            this.toolStripMenuItem1.Text = "Map Local";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.toolStripMenuItem2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripMenuItem2.ForeColor = System.Drawing.Color.White;
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(173, 22);
            this.toolStripMenuItem2.Text = "Map Remote";
            this.toolStripMenuItem2.Click += new System.EventHandler(this.ToolStripMenuItem2_Click);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.toolStripMenuItem3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripMenuItem3.ForeColor = System.Drawing.Color.White;
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(173, 22);
            this.toolStripMenuItem3.Text = "Breakpoints";
            this.toolStripMenuItem3.Click += new System.EventHandler(this.ToolStripMenuItem3_Click);
            // 
            // checkForUpdatesToolStripMenuItem
            // 
            this.checkForUpdatesToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.checkForUpdatesToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.checkForUpdatesToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.checkForUpdatesToolStripMenuItem.Name = "checkForUpdatesToolStripMenuItem";
            this.checkForUpdatesToolStripMenuItem.Size = new System.Drawing.Size(173, 22);
            this.checkForUpdatesToolStripMenuItem.Text = "Check For Updates";
            this.checkForUpdatesToolStripMenuItem.Click += new System.EventHandler(this.CheckForUpdatesToolStripMenuItem_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sSLProxyingToolStripMenuItem,
            this.aboutToolStripMenuItem,
            this.howToUseToolStripMenuItem});
            this.helpToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.helpToolStripMenuItem.Text = "&Help";
            // 
            // sSLProxyingToolStripMenuItem
            // 
            this.sSLProxyingToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.sSLProxyingToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.sSLProxyingToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.installCertificatesToolStripMenuItem,
            this.uninstallCertificatesToolStripMenuItem});
            this.sSLProxyingToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.sSLProxyingToolStripMenuItem.Name = "sSLProxyingToolStripMenuItem";
            this.sSLProxyingToolStripMenuItem.Size = new System.Drawing.Size(142, 22);
            this.sSLProxyingToolStripMenuItem.Text = "SSL Proxying";
            // 
            // installCertificatesToolStripMenuItem
            // 
            this.installCertificatesToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.installCertificatesToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.installCertificatesToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.installCertificatesToolStripMenuItem.Name = "installCertificatesToolStripMenuItem";
            this.installCertificatesToolStripMenuItem.Size = new System.Drawing.Size(182, 22);
            this.installCertificatesToolStripMenuItem.Text = "Install Certificates";
            this.installCertificatesToolStripMenuItem.Click += new System.EventHandler(this.InstallCertificatesToolStripMenuItem_Click);
            // 
            // uninstallCertificatesToolStripMenuItem
            // 
            this.uninstallCertificatesToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.uninstallCertificatesToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.uninstallCertificatesToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.uninstallCertificatesToolStripMenuItem.Name = "uninstallCertificatesToolStripMenuItem";
            this.uninstallCertificatesToolStripMenuItem.Size = new System.Drawing.Size(182, 22);
            this.uninstallCertificatesToolStripMenuItem.Text = "Uninstall Certificates";
            this.uninstallCertificatesToolStripMenuItem.Click += new System.EventHandler(this.UninstallCertificatesToolStripMenuItem_Click);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.aboutToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.aboutToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(142, 22);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.AboutToolStripMenuItem_Click);
            // 
            // howToUseToolStripMenuItem
            // 
            this.howToUseToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.howToUseToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.howToUseToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.howToUseToolStripMenuItem.Name = "howToUseToolStripMenuItem";
            this.howToUseToolStripMenuItem.Size = new System.Drawing.Size(142, 22);
            this.howToUseToolStripMenuItem.Text = "How To Use";
            this.howToUseToolStripMenuItem.Click += new System.EventHandler(this.HowToUseToolStripMenuItem_Click);
            // 
            // creditsToolStripMenuItem
            // 
            this.creditsToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.creditsToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.creditsToolStripMenuItem.Name = "creditsToolStripMenuItem";
            this.creditsToolStripMenuItem.Size = new System.Drawing.Size(56, 20);
            this.creditsToolStripMenuItem.Text = "&Credits";
            this.creditsToolStripMenuItem.Click += new System.EventHandler(this.CreditsToolStripMenuItem_Click);
            // 
            // changeLogToolStripMenuItem
            // 
            this.changeLogToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.changeLogToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.changeLogToolStripMenuItem.Name = "changeLogToolStripMenuItem";
            this.changeLogToolStripMenuItem.Size = new System.Drawing.Size(79, 20);
            this.changeLogToolStripMenuItem.Text = "&Whats New";
            this.changeLogToolStripMenuItem.Click += new System.EventHandler(this.ChangeLogToolStripMenuItem_Click);
            // 
            // removeLimitationsToolStripMenuItem
            // 
            this.removeLimitationsToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.removeLimitationsToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.removeLimitationsToolStripMenuItem.Name = "removeLimitationsToolStripMenuItem";
            this.removeLimitationsToolStripMenuItem.Size = new System.Drawing.Size(124, 20);
            this.removeLimitationsToolStripMenuItem.Text = "&Remove Limitations";
            this.removeLimitationsToolStripMenuItem.Click += new System.EventHandler(this.RemoveLimitationsToolStripMenuItem_Click);
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.WorkerReportsProgress = true;
            this.backgroundWorker1.WorkerSupportsCancellation = true;
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.BackgroundWorker1_DoWork);
            // 
            // backgroundWorker2
            // 
            this.backgroundWorker2.WorkerReportsProgress = true;
            this.backgroundWorker2.WorkerSupportsCancellation = true;
            this.backgroundWorker2.DoWork += new System.ComponentModel.DoWorkEventHandler(this.BackgroundWorker2_DoWork);
            // 
            // backgroundWorker3
            // 
            this.backgroundWorker3.WorkerReportsProgress = true;
            this.backgroundWorker3.WorkerSupportsCancellation = true;
            this.backgroundWorker3.DoWork += new System.ComponentModel.DoWorkEventHandler(this.BackgroundWorker3_DoWork);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.ClientSize = new System.Drawing.Size(1079, 742);
            this.Controls.Add(this.clsNeoBuxTheme1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quantium";
            this.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Shown += new System.EventHandler(this.Form1_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.clsNeoBuxTheme1.ResumeLayout(false);
            this.clsNeoBuxTheme1.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.contextMenuStrip1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.vitalityTabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage5.ResumeLayout(false);
            this.vitalityTabControl2.ResumeLayout(false);
            this.tabPage4.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage6.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private CS_ClassLibraryTester.clsNeoBuxTheme clsNeoBuxTheme1;
        private CS_ClassLibraryTester.clsControlMenu clsControlMenu1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem sSLProxyingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem installCertificatesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem uninstallCertificatesToolStripMenuItem;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ListBox apis;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private VitalityTabControl vitalityTabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private VitalityTabControl vitalityTabControl2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TreeView req;
        private System.Windows.Forms.RichTextBox reqJson;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TreeView res;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem creditsToolStripMenuItem;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.RichTextBox resJson;
        private System.Windows.Forms.ToolStripMenuItem howToUseToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem copyURLToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem breakpointToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clearToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mapLocalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mapRemoteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem changeLogToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem checkForUpdatesToolStripMenuItem;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.ComponentModel.BackgroundWorker backgroundWorker2;
        private System.Windows.Forms.ToolStripMenuItem removeLimitationsToolStripMenuItem;
        private System.ComponentModel.BackgroundWorker backgroundWorker3;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.RichTextBox reqRaw;
        private System.Windows.Forms.TabPage tabPage6;
        private System.Windows.Forms.RichTextBox resRaw;
        private System.Windows.Forms.ToolStripMenuItem addonsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem colorConverterToolStripMenuItem;
        private System.Windows.Forms.Button button4;
    }
}

