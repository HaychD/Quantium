using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.IO;
using System.Windows.Forms;
using AesEverywhere;
using Newtonsoft.Json;
using System.Security.Cryptography;
using Fiddler;
using System.Threading;

namespace Quantium.Utils
{
    public static class Grant
    {

        #region Vars
        private static string Main_Directory = @"C:\Users\" + Environment.UserName + @"\";
        private static string Main_Folder = ".quantium";
        public static string Granter = "";
        private static int Special = 0;
        public static bool Grantered = true;
        public static bool Grantered2 = true;
        #endregion

        public static bool FirstGrantExisting()
        {
            try
            {
                if (!File.Exists(Main_Directory + Main_Folder + @"\h723SADB.txt"))
                    return false;
                else
                    return true;
            }
            catch (Exception) { MessageBox.Show("Something went wrong with searching grants.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return false; }
        }

        public static void SetFirstGrant()
        {
            try
            {
                using (StreamWriter file = new StreamWriter(Main_Directory + Main_Folder + @"\h723SADB.txt"))
                {
                    file.Write(new AES256().Encrypt(Environment.MachineName + "," + Environment.UserName, "RmIUD0cXXBufiWt"));
                    file.Close();
                }
            }
            catch (Exception) { MessageBox.Show("Something went wrong with setting first grants.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        public static void UpdateGrant()
        {
            try
            {
                if (FirstGrantExisting())
                    File.WriteAllText(Main_Directory + Main_Folder + @"\h723SADB.txt", new AES256().Encrypt(new AES256().Decrypt(GrabGrant(), "RmIUD0cXXBufiWt"), "RmIUD0cXXBufiWt"));
            }
            catch (Exception) { MessageBox.Show("Something went wrong with updating grants.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private static string GrabGrant()
        {
            try
            {
                if (FirstGrantExisting())
                    return File.ReadAllText(Main_Directory + Main_Folder + @"\h723SADB.txt");
                else
                    return null;
            }
            catch (Exception) { MessageBox.Show("Something went wrong with grabbing grants.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return null; }
        }

        public static bool CheckGrant(string grant = null)
        {
            try
            {
                using(WebClient c = new WebClient())
                {
                    if (grant == "" || grant == null)
                    {
                        if (Granter == "" || Granter == null)
                            Granter = GrabGrant();
                    }
                    else
                        Granter = grant;

                    c.Headers[HttpRequestHeader.ContentType] = "application/json";
                    string data = Encoding.UTF8.GetString(c.UploadData("https://desou.xyz/api/quantium/check-the-grant.php", "POST", SetupGrant(Granter)));
                    string dec = new AES256().Decrypt(data, "RmIUD0cXXBufiWt");

                    if (dec == "" || dec == null)
                    {
                        MessageBox.Show("Something went wrong with grants.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Application.Exit();
                        Environment.Exit(1);
                        return false;
                    }
                    else if(string.IsNullOrEmpty(dec) || string.IsNullOrWhiteSpace(dec))
                    {
                        MessageBox.Show("Something went wrong with grants.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Application.Exit();
                        Environment.Exit(1);
                        return false;
                    }
                    else if (dec.Contains("access_granted") && dec.Contains(Special.ToString()))
                    {
                        Grantered2 = true;
                        return true;
                    }
                    else if (dec.Contains("access_expired"))
                    {
                        Grantered2 = true;
                        return false;
                    }
                    else
                    {
                        if (FiddlerApplication.IsStarted())
                            FiddlerApplication.Shutdown();
                        Quantium.Utils.Proxy.DisEn("");

                        var t = new Thread(() =>
                        {
                            Clipboard.SetText("My Key: " + Granter);
                        })
                        { IsBackground = true };
                        t.SetApartmentState(ApartmentState.STA);
                        t.Start();

                        MessageBox.Show(dec.Split('|')[0] + "\r\n\r\n[Your key has been copied to clipboard. Be sure to paste it to Desource, DarkkEXPLOIT, or Loc]", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Application.Exit();
                        Environment.Exit(1);
                        return false;
                    }
                }
            }
            catch(Exception) { if (FiddlerApplication.IsStarted()) FiddlerApplication.Shutdown(); Quantium.Utils.Proxy.DisEn(""); MessageBox.Show("Hello there. Good try trying to bypass Quantium access. Have a good day!", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); Application.Exit(); Environment.Exit(1); return false; }
        }

        private static byte[] SetupGrant(string grant)
        {
            try
            {
                Special = new Random().Next();
                string json = JsonConvert.SerializeObject(new { k = new AES256().Encrypt(new AES256().Decrypt(grant, "RmIUD0cXXBufiWt") + "|" + Special.ToString(), "RmIUD0cXXBufiWt") });
                return Encoding.UTF8.GetBytes(json);
            }
            catch (Exception) { MessageBox.Show("Unable to setup grants.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return null; }
        }

    }
}
