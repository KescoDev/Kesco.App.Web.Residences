using System;
using System.Data;
using System.Collections.Specialized;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Resources
{
	public class AktsizGroup: Kesco.Lib.Web.Entities.Entity
	{
		public class Rate: Kesco.Lib.Web.Entities.Entity
		{
			static StringDictionary defaultMapping;
			public static StringDictionary DefaultMapping
			{
				get{return defaultMapping;}
			}
			public string _AktsizGroup	{get{return GetProp("aktsizGroup");}}
			public string _Value		{get{return GetProp("value");}}
			public string _ValidFrom	{get{return GetProp("validFrom");}}
			public string _Unit			{get{return GetProp("unit");}}
			public string _Description	{get{return GetProp("description");}}

			public Decimal Value		{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Value);}}
			public DateTime ValidFrom	{get{return	Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_ValidFrom);}}


			public override void Load()
			{
				DataTable dt = new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Persons.Find("SELECT * FROM СтавкиАкцизов WHERE КодСтавкиАкциза="+_ID,dt);
				if (dt.Rows.Count==1) Populate(dt.Rows[0],defaultMapping);
				else props[ strPropUnavailable ] = strValTrue;
			}


			static Rate()
			{
				defaultMapping=new StringDictionary();
				defaultMapping.Add("КодСтавкиАкциза","id");
				defaultMapping.Add("КодВидаПодакцизногоТовара","aktsizGroup");
				defaultMapping.Add("СтавкаАкциза","value");
				defaultMapping.Add("НачалоДействия","validFrom");
				defaultMapping.Add("КодЕдиницыИзмерения","unit");
				defaultMapping.Add("Описание","description");
			}


			public Rate(string id):base(id,"RcAgRt",Kesco.Lib.Web.DataObjectModel.Env.Resources)
			{
			}
		}


		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping
		{
			get{return defaultMapping;}
		}


		public string _Name			{get{return GetProp("name");}}
		public string _Description	{get{return GetProp("description");}}

		public string _Rates		{get{if (!props.ContainsKey("rates"))	LoadRates();return props["rates"];}}


		public Rate[] Rates
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Rates);
				Rate[] arr = new Rate[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i] = new Rate(col[i]);
				return arr;
			}
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find("SELECT * FROM ВидыПодакцизныхТоваров WHERE КодВидаПодакцизногоТовара="+_ID,dt);
			if (dt.Rows.Count==1) Populate(dt.Rows[0],defaultMapping);
			else props[ strPropUnavailable ] = strValTrue;
		}

		public void LoadRates()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find("SELECT * FROM СтавкиАкцизов WHERE КодВидаПодакцизногоТовара="+_ID+" ORDER BY НачалоДействия",dt);
			Rate rt;
			StringCollection col = new StringCollection();
			foreach(DataRow row in dt.Rows)
			{
				rt=new Rate(row["КодСтавкиАкциза"].ToString());
				rt.Populate(row,Rate.DefaultMapping);
				col.Add(rt._ID);
			}
			props["rates"]= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		public static void FillItems(NameValueCollection items)
		{
			DataTable dt = new DataTable();

			Kesco.Lib.Web.DataObjectModel.Env.Resources.Find(@"SELECT * FROM ВидыПодакцизныхТоваров 
ORDER BY CASE WHEN КодВидаПодакцизногоТовара>=600 THEN 0 ELSE 1 END, КодВидаПодакцизногоТовара",dt);

			AktsizGroup ag;
			foreach(DataRow row in dt.Rows)
			{
				ag=new AktsizGroup(row["КодВидаПодакцизногоТовара"].ToString());
				ag.Populate(row,defaultMapping);
				items.Add(ag._ID,ag._ID+" "+ag._Name);
			}
		}


		static AktsizGroup()
		{
			defaultMapping=new StringDictionary();
			defaultMapping.Add("КодВидаПодакцизногоТовара","id");
			defaultMapping.Add("ВидПодакцизногоТовара","name");
			defaultMapping.Add("Описание","description");
		}

		public AktsizGroup(string id):base(id,"RcAg",Kesco.Lib.Web.DataObjectModel.Env.Resources)
		{
		}
	}
}
