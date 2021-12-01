namespace Quantium
{
    partial class Form5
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form5));
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.removeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.clsNeoBuxTheme1 = new CS_ClassLibraryTester.clsNeoBuxTheme();
            this.button2 = new System.Windows.Forms.Button();
            this.clsControlMenu21 = new CS_ClassLibraryTester.clsControlMenu2();
            this.mapRemoteFrom = new System.Windows.Forms.TextBox();
            this.mapRemoteTo = new System.Windows.Forms.TextBox();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.clsNeoBuxTheme1.SuspendLayout();
            this.SuspendLayout();
            // 
            // listBox1
            // 
            this.listBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.listBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listBox1.ContextMenuStrip = this.contextMenuStrip1;
            this.listBox1.ForeColor = System.Drawing.Color.White;
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 15;
            this.listBox1.Location = new System.Drawing.Point(5, 241);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(980, 242);
            this.listBox1.TabIndex = 16;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.ListBox1_SelectedIndexChanged);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.removeToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(118, 26);
            // 
            // removeToolStripMenuItem
            // 
            this.removeToolStripMenuItem.Name = "removeToolStripMenuItem";
            this.removeToolStripMenuItem.Size = new System.Drawing.Size(117, 22);
            this.removeToolStripMenuItem.Text = "Remove";
            this.removeToolStripMenuItem.Click += new System.EventHandler(this.RemoveToolStripMenuItem_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.pictureBox1.ErrorImage = null;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.InitialImage = null;
            this.pictureBox1.Location = new System.Drawing.Point(394, 46);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(202, 150);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 15;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.WaitOnLoad = true;
            // 
            // clsNeoBuxTheme1
            // 
            this.clsNeoBuxTheme1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.clsNeoBuxTheme1.BorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.clsNeoBuxTheme1.Controls.Add(this.listBox1);
            this.clsNeoBuxTheme1.Controls.Add(this.button2);
            this.clsNeoBuxTheme1.Controls.Add(this.clsControlMenu21);
            this.clsNeoBuxTheme1.Controls.Add(this.mapRemoteFrom);
            this.clsNeoBuxTheme1.Controls.Add(this.mapRemoteTo);
            this.clsNeoBuxTheme1.Customization = "/////w==";
            this.clsNeoBuxTheme1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clsNeoBuxTheme1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.clsNeoBuxTheme1.Image = ((System.Drawing.Image)(resources.GetObject("clsNeoBuxTheme1.Image")));
            this.clsNeoBuxTheme1.Location = new System.Drawing.Point(0, 0);
            this.clsNeoBuxTheme1.Movable = true;
            this.clsNeoBuxTheme1.Name = "clsNeoBuxTheme1";
            this.clsNeoBuxTheme1.NoRounding = false;
            this.clsNeoBuxTheme1.Sizable = false;
            this.clsNeoBuxTheme1.Size = new System.Drawing.Size(990, 490);
            this.clsNeoBuxTheme1.SmartBounds = true;
            this.clsNeoBuxTheme1.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.clsNeoBuxTheme1.TabIndex = 19;
            this.clsNeoBuxTheme1.Text = "Quantium Debugger";
            this.clsNeoBuxTheme1.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.clsNeoBuxTheme1.Transparent = false;
            // 
            // button2
            // 
            this.button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(869, 206);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(116, 29);
            this.button2.TabIndex = 18;
            this.button2.Text = "Save";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.Button2_Click);
            // 
            // clsControlMenu21
            // 
            this.clsControlMenu21.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.clsControlMenu21.Customization = "GRkZ/////wD///8A";
            this.clsControlMenu21.Font = new System.Drawing.Font("Verdana", 8F);
            this.clsControlMenu21.Image = null;
            this.clsControlMenu21.Location = new System.Drawing.Point(919, 3);
            this.clsControlMenu21.Name = "clsControlMenu21";
            this.clsControlMenu21.NoRounding = false;
            this.clsControlMenu21.Size = new System.Drawing.Size(71, 19);
            this.clsControlMenu21.TabIndex = 0;
            this.clsControlMenu21.Text = "clsControlMenu21";
            this.clsControlMenu21.Transparent = false;
            // 
            // mapRemoteFrom
            // 
            this.mapRemoteFrom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.mapRemoteFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mapRemoteFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.mapRemoteFrom.ForeColor = System.Drawing.Color.White;
            this.mapRemoteFrom.Location = new System.Drawing.Point(5, 206);
            this.mapRemoteFrom.Name = "mapRemoteFrom";
            this.mapRemoteFrom.Size = new System.Drawing.Size(425, 29);
            this.mapRemoteFrom.TabIndex = 5;
            this.mapRemoteFrom.Text = "FROM";
            // 
            // mapRemoteTo
            // 
            this.mapRemoteTo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.mapRemoteTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mapRemoteTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.mapRemoteTo.ForeColor = System.Drawing.Color.White;
            this.mapRemoteTo.Location = new System.Drawing.Point(436, 206);
            this.mapRemoteTo.Name = "mapRemoteTo";
            this.mapRemoteTo.Size = new System.Drawing.Size(427, 29);
            this.mapRemoteTo.TabIndex = 11;
            this.mapRemoteTo.Text = "TO [URL]";
            // 
            // Form5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(990, 490);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.clsNeoBuxTheme1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form5";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quantium | Map Remote";
            this.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.Load += new System.EventHandler(this.Form5_Load);
            this.Shown += new System.EventHandler(this.Form5_Shown);
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.clsNeoBuxTheme1.ResumeLayout(false);
            this.clsNeoBuxTheme1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private CS_ClassLibraryTester.clsNeoBuxTheme clsNeoBuxTheme1;
        private CS_ClassLibraryTester.clsControlMenu2 clsControlMenu21;
        private System.Windows.Forms.TextBox mapRemoteFrom;
        private System.Windows.Forms.TextBox mapRemoteTo;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem removeToolStripMenuItem;
    }
}