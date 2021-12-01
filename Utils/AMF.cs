using AesEverywhere;
using FluorineFx.AMF3;
using FluorineFx.IO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quantium.Utils
{

    public class FluorineFxConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(FluorineFx.AMF3.ByteArray) || objectType == typeof(DateTime) || objectType == typeof(ArrayCollection);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            return null;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if(value is DateTime)
            {
                DateTime date = (DateTime)value;
                writer.WriteValue(date.Year.ToString("0000") + "-" + date.Month.ToString("00") + "-" + date.Day.ToString("00") + "T" + date.Hour.ToString("00") + ":" + date.Minute.ToString("00") + ":" + date.Second.ToString("00") + "Z");
            }
            else if(value is ByteArray)
            {
                ByteArrayConverter byteArrayConverter = new ByteArrayConverter();
                if (byteArrayConverter.CanConvertTo(typeof(byte[])))
                {
                    ByteArray bytes = (ByteArray)value;
                    writer.WriteValue(ByteArrayToString(bytes.ToArray()));
                }
            }
            else if(value is ArrayCollection)
            {
                var collection = (ArrayCollection)value;
                var list = collection.ToArray().ToList();

                list.Add(new { IsArrayCollection = "DO NOT EDIT THIS. EDITING THIS ARRAY COULD END UP IN AN ERROR TO YOUR NEW RESPONSE." });
                serializer.Serialize(writer, list);
            }
        }

        private static string ByteArrayToString(byte[] bytes)
        {
            var sb = new StringBuilder();
            foreach (byte b in bytes)
            {
                var hex = b.ToString("x2");
                sb.Append(hex);
            }

            return sb.ToString();
        }
    }

    public static class AMF
    {

        private static string Main_Directory = @"C:\Users\" + Environment.UserName + @"\";
        private static string Main_Folder = ".quantium";

        public static string DecodeAMF(byte[] body, bool indent = false)
        {
            try
            {
                var jsonoutput = "";
                AMFMessage message = null;
                var stream = new MemoryStream(body);

                try
                {
                    var deserializer = new AMFDeserializer(stream);
                    message = deserializer.ReadAMFMessage();
                }
                catch (DecoderFallbackException ex)
                {
                    stream.Position = 0;

                    var reader = new AMFReader(stream);
                    reader.FaultTolerancy = true;

                    var data = reader.ReadAMF3Data();

                    message = new AMFMessage(3);
                    message.AddBody(new AMFBody(string.Empty, string.Empty, data));

                    Console.WriteLine(ex.ToString());
                }

                foreach (var something in message.Bodies)
                {
                    if (indent)
                        jsonoutput = JsonConvert.SerializeObject(something.Content, Formatting.Indented, new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore,
                            Converters = { new FluorineFxConverter() }
                        });
                    else
                        jsonoutput = JsonConvert.SerializeObject(something.Content, new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore,
                            Converters = { new FluorineFxConverter() }
                        });
                }

                return jsonoutput;
            }
            catch(Exception x) { MessageBox.Show("Unable to decode request/response. (This could mean there was a server error on MSPs end)\r\n\r\n" + x.ToString(), "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return null; }
        }

        public static bool ChecksumRequired(byte[] body)
        {
            try
            {
                AMFMessage message = null;
                var stream = new MemoryStream(body);

                try
                {
                    var deserializer = new AMFDeserializer(stream);
                    message = deserializer.ReadAMFMessage();
                }
                catch (DecoderFallbackException ex)
                {
                    stream.Position = 0;

                    var reader = new AMFReader(stream);
                    reader.FaultTolerancy = true;

                    var data = reader.ReadAMF3Data();

                    message = new AMFMessage(3);
                    message.AddBody(new AMFBody(string.Empty, string.Empty, data));

                    MessageBox.Show(ex.ToString());
                }

                if (message.GetHeader("id") != null || message.GetHeader("hashContent") != null)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static string GetSessionID(byte[] body)
        {
            try
            {
                AMFMessage message = null;
                var stream = new MemoryStream(body);

                try
                {
                    var deserializer = new AMFDeserializer(stream);
                    message = deserializer.ReadAMFMessage();
                }
                catch (DecoderFallbackException ex)
                {
                    stream.Position = 0;

                    var reader = new AMFReader(stream);
                    reader.FaultTolerancy = true;

                    var data = reader.ReadAMF3Data();

                    message = new AMFMessage(3);
                    message.AddBody(new AMFBody(string.Empty, string.Empty, data));

                    MessageBox.Show(ex.ToString());
                }

                if (message.GetHeader("sessionID") != null)
                    return (string)message.GetHeader("sessionID").Content;
                else
                    return "";
            }
            catch (Exception)
            {
                return "";
            }
        }

        public static byte[] EncodeAMF(string jsonData)
        {
            try
            {
                using(WebClient c = new WebClient())
                {
                    c.Headers[HttpRequestHeader.ContentType] = "application/json; charset=utf-8";
                    // change to https://desou.xyz/amf/encode.php
                    return c.UploadData("http://localhost/checks/AMF/encode.php", "POST", Encoding.UTF8.GetBytes(jsonData));
                }
            }
            catch(Exception) { return null; }
        }

        public static string GetMethodFromUrl(string url)
        {
            try
            {
                string[] a = new string[] { "Gateway.aspx?method=" };
                var aa = url.Split(a, StringSplitOptions.None);
                return aa[1];
            }
            catch(Exception) { MessageBox.Show("Unable to get method from provided url.", "Quantium | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return null; }
        }

        public static bool ComposeAMF(string jsonData)
        {
            try
            {
                dynamic o = JsonConvert.DeserializeObject(jsonData);

                if (ContainsTicketHeader(jsonData))
                    o.content[0].Ticket = new TicketGenerator().GenerateHeader(GetTicket(jsonData));

                using (WebClient c = new WebClient())
                {
                    if(jsonData.Contains("ws-tr"))
                        c.Headers.Add("Origin", "https://www.moviestarplanet.com.tr");
                    c.Headers[HttpRequestHeader.UserAgent] = @"Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/85.0.4183.121 Safari/537.36 OPR/71.0.3770.234";
                    c.Headers[HttpRequestHeader.Referer] = "https://assets.mspcdns.com/msp/92.0.0/Main_20200915_141659.swf/[[DYNAMIC]]/1";
                    c.Headers.Add("X-Requested-With", "ShockwaveFlash/32.0.0.433");
                    c.Headers[HttpRequestHeader.AcceptLanguage] = "en-US,en;q=0.9";
                    c.Headers[HttpRequestHeader.ContentType] = "application/x-amf";

                    c.UploadData((string)o.url, "POST", EncodeAMF(JsonConvert.SerializeObject(o)));
                }

                return true;
            }
            catch (Exception) { return false; }
        }

        public static bool DoesComposedMethodExist(string method)
        {
            try
            {
                if (File.Exists(Main_Directory + Main_Folder + @"\Composer\" + method + ".txt"))
                    return true;
                else
                    return false;
            }
            catch(Exception) { return false; }
        }

        private static bool ContainsTicketHeader(string jsonData)
            => jsonData.Contains("\"Ticket\":\"");

        public static string GetTicket(string jsonData)
        {
            try
            {
                string[] a = new string[] { "\"Ticket\":\"" };
                var aa = jsonData.Split(a, StringSplitOptions.None);
                string x = aa[1];
                string[] b = new string[] { "\"" };
                var bb = x.Split(b, StringSplitOptions.None);
                string ticket = bb[0].ToString();

                if (!ticket.Contains(","))
                    return null;
                else
                    return ticket.Split(',')[0] + "," + ticket.Split(',')[1] + "," + ticket.Split(',')[2] + "," + ticket.Split(',')[3] + "," + ticket.Split(',')[4] + "," + ticket.Split(',')[5];
            }
            catch (Exception) { return null; }
        }

        /*public static bool SendQuantiumMsg(string ticket)
        {
            try
            {
                using(WebClient c = new WebClient())
                {
                    c.Headers[HttpRequestHeader.ContentType] = "application/json";
                    string data = Encoding.UTF8.GetString(c.UploadData("https://desou.xyz/amf/send-quantium-msg.php", "POST", SetupQuantiumMsg(ticket)));
                    string dec = new AES256().Decrypt(data, "RmIUD0cXXBufiWt");

                    if (dec.Contains("done"))
                        return true;
                    else
                        return false;
                }
            }
            catch(Exception) { return false; }
        }

        private static byte[] SetupQuantiumMsg(string t)
        {
            try
            {
                string json = JsonConvert.SerializeObject(new { k = Grant.Granter, ticket = t });
                return Encoding.UTF8.GetBytes(json);
            }
            catch(Exception) { return null; }
        }*/

    }
}
