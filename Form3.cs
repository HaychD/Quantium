using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;

namespace Quantium
{
    public partial class Form3 : Form
    {
        #region Vars
        private string Main_Directory = @"C:\Users\" + Environment.UserName + @"\";
        private string Main_Folder = ".quantium";
        #endregion

        public Form3()
        {
            CheckForIllegalCrossThreadCalls = false;
            //HttpWebRequest.DefaultWebProxy = new WebProxy();
            InitializeComponent();
        }

        #region FormEvents
        private void Form3_Load(object sender, EventArgs e)
        {
            try
            {
                string[] readText = File.ReadAllLines(Main_Directory + Main_Folder + @"\Mapping\Local.txt");
                foreach (string s in readText)
                {
                    if (s != "" && s != null)
                        listBox1.Items.Add(s);
                }
            }
            catch(Exception) { MessageBox.Show("Unable to load MapLocal file.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Form3_Shown(object sender, EventArgs e)
        {
            this.CenterToScreen();
        }
        #endregion

        #region ButtonClicks
        private void button2_Click(object sender, EventArgs e)
        {
            if (mapLocalFrom.Text == "" || mapLocalTo.Text == "")
                MessageBox.Show("Please fill out all fields!", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (mapLocalTo.Text.Contains("https://") || mapLocalTo.Text.Contains("http://"))
                MessageBox.Show("You are trying to Map Local to a link, which is not going to work. You must use the 'Map Remote' feature in order to map to another URL.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                try
                {
                    foreach(string api in listBox1.Items)
                    {
                        if(mapLocalFrom.Text == api.Split('|')[0])
                        {
                            MessageBox.Show("This asset is already added to Map Local.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    string mapLocalFile = Main_Directory + Main_Folder + @"\Mapping\Local.txt";
                    using (StreamWriter file = new StreamWriter(mapLocalFile, true))
                    {
                        string line = mapLocalFrom.Text + "|" + mapLocalTo.Text;
                        file.WriteLine(line);
                        file.Close();
                        BeginInvoke(new Action<string>((text) => { listBox1.Items.Add(text); }), line);
                        mapLocalFrom.Text = "FROM";
                        mapLocalTo.Text = "TO [FILE] (Press button to select a file)";
                    }
                    MessageBox.Show("Successfully saved msp api to Map Local file!", "Quantium | Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception) { MessageBox.Show("Unable to save msp api to maplocal file.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var t = new Thread(() =>
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.InitialDirectory = @"C:\";
                openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
                openFileDialog.FilterIndex = 2;
                openFileDialog.RestoreDirectory = true;

                if(openFileDialog.ShowDialog() == DialogResult.OK)
                    mapLocalTo.Text = openFileDialog.FileName;
            });

            t.SetApartmentState(ApartmentState.STA);
            t.Start();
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
                    string mapLocalFile = Main_Directory + Main_Folder + @"\Mapping\Local.txt";
                    string data = "";

                    foreach (string api in listBox1.Items)
                        data += api + "\r\n";

                    using (StreamWriter file = new StreamWriter(mapLocalFile))
                    {
                        file.Write(data);
                        file.Close();
                    }
                    MessageBox.Show("Successfully removed from maplocal file!", "Quantium | Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception) { MessageBox.Show("Unable to save to maplocal file.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            else
                MessageBox.Show("Please select something to remove.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        #endregion

        #region ListBoxEvents
        private void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (listBox1.SelectedIndex != -1)
                {
                    mapLocalFrom.Text = listBox1.Items[listBox1.SelectedIndex].ToString().Split('|')[0];
                    mapLocalTo.Text = listBox1.Items[listBox1.SelectedIndex].ToString().Split('|')[1];
                }
            }
            catch(Exception) { }
        }
        #endregion

    }
}
