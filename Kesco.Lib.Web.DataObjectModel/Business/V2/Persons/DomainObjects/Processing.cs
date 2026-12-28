using System.Collections.Specialized;
using Kesco.Lib.Web.DataObjectModel.Business.V2;
using System.Data;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{
	public class Processing: Kesco.Lib.Web.Entities.Entity
	{
		public class Position: Kesco.Lib.Web.Entities.Entity
		{
			static StringDictionary defaultMapping;
			public static StringDictionary DefaultMapping	{get{return defaultMapping;}}

			public string _Processing	{get{return GetProp("processing");} set{SetProp("processing",value);}}
			public string _Product		{get{return GetProp("product");}	set{SetProp("product",value);}}
			public string _Semis		{get{return GetProp("semis");}		set{SetProp("semis",value);}}
			public string _Percent		{get{return GetProp("P");}			set{SetProp("P",value);}}
			public string _AmountPlan	{get{return GetProp("AP");}			set{SetProp("AP",value);}}
			public string _AmountFact	{get{return GetProp("AF");}			set{SetProp("AF",value);}}

			public decimal Semis		{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Semis,0);}}
			public decimal Percent		{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_Percent,0);}}
			public decimal AmountPlan	{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_AmountPlan,0);}}
			public decimal AmountFact	{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_AmountFact,0);}}
			public Processing Processing {get{return _Processing.Length==0?null:new Processing(_Processing);}}


			public override void Save()
			{
				DataTable dt = new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Processing.Find(SaveCommandText,dt);
				if (dt.Rows.Count==1) ChangeID(dt.Rows[0][0].ToString());
			}


			protected override void RenderCmdTextUpdate(System.IO.StringWriter w)
			{
				w.Write("UPDATE ПозицииПроцессингов SET");

				w.Write(" Полуфабрикаты=");
				RenderSqlValue(w,_Semis);
				w.Write(", Процент=");
				RenderSqlValue(w,_Percent);
				w.Write(", КоличествоПлан=");
				RenderSqlValue(w,_AmountPlan);
				w.Write(", КоличествоФакт=");
				RenderSqlValue(w,_AmountFact);
				w.Write(" WHERE КодПозицииПроцессинга={0}",_ID);
			}


			public override void Load()
			{
				DataTable dt = new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Processing.Find("SELECT * FROM ПозицииПроцессингов WHERE КодПозицииПроцессинга="+_ID,dt);
				if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
				else props[ strPropUnavailable ] = strValTrue;
			}


			static Position()
			{
				defaultMapping=new StringDictionary();

				defaultMapping.Add("КодПозицииПроцессинга","id");
				defaultMapping.Add("КодПроцессинга","processing");
				defaultMapping.Add("КодПродукта","product");
				defaultMapping.Add("Полуфабрикаты","semis");
				defaultMapping.Add("Процент","P");
				defaultMapping.Add("КоличествоПлан","AP");
				defaultMapping.Add("КоличествоФакт","AF");
				defaultMapping.Add("Порядок","order");
			}


			public Position(string id):base(id,"prPos",Kesco.Lib.Web.DataObjectModel.Env.Processing)
			{
			}
		}


		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping	{get{return defaultMapping;}}
		
		public string _Name				{get{return GetProp("name");}		set{SetProp("name",value);}}
		public string _Period			{get{return GetProp("period");}		set{SetProp("period",value);}}
		public string _Factory			{get{return GetProp("factory");}	set{SetProp("factory",value);}}
		public string _Stuff			{get{return GetProp("stuff");}		set{SetProp("stuff",value);}}
		public string _StuffAmount		{get{return GetProp("stuffA");}		set{SetProp("stuffA",value);}}
		public string _LossPercent		{get{return GetProp("lossP");}		set{SetProp("lossP",value);}}
		public string _LossAmountPlan	{get{return GetProp("lossAP");}		set{SetProp("lossAP",value);}}
		public string _LossAmountFact	{get{return GetProp("lossAF");}		set{SetProp("lossAF",value);}}
		public string _SemisPercent		{get{return GetProp("semisP");}		set{SetProp("semisP",value);}}
		public string _SemisAmountPlan	{get{return GetProp("semisAP");}	set{SetProp("semisAP",value);}}
		public string _SemisAmountFact	{get{return GetProp("semisAF");}	set{SetProp("semisAF",value);}}
		public string _SummaNDS			{get{return GetProp("summaNDS");}	set{SetProp("summaNDS",value);}}
		public string _Total			{get{return GetProp("total");}		set{SetProp("total",value);}}

		public string _Editor			{get{return GetProp("editor");}}
		public string _Edited			{get{return GetProp("edited");}}

		public string _Positions		{get{return GetProp("pos", new Kesco.Lib.Web.Entities.LoadDelegate(LoadPositions));}	set{SetProp("pos",value);}}

		public decimal StuffAmount		{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_StuffAmount,0);}}


		public Position[] Positions
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);
				Position[] arr = new Position[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i] = new Position(col[i]);
				return arr;
			}
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Processing.Find("SELECT * FROM Процессинги WHERE КодПроцессинга="+_ID,dt);
			if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
			else props[ strPropUnavailable ] = strValTrue;
		}


		public void LoadPositions()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Processing.Find("SELECT * FROM ПозицииПроцессингов WHERE КодПроцессинга="+_ID+" ORDER BY Порядок",dt);
			Position pos;
			StringCollection col = new StringCollection();
			foreach(DataRow row in dt.Rows)
			{
				pos=new Position(row["КодПозицииПроцессинга"].ToString());
				pos.Populate(row,Position.DefaultMapping);
				col.Add(pos._ID);
			}
			props["pos"]= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}


		static Processing()
		{
			defaultMapping=new StringDictionary();

			defaultMapping.Add("КодПроцессинга","id");
			defaultMapping.Add("Процессинг","name");
			defaultMapping.Add("Период","period");
			defaultMapping.Add("КодЗавода","factory");
			defaultMapping.Add("КодСырья","stuff");
			defaultMapping.Add("КоличествоСырья","stuffA");
			defaultMapping.Add("ПотериПроцент","lossP");
			defaultMapping.Add("ПотериКоличествоПлан","lossAP");
			defaultMapping.Add("ПотериКоличествоФакт","lossAF");
			defaultMapping.Add("ПолуфабрикатыПроцент","semisP");
			defaultMapping.Add("ПолуфабрикатыКоличествоПлан","semisAP");
			defaultMapping.Add("ПолуфабрикатыКоличествоФакт","semisAF");
			defaultMapping.Add("СуммаНДС","summaNDS");
			defaultMapping.Add("СуммаСНалогами","total");
			defaultMapping.Add("Изменил","editor");
			defaultMapping.Add("Изменено","edited");
		}


		public Processing(string id):base(id,"Processing",Kesco.Lib.Web.DataObjectModel.Env.Processing)
		{
		}
	}
}
