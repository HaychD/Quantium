using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Threading;

namespace Quantium
{
    public partial class Form4 : Form
    {
        #region Vars
        private string Main_Directory = @"C:\Users\" + Environment.UserName + @"\";
        private string Main_Folder = ".quantium";
        #endregion

        public Form4()
        {
            CheckForIllegalCrossThreadCalls = false;
            //HttpWebRequest.DefaultWebProxy = new WebProxy();
            InitializeComponent();
        }

        #region FormEvents
        private void Form4_Load(object sender, EventArgs e)
        {
            try
            {
                string[] readText = File.ReadAllLines(Main_Directory + Main_Folder + @"\Breakpoints.txt");
                foreach (string s in readText)
                {
                    if (s != "" && s != null)
                        listBox1.Items.Add(s);
                }
            }
            catch(Exception) { MessageBox.Show("Unable to open Breakpoints file.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Form4_Shown(object sender, EventArgs e)
        {
            this.CenterToScreen();
        }
        #endregion

        #region ButtonClicks
        private void Button2_Click(object sender, EventArgs e)
        {
            if (api.Text == "")
                MessageBox.Show("Please fill out all fields!", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (api.Text.Contains("https://") && api.Text.Contains("mspapis") || api.Text.Contains("http://") && api.Text.Contains("mspapis"))
            {
                try
                {
                    foreach (string ap in listBox1.Items)
                    {
                        if (api.Text == ap)
                        {
                            MessageBox.Show("This API is already added to breakpoints.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    string BreakpointsFile = Main_Directory + Main_Folder + @"\Breakpoints.txt";
                    using (StreamWriter file = new StreamWriter(BreakpointsFile, true))
                    {
                        file.WriteLine(api.Text);
                        file.Close();
                        BeginInvoke(new Action<string>((url) => { listBox1.Items.Add(url); }), api.Text);
                        api.Text = "API URL";
                    }
                    MessageBox.Show("Successfully saved msp api to breakpoints file!", "Quantium | Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception) { MessageBox.Show("Unable to save msp api to breakpoints file.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            else
                MessageBox.Show("Please enter a valid msp api url.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        #endregion

        #region MenuStrip
        private void RemoveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                listBox1.Items.RemoveAt(listBox1.SelectedIndex);
                try
                {
                    string BreakpointsFile = Main_Directory + Main_Folder + @"\Breakpoints.txt";
                    string data = "";

                    foreach (string api in listBox1.Items)
                        data += api + "\r\n";

                    using (StreamWriter file = new StreamWriter(BreakpointsFile))
                    {
                        file.Write(data);
                        file.Close();
                    }
                    MessageBox.Show("Successfully removed msp api to breakpoints file!", "Quantium | Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception) { MessageBox.Show("Unable to save msp api to breakpoints file.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            else
                MessageBox.Show("Please select an API to remove.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void CopyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(listBox1.SelectedIndex != -1)
            {
                var t = new Thread(() => { Clipboard.SetText(listBox1.Items[listBox1.SelectedIndex].ToString()); MessageBox.Show("Url has been copied to clipboard!", "Quantium | Success", MessageBoxButtons.OK, MessageBoxIcon.Information); }) { IsBackground = true };
                t.SetApartmentState(ApartmentState.STA);
                t.Start();
            }
            else
                MessageBox.Show("Please select an API to copy.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        #endregion

    }
}
