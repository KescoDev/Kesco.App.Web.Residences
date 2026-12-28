using System.Data;
using System.Collections.Specialized;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Payments
{
	public class ClientBankData : Kesco.Lib.Web.Entities.Entity
	{
		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping
		{
			get{return defaultMapping;}
		}

		public string _КодТипаДокумента	{get{return GetProp("type");}	set{SetProp("type",value);}}
		public string _НомерДокумента	{get{return GetProp("n");}	set{SetProp("n",value);}}
		public string _ДатаДокумента	{get{return GetProp("d");}	set{SetProp("d",value);}}
		public string _Сумма	{get{return GetProp("s");}	set{SetProp("s",value);}}
		public string _КодСчетаДО	{get{return GetProp("accb");}	set{SetProp("accb",value);}}
		public string _КодСчетаПосле	{get{return GetProp("acca");}	set{SetProp("acca",value);}}
		public string _НазначениеПлатежа	{get{return GetProp("np");}	set{SetProp("np",value);}}
		public string _КодОрганизации	{get{return GetProp("orgid");}	set{SetProp("orgid",value);}}
		public string _ИмяОрганизации	{get{return GetProp("orgname");}	set{SetProp("orgname",value);}}
		public string _ИННОрганизации	{get{return GetProp("orginn");}	set{SetProp("orginn",value);}}
		public string _НомерРСОрганизации	{get{return GetProp("orgrsnum");}	set{SetProp("orgrsnum",value);}}
		public string _БИКБанкаРСОрганизации	{get{return GetProp("orgbik");}	set{SetProp("orgbik",value);}}
		public string _ИсходныеДанные	{get{return GetProp("idata");}	set{SetProp("idata",value);}}
		public string _ИмяФайла	{get{return GetProp("file");}	set{SetProp("file",value);}}
		public string _КодДокумента	{get{return GetProp("docid");}	set{SetProp("docid",value);}}

		public override void Load()
		{
			DataTable dt = new DataTable();
			module.Find("SELECT * FROM vwБанкКлиентДокументы WHERE КодКлиентБанкДокумента="+_ID,dt);
			if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
			else props[ strPropUnavailable ] = strValTrue;
		}

		public ClientBankData()
		{
			defaultMapping=new StringDictionary();
			defaultMapping.Add("КодКлиентБанкДокумента","id");
			defaultMapping.Add("КодТипаДокумента","type");
			defaultMapping.Add("НомерДокумента","n");
			defaultMapping.Add("ДатаДокумента","d");
			defaultMapping.Add("Сумма","s");
			defaultMapping.Add("КодСчетаДО","accb");
			defaultMapping.Add("КодСчетаПосле","acca");
			defaultMapping.Add("НазначениеПлатежа","np");
			defaultMapping.Add("КодОрганизации","orgid");
			defaultMapping.Add("ИмяОрганизации","orgname");
			defaultMapping.Add("ИННОрганизации","orginn");
			defaultMapping.Add("НомерРСОрганизации","orgrsnum");
			defaultMapping.Add("БИКБанкаРСОрганизации","orgbik");
			defaultMapping.Add("ИсходныеДанные","idata");
			defaultMapping.Add("ИмяФайла","file");
			defaultMapping.Add("КодДокумента","docid");
			
		}

		public ClientBankData(string id):base(id,"ClientBankData",Kesco.Lib.Web.DataObjectModel.Env.Docs)
		{
		}
	}
}
