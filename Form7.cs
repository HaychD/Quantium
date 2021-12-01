using PopupEffect;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quantium
{
    public partial class Form7 : Form
    {
        #region Vars
        private string Selected_Api = "";
        #endregion

        public Form7(string selected_api = "")
        {
            Selected_Api = selected_api;
            CheckForIllegalCrossThreadCalls = false;
            //HttpWebRequest.DefaultWebProxy = new WebProxy();
            InitializeComponent();
        }

        #region FormEvents
        private void Form7_Shown(object sender, EventArgs e)
        {
            this.CenterToScreen();
            if (Selected_Api == "" || Selected_Api == null)
                new transparentBg(this.FindForm(), new Form9());
            else
            {
                // do this later
            }
        }
        #endregion

    }
}
