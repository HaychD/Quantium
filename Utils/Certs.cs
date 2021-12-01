using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fiddler;
using FiddlerCore;
using BCCertMaker;
using System.ComponentModel;

namespace Quantium.Utils
{
    public static class Certs
    {

        [Browsable(false)]
        public static string Cert { get; set; }

        [Browsable(false)]
        public static string Key { get; set; }

        public static bool InstallCertificate()
        {
            if (!CertMaker.rootCertExists())
            {
                if (!CertMaker.createRootCert())
                    return false;

                if (!CertMaker.trustRootCert())
                    return false;

                Cert = FiddlerApplication.Prefs.GetStringPref("fiddler.certmaker.bc.cert", null);
                Key = FiddlerApplication.Prefs.GetStringPref("fiddler.certmaker.bc.key", null);
            }

            return true;
        }

        public static bool UninstallCertificate()
        {
            if (CertMaker.rootCertExists())
            {
                if (!CertMaker.removeFiddlerGeneratedCerts(true))
                    return false;
            }

            Cert = null;
            Key = null;
            return true;
        }

    }
}
