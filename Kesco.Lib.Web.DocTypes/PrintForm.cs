using System.Collections.Specialized;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.Entities;

namespace Kesco.Lib.Web.DocTypes
{
    public class PrintForm : Entity
    {
        private static readonly StringDictionary defaultMapping;

        static PrintForm()
        {
            defaultMapping = new StringDictionary();
            defaultMapping.Add(" одѕечатной‘ормы", "id");
            defaultMapping.Add(" од“ипаƒокумента", "doctypeid");
            defaultMapping.Add("ѕечатна€‘орма", "name");
            defaultMapping.Add("URL", "url");
            defaultMapping.Add("“ипѕечати", "printType");
        }


        public PrintForm(string id) : base(id, "DocPF", Env.DBM_DocType)
        {
        }

        public static StringDictionary DefaultMapping
        {
            get { return defaultMapping; }
        }

        public string _Name
        {
            get { return GetProp("name"); }
        }

        public string _Url
        {
            get { return GetProp("url"); }
        }

        public string _PrintType
        {
            get { return GetProp("id"); }
        }


        public string GetUrlWithID(string id)
        {
            return Regex.Replace(_Url, "(?<a>(\\?|&)id=)[^&]{0,}(?<b>&|$)", "${a}" + id + "${b}",
                                 RegexOptions.IgnoreCase);
        }
    }
}