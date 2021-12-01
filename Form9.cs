using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quantium
{
    public partial class Form9 : Form
    {

        #region Vars
        private string Main_Directory = @"C:\Users\" + Environment.UserName + @"\";
        private string Main_Folder = ".quantium";
        #endregion

        public Form9()
        {
            CheckForIllegalCrossThreadCalls = false;
            //HttpWebRequest.DefaultWebProxy = new WebProxy();
            InitializeComponent();
        }

        #region FormEvents
        private void Form9_Load(object sender, EventArgs e)
        {
            foreach (var file in new DirectoryInfo(Main_Directory + Main_Folder + @"\Composer").GetFiles("*.txt"))
                listBox1.Items.Add(file.Name.Replace(file.Extension, string.Empty));
        }
        #endregion

        #region ButtonClicks
        private void ClsButtonBlue1_Click(object sender, EventArgs e)
            => this.Close();
        #endregion

    }
}
