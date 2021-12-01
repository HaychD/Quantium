using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quantium.Utils
{
    public static class Updater
    {

        #region Vars
        public static string Version = "1.7";
        private static string Main_Directory = @"C:\Users\" + Environment.UserName + @"\";
        private static string Main_Folder = ".quantium";
        private static bool Downloaded = false;
        #endregion

        public static bool IsExisting()
        {
            try
            {
                if (!File.Exists(Main_Directory + Main_Folder + @"\Updater.exe"))
                    return false;
                else
                    return true;
            }
            catch (Exception) { MessageBox.Show("Something went wrong with searching updater.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return false; }
        }

        public static bool Download()
        {
            try
            {
                return true;

                using(WebClient c = new WebClient())
                {
                    c.DownloadDataCompleted += new DownloadDataCompletedEventHandler(C_DownloadDataCompleted);
                    c.DownloadDataAsync(new Uri("https://msptools.cc/quantium/Updater.exe"));
                }

                while (!Downloaded) { }

                if (IsExisting())
                    return true;
                else
                    return false;
            }
            catch(Exception) { MessageBox.Show("Unable to download updater.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); Downloaded = false; return false; }
        }

        private static void C_DownloadDataCompleted(object sender, DownloadDataCompletedEventArgs e)
        {
            try
            {
                File.WriteAllBytes(Main_Directory + Main_Folder + @"\Updater.exe", e.Result);
                Downloaded = true;
            }
            catch(Exception) { MessageBox.Show("There was a problem placing the updater", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); Downloaded = true; }
        }

        public static bool Required()
        {
            try
            {
                using(WebClient c = new WebClient())
                {
                    //string version = c.DownloadString("https://msptools.cc/quantium/version.php");
                    string version = "1.7";

                    if (version != Version)
                    {
                        Version = version;
                        return true;
                    }
                    else
                        return false;
                }
            }
            catch(Exception) { MessageBox.Show("Unable to check for updates.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); Application.Exit(); Environment.Exit(1); return false; }
        }
    }
}
