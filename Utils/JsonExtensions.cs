using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Newtonsoft;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Web;

namespace Quantium.Utils
{
    public static partial class JsonExtensions
    {

        public static string JsonPrettify(string json, Formatting formatting = Formatting.Indented)
        {
            using (var stringReader = new StringReader(json))
            using (var stringWriter = new StringWriter())
            {
                return JsonPrettify(stringReader, stringWriter, formatting).ToString();
            }
        }

        public static TextWriter JsonPrettify(TextReader textReader, TextWriter textWriter, Formatting formatting = Formatting.Indented)
        {
            // Let caller who allocated the the incoming readers and writers dispose them also
            // Disable date recognition since we're just reformatting
            using (var jsonReader = new JsonTextReader(textReader) { DateParseHandling = DateParseHandling.None, CloseInput = false })
            using (var jsonWriter = new JsonTextWriter(textWriter) { Formatting = formatting, CloseOutput = false })
            {
                jsonWriter.WriteToken(jsonReader);
            }
            return textWriter;
        }

        public static string RemoveEmojis(string input)
        {
            string result = Regex.Replace(input, @"\p{Cs}", "(SpCh)");
            result = Regex.Replace(result, @"[^\u0000-\u007F]+", "(SpCh)");
            return result;
        }
    }
}
