using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web;
using Kesco.Lib.Web.DBManager;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
    public class DSOEquipmentSimple : Kesco.Lib.Web.DBManager.DSO
    {
        public class SearchTextOption : FOptText
        {
            public string Value { get; set; }
            public override void RenderSqlWhereClause()
            {
                var _text = Text.Replace("'", "''");
                ds.w.Write("(T0.СетевоеИмя LIKE '" + _text + "%'");
                if (Regex.IsMatch(Text, "^\\d+$"))
                    ds.w.Write(" OR T0.КодОборудования=" + _text);
                ds.w.Write(")");
               
            }

            public override void SaveToUrl(ref string url)
            {
                if (string.IsNullOrEmpty(Value)) return;
                var m = Regex.Match(url, "(\\?|&|^)(_?)NETNAME=([^&]{0,})(&|$)", RegexOptions.IgnoreCase);
                if (m.Success) url = url.Remove(m.Groups[2].Index, m.Value.Length - m.Groups[1].Length);
                var s = "";
                s += Fixed ? "" : "_";
                s += "NETNAME=1" + HttpUtility.UrlEncode(Value);
                url += "&" + s;
            }
            public SearchTextOption(Kesco.Lib.Web.DBManager.DSO filter, string id) : base(filter, id)
            {
                description = "СетевоеИмя";
                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
            }
        }

        public class NetNameExistOption : FOpt
        {
            public override bool RenderSqlPrepClause()
            {
                if (!base.RenderSqlPrepClause()) return false;
                return true;
            }

            public override void SaveToUrl(ref string url)
            {
                var m = Regex.Match(url, "(\\?|&|^)(_?)NETNAME=([^&]{0,})(&|$)", RegexOptions.IgnoreCase);
                if (m.Success) url = url.Remove(m.Groups[2].Index, m.Value.Length - m.Groups[1].Length);
                var s = "";
                s += Fixed ? "" : "_";
                s += "NETNAME=B";
                url += "&" + s;
            }

            public override void RenderSqlWhereClause()
            {
                ds.w.Write("T0.СетевоеИмя <> '' ");
            }

            public NetNameExistOption(Kesco.Lib.Web.DBManager.DSO filter, string id) : base( filter, id )
            {
                description = "искать только где есть сетевое имя";
                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
            }

        }

        public class NotSpisanoOption : FOpt
        {
            public override bool RenderSqlPrepClause()
            {
                if (!base.RenderSqlPrepClause()) return false;
                return true;
            }

            public override void SaveToUrl(ref string url)
            {
                var m = Regex.Match(url, "(\\?|&|^)(_?)SPBOOL=([^&]{0,})(&|$)", RegexOptions.IgnoreCase);
                if (m.Success) url = url.Remove(m.Groups[2].Index, m.Value.Length - m.Groups[1].Length);
                var s = "";
                s += Fixed ? "" : "_";
                s += "SPBOOL=false";
                url += "&" + s;
            }

            public override void RenderSqlWhereClause()
            {
                ds.w.Write("T0.Списано IS NULL");
            }

            public NotSpisanoOption(Kesco.Lib.Web.DBManager.DSO filter, string id) : base(filter, id)
            {
                description = "искать не списанное";
                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
            }

        }

        public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
        {
            protected override void RenderSqlLValue()
            {
                ds.w.Write("T0.КодОборудования");
            }

            public IDsOption(Kesco.Lib.Web.DBManager.DSO filter, string id) : base(filter, id)
            {
                description = "код оборудования";

                flags = FOptFlags.MatchAnyItem;
                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
                itemFlagsDefault = FOptItemFlags.Equals;
                itemFlagsMask = FOptItemFlags.Equals;
            }
        }


        public class TypeIdOption : Kesco.Lib.Web.DBManager.FOptInt
        {
            protected override void RenderSqlLValue()
            {
                ds.w.Write("T0.КодТипаОборудования");
            }

            private string id2 = "KODTIPAOBORUDOVANIA";


            public override void GetIDs(string[] ids, ref int i)
            {
                base.GetIDs(ids, ref i);
                ids[i++] = id2;
            }


            public override void SaveToUrl(ref string url)
            {
                base.SaveToUrl(ref url);
                SaveToUrl2Inv(ref url, id2);
            }
            
            
            public TypeIdOption(Kesco.Lib.Web.DBManager.DSO filter, string id) : base(filter, id)
            {
                description = "код типа оборудования";

                flags = FOptFlags.MatchAnyItem;
                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
                itemFlagsDefault = FOptItemFlags.Equals;
                itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.EqualsOrLess | FOptItemFlags.EqualsOrMore; 
            }
        }
  

        private IDsOption ids;
        private TypeIdOption typeId;
        private SearchTextOption searchText;
        private NetNameExistOption netNameExist;
        private NotSpisanoOption notSpisano;
        
       


        public IDsOption IDs
        {
            get { return ids; }
        }

        public TypeIdOption TypeId
        {
            get { return typeId; }

        }
        
        public SearchTextOption SearchText
        {
            get { return searchText; }
        }

        public NetNameExistOption NetNameExist
        {
            get { return netNameExist; }
        }

        public NotSpisanoOption NotSpisano
        {
            get { return notSpisano; }
        }

        public override string GetID(System.Data.DataRow row)
        {
            return row["КодОборудования"].ToString();
        }


        public override string GetName(System.Data.DataRow row)
        {
            return (row["СетевоеИмя"].ToString().Length > 0 ? $"{row["СетевоеИмя"]} (" : "") + row["ТипОборудования"] + " " + row["МодельОборудования"] + (row["СетевоеИмя"].ToString().Length > 0 ? ")" : "");
        }

        protected override void RenderSqlSelectClause()
        {
            w.Write(@"
SELECT");
            if (maxRecords > 0) w.Write(" TOP {0}", startRecord + maxRecords);
            w.WriteLine(@"
T0.* 
FROM (	SELECT	vwОборудование.КодОборудования, vwОборудование.КодМоделиОборудования,  МоделиОборудования.МодельОборудования,
	        	ТипыОборудования.КодТипаОборудования, ТипыОборудования.ТипОборудования, vwОборудование.СетевоеИмя, vwОборудование.Списано
    	FROM	vwОборудование INNER JOIN
		        МоделиОборудования ON  vwОборудование.КодМоделиОборудования = МоделиОборудования.КодМоделиОборудования INNER JOIN
		        ТипыОборудования ON ТипыОборудования.КодТипаОборудования = МоделиОборудования.КодТипаОборудования
	        ) T0 ");
        }

        public DSOEquipmentSimple() : base( Kesco.Lib.Web.DataObjectModel.Env.Corporate )
        {
            ids = new IDsOption(this, "id");
            searchText = new SearchTextOption(this, "search");
            typeId = new TypeIdOption(this, "typeid");
            netNameExist = new NetNameExistOption(this, "netnameexist");
            notSpisano = new NotSpisanoOption(this, "notspisano");
        }
    }
}
