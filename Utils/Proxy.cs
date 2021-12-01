using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Quantium.Utils
{
    internal class Proxy
    {
        public const int INTERNET_OPTION_SETTINGS_CHANGED = 39;
        public const int INTERNET_OPTION_REFRESH = 37;
        [DllImport("wininet.dll")]
        public static extern bool InternetSetOption(IntPtr hInternet, int dwOption, IntPtr ipbuffer, int dwBufferLength);

        public static void setProxy(string proxyhost, bool proxyEnabled)
        {
            Registry.SetValue("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\Internet Settings", "ProxyServer", proxyhost);
            Registry.SetValue("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\Internet Settings", "ProxyEnable", proxyEnabled ? 1 : 0);
            Proxy.InternetSetOption(IntPtr.Zero, 39, IntPtr.Zero, 0);
            Proxy.InternetSetOption(IntPtr.Zero, 37, IntPtr.Zero, 0);
        }

        public static void DisEn(string args)
        {
            if (args.Length == 0)
            {
                Proxy.setProxy("", false);
            }
            else
            {
                Proxy.setProxy(args = "0", true);
            }
        }

    }
}
