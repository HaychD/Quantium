using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.IO;
using System.Threading;
using System.Security.Cryptography;

namespace Quantium
{
    public class TicketGenerator
    {

        public static int markingID = (int)(new Random().NextDouble() * 1000);

        public string GenerateHeader(string Ticket)
        {
            return Ticket + getMarkingID();
        }

        private string getMarkingID()
        {
            markingID++;
            string markingIdString = markingID.ToString();
            byte[] markid = Encoding.UTF8.GetBytes(markingIdString);
            using (MD5 md5 = MD5.Create())
            {
                byte[] bytemarkingid = md5.ComputeHash(markid);
                string markingIdMd5Hex = HexStringFromBytes(bytemarkingid);
                string markingIdStringHex = HexStringFromBytes(markid);

                return markingIdMd5Hex + markingIdStringHex;
            }
        }

        private string SHA1HashStringForUTF8String(string s)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(s);

            var sha1 = SHA1.Create();
            byte[] hashBytes = sha1.ComputeHash(bytes);

            return HexStringFromBytes(hashBytes);
        }

        private string HexStringFromBytes(byte[] bytes)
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
}
