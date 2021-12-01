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

namespace Quantium
{
    public partial class Form5 : Form
    {

        #region Vars
        private string Main_Directory = @"C:\Users\" + Environment.UserName + @"\";
        private string Main_Folder = ".quantium";
        private string API = "";
        public static string TO = "";
        #endregion

        public Form5(string api = null)
        {
            CheckForIllegalCrossThreadCalls = false;
            //HttpWebRequest.DefaultWebProxy = new WebProxy();
            InitializeComponent();
            API = api;
        }

        #region FormEvents
        private void Form5_Load(object sender, EventArgs e)
        {
            try
            {
                string[] readText = File.ReadAllLines(Main_Directory + Main_Folder + @"\Mapping\Remote.txt");
                foreach (string s in readText)
                {
                    if (s != "" && s != null)
                        listBox1.Items.Add(s);
                }
            }
            catch (Exception) { MessageBox.Show("Unable to load MapRemote file.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            if (API != "" && API != null)
            {
                mapRemoteFrom.Text = API;
                mapRemoteFrom.ReadOnly = true;
            }
        }

        private void Form5_Shown(object sender, EventArgs e)
        {
            this.CenterToScreen();
        }
        #endregion

        #region ButtonClicks
        private void Button2_Click(object sender, EventArgs e)
        {
            if (mapRemoteFrom.Text == "" || mapRemoteTo.Text == "")
                MessageBox.Show("Please fill out all fields!", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (!mapRemoteTo.Text.Contains("https://") && !mapRemoteTo.Text.Contains("http://"))
                MessageBox.Show("You are trying to Map Remote to a file, which is not going to work. You must use the 'Map Local' feature in order to map to another file.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if(API != "" && API != null)
            {
                TO = mapRemoteTo.Text;
                this.Close();
            }
            else
            {
                try
                {
                    foreach(string api in listBox1.Items)
                    {
                        if(mapRemoteFrom.Text == api.Split('|')[0])
                        {
                            MessageBox.Show("This API is already added to Map Remote.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    string mapRemoteFile = Main_Directory + Main_Folder + @"\Mapping\Remote.txt";
                    using (StreamWriter file = new StreamWriter(mapRemoteFile, true))
                    {
                        string line = mapRemoteFrom.Text + "|" + mapRemoteTo.Text;
                        file.WriteLine(line);
                        file.Close();
                        BeginInvoke(new Action<string>((text) => { listBox1.Items.Add(text); }), line);
                        mapRemoteFrom.Text = "FROM";
                        mapRemoteTo.Text = "TO [URL]";
                        MessageBox.Show("Successfully saved msp api to Map Remote file!", "Quantium | Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception) { MessageBox.Show("Unable to save msp api to mapremote file.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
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
                    string mapRemoteFile = Main_Directory + Main_Folder + @"\Mapping\Remote.txt";
                    string data = "";

                    foreach (string api in listBox1.Items)
                        data += api + "\r\n";

                    using (StreamWriter file = new StreamWriter(mapRemoteFile))
                    {
                        file.Write(data);
                        file.Close();
                    }
                    MessageBox.Show("Successfully removed msp api to mapremote file!", "Quantium | Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception) { MessageBox.Show("Unable to save msp api to mapremote file.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            else
                MessageBox.Show("Please select an API to remove.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        #endregion

        #region ListBoxEvents
        private void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                mapRemoteFrom.Text = listBox1.Items[listBox1.SelectedIndex].ToString().Split('|')[0];
                mapRemoteTo.Text = listBox1.Items[listBox1.SelectedIndex].ToString().Split('|')[1];
            }
            catch(Exception) { }
        }
        #endregion

    }
}
