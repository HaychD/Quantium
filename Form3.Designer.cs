namespace Quantium
{
    partial class Form3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.removeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mapLocalFrom = new System.Windows.Forms.TextBox();
            this.mapLocalTo = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.clsNeoBuxTheme1 = new CS_ClassLibraryTester.clsNeoBuxTheme();
            this.clsControlMenu21 = new CS_ClassLibraryTester.clsControlMenu2();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.clsNeoBuxTheme1.SuspendLayout();
            this.SuspendLayout();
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
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.WaitOnLoad = true;
            // 
            // listBox1
            // 
            this.listBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.listBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listBox1.ContextMenuStrip = this.contextMenuStrip1;
            this.listBox1.ForeColor = System.Drawing.Color.White;
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(5, 241);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(980, 249);
            this.listBox1.TabIndex = 4;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.ListBox1_SelectedIndexChanged);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.removeToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(181, 48);
            // 
            // removeToolStripMenuItem
            // 
            this.removeToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.removeToolStripMenuItem.Name = "removeToolStripMenuItem";
            this.removeToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.removeToolStripMenuItem.Text = "Remove";
            this.removeToolStripMenuItem.Click += new System.EventHandler(this.RemoveToolStripMenuItem_Click);
            // 
            // mapLocalFrom
            // 
            this.mapLocalFrom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.mapLocalFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mapLocalFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.mapLocalFrom.ForeColor = System.Drawing.Color.White;
            this.mapLocalFrom.Location = new System.Drawing.Point(5, 206);
            this.mapLocalFrom.Name = "mapLocalFrom";
            this.mapLocalFrom.Size = new System.Drawing.Size(425, 29);
            this.mapLocalFrom.TabIndex = 5;
            this.mapLocalFrom.Text = "FROM";
            // 
            // mapLocalTo
            // 
            this.mapLocalTo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.mapLocalTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mapLocalTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.mapLocalTo.ForeColor = System.Drawing.Color.White;
            this.mapLocalTo.Location = new System.Drawing.Point(436, 206);
            this.mapLocalTo.Name = "mapLocalTo";
            this.mapLocalTo.ReadOnly = true;
            this.mapLocalTo.Size = new System.Drawing.Size(427, 29);
            this.mapLocalTo.TabIndex = 11;
            this.mapLocalTo.Text = "TO [FILE] (Press button to select a file)";
            // 
            // button1
            // 
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(871, 206);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(37, 29);
            this.button1.TabIndex = 12;
            this.button1.Text = "...";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(914, 206);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(71, 29);
            this.button2.TabIndex = 13;
            this.button2.Text = "Save";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // clsNeoBuxTheme1
            // 
            this.clsNeoBuxTheme1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.clsNeoBuxTheme1.BorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.clsNeoBuxTheme1.Controls.Add(this.clsControlMenu21);
            this.clsNeoBuxTheme1.Controls.Add(this.mapLocalFrom);
            this.clsNeoBuxTheme1.Controls.Add(this.mapLocalTo);
            this.clsNeoBuxTheme1.Customization = "/////w==";
            this.clsNeoBuxTheme1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clsNeoBuxTheme1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.clsNeoBuxTheme1.Image = null;
            this.clsNeoBuxTheme1.Location = new System.Drawing.Point(0, 0);
            this.clsNeoBuxTheme1.Movable = true;
            this.clsNeoBuxTheme1.Name = "clsNeoBuxTheme1";
            this.clsNeoBuxTheme1.NoRounding = false;
            this.clsNeoBuxTheme1.Sizable = false;
            this.clsNeoBuxTheme1.Size = new System.Drawing.Size(990, 496);
            this.clsNeoBuxTheme1.SmartBounds = true;
            this.clsNeoBuxTheme1.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.clsNeoBuxTheme1.TabIndex = 14;
            this.clsNeoBuxTheme1.Text = "Quantium Debugger";
            this.clsNeoBuxTheme1.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.clsNeoBuxTheme1.Transparent = false;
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
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.ClientSize = new System.Drawing.Size(990, 496);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.clsNeoBuxTheme1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quantium | Map Local";
            this.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.Load += new System.EventHandler(this.Form3_Load);
            this.Shown += new System.EventHandler(this.Form3_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.clsNeoBuxTheme1.ResumeLayout(false);
            this.clsNeoBuxTheme1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.TextBox mapLocalFrom;
        private System.Windows.Forms.TextBox mapLocalTo;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private CS_ClassLibraryTester.clsNeoBuxTheme clsNeoBuxTheme1;
        private CS_ClassLibraryTester.clsControlMenu2 clsControlMenu21;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem removeToolStripMenuItem;
    }
}