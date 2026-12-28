using System.Collections.Specialized;
using System.Data;
using Kesco.Lib.Web.Entities;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Payments
{
	public class BCDoc: Kesco.Lib.Web.Entities.Entity
	{
		public const string _tableName="БанкКлиентДокументы";
		public const string _pkName="КодБанкКлиентДокумента";
		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping{get{return defaultMapping;}}

		public string _DocumentId {get{return GetProp("DocumentId");} set{ SetProp("DocumentId",value);}}
		public string _RSBankClientId {get{return GetProp("RSBankClientId");} set{ SetProp("RSBankClientId",value);}}
		public string _BankClientId {get{return GetProp("BankClientId");} set{ SetProp("BankClientId",value);}}
		public string _PlatelshikName {get{return GetProp("PlatelshikName");} set{ SetProp("PlatelshikName",value);}}
		public string _PlatelshikINN {get{return GetProp("PlatelshikINN");} set{ SetProp("PlatelshikINN",value);}}
		public string _PlatelshikBankBIK {get{return GetProp("PlatelshikBankBIK");} set{ SetProp("PlatelshikBankBIK",value);}}
		public string _PlatelshikRS {get{return GetProp("PlatelshikRS");} set{ SetProp("PlatelshikRS",value);}}
		public string _DocumentNumber {get{return GetProp("DocumentNumber");} set{ SetProp("DocumentNumber",value);}}
		public string _DocumentDate {get{return GetProp("DocumentDate");} set{ SetProp("DocumentDate",value);}}
		public string _Summ {get{return GetProp("Summ");} set{ SetProp("Summ",value);}}
		public string _FileName {get{return GetProp("FileName");} set{ SetProp("FileName",value);}}
		public string _Naznachenie {get{return GetProp("Naznachenie");} set{ SetProp("Naznachenie",value);}}

		static BCDoc()
		{
			defaultMapping=new StringDictionary();
			defaultMapping.Add("КодБанкКлиентДокумента","id");
			defaultMapping.Add("КодДокумента","DocumentId");
			defaultMapping.Add("КодСчетаБанкКлиента","RSBankClientId");
			defaultMapping.Add("КодБанкКлиента","BankClientId");
			defaultMapping.Add("ИмяОрганизации","PlatelshikName");
			defaultMapping.Add("ИННОрганизации","PlatelshikINN");
			defaultMapping.Add("БИКБанкаРСОрганизации","PlatelshikBankBIK");
			defaultMapping.Add("НомерРСОрганизации","PlatelshikRS");
			defaultMapping.Add("НомерДокумента","DocumentNumber");
			defaultMapping.Add("ДатаДокумента","DocumentDate");
			defaultMapping.Add("Сумма","Summ");
			defaultMapping.Add("ИмяФайла","FileName");
			defaultMapping.Add("НазначениеПлатежа","Naznachenie");
		}

		public BCDoc(string id):base(id,"BCDoc",Kesco.Lib.Web.DataObjectModel.Env.Docs)
		{
		}

		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwБанкКлиентДокументы WHERE КодБанкКлиентДокумента = " + _ID, dt);
			if (dt.Rows.Count == 1) Populate(dt.Rows[0], DefaultMapping);
			else props[ strPropUnavailable ] = strValTrue;
		}

		public void LoadBCDocByDocId(string id)
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwБанкКлиентДокументы WHERE ВходящийДокумент='0' AND КодДокумента = " + id, dt);
			if (dt.Rows.Count == 1) Populate(dt.Rows[0], DefaultMapping);
			else props[ strPropUnavailable ] = strValTrue;
		}
	}
}
