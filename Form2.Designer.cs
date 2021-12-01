namespace Quantium
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.log = new VitalityLabel();
            this.vitalityLabel2 = new VitalityLabel();
            this.vitalityLabel1 = new VitalityLabel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(12, 25);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(304, 245);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.panel1.Controls.Add(this.log);
            this.panel1.Controls.Add(this.vitalityLabel2);
            this.panel1.Location = new System.Drawing.Point(-12, 296);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(774, 100);
            this.panel1.TabIndex = 2;
            // 
            // log
            // 
            this.log.AutoSize = true;
            this.log.BackColor = System.Drawing.Color.Transparent;
            this.log.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.log.ForeColor = System.Drawing.Color.White;
            this.log.Location = new System.Drawing.Point(689, 20);
            this.log.Name = "log";
            this.log.Size = new System.Drawing.Size(61, 13);
            this.log.TabIndex = 4;
            this.log.Text = "Please wait";
            // 
            // vitalityLabel2
            // 
            this.vitalityLabel2.AutoSize = true;
            this.vitalityLabel2.BackColor = System.Drawing.Color.Transparent;
            this.vitalityLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vitalityLabel2.ForeColor = System.Drawing.Color.White;
            this.vitalityLabel2.Location = new System.Drawing.Point(20, 9);
            this.vitalityLabel2.Name = "vitalityLabel2";
            this.vitalityLabel2.Size = new System.Drawing.Size(195, 20);
            this.vitalityLabel2.TabIndex = 3;
            this.vitalityLabel2.Text = "DarkkEXPLOIT, Desource";
            // 
            // vitalityLabel1
            // 
            this.vitalityLabel1.AutoSize = true;
            this.vitalityLabel1.BackColor = System.Drawing.Color.Transparent;
            this.vitalityLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F);
            this.vitalityLabel1.ForeColor = System.Drawing.Color.White;
            this.vitalityLabel1.Location = new System.Drawing.Point(252, 126);
            this.vitalityLabel1.Name = "vitalityLabel1";
            this.vitalityLabel1.Size = new System.Drawing.Size(458, 55);
            this.vitalityLabel1.TabIndex = 1;
            this.vitalityLabel1.Text = "Quantium Debugger";
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ClientSize = new System.Drawing.Size(740, 333);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.vitalityLabel1);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quantium | Loader";
            this.TransparencyKey = System.Drawing.Color.Fuchsia;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form2_FormClosing);
            this.Shown += new System.EventHandler(this.Form2_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private VitalityLabel vitalityLabel1;
        private System.Windows.Forms.Panel panel1;
        private VitalityLabel vitalityLabel2;
        private VitalityLabel log;
        private System.Windows.Forms.Timer timer1;
    }
}