namespace Quantium
{
    partial class Form9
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form9));
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.clsButtonBlue1 = new CS_ClassLibraryTester.clsButtonBlue();
            this.vitalityLabel1 = new VitalityLabel();
            this.SuspendLayout();
            // 
            // listBox1
            // 
            this.listBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.listBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listBox1.ForeColor = System.Drawing.Color.White;
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(12, 37);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(381, 145);
            this.listBox1.TabIndex = 16;
            // 
            // clsButtonBlue1
            // 
            this.clsButtonBlue1.Customization = "9fX1/6mpqf8=";
            this.clsButtonBlue1.Font = new System.Drawing.Font("Verdana", 8F);
            this.clsButtonBlue1.Image = null;
            this.clsButtonBlue1.Location = new System.Drawing.Point(130, 188);
            this.clsButtonBlue1.Name = "clsButtonBlue1";
            this.clsButtonBlue1.NoRounding = false;
            this.clsButtonBlue1.Size = new System.Drawing.Size(144, 30);
            this.clsButtonBlue1.TabIndex = 17;
            this.clsButtonBlue1.Text = "Cancel";
            this.clsButtonBlue1.Transparent = false;
            this.clsButtonBlue1.Click += new System.EventHandler(this.ClsButtonBlue1_Click);
            // 
            // vitalityLabel1
            // 
            this.vitalityLabel1.AutoSize = true;
            this.vitalityLabel1.BackColor = System.Drawing.Color.Transparent;
            this.vitalityLabel1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vitalityLabel1.ForeColor = System.Drawing.Color.Gray;
            this.vitalityLabel1.Location = new System.Drawing.Point(12, 9);
            this.vitalityLabel1.Name = "vitalityLabel1";
            this.vitalityLabel1.Size = new System.Drawing.Size(232, 25);
            this.vitalityLabel1.TabIndex = 2;
            this.vitalityLabel1.Text = "Select Composed Request:";
            // 
            // Form9
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.ClientSize = new System.Drawing.Size(405, 228);
            this.Controls.Add(this.clsButtonBlue1);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.vitalityLabel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form9";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quantium | Load Composed Request";
            this.Load += new System.EventHandler(this.Form9_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private VitalityLabel vitalityLabel1;
        private System.Windows.Forms.ListBox listBox1;
        private CS_ClassLibraryTester.clsButtonBlue clsButtonBlue1;
    }
}