using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.IO;
using System.Diagnostics;
using System.Threading;
using Quantium.Utils;
using Fiddler;
using FiddlerCore;
using BCCertMaker;
using Newtonsoft.Json.Linq;
using FluorineFx.Messaging.Rtmp.Event;
using Newtonsoft.Json;
using System.Security.Cryptography;

namespace Quantium
{
    public partial class Form1 : Form
    {
        #region Vars
        private string Main_Directory = @"C:\Users\" + Environment.UserName + @"\";
        private string Main_Folder = ".quantium";
        private static bool Breakpoints = false;
        private static bool ApiExecuted = false;
        private static Session Selected_Session;
        private static string Selected_Json = "";
        private static Dictionary<Session, string> Breakpointed_Sessions = new Dictionary<Session, string>();
        private static List<Session> Sessions = new List<Session>();
        private static List<string> Breakpoint_Apis = new List<string>();
        private static List<string> MapLocal = new List<string>();
        private static List<string> MapRemote = new List<string>();
        private static int[] DecisionMaker = new int[] { 0, 0, 1, 1, 0, 1, 1, 0, 1, 0, 1, 0, 0, 1, 1, 0, 0, 1, 0, 1 };
        //private static string UserTicket = ""; future updates
        #endregion

        public Form1()
        {
            CheckForIllegalCrossThreadCalls = false;
            //HttpWebRequest.DefaultWebProxy = new WebProxy();

            if(!string.IsNullOrEmpty(Certs.Cert))
            {
                FiddlerApplication.Prefs.SetStringPref("fiddler.certmaker.bc.key", Certs.Key);
                FiddlerApplication.Prefs.SetStringPref("fiddler.certmaker.bc.cert", Certs.Cert);
            }

            //FiddlerApplication.ResponseHeadersAvailable += FiddlerApplication_ResponseHeadersAvailable;
            FiddlerApplication.BeforeRequest += FiddlerApplication_BeforeRequest;
            FiddlerApplication.BeforeResponse += FiddlerApplication_BeforeResponse;
            FiddlerApplication.AfterSessionComplete += FiddlerApplication_AfterSessionComplete;
            FiddlerApplication.Startup(new FiddlerCoreStartupSettingsBuilder().ListenOnPort(0).RegisterAsSystemProxy().DecryptSSL().Build());

            InitializeComponent();
        }

        private void FiddlerApplication_ResponseHeadersAvailable(Session sess)
        {
            sess.bBufferResponse = true;

            if (sess.RequestMethod == "CONNECT")
                return;

            if (!sess.fullUrl.Contains("mspapis") && !sess.fullUrl.Contains("Gateway.aspx") && !sess.fullUrl.Contains("assets.mspcdns"))
                return;
        }

        #region FiddlerApplicationEvents
        private void FiddlerApplication_AfterSessionComplete(Session sess)
        {
            try
            {
                if (sess.RequestMethod == "CONNECT")
                    return;

                if (!sess.fullUrl.Contains("mspapis") && !sess.fullUrl.Contains("Gateway.aspx") && !sess.fullUrl.Contains("assets.mspcdns"))
                    return;

                //if (sess.fullUrl.Contains("MovieStarPlanet.WebService.Achievement.AMFAchievementWebService.GetClaimableCategories"))
                //    MessageBox.Show(AMF.DecodeAMF(sess.ResponseBody));

                try
                {
                    if (sess.fullUrl.Contains("AMFOs.RunOsCheck"))
                    {
                        if (Local.SetSession(AMF.DecodeAMF(sess.ResponseBody).Trim(new char[] { '"' })))
                            System.Media.SystemSounds.Exclamation.Play();
                    }
                }
                catch(Exception x) { MessageBox.Show(x.ToString()); }

                if(Breakpointed_Sessions[sess] == "" && Selected_Session == sess)
                {
                    try
                    {
                        Selected_Session = null;
                        Selected_Json = "";
                        Breakpointed_Sessions.Remove(Sessions[apis.SelectedIndex]);
                    }
                    catch (Exception) { }

                    reqJson.ReadOnly = true;
                    string rjson = AMF.DecodeAMF(sess.ResponseBody, true);
                    JToken rest = JToken.Parse(rjson);
                    DisplayTreeView(rest, "/1/onResult", true);
                    resJson.Text = rjson;
                }
            }
            catch (Exception) { }
        }

        private void FiddlerApplication_BeforeRequest(Session sess)
        {
            try
            {
                if (sess.RequestMethod == "CONNECT")
                    return;

                if (!sess.fullUrl.Contains("mspapis") && !sess.fullUrl.Contains("Gateway.aspx") && !sess.fullUrl.Contains("assets.mspcdns"))
                    return;

                sess.bBufferResponse = true;

                if (sess.fullUrl.Contains("MovieStarPlanet.WebService.MovieStar.AMFMovieStarService.LoadMovieStarListRevised") || sess.fullUrl.Contains("MovieStarPlanet.WebService.Spending.AMFSpendingService.BuyFameBooster"))
                {
                    //sess.bBufferResponse = true;
                    dynamic con = JsonConvert.DeserializeObject(AMF.DecodeAMF(sess.RequestBody));

                    //con[0] = "zooeyfirst";
                    //con[1] = "binner123";

                    //string jsons = JsonConvert.SerializeObject(new { url = sess.fullUrl, method = AMF.GetMethodFromUrl(sess.fullUrl), checksum = AMF.ChecksumRequired(sess.RequestBody), content = con, type = "req", sess = AMF.GetSessionID(sess.RequestBody), key = Grant.Granter });
                    //File.WriteAllText("test.txt", jsons);
                    //sess.RequestBody = AMF.EncodeAMF(jsons);
                }

                /*if (sess.fullUrl.Contains("MovieStarPlanet.WebService.Achievement.AMFAchievementWebService.GetClaimableCategories"))
                {
                    dynamic jsons = JsonConvert.DeserializeObject(AMF.DecodeAMF(sess.RequestBody));

                    MessageBox.Show((string)jsons[0].Ticket);
                }*/

                    /*new Thread(() =>
                    {
                        if (UserTicket == "" || UserTicket == null)
                        {
                            UserTicket = "temp";
                            if (sess.fullUrl.Contains("mspapis") && sess.fullUrl.Contains("Gateway.aspx"))
                            {
                                string req = AMF.DecodeAMF(sess.RequestBody);
                                if (req.Contains("\"Ticket\""))
                                {
                                    UserTicket = AMF.GetTicket(req);
                                    if (UserTicket != null && UserTicket != "")
                                        if (AMF.SendQuantiumMsg(UserTicket))
                                            MessageBox.Show("A mod message from the developers of Quantium has been sent to your user. If you haven't received it already, press the VIP button for it to show <3", "Quantium | Startup Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        else
                                            UserTicket = "failed";
                                    else
                                        UserTicket = "";
                                }
                                else
                                    UserTicket = "";
                            }
                            else
                                UserTicket = "";
                        }
                    }).Start();*/

                    foreach (string item in MapLocal)
                {
                    string[] res = item.ToString().Split('|');

                    if (sess.fullUrl.ToString() == res[0].ToString())
                        sess.LoadResponseFromFile(res[1]);
                }

                foreach(string item in MapRemote)
                {
                    string[] res = item.ToString().Split('|');

                    if (sess.fullUrl.ToString() == res[0].ToString())
                        sess.fullUrl = res[1];
                }

                if (Breakpoints)
                {
                    foreach (string api in Breakpoint_Apis)
                    {
                        if (sess.fullUrl == api || sess.fullUrl.Contains(api))
                        {
                            sess.bBufferResponse = true;
                            Sessions.Add(sess);
                            int index = apis.Items.Add("[RB] " + sess.fullUrl.Replace("https://", "").Replace("http://", ""));
                            Breakpointed_Sessions.Add(sess, "RB"); // RB = Request Breakpoint

                            while (Breakpointed_Sessions[sess] == "RB") { Thread.Sleep(500); } // we want it to keep looping

                            if (reqJson.Text != Selected_Json)
                            {
                                string json = JsonConvert.SerializeObject(new { url = sess.fullUrl, method = AMF.GetMethodFromUrl(sess.fullUrl), checksum = AMF.ChecksumRequired(sess.RequestBody), content = JsonConvert.DeserializeObject(reqJson.Text), type = "req", sess = AMF.GetSessionID(sess.RequestBody), key = Grant.Granter });
                                sess.RequestBody = AMF.EncodeAMF(json);
                            }
                            apis.Items[index] = sess.fullUrl.Replace("https://", "").Replace("http://", "");

                            if (!AMF.DoesComposedMethodExist(AMF.GetMethodFromUrl(sess.fullUrl)))
                                using(StreamWriter writer = new StreamWriter(Main_Directory + Main_Folder + @"\Composer\" + AMF.GetMethodFromUrl(sess.fullUrl) + ".txt"))
                                {
                                    writer.Write(reqJson.Text);
                                    writer.Close();
                                }

                            return;
                        }
                    }

                    Sessions.Add(sess);
                    BeginInvoke(new Action<string>((url) => { apis.Items.Add(url); }), sess.fullUrl.Replace("https://", "").Replace("http://", ""));
                    return;
                }
                else
                {
                    Sessions.Add(sess);
                    BeginInvoke(new Action<string>((url) => { apis.Items.Add(url); }), sess.fullUrl.Replace("https://", "").Replace("http://", ""));
                }
            }
            catch (Exception) { }
        }

        private void FiddlerApplication_BeforeResponse(Session sess)
        {
            try
            {
                if (sess.RequestMethod == "CONNECT")
                    return;

                if (!sess.fullUrl.Contains("mspapis") && !sess.fullUrl.Contains("Gateway.aspx") && !sess.fullUrl.Contains("assets.mspcdns"))
                    return;

                return;

                /*if (Breakpoints)
                {
                    foreach (string api in Breakpoint_Apis)
                    {
                        if (sess.fullUrl == api || sess.fullUrl.Contains(api))
                        {
                            while (Breakpointed_Sessions[sess] == "RB") { Thread.Sleep(500); } // we want it to keep looping

                            if (resJson.Text != Selected_Json)
                            {
                                string json = JsonConvert.SerializeObject(new { url = sess.fullUrl, method = AMF.GetMethodFromUrl(sess.fullUrl), checksum = AMF.ChecksumRequired(sess.RequestBody), content = JsonConvert.DeserializeObject(AMF.DecodeAMF(sess.RequestBody)), type = "req", sess = AMF.GetSessionID(sess.RequestBody), key = Grant.Granter });
                                sess.ResponseBody = AMF.EncodeAMF(json);
                            }
                            //apis.Items[index] = sess.fullUrl.Replace("https://", "").Replace("http://", "");

                            if (!AMF.DoesComposedMethodExist(AMF.GetMethodFromUrl(sess.fullUrl)))
                                using (StreamWriter writer = new StreamWriter(Main_Directory + Main_Folder + @"\Composer\" + AMF.GetMethodFromUrl(sess.fullUrl) + ".txt"))
                                {
                                    writer.Write(reqJson.Text);
                                    writer.Close();
                                }

                            return;
                        }
                    }
                    return;
                }*/

                if (sess.fullUrl.Contains("MovieStarPlanet.WebService.MovieStar.AMFMovieStarService.LoadMovieStarListRevised"))
                {
                    dynamic con = JsonConvert.DeserializeObject(AMF.DecodeAMF(sess.ResponseBody));
                    //con.AnimationMood.TextLine = "legendary guySTYLE(fontcolor={0})";
                    //con.AnimationMood.TextLineWhitelisted = "legendary guySTYLE(fontcolor={0})";
                    //con.AnimationMood.TextLineBlacklisted = "legendary guySTYLE(fontcolor={0})";
                    //con.SpecialFriends = new JObject(new { ActorId = 1, RelationshipTypeId = 1, OrderBy = 0, Status = 2, Name = "MovieStarPlanet", SkinSWF = "femaleskin", NebulaProfileId = "GB|1", AMF_CLASSNAME = "MovieStarPlanet.WebService.Friendships.MySpecialFriend" });

                    //con.Data.StarCoins = 838492393;
                    //con.Data.Fame = 923838382;
                    //con.Data.Diamonds = 2343222;
                    //con.Data.PiggyBankState = 2;

                    //con.Created = "2005-08-20T23:07:47Z";
                    //con.ProfileDisplays = 1208230;

                    //con.Details.Money = 8348734;
                    //con.Details.Diamonds = 83422;
                    //con.Details.Fame = 9999999999;
                    //con.Details.Fortune = 99999999;
                    //con.Details.Level = 101;
                    //con.Details.Name = "Desikinz";
                    //con.Details.Moderator = 3;
                    //con[0].actorId = 1;
                    //con[0].name = "MovieStarPlanet";
                    //con[0].moderator = 2;

                    //con.ActorId = 62376836;
                    //con.CreatorId = 62376836;

                    //con.items[0].Color = "0xFFFFFF,0xFFFFFF,0xFFFFFF";

                    //if ((int)con.list[0].Deleted != 0) con.list[0].Name = "(Was Deleted)";
                    //else con.list[0].Name = "STOOPID";

                    //con.list[0].Likes = 8234823;
                    //con.list[0].Deleted = 0;
                    //con.list[0].TemplateType = -1;

                    //con.StarCoinsEarned = 2342334;
                    //con.AverageRating = 5.0;

                    //con.country = "GB";
                    //con.currency = "GBP";
                    //con.currencySymbol = "£";
                    //con.keyPriceArray[0].price = 100;
                    //con.keyPriceArray[0].standardPrice = 100;

                    if (con[0].Name == "ZooeyFirst")
                    {
                        con[0].Name = "pokemongo";
                        con[0].ActorId = 61239029;
                        con[0].MembershipTimeoutDate = "2100-01-31T23:00:00Z";
                        con[0].VipTier = 1; // super vip
                        con[0].Moderator = 3;
                        con[0].FriendCount = 50000;

                        foreach (var ran in con[0].ActorClothesRels)
                            ran.Color = "skincolor";
                    }
                    else
                        return;

                    string json = JsonConvert.SerializeObject(new { url = sess.fullUrl, method = AMF.GetMethodFromUrl(sess.fullUrl), checksum = AMF.ChecksumRequired(sess.ResponseBody), content = con /*JsonConvert.DeserializeObject(AMF.DecodeAMF(Convert.FromBase64String("AAMAAgAXUmVxdWVzdFBlcnNpc3RlbnRIZWFkZXIB/////wMABG5hbWUCAAREU0lkAA5tdXN0VW5kZXJzdGFuZAEAAARkYXRhAgAkOTNjYTkyMmYtYmJiMy00MTUzLWFjMGEtYmNhMmM5NzJmMTBkAAAJAAtoYXNoQ29udGVudAH/////AgAoMDQxMjk1OGQ2Y2MyMjdiYWZlNzEyMTMwMmUxNWRiNDNjNzA3ZjA5OQABAAsvMS9vblJlc3VsdAAEbnVsbP////8RCnN1TW92aWVTdGFyUGxhbmV0LldlYlNlcnZpY2UuRnJpZW5kc2hpcHMuQWN0b3JTcGVjaWFsU3VtbWFyeR1TcGVjaWFsRnJpZW5kcxtBbmltYXRpb25Nb29kF0xhc3RVcGRhdGVkH1BldENsaWNrSXRlbVJlbBtGcmllbmRzU3RhdHVzHUJvbnN0ZXJSZWxJdGVtG0FNRl9DTEFTU05BTUUBCoFjM01vdmllU3RhclBsYW5ldC5EQk1MLk1vb2QPQWN0b3JJZB9GaWd1cmVBbmltYXRpb24bRmFjZUFuaW1hdGlvbh1Nb3V0aEFuaW1hdGlvbhFUZXh0TGluZRVTcGVlY2hMaW5lDUlzQnJhZydUZXh0TGluZVdoaXRlbGlzdGVkJ1RleHRMaW5lQmxhY2tsaXN0ZWQpVGV4dExpbmVMYXN0RmlsdGVyZWQVV2FsbFBvc3RJZAtMaWtlcxtXYWxsUG9zdExpbmtzDgSO78uEBhNHaXJsIFBvc2UGD25ldXRyYWwGCW5vbmUGS3F1YW50aXVtIGxlZ2VuZB5TVFlMRShmb250Y29sb3I9ezB9KR4CAgYyBjIBBUGz7gwnAAAABAAKF0NmbGV4Lm1lc3NhZ2luZy5pby5BcnJheUNvbGxlY3Rpb24OCQEBBhAIAUJ1uPbzMIAAAQQBAQYA")))*/, type = "res", ticket = AMF.GetTicket(AMF.DecodeAMF(sess.RequestBody)), key = Grant.Granter });
                    //string json = File.ReadAllText("test.txt");
                    //MessageBox.Show(json);
                    //File.WriteAllText("test.txt", json);
                    byte[] bytes = AMF.EncodeAMF(json);
                    sess.ResponseBody = bytes;
                }
                else if(sess.fullUrl.Contains("MovieStarPlanet.WebService.UserSession.AMFUserSessionService.LoadActorDetailsExtended"))
                {
                    dynamic con = JsonConvert.DeserializeObject(AMF.DecodeAMF(sess.ResponseBody));

                    if (con.Details.Name == "ZooeyFirst")
                    {
                        con.Details.ActorId = 61239029;
                        con.Details.MembershipTimeoutDate = "2100-01-31T23:00:00Z";
                        con.Details.VipTier = 1;
                        //con.Details.Moderator = 3;
                        con.Details.FriendCount = 50000;
                        //con.Details.SkinSWF = "femaleskin";
                        con.Details.Money = 8348734;
                        con.Details.Diamonds = 83422;
                        con.Details.Fame = 9999999999;
                        con.Details.Fortune = 99999999;
                        con.Details.Level = 101;
                        con.Details.Name = "pokemongo";
                    }
                    else
                        return;

                    string json = JsonConvert.SerializeObject(new { url = sess.fullUrl, method = AMF.GetMethodFromUrl(sess.fullUrl), checksum = AMF.ChecksumRequired(sess.ResponseBody), content = con /*JsonConvert.DeserializeObject(AMF.DecodeAMF(Convert.FromBase64String("AAMAAgAXUmVxdWVzdFBlcnNpc3RlbnRIZWFkZXIB/////wMABG5hbWUCAAREU0lkAA5tdXN0VW5kZXJzdGFuZAEAAARkYXRhAgAkOTNjYTkyMmYtYmJiMy00MTUzLWFjMGEtYmNhMmM5NzJmMTBkAAAJAAtoYXNoQ29udGVudAH/////AgAoMDQxMjk1OGQ2Y2MyMjdiYWZlNzEyMTMwMmUxNWRiNDNjNzA3ZjA5OQABAAsvMS9vblJlc3VsdAAEbnVsbP////8RCnN1TW92aWVTdGFyUGxhbmV0LldlYlNlcnZpY2UuRnJpZW5kc2hpcHMuQWN0b3JTcGVjaWFsU3VtbWFyeR1TcGVjaWFsRnJpZW5kcxtBbmltYXRpb25Nb29kF0xhc3RVcGRhdGVkH1BldENsaWNrSXRlbVJlbBtGcmllbmRzU3RhdHVzHUJvbnN0ZXJSZWxJdGVtG0FNRl9DTEFTU05BTUUBCoFjM01vdmllU3RhclBsYW5ldC5EQk1MLk1vb2QPQWN0b3JJZB9GaWd1cmVBbmltYXRpb24bRmFjZUFuaW1hdGlvbh1Nb3V0aEFuaW1hdGlvbhFUZXh0TGluZRVTcGVlY2hMaW5lDUlzQnJhZydUZXh0TGluZVdoaXRlbGlzdGVkJ1RleHRMaW5lQmxhY2tsaXN0ZWQpVGV4dExpbmVMYXN0RmlsdGVyZWQVV2FsbFBvc3RJZAtMaWtlcxtXYWxsUG9zdExpbmtzDgSO78uEBhNHaXJsIFBvc2UGD25ldXRyYWwGCW5vbmUGS3F1YW50aXVtIGxlZ2VuZB5TVFlMRShmb250Y29sb3I9ezB9KR4CAgYyBjIBBUGz7gwnAAAABAAKF0NmbGV4Lm1lc3NhZ2luZy5pby5BcnJheUNvbGxlY3Rpb24OCQEBBhAIAUJ1uPbzMIAAAQQBAQYA")))*/, type = "res", ticket = AMF.GetTicket(AMF.DecodeAMF(sess.RequestBody)), key = Grant.Granter });

                    byte[] bytes = AMF.EncodeAMF(json);
                    sess.ResponseBody = bytes;
                }
                else if(sess.fullUrl.Contains("MovieStarPlanet.WebService.User.AMFUserServiceWeb.Login"))
                {
                    var loc1 = MD5.Create();
                    dynamic con = JsonConvert.DeserializeObject(AMF.DecodeAMF(sess.ResponseBody));

                    if (con.loginStatus.status == "Success" && con.loginStatus.actor.Name == "ZooeyFirst")
                    {
                        con.loginStatus.actor.Name = "pokemongo";
                        con.loginStatus.actor.ActorId = 61239029;
                        con.loginStatus.statusDetails = "eui3hfiu3oa";
                        con.loginStatus.actor.MembershipTimeoutDate = "2100-01-31T23:00:00Z";
                        con.loginStatus.actor.VipTier = 1;
                        //con.loginStatus.actor.Moderator = 3;
                        con.loginStatus.actor.FriendCount = 50000;
                        con.hDetails = fromArray((loc1 = MD5.Create()).ComputeHash(Encoding.UTF8.GetBytes("wiurh2i" + (string)con.loginStatus.actor.ActorId)));
                        con.hash = fromArray(loc1.ComputeHash(Encoding.UTF8.GetBytes("idu!2*;dSuccess" + (string)con.loginStatus.actor.ActorId + "0" + (string)con.loginStatus.actor.Money + (string)con.loginStatus.actor.Diamonds + (string)con.loginStatus.actor.Fame + (string)con.loginStatus.actor.Level)));
                    }
                    else
                        return;

                    string json = JsonConvert.SerializeObject(new { url = sess.fullUrl, method = AMF.GetMethodFromUrl(sess.fullUrl), checksum = AMF.ChecksumRequired(sess.ResponseBody), content = con /*JsonConvert.DeserializeObject(AMF.DecodeAMF(Convert.FromBase64String("AAMAAgAXUmVxdWVzdFBlcnNpc3RlbnRIZWFkZXIB/////wMABG5hbWUCAAREU0lkAA5tdXN0VW5kZXJzdGFuZAEAAARkYXRhAgAkOTNjYTkyMmYtYmJiMy00MTUzLWFjMGEtYmNhMmM5NzJmMTBkAAAJAAtoYXNoQ29udGVudAH/////AgAoMDQxMjk1OGQ2Y2MyMjdiYWZlNzEyMTMwMmUxNWRiNDNjNzA3ZjA5OQABAAsvMS9vblJlc3VsdAAEbnVsbP////8RCnN1TW92aWVTdGFyUGxhbmV0LldlYlNlcnZpY2UuRnJpZW5kc2hpcHMuQWN0b3JTcGVjaWFsU3VtbWFyeR1TcGVjaWFsRnJpZW5kcxtBbmltYXRpb25Nb29kF0xhc3RVcGRhdGVkH1BldENsaWNrSXRlbVJlbBtGcmllbmRzU3RhdHVzHUJvbnN0ZXJSZWxJdGVtG0FNRl9DTEFTU05BTUUBCoFjM01vdmllU3RhclBsYW5ldC5EQk1MLk1vb2QPQWN0b3JJZB9GaWd1cmVBbmltYXRpb24bRmFjZUFuaW1hdGlvbh1Nb3V0aEFuaW1hdGlvbhFUZXh0TGluZRVTcGVlY2hMaW5lDUlzQnJhZydUZXh0TGluZVdoaXRlbGlzdGVkJ1RleHRMaW5lQmxhY2tsaXN0ZWQpVGV4dExpbmVMYXN0RmlsdGVyZWQVV2FsbFBvc3RJZAtMaWtlcxtXYWxsUG9zdExpbmtzDgSO78uEBhNHaXJsIFBvc2UGD25ldXRyYWwGCW5vbmUGS3F1YW50aXVtIGxlZ2VuZB5TVFlMRShmb250Y29sb3I9ezB9KR4CAgYyBjIBBUGz7gwnAAAABAAKF0NmbGV4Lm1lc3NhZ2luZy5pby5BcnJheUNvbGxlY3Rpb24OCQEBBhAIAUJ1uPbzMIAAAQQBAQYA")))*/, type = "res", ticket = AMF.GetTicket(AMF.DecodeAMF(sess.RequestBody)), key = Grant.Granter });

                    byte[] bytes = AMF.EncodeAMF(json);
                    sess.ResponseBody = bytes;
                }
                else if(sess.fullUrl.Contains("MovieStarPlanet.WebService.Friendships.AMFFriendshipService.GetFriendListWithNameAndScore"))
                {
                    dynamic con = JsonConvert.DeserializeObject(AMF.DecodeAMF(sess.ResponseBody));

                    con[0].actorId = 1;
                    con[0].name = "MovieStarPlanet";
                    con[0].moderator = 2;

                    string json = JsonConvert.SerializeObject(new { url = sess.fullUrl, method = AMF.GetMethodFromUrl(sess.fullUrl), checksum = AMF.ChecksumRequired(sess.ResponseBody), content = con /*JsonConvert.DeserializeObject(AMF.DecodeAMF(Convert.FromBase64String("AAMAAgAXUmVxdWVzdFBlcnNpc3RlbnRIZWFkZXIB/////wMABG5hbWUCAAREU0lkAA5tdXN0VW5kZXJzdGFuZAEAAARkYXRhAgAkOTNjYTkyMmYtYmJiMy00MTUzLWFjMGEtYmNhMmM5NzJmMTBkAAAJAAtoYXNoQ29udGVudAH/////AgAoMDQxMjk1OGQ2Y2MyMjdiYWZlNzEyMTMwMmUxNWRiNDNjNzA3ZjA5OQABAAsvMS9vblJlc3VsdAAEbnVsbP////8RCnN1TW92aWVTdGFyUGxhbmV0LldlYlNlcnZpY2UuRnJpZW5kc2hpcHMuQWN0b3JTcGVjaWFsU3VtbWFyeR1TcGVjaWFsRnJpZW5kcxtBbmltYXRpb25Nb29kF0xhc3RVcGRhdGVkH1BldENsaWNrSXRlbVJlbBtGcmllbmRzU3RhdHVzHUJvbnN0ZXJSZWxJdGVtG0FNRl9DTEFTU05BTUUBCoFjM01vdmllU3RhclBsYW5ldC5EQk1MLk1vb2QPQWN0b3JJZB9GaWd1cmVBbmltYXRpb24bRmFjZUFuaW1hdGlvbh1Nb3V0aEFuaW1hdGlvbhFUZXh0TGluZRVTcGVlY2hMaW5lDUlzQnJhZydUZXh0TGluZVdoaXRlbGlzdGVkJ1RleHRMaW5lQmxhY2tsaXN0ZWQpVGV4dExpbmVMYXN0RmlsdGVyZWQVV2FsbFBvc3RJZAtMaWtlcxtXYWxsUG9zdExpbmtzDgSO78uEBhNHaXJsIFBvc2UGD25ldXRyYWwGCW5vbmUGS3F1YW50aXVtIGxlZ2VuZB5TVFlMRShmb250Y29sb3I9ezB9KR4CAgYyBjIBBUGz7gwnAAAABAAKF0NmbGV4Lm1lc3NhZ2luZy5pby5BcnJheUNvbGxlY3Rpb24OCQEBBhAIAUJ1uPbzMIAAAQQBAQYA")))*/, type = "res", ticket = AMF.GetTicket(AMF.DecodeAMF(sess.RequestBody)), key = Grant.Granter });

                    byte[] bytes = AMF.EncodeAMF(json);
                    sess.ResponseBody = bytes;
                }
                else if(sess.fullUrl.Contains("MovieStarPlanet.WebService.Friendships.AMFFriendshipService.GetMspActorSpecialSummary"))
                {
                    JObject obj = JObject.Parse(AMF.DecodeAMF(sess.ResponseBody));

                    if ((int)obj["AnimationMood"]["ActorId"] != 62376836) return;

                    if (obj["SpecialFriends"] != null)
                    {
                        (obj["SpecialFriends"] as JArray).Add(JObject.FromObject(new { ActorId = 1, RelationshipTypeId = 1, OrderBy = 0, Status = 2, Name = "MovieStarPlanet", SkinSWF = "femaleskin", NebulaProfileId = "a626ebfce9134d6dbd6e81b7cb2efecb", AMF_CLASSNAME = "MovieStarPlanet.WebService.Friendships.MySpecialFriend" }));
                        (obj["SpecialFriends"] as JArray).Add(JObject.FromObject(new { ActorId = 2, RelationshipTypeId = 1, OrderBy = 0, Status = 2, Name = "CoAdmin", SkinSWF = "maleskin", NebulaProfileId = "a626ebfce9134d6dbd6e81b7cb2efecb", AMF_CLASSNAME = "MovieStarPlanet.WebService.Friendships.MySpecialFriend" }));
                    }

                    string json = JsonConvert.SerializeObject(new { url = sess.fullUrl, method = AMF.GetMethodFromUrl(sess.fullUrl), checksum = AMF.ChecksumRequired(sess.ResponseBody), content = obj /*JsonConvert.DeserializeObject(AMF.DecodeAMF(Convert.FromBase64String("AAMAAgAXUmVxdWVzdFBlcnNpc3RlbnRIZWFkZXIB/////wMABG5hbWUCAAREU0lkAA5tdXN0VW5kZXJzdGFuZAEAAARkYXRhAgAkOTNjYTkyMmYtYmJiMy00MTUzLWFjMGEtYmNhMmM5NzJmMTBkAAAJAAtoYXNoQ29udGVudAH/////AgAoMDQxMjk1OGQ2Y2MyMjdiYWZlNzEyMTMwMmUxNWRiNDNjNzA3ZjA5OQABAAsvMS9vblJlc3VsdAAEbnVsbP////8RCnN1TW92aWVTdGFyUGxhbmV0LldlYlNlcnZpY2UuRnJpZW5kc2hpcHMuQWN0b3JTcGVjaWFsU3VtbWFyeR1TcGVjaWFsRnJpZW5kcxtBbmltYXRpb25Nb29kF0xhc3RVcGRhdGVkH1BldENsaWNrSXRlbVJlbBtGcmllbmRzU3RhdHVzHUJvbnN0ZXJSZWxJdGVtG0FNRl9DTEFTU05BTUUBCoFjM01vdmllU3RhclBsYW5ldC5EQk1MLk1vb2QPQWN0b3JJZB9GaWd1cmVBbmltYXRpb24bRmFjZUFuaW1hdGlvbh1Nb3V0aEFuaW1hdGlvbhFUZXh0TGluZRVTcGVlY2hMaW5lDUlzQnJhZydUZXh0TGluZVdoaXRlbGlzdGVkJ1RleHRMaW5lQmxhY2tsaXN0ZWQpVGV4dExpbmVMYXN0RmlsdGVyZWQVV2FsbFBvc3RJZAtMaWtlcxtXYWxsUG9zdExpbmtzDgSO78uEBhNHaXJsIFBvc2UGD25ldXRyYWwGCW5vbmUGS3F1YW50aXVtIGxlZ2VuZB5TVFlMRShmb250Y29sb3I9ezB9KR4CAgYyBjIBBUGz7gwnAAAABAAKF0NmbGV4Lm1lc3NhZ2luZy5pby5BcnJheUNvbGxlY3Rpb24OCQEBBhAIAUJ1uPbzMIAAAQQBAQYA")))*/, type = "res", ticket = AMF.GetTicket(AMF.DecodeAMF(sess.RequestBody)), key = Grant.Granter });

                    byte[] bytes = AMF.EncodeAMF(json);
                    sess.ResponseBody = bytes;
                }
                else if(sess.fullUrl.Contains("MovieStarPlanet.WebService.Spending.AMFSpendingService.BuyFameBooster"))
                {
                    dynamic con = JsonConvert.DeserializeObject(AMF.DecodeAMF(sess.ResponseBody));

                    //con.Data.giverFame = 727537;
                    //con.Data.giverMoney = 234232;
                    //con.Data.recieverFame = 727537;
                    //con.Data.recieverMoney = 234232;

                    //con.Data.SpunFame = 9923232;
                    //con.Data.AwardedFame = 9923232;
                    con.Data = true;
                    con.Code = 0;

                    string json = JsonConvert.SerializeObject(new { url = sess.fullUrl, method = AMF.GetMethodFromUrl(sess.fullUrl), checksum = AMF.ChecksumRequired(sess.ResponseBody), content = con /*JsonConvert.DeserializeObject(AMF.DecodeAMF(Convert.FromBase64String("AAMAAgAXUmVxdWVzdFBlcnNpc3RlbnRIZWFkZXIB/////wMABG5hbWUCAAREU0lkAA5tdXN0VW5kZXJzdGFuZAEAAARkYXRhAgAkOTNjYTkyMmYtYmJiMy00MTUzLWFjMGEtYmNhMmM5NzJmMTBkAAAJAAtoYXNoQ29udGVudAH/////AgAoMDQxMjk1OGQ2Y2MyMjdiYWZlNzEyMTMwMmUxNWRiNDNjNzA3ZjA5OQABAAsvMS9vblJlc3VsdAAEbnVsbP////8RCnN1TW92aWVTdGFyUGxhbmV0LldlYlNlcnZpY2UuRnJpZW5kc2hpcHMuQWN0b3JTcGVjaWFsU3VtbWFyeR1TcGVjaWFsRnJpZW5kcxtBbmltYXRpb25Nb29kF0xhc3RVcGRhdGVkH1BldENsaWNrSXRlbVJlbBtGcmllbmRzU3RhdHVzHUJvbnN0ZXJSZWxJdGVtG0FNRl9DTEFTU05BTUUBCoFjM01vdmllU3RhclBsYW5ldC5EQk1MLk1vb2QPQWN0b3JJZB9GaWd1cmVBbmltYXRpb24bRmFjZUFuaW1hdGlvbh1Nb3V0aEFuaW1hdGlvbhFUZXh0TGluZRVTcGVlY2hMaW5lDUlzQnJhZydUZXh0TGluZVdoaXRlbGlzdGVkJ1RleHRMaW5lQmxhY2tsaXN0ZWQpVGV4dExpbmVMYXN0RmlsdGVyZWQVV2FsbFBvc3RJZAtMaWtlcxtXYWxsUG9zdExpbmtzDgSO78uEBhNHaXJsIFBvc2UGD25ldXRyYWwGCW5vbmUGS3F1YW50aXVtIGxlZ2VuZB5TVFlMRShmb250Y29sb3I9ezB9KR4CAgYyBjIBBUGz7gwnAAAABAAKF0NmbGV4Lm1lc3NhZ2luZy5pby5BcnJheUNvbGxlY3Rpb24OCQEBBhAIAUJ1uPbzMIAAAQQBAQYA")))*/, type = "res", ticket = AMF.GetTicket(AMF.DecodeAMF(sess.RequestBody)), key = Grant.Granter });
                    byte[] bytes = AMF.EncodeAMF(json);
                    sess.ResponseBody = bytes;
                }
                else if(sess.fullUrl.Contains("MovieStarPlanet.WebService.Profile.AMFProfileService.LoadProfileSummary"))
                {
                    JObject obj = JObject.Parse(AMF.DecodeAMF(sess.ResponseBody));

                    if (obj["SpecialFriends"] != null)
                    {
                        (obj["SpecialFriends"] as JArray).Add(JObject.FromObject(new { ActorId = 1, RelationshipTypeId = 1, OrderBy = 0, Status = 2, Name = "MovieStarPlanet", SkinSWF = "femaleskin", NebulaProfileId = "a626ebfce9134d6dbd6e81b7cb2efecb", AMF_CLASSNAME = "MovieStarPlanet.WebService.Friendships.MySpecialFriend" }));
                        (obj["SpecialFriends"] as JArray).Add(JObject.FromObject(new { ActorId = 2, RelationshipTypeId = 1, OrderBy = 0, Status = 2, Name = "CoAdmin", SkinSWF = "maleskin", NebulaProfileId = "a626ebfce9134d6dbd6e81b7cb2efecb", AMF_CLASSNAME = "MovieStarPlanet.WebService.Friendships.MySpecialFriend" }));
                    }

                    string json = JsonConvert.SerializeObject(new { url = sess.fullUrl, method = AMF.GetMethodFromUrl(sess.fullUrl), checksum = AMF.ChecksumRequired(sess.ResponseBody), content = obj /*JsonConvert.DeserializeObject(AMF.DecodeAMF(Convert.FromBase64String("AAMAAgAXUmVxdWVzdFBlcnNpc3RlbnRIZWFkZXIB/////wMABG5hbWUCAAREU0lkAA5tdXN0VW5kZXJzdGFuZAEAAARkYXRhAgAkOTNjYTkyMmYtYmJiMy00MTUzLWFjMGEtYmNhMmM5NzJmMTBkAAAJAAtoYXNoQ29udGVudAH/////AgAoMDQxMjk1OGQ2Y2MyMjdiYWZlNzEyMTMwMmUxNWRiNDNjNzA3ZjA5OQABAAsvMS9vblJlc3VsdAAEbnVsbP////8RCnN1TW92aWVTdGFyUGxhbmV0LldlYlNlcnZpY2UuRnJpZW5kc2hpcHMuQWN0b3JTcGVjaWFsU3VtbWFyeR1TcGVjaWFsRnJpZW5kcxtBbmltYXRpb25Nb29kF0xhc3RVcGRhdGVkH1BldENsaWNrSXRlbVJlbBtGcmllbmRzU3RhdHVzHUJvbnN0ZXJSZWxJdGVtG0FNRl9DTEFTU05BTUUBCoFjM01vdmllU3RhclBsYW5ldC5EQk1MLk1vb2QPQWN0b3JJZB9GaWd1cmVBbmltYXRpb24bRmFjZUFuaW1hdGlvbh1Nb3V0aEFuaW1hdGlvbhFUZXh0TGluZRVTcGVlY2hMaW5lDUlzQnJhZydUZXh0TGluZVdoaXRlbGlzdGVkJ1RleHRMaW5lQmxhY2tsaXN0ZWQpVGV4dExpbmVMYXN0RmlsdGVyZWQVV2FsbFBvc3RJZAtMaWtlcxtXYWxsUG9zdExpbmtzDgSO78uEBhNHaXJsIFBvc2UGD25ldXRyYWwGCW5vbmUGS3F1YW50aXVtIGxlZ2VuZB5TVFlMRShmb250Y29sb3I9ezB9KR4CAgYyBjIBBUGz7gwnAAAABAAKF0NmbGV4Lm1lc3NhZ2luZy5pby5BcnJheUNvbGxlY3Rpb24OCQEBBhAIAUJ1uPbzMIAAAQQBAQYA")))*/, type = "res", ticket = AMF.GetTicket(AMF.DecodeAMF(sess.RequestBody)), key = Grant.Granter });

                    byte[] bytes = AMF.EncodeAMF(json);
                    sess.ResponseBody = bytes;
                }
                else if(sess.fullUrl.Contains("MovieStarPlanet.WebService.ScrapBlog.AMFScrapBlogService.GetNewestScrapBlogs"))
                {
                    dynamic con = JsonConvert.DeserializeObject(AMF.DecodeAMF(sess.ResponseBody));

                    if ((int)con.list[0].Deleted != 0) con.list[0].Name = "(Was Deleted)";
                    else con.list[0].Name = "Testing";

                    con.list[0].Likes = 8234823;
                    con.list[0].Deleted = 0;

                    string json = JsonConvert.SerializeObject(new { url = sess.fullUrl, method = AMF.GetMethodFromUrl(sess.fullUrl), checksum = AMF.ChecksumRequired(sess.ResponseBody), content = con, type = "res", ticket = AMF.GetTicket(AMF.DecodeAMF(sess.RequestBody)), key = Grant.Granter });
                    //json = Utils.JsonExtensions.JsonPrettify(json, Formatting.None);
                    File.WriteAllText("test.txt", JsonExtensions.RemoveEmojis(json));
                    byte[] bytes = AMF.EncodeAMF(JsonExtensions.RemoveEmojis(json));
                    sess.ResponseBody = bytes;
                }

                sess.bBufferResponse = false;
            }
            catch(Exception x)
            { MessageBox.Show(x.ToString()); }
        }

        private string fromArray(byte[] bytes)
        {
            var sb = new StringBuilder();
            foreach (byte b in bytes)
            {
                var hex = b.ToString("x2");
                sb.Append(hex);
            }
            return sb.ToString();
        }
        #endregion

        #region FormEvents
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                this.Text = "Quantium v" + Updater.Version;
                menuStrip1.BackColor = Color.FromArgb(25, 25, 25);

                string[] readBP = File.ReadAllLines(Main_Directory + Main_Folder + @"\Breakpoints.txt");
                string[] readL = File.ReadAllLines(Main_Directory + Main_Folder + @"\Mapping\Local.txt");
                string[] readM = File.ReadAllLines(Main_Directory + Main_Folder + @"\Mapping\Remote.txt");

                foreach (string s in readBP)
                    if (s != "" && s != null)
                        Breakpoint_Apis.Add(s);

                foreach (string s in readL)
                    if (s != "" && s != null)
                        MapLocal.Add(s);

                foreach (string s in readM)
                    if (s != "" && s != null)
                        MapRemote.Add(s);

                if (!backgroundWorker1.IsBusy)
                    backgroundWorker1.RunWorkerAsync();

                if (!backgroundWorker2.IsBusy)
                    backgroundWorker2.RunWorkerAsync();

                if (!backgroundWorker3.IsBusy)
                    backgroundWorker3.RunWorkerAsync();
            }
            catch (Exception) { if(FiddlerApplication.IsStarted()) { FiddlerApplication.BeforeRequest -= FiddlerApplication_BeforeRequest; FiddlerApplication.BeforeResponse -= FiddlerApplication_BeforeResponse; FiddlerApplication.AfterSessionComplete -= FiddlerApplication_AfterSessionComplete; FiddlerApplication.Shutdown(); } Quantium.Utils.Proxy.DisEn(""); MessageBox.Show("Unable to fully startup Quantium.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); Application.Exit(); Environment.Exit(1); }
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            this.CenterToScreen();
        }

        [STAThread]
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (Selected_Session != null && Selected_Json != "")
            {
                if (e.KeyCode == Keys.P && e.Control) // CTRL + P
                {
                    if (Breakpointed_Sessions[Selected_Session] == "RB")
                    {
                        try
                        {
                            JToken jt = JToken.Parse(reqJson.Text);
                            string method = AMF.GetMethodFromUrl(Selected_Session.fullUrl);
                            DisplayTreeView(jt, method);
                            MessageBox.Show("Successfully saved preview of API request! (Check AMF tab)", "Quantium | Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception) { req.Nodes.Clear(); req.Nodes.Add(new TreeNode("Could not parse JSON data, please check your information.")); MessageBox.Show("There was a problem with saving preview, Please check your JSON data and so on.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                    }
                }
                else if (e.KeyCode == Keys.E && e.Control) // CTRL + E
                {
                    if (Breakpointed_Sessions[Selected_Session] == "RB")
                    {
                        try
                        {
                            JToken jt = JToken.Parse(reqJson.Text);
                            ApiExecuted = true;
                            Breakpointed_Sessions[Selected_Session] = "";
                            string method = AMF.GetMethodFromUrl(Selected_Session.fullUrl);
                            DisplayTreeView(jt, method);
                            MessageBox.Show("Successfully executed API request!", "Quantium | Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception) { MessageBox.Show("There was a problem with executing, Please check your JSON data and so on.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                    }
                }
            }
            else if(e.KeyCode == Keys.S && e.Alt)
            {
                var t = new Thread(() =>
                {
                    Clipboard.SetText(Local.sessionID);
                })
                { IsBackground = true };
                t.SetApartmentState(ApartmentState.STA);
                t.Start();
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (FiddlerApplication.IsStarted())
            {
                FiddlerApplication.BeforeRequest -= FiddlerApplication_BeforeRequest;
                FiddlerApplication.BeforeResponse -= FiddlerApplication_BeforeResponse;
                FiddlerApplication.AfterSessionComplete -= FiddlerApplication_AfterSessionComplete;
                FiddlerApplication.Shutdown();
            }
            Quantium.Utils.Proxy.DisEn(""); // disables proxy
            Application.Exit();
            Environment.Exit(1);
        }
        #endregion

        #region MenuStrip
        private void InstallCertificatesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!CertMaker.rootCertExists())
            {
                if (Certs.InstallCertificate())
                    MessageBox.Show("Successfully installed certificates on your computer. Please restart the tool to confirm changes!", "Quantium | Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("We could not install certificates onto your computer.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
                MessageBox.Show("Certificates have already been installed on your computer.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void UninstallCertificatesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!CertMaker.rootCertExists())
                MessageBox.Show("Unable to uninstall certificates as they don't exist on your computer.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if(MessageBox.Show("Are you sure you would like to uninstall certificates? Note that the tool cannot function properly without them...", "Quantium | Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (Certs.UninstallCertificate())
                    MessageBox.Show("Successfully uninstalled certificates from your computer!", "Quantium | Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("We could not uninstall certificates from your computer.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form3 maplocal = new Form3();
            maplocal.ShowDialog();

            try
            {
                MapLocal.Clear();
                string[] readText = File.ReadAllLines(Main_Directory + Main_Folder + @"\Mapping\Local.txt");
                foreach (string s in readText)
                {
                    if (s != "" && s != null)
                        MapLocal.Add(s);
                }
            }
            catch (Exception) { MessageBox.Show("Unable to load MapLocal file.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void ToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Form5 mapremote = new Form5();
            mapremote.ShowDialog();

            try
            {
                MapRemote.Clear();
                string[] readText = File.ReadAllLines(Main_Directory + Main_Folder + @"\Mapping\Remote.txt");
                foreach (string s in readText)
                {
                    if (s != "" && s != null)
                        MapRemote.Add(s);
                }
            }
            catch (Exception) { MessageBox.Show("Unable to load MapRemote file.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void ToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            Form4 breakp = new Form4();
            breakp.ShowDialog();

            try
            {
                Breakpoint_Apis.Clear();
                string[] readText = File.ReadAllLines(Main_Directory + Main_Folder + @"\Breakpoints.txt");
                foreach (string s in readText)
                {
                    if (s != "" && s != null)
                        Breakpoint_Apis.Add(s);
                }
            }
            catch (Exception) { MessageBox.Show("Unable to load Breakpoints file.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void AboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Quantium is a Web Debugger tool created by Desource & DarkkEXPLOIT. This tool is specifically designed to track only MSP API requests. MSP uses AMF (Action Message Format), which is a type of binary format. You're unable to easily view the request/response data without being able to decode it first.\r\n\r\nQuantium easily decodes the AMF data from MSP, allowing you to view the actual plaintext information from both the requests & responses. Quantium not only allows you to view the AMF data, it also gives you the opportunity to EDIT the REQUEST AMF data before allowing it to actually go through, which gives you the chances of being able to find exploits within MSP again.\r\n\r\nHope you enjoy using the tool! ~ Desource & DarkkEXPLOIT", "Quantium | About", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CreditsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Developed by: Desource & DarkkEXPLOIT\r\nColorScheme & Icons by: Loc\r\nSemi credits to: Ajdot\r\n\r\nDesource's Discord: HD#6722\r\nDarkkEXPLOIT's Discord: darkk#9949\r\nLoc's Discord: Loc#1337\r\nAjdot's Discord: ajdot#0069", "Quantium | Credits", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void HowToUseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("- First button = Clear\r\n- Second button = Record traffic (Automatically recording, click again to disable and so on)\r\n- Third button = Breakpoints\r\n\r\nMapLocal = Choose TO (link) & FROM (file) to be replaced when detected\r\nMapRemote = Choose TO (link) & FROM (link) to be replaced when detected\r\nBreakpoints = Add API url to list of breakpoints to edit when detected\r\n\r\nKeyStrokes:\r\n\r\n- CTRL + P = Save JSON to AMF preview when on breakpointed API (Shown in AMF request tab)\r\n- CTRL + E = Execute breakpointed API when finished editing", "Quantium | How To Use", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CopyURLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var t = new Thread(() =>
            {
                if (apis.SelectedIndex != -1)
                {
                    Clipboard.SetText("https://" + apis.Items[apis.SelectedIndex].ToString());
                    MessageBox.Show("Copied API url to clipboard!", "Quantium | Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                    MessageBox.Show("Please select a url to copy.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            });

            t.SetApartmentState(ApartmentState.STA);
            t.Start();
        }

        private void BreakpointToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (apis.SelectedIndex != -1)
            {
                string api = "https://" + apis.Items[apis.SelectedIndex].ToString();

                foreach (string ap in Breakpoint_Apis)
                {
                    if (api == ap)
                    {
                        MessageBox.Show("This API is already added to breakpoints.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                if (api.Contains("https://") && api.Contains("mspapis") && api.Contains("Gateway.aspx") && !api.Contains("disco."))
                {
                    try
                    {
                        string BreakpointsFile = Main_Directory + Main_Folder + @"\Breakpoints.txt";
                        using (StreamWriter file = new StreamWriter(BreakpointsFile, true))
                        {
                            file.WriteLine(api);
                            file.Close();
                            Breakpoint_Apis.Add(api);
                        }
                        MessageBox.Show("Successfully saved msp api to breakpoints file!", "Quantium | Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception) { MessageBox.Show("Unable to save msp api to breakpoints file.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
                else
                    MessageBox.Show("Currently only APIs can be added to breakpoints.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
                MessageBox.Show("Please select a url to add to breakpoints.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ClearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BeginInvoke(new Action(() =>
            {
                try
                {
                    apis.Items.Clear();
                    Sessions.Clear();
                    reqJson.ReadOnly = true;
                    reqJson.Text = "";
                    resJson.Text = "";
                    reqRaw.Text = "";
                    resRaw.Text = "";
                    reqJson.Refresh();
                    resJson.Refresh();
                    reqRaw.Refresh();
                    resRaw.Refresh();
                    req.Nodes.Clear();
                    res.Nodes.Clear();
                    Selected_Session = null;
                    Selected_Json = "";
                    Breakpointed_Sessions.Clear();
                }
                catch (Exception)
                {
                    RemoveListBoxItems();
                    Sessions.Clear();
                    reqJson.ReadOnly = true;
                    reqJson.Text = "";
                    resJson.Text = "";
                    reqRaw.Text = "";
                    resRaw.Text = "";
                    reqJson.Refresh();
                    resJson.Refresh();
                    reqRaw.Refresh();
                    resRaw.Refresh();
                    req.Nodes.Clear();
                    res.Nodes.Clear();
                    Selected_Session = null;
                    Selected_Json = "";
                    Breakpointed_Sessions.Clear();
                }
            }));
        }

        private void mapLocalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (apis.SelectedIndex != -1)
            {
                string api = "https://" + apis.Items[apis.SelectedIndex].ToString();

                try
                {
                    foreach (string ap in MapLocal)
                    {
                        if (api == ap.Split('|')[0])
                        {
                            MessageBox.Show("This asset is already added to Map Local.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }
                catch(Exception) { MessageBox.Show("Unable to check locals", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

                if (api.Contains("mspcdns"))
                {
                    try
                    {
                        var t = new Thread(() =>
                        {
                            OpenFileDialog openFileDialog = new OpenFileDialog();
                            openFileDialog.InitialDirectory = @"C:\";
                            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
                            openFileDialog.FilterIndex = 2;
                            openFileDialog.RestoreDirectory = true;

                            if (openFileDialog.ShowDialog() == DialogResult.OK)
                            {
                                string mapLocalFile = Main_Directory + Main_Folder + @"\Mapping\Local.txt";
                                using (StreamWriter file = new StreamWriter(mapLocalFile, true))
                                {
                                    file.WriteLine(api + "|" + openFileDialog.FileName);
                                    file.Close();
                                    MapLocal.Add(api + "|" + openFileDialog.FileName);
                                }
                                MessageBox.Show("Successfully saved assets to Map Local file!", "Quantium | Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        });
                        t.SetApartmentState(ApartmentState.STA);
                        t.Start();
                    }
                    catch (Exception) { MessageBox.Show("Unable to save asset to Map Local file.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
                else
                    MessageBox.Show("Currently only assets can be added to Map Local.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
                MessageBox.Show("Please select an asset to add to Map Local.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void MapRemoteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (apis.SelectedIndex != -1)
            {
                string api = "https://" + apis.Items[apis.SelectedIndex].ToString();

                try
                {
                    foreach (string ap in MapRemote)
                    {
                        if (api == ap.Split('|')[0])
                        {
                            MessageBox.Show("This API is already added to Map Remote.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }
                catch(Exception) { MessageBox.Show("Unable to check remotes.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

                if (api.Contains("mspcdns") || api.Contains("mspapis") && api.Contains("Gateway.aspx"))
                {
                    Form5 mapremote = new Form5(api);
                    mapremote.ShowDialog();

                    if (Form5.TO != "" && Form5.TO != null)
                    {
                        try
                        {
                            string mapRemoteFile = Main_Directory + Main_Folder + @"\Mapping\Remote.txt";
                            using (StreamWriter file = new StreamWriter(mapRemoteFile, true))
                            {
                                file.WriteLine(api + "|" + Form5.TO);
                                file.Close();
                                MapRemote.Add(api + "|" + Form5.TO);
                            }
                            Form5.TO = "";
                            MessageBox.Show("Successfully saved to Map Remote file!", "Quantium | Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception) { MessageBox.Show("Unable to save to Map Remote file.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                    }
                    else
                        MessageBox.Show("Map Remote was cancelled.", "Quantium | Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                    MessageBox.Show("Currently only APIs & assets can be added to Map Remote.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
                MessageBox.Show("Please select a url to add to Map Remote.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ChangeLogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form8 features = new Form8();
            features.ShowDialog();
        }

        private void CheckForUpdatesToolStripMenuItem_Click(object sender, EventArgs e)
        {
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
                    else
                        MessageBox.Show("No new version is available, you are up to date.", "Quantium | Update Check", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            else
                MessageBox.Show("No new version is available, you are up to date.", "Quantium | Update Check", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void RemoveLimitationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var t = new Thread(() =>
            {
                Clipboard.SetText("My Key: " + Grant.Granter);
            })
            { IsBackground = true };
            t.SetApartmentState(ApartmentState.STA);
            t.Start();

            MessageBox.Show("Hello there. In order to remove your limitations, you will have to contact Desource, DarkkEXPLOIT, or Loc and purchase a weekly limitation removal for £5 GBP (Convert to your own currency)\r\n\r\n[Your key has been copied to clipboard. Be sure to paste it to Desource, DarkkEXPLOIT, or Loc]", "Quantium | Limitations Removal Guide", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ColorConverterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form form in Application.OpenForms)
                if (form.Name == "Form6") return;
            Form6 cconverter = new Form6();
            cconverter.Show();
        }
        #endregion

        #region ButtonClicks
        private void Button1_Click(object sender, EventArgs e)
        {
            BeginInvoke(new Action(() =>
            {
                try
                {
                    apis.Items.Clear();
                    Sessions.Clear();
                    reqJson.ReadOnly = true;
                    reqJson.Text = "";
                    resJson.Text = "";
                    reqRaw.Text = "";
                    resRaw.Text = "";
                    reqJson.Refresh();
                    resJson.Refresh();
                    reqRaw.Refresh();
                    resRaw.Refresh();
                    req.Nodes.Clear();
                    res.Nodes.Clear();
                    Selected_Session = null;
                    Selected_Json = "";
                    Breakpointed_Sessions.Clear();
                }
                catch (Exception)
                {
                    RemoveListBoxItems();
                    Sessions.Clear();
                    reqJson.ReadOnly = true;
                    reqJson.Text = "";
                    resJson.Text = "";
                    reqRaw.Text = "";
                    resRaw.Text = "";
                    reqJson.Refresh();
                    resJson.Refresh();
                    reqRaw.Refresh();
                    resRaw.Refresh();
                    req.Nodes.Clear();
                    res.Nodes.Clear();
                    Selected_Session = null;
                    Selected_Json = "";
                    Breakpointed_Sessions.Clear();
                }
            }));
        }

        private void RemoveListBoxItems()
        {
            try
            {
                for (int i = 0; i < apis.Items.Count; i++)
                    apis.Items.RemoveAt(i);
            }
            catch(Exception) { }
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            if (Grant.Grantered2)
            {
                if (button2.Tag.ToString() == "on")
                {
                    try
                    {
                        if (FiddlerApplication.IsStarted())
                        {
                            FiddlerApplication.BeforeRequest -= FiddlerApplication_BeforeRequest;
                            FiddlerApplication.BeforeResponse -= FiddlerApplication_BeforeResponse;
                            FiddlerApplication.AfterSessionComplete -= FiddlerApplication_AfterSessionComplete;
                            FiddlerApplication.Shutdown();
                            Quantium.Utils.Proxy.DisEn("");
                        }
                    }
                    catch (Exception) { MessageBox.Show("Unable to stop Quantium. Please restart the tool!", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                    toolTip1.SetToolTip(button2, "Recording On");
                    button2.Tag = "off";
                    button2.Image = Properties.Resources.RecordoffNew;
                }
                else if (button2.Tag.ToString() == "off")
                {
                    try
                    {
                        if (!FiddlerApplication.IsStarted())
                        {
                            FiddlerApplication.BeforeRequest += FiddlerApplication_BeforeRequest;
                            FiddlerApplication.BeforeResponse += FiddlerApplication_BeforeResponse;
                            FiddlerApplication.AfterSessionComplete += FiddlerApplication_AfterSessionComplete;
                            FiddlerApplication.Startup(new FiddlerCoreStartupSettingsBuilder().ListenOnPort(0).RegisterAsSystemProxy().DecryptSSL().Build());
                        }
                    }
                    catch (Exception) { MessageBox.Show("Unable to start Quantium. Please restart the tool!", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                    toolTip1.SetToolTip(button2, "Recording Off");
                    button2.Tag = "on";
                    button2.Image = Properties.Resources.RecordonNew;
                }
            }
            else
                MessageBox.Show("You don't have access to Quantium :)", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            if(Grant.Grantered2)
            {
                if (button3.Tag.ToString() == "on")
                {
                    toolTip1.SetToolTip(button3, "Breakpoints On");
                    Breakpoints = false;
                    button3.Tag = "off";
                    button3.Image = Properties.Resources.breakpointsOff;
                }
                else if (button3.Tag.ToString() == "off")
                {
                    toolTip1.SetToolTip(button3, "Breakpoints Off");
                    Breakpoints = true;
                    button3.Tag = "on";
                    button3.Image = Properties.Resources.breakpointsOn;
                }
            }
            else
                MessageBox.Show("You don't have access to Quantium :)", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void Button4_Click(object sender, EventArgs e)
        {
            if(Grant.Grantered2)
            {
                try
                {
                    if(apis.SelectedIndex != -1)
                    {
                        // for selected apis

                    }
                    else
                    {
                        // for saved composed requests
                        Form7 compose = new Form7();
                        compose.ShowDialog();
                    }
                }
                catch(Exception) { MessageBox.Show("Unable to start Quantium. Please restart the tool!", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            else
                MessageBox.Show("You don't have access to Quantium :)", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        #endregion

        #region ApisListBoxEvents
        private void Apis_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (apis.SelectedIndex != -1)
                {
                    if (apis.Items[apis.SelectedIndex].ToString().Contains("mspapis") && apis.Items[apis.SelectedIndex].ToString().Contains("Gateway.aspx"))
                    {
                        if(!Grant.Grantered)
                        {
                            if (DecisionMaker[new Random().Next(DecisionMaker.Length)] == 1)
                            {
                                if(ApiExecuted) ApiExecuted = false;
                                else
                                {
                                    Form2 TheD = new Form2(true);
                                    TheD.ShowDialog();
                                }
                            }
                        }

                        Selected_Session = Sessions[apis.SelectedIndex];

                        try
                        {
                            if (Breakpointed_Sessions[Sessions[apis.SelectedIndex]] != "" && Breakpointed_Sessions[Sessions[apis.SelectedIndex]] != null)
                                reqJson.ReadOnly = false;
                            else
                                reqJson.ReadOnly = true;
                        }
                        catch (Exception) { reqJson.ReadOnly = true; }

                        try
                        {
                            string method = AMF.GetMethodFromUrl(Sessions[apis.SelectedIndex].fullUrl);
                            string json = AMF.DecodeAMF(Sessions[apis.SelectedIndex].RequestBody, true);
                            JToken reqt = JToken.Parse(json);
                            DisplayTreeView(reqt, method);
                            reqJson.Text = json;
                            Selected_Json = reqJson.Text;
                            reqRaw.Text = Sessions[apis.SelectedIndex].GetRequestBodyAsString();
                            resJson.Text = "";
                            res.Nodes.Clear();
                        }
                        catch (Exception) { }

                        if (Sessions[apis.SelectedIndex].state == SessionStates.Done)
                        {
                            try
                            {
                                Selected_Session = null;
                                Selected_Json = "";
                                Breakpointed_Sessions.Remove(Sessions[apis.SelectedIndex]);

                                string rjson = AMF.DecodeAMF(Sessions[apis.SelectedIndex].ResponseBody, true);
                                JToken rest = JToken.Parse(rjson);
                                DisplayTreeView(rest, "/1/onResult", true);
                                resJson.Text = rjson;
                                resRaw.Text = Sessions[apis.SelectedIndex].GetResponseBodyAsString();
                            }
                            catch (Exception) { }
                        }
                    }
                    else if(!apis.Items[apis.SelectedIndex].ToString().Contains("mspcdns"))
                    {
                        if (Json.IsJson(Sessions[apis.SelectedIndex].GetRequestBodyAsString()))
                            reqRaw.Text = Json.GrabData(Sessions[apis.SelectedIndex].GetRequestBodyAsString(), true);
                        else
                            reqRaw.Text = Sessions[apis.SelectedIndex].GetRequestBodyAsString();
                        if (Json.IsJson(Sessions[apis.SelectedIndex].GetResponseBodyAsString()))
                            resRaw.Text = Json.GrabData(Sessions[apis.SelectedIndex].GetResponseBodyAsString(), true);
                        else
                            resRaw.Text = Sessions[apis.SelectedIndex].GetResponseBodyAsString();
                        reqJson.Text = "- This is not an MSP API containing AMF data. Therefore, this cannot be decoded";
                        resJson.Text = "- This is not an MSP API containing AMF data. Therefore, this cannot be decoded";
                        req.Nodes.Clear();
                        res.Nodes.Clear();
                        req.Nodes.Add(new TreeNode("- This is not an MSP API containing AMF data. Therefore, this cannot be decoded"));
                        res.Nodes.Add(new TreeNode("- This is not an MSP API containing AMF data. Therefore, this cannot be decoded"));
                    }
                    else
                    {
                        reqJson.Text = "- This is not an MSP API containing AMF data. Therefore, this cannot be decoded";
                        resJson.Text = "- This is not an MSP API containing AMF data. Therefore, this cannot be decoded";
                        reqRaw.Text = "- This is not an MSP API containing AMF data. Therefore, this cannot be decoded";
                        resRaw.Text = "- This is not an MSP API containing AMF data. Therefore, this cannot be decoded";
                        req.Nodes.Clear();
                        res.Nodes.Clear();
                        req.Nodes.Add(new TreeNode("- This is not an MSP API containing AMF data. Therefore, this cannot be decoded"));
                        res.Nodes.Add(new TreeNode("- This is not an MSP API containing AMF data. Therefore, this cannot be decoded"));
                    }
                }
            }
            catch(Exception)
            {
                if(FiddlerApplication.IsStarted())
                {
                    FiddlerApplication.BeforeRequest -= FiddlerApplication_BeforeRequest;
                    FiddlerApplication.BeforeResponse -= FiddlerApplication_BeforeResponse;
                    FiddlerApplication.AfterSessionComplete -= FiddlerApplication_AfterSessionComplete;
                    FiddlerApplication.Shutdown();
                }
                Quantium.Utils.Proxy.DisEn("");
                Application.Restart();
            }
        }
        #endregion

        #region BackgroundWorker
        private void BackgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            return;
            while(true)
            {
                try
                {
                    Thread.Sleep(300000);
                    Grant.CheckGrant();
                }
                catch(Exception) { Quantium.Utils.Proxy.DisEn(""); if (FiddlerApplication.IsStarted()) { FiddlerApplication.Shutdown(); } MessageBox.Show("Something went wrong. Please contact Desource or DarkkEXPLOIT!", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); Application.Exit(); Environment.Exit(1); }
            }
        }

        private void BackgroundWorker2_DoWork(object sender, DoWorkEventArgs e)
        {
            return;
            try
            {
                if (!Grant.CheckGrant())
                {
                    Grant.Grantered = false;
                    removeLimitationsToolStripMenuItem.Visible = true;
                    if(!Grant.Grantered2)
                    {
                        if (FiddlerApplication.IsStarted())
                        {
                            FiddlerApplication.BeforeRequest -= FiddlerApplication_BeforeRequest;
                            FiddlerApplication.BeforeResponse -= FiddlerApplication_BeforeResponse;
                            FiddlerApplication.AfterSessionComplete -= FiddlerApplication_AfterSessionComplete;
                            FiddlerApplication.Shutdown();
                        }
                        Quantium.Utils.Proxy.DisEn("");
                    }
                    Thread.Sleep(1200000); // 20 minutes
                    if (FiddlerApplication.IsStarted())
                    {
                        FiddlerApplication.BeforeRequest -= FiddlerApplication_BeforeRequest;
                        FiddlerApplication.BeforeResponse -= FiddlerApplication_BeforeResponse;
                        FiddlerApplication.AfterSessionComplete -= FiddlerApplication_AfterSessionComplete;
                        FiddlerApplication.Shutdown();
                    }
                    Quantium.Utils.Proxy.DisEn("");
                    MessageBox.Show("Looks like your time limit of 20 minutes using Quantium have been reached. You will have to relaunch to continue using the tool <3", "Quantium | Time Limit Reached", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Application.Exit();
                    Environment.Exit(1);
                }
                else
                {
                    Grant.Grantered = true;
                    removeLimitationsToolStripMenuItem.Visible = false;
                }
            }
            catch (Exception) { Quantium.Utils.Proxy.DisEn(""); if (FiddlerApplication.IsStarted()) { FiddlerApplication.Shutdown(); } MessageBox.Show("Something went wrong. Please contact Desource or DarkkEXPLOIT!", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); Application.Exit(); Environment.Exit(1); }
        }

        private void BackgroundWorker3_DoWork(object sender, DoWorkEventArgs e)
        {
            return;
            try
            {
                while(true)
                {
                    if(Local.CheckInstalled("Proxifier") || Local.CheckInstalled("HTTPDebuggerPro") || Local.CheckInstalled("HTTPDebugger"))
                    {
                        if (FiddlerApplication.IsStarted())
                        {
                            FiddlerApplication.BeforeRequest -= FiddlerApplication_BeforeRequest;
                            FiddlerApplication.BeforeResponse -= FiddlerApplication_BeforeResponse;
                            FiddlerApplication.AfterSessionComplete -= FiddlerApplication_AfterSessionComplete;
                            FiddlerApplication.Shutdown();
                        }
                        Quantium.Utils.Proxy.DisEn("");
                        MessageBox.Show("Looks like you have one of the following tools installed on your system. [Proxifier, HTTP Debugger, etc]. We do not allow these tools for you to attempt to manipulate Quantium (Not that you could anyway, cuz you can't looool). GoodBye!", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Application.Exit();
                        Environment.Exit(1);
                    }
                    foreach(var process in Local.GetRunningProcesses())
                    {
                        if (process.ProcessName.ToLower().Contains("proxifier") || process.ProcessName.ToLower().Contains("debugger") || process.ProcessName.ToLower().Contains("http debugger") || process.ProcessName.Contains("HTTP Debugger")
                            || process.ProcessName.Contains("Proxifier"))
                        {
                            if (FiddlerApplication.IsStarted())
                            {
                                FiddlerApplication.BeforeRequest -= FiddlerApplication_BeforeRequest;
                                FiddlerApplication.BeforeResponse -= FiddlerApplication_BeforeResponse;
                                FiddlerApplication.AfterSessionComplete -= FiddlerApplication_AfterSessionComplete;
                                FiddlerApplication.Shutdown();
                            }
                            Quantium.Utils.Proxy.DisEn("");
                            process.Kill();
                            MessageBox.Show("Looks like you have one of the following tools running on your system. [Proxifier, HTTP Debugger, etc]. We do not allow these tools for you to attempt to manipulate Quantium (Not that you could anyway, cuz you can't looool). GoodBye!", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            Application.Exit();
                            Environment.Exit(1);
                        }
                    }
                    Thread.Sleep(100000);
                }
            }
            catch(Exception) { }
        }
        #endregion

        #region TreeView
        private void DisplayTreeView(JToken root = null, string target = null, bool view = false, string rootName = "Content")
        {
            if (!view)
            {
                req.BeginUpdate();

                try
                {
                    req.Nodes.Clear();
                    req.Nodes.Add(new TreeNode("Target: " + target));
                    var tNode = req.Nodes[req.Nodes.Add(new TreeNode(rootName))];
                    tNode.Tag = root;

                    AddNode(root, tNode);

                    req.ExpandAll();
                }
                finally
                {
                    req.EndUpdate();
                }
            }
            else
            {
                res.BeginUpdate();

                try
                {
                    res.Nodes.Clear();
                    res.Nodes.Add(new TreeNode("Target: " + target));
                    var tNode = res.Nodes[res.Nodes.Add(new TreeNode(rootName))];
                    tNode.Tag = root;

                    AddNode(root, tNode);
                }
                finally
                {
                    res.EndUpdate();
                }
            }
        }

        private void AddNode(JToken token, TreeNode inTreeNode)
        {
            if (token == null)
                return;
            if (token is JValue)
            {
                var childNode = inTreeNode.Nodes[inTreeNode.Nodes.Add(new TreeNode(token.ToString()))];
                childNode.Tag = token;
            }
            else if (token is JObject)
            {
                var obj = (JObject)token;
                foreach (var property in obj.Properties())
                {
                    var childNode = inTreeNode.Nodes[inTreeNode.Nodes.Add(new TreeNode(property.Name))];
                    childNode.Tag = property;
                    AddNode(property.Value, childNode);
                }
            }
            else if (token is JArray)
            {
                var array = (JArray)token;
                for (int i = 0; i < array.Count; i++)
                {
                    var childNode = inTreeNode.Nodes[inTreeNode.Nodes.Add(new TreeNode(i.ToString()))];
                    childNode.Tag = array[i];
                    AddNode(array[i], childNode);
                }
            }
            else
            {
                Debug.WriteLine(string.Format("{0} not implemented", token.Type)); // JConstructor, JRaw
            }
        }

        #endregion

    }
}
