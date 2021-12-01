using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quantium
{
    public partial class Form6 : Form
    {

        public Form6()
        {
            CheckForIllegalCrossThreadCalls = false;
            //HttpWebRequest.DefaultWebProxy = new WebProxy();
            InitializeComponent();
        }

        #region FormEvents
        private void Form6_Shown(object sender, EventArgs e)
            => this.CenterToScreen();
        #endregion

        #region Detection
        private void ClsButtonBlue1_Click(object sender, EventArgs e)
        {
            Clear();
            clsButtonBlue1.Visible = false;
            color.ReadOnly = true;
            color.Text = "";
            MessageBox.Show("Color detection will activate after you close this message box. Place your cursor over a color and the Color Panel will detect that color. To confirm color detection, simply press CTRL on your keyboard to get the color!", "Quantium | Color Detection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            timer1.Start();
            timer2.Start();
        }

        private void Timer1_Tick(object sender, EventArgs e)
            => colorpanel.BackColor = Quantium.Utils.ColorConverter.GetPixelColor(MousePosition.X, MousePosition.Y);

        private void Timer2_Tick(object sender, EventArgs e)
        {
            if(Control.ModifierKeys == Keys.Control)
            {
                timer1.Stop();
                timer2.Stop();
                clsButtonBlue1.Visible = true;
                color.ReadOnly = false;
                cname.Text = Quantium.Utils.ColorConverter.GetColorName(colorpanel.BackColor);
                crgb.Text = "rgb(" + Quantium.Utils.ColorConverter.GetRgbFromColor(colorpanel.BackColor) + ")";
                chex.Text = "#" + Quantium.Utils.ColorConverter.GetHexFromColor(colorpanel.BackColor);
                cdec.Text = Quantium.Utils.ColorConverter.GetDecimalFromHex(chex.Text);
                MessageBox.Show("Color detection was successful, and everything has been converted!", "Quantium | Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        #endregion

        #region TextChangedEvent
        private void Color_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(color.Text))
                    Clear();
                else if (Quantium.Utils.ColorConverter.IsDecimalColor(color.Text))
                {
                    cdec.Text = color.Text;
                    crgb.Text = "rgb(" + Quantium.Utils.ColorConverter.GetRgbFromDecimal(int.Parse(color.Text)) + ")";
                    chex.Text = "#" + Quantium.Utils.ColorConverter.GetHexFromDecimal(int.Parse(color.Text));
                    colorpanel.BackColor = Quantium.Utils.ColorConverter.GetColorFromHex(int.Parse(color.Text));
                    cname.Text = Quantium.Utils.ColorConverter.GetColorName(colorpanel.BackColor);
                }
                else if(Quantium.Utils.ColorConverter.IsHexColor(color.Text) && color.Text.Contains("#"))
                {
                    chex.Text = color.Text;
                    crgb.Text = "rgb(" + Quantium.Utils.ColorConverter.GetRgbFromHex(color.Text) + ")";
                    cdec.Text = Quantium.Utils.ColorConverter.GetDecimalFromHex(color.Text);
                    colorpanel.BackColor = Quantium.Utils.ColorConverter.GetColorFromHex(color.Text);
                    cname.Text = Quantium.Utils.ColorConverter.GetColorName(colorpanel.BackColor);
                }
                else if(Quantium.Utils.ColorConverter.IsRgbColor(color.Text))
                {
                    crgb.Text = color.Text;
                    chex.Text = "#" + Quantium.Utils.ColorConverter.GetHexFromRgb(color.Text);
                    cdec.Text = Quantium.Utils.ColorConverter.GetDecimalFromHex(chex.Text);
                    colorpanel.BackColor = Quantium.Utils.ColorConverter.GetColorFromHex(chex.Text);
                    cname.Text = Quantium.Utils.ColorConverter.GetColorName(colorpanel.BackColor);
                }
            }
            catch(Exception) { } // not going to say anything here
        }

        private void Clear()
        {
            cname.Text = "";
            crgb.Text = "";
            chex.Text = "";
            cdec.Text = "";
            colorpanel.BackColor = Color.FromArgb(25, 25, 25);
        }
        #endregion

    }
}
