using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Threading;
using Quantium.Utils;
using AesEverywhere;

namespace Quantium
{
    public partial class Form2 : Form
    {
        #region Vars
        private string Main_Directory = @"C:\Users\" + Environment.UserName + @"\";
        private string Main_Folder = ".quantium";
        private bool TheD = false;
        private bool TheDFinished = false;
        private int TheDSecs = 5;
        #endregion

        public Form2(bool delay = false)
        {
            TheD = delay;
            CheckForIllegalCrossThreadCalls = false;
            //HttpWebRequest.DefaultWebProxy = new WebProxy();
            InitializeComponent();
        }

        #region FormEvents
        private void Form2_Shown(object sender, EventArgs e)
        {
            if (!TheD)
            {
                new Thread(() =>
                {
                    if (!Directory.Exists(Main_Directory + Main_Folder))
                        Directory.CreateDirectory(Main_Directory + Main_Folder);

                    if (!Directory.Exists(Main_Directory + Main_Folder + @"\Mapping"))
                        Directory.CreateDirectory(Main_Directory + Main_Folder + @"\Mapping");

                    if (!Directory.Exists(Main_Directory + Main_Folder + @"\Composer"))
                        Directory.CreateDirectory(Main_Directory + Main_Folder + @"\Composer");

                    if (!File.Exists(Main_Directory + Main_Folder + @"\Breakpoints.txt"))
                        using (FileStream stream = File.Create(Main_Directory + Main_Folder + @"\Breakpoints.txt")) stream.Close();

                    if (!File.Exists(Main_Directory + Main_Folder + @"\Mapping\Remote.txt"))
                        using (FileStream stream = File.Create(Main_Directory + Main_Folder + @"\Mapping\Remote.txt")) stream.Close();

                    if (!File.Exists(Main_Directory + Main_Folder + @"\Mapping\Local.txt"))
                        using (FileStream stream = File.Create(Main_Directory + Main_Folder + @"\Mapping\Local.txt")) stream.Close();

                    if (!Updater.IsExisting())
                    {
                        if (Updater.Download())
                        {
                            if (Updater.Required())
                            {
                                MessageBox.Show("New version [v" + Updater.Version + "] is available. The updater will now run to update and Quantium will restart when finished.", "Quantium | New Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                Process update = new Process();
                                update.StartInfo.Arguments = Environment.CurrentDirectory.ToString().Replace(" ", "-");
                                update.StartInfo.FileName = Main_Directory + Main_Folder + @"\Updater.exe";
                                update.Start();
                                Application.Exit();
                                Environment.Exit(1);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Unable to download updater, goodbye", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            Application.Exit();
                            Environment.Exit(1);
                        }
                    }
                    else if (Updater.Required())
                    {
                        MessageBox.Show("New version [v" + Updater.Version + "] is available. The updater will now run to update and Quantium will restart when finished.", "Quantium | New Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Process update = new Process();
                        update.StartInfo.Arguments = Environment.CurrentDirectory.ToString().Replace(" ", "-");
                        update.StartInfo.FileName = Main_Directory + Main_Folder + @"\Updater.exe";
                        update.Start();
                        Application.Exit();
                        Environment.Exit(1);
                    }

                    if (!Grant.FirstGrantExisting())
                        Grant.SetFirstGrant();
                    else
                        Grant.UpdateGrant();

                    Proxy.DisEn(""); // disables any enabled proxies
                    Thread.Sleep(3000);

                    this.Hide();
                    Form1 dbugger = new Form1();
                    dbugger.ShowDialog();
                }).Start();
            }
            else
            {
                log.Text = "Delay " + TheDSecs.ToString() + " sec";
                timer1.Start();
            }
        }

        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!TheD)
            {
                Application.Exit();
                Environment.Exit(1);
            }
            else if(!TheDFinished)
                e.Cancel = true;
        }
        #endregion

        #region TimerEvents
        private void Timer1_Tick(object sender, EventArgs e)
        {
            if (TheDSecs <= 0) { timer1.Stop(); TheDFinished = true; this.Close(); }
            TheDSecs--;
            log.Text = "Delay " + TheDSecs.ToString() + " sec";
        }
        #endregion

    }
}
