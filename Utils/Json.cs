using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantium.Utils
{
    public static class Json
    {

        public static bool IsJson(string text)
        {
            try
            {
                JToken token = JToken.Parse(text);
                return true;
            }
            catch (Exception) { return false; };
        }

        public static string GrabData(string jsonData, bool indent = false)
        {
            try
            {
                return JsonConvert.SerializeObject(JsonConvert.DeserializeObject(jsonData), (!!indent ? Formatting.Indented : Formatting.None));
            }
            catch (Exception) { return null; }
        }

    }
}
