using System.Data;
using System.Collections.Specialized;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.expenseItems
{
	public class ExpenseItem: Kesco.Lib.Web.Entities.Entity
	{
		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping
		{
			get{return defaultMapping;}
		}

		public string _Name		{get{return GetProp("name");}	set{SetProp("name",value);}}

		public string Name		{get{return _Name;}}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Resources.Find("SELECT * FROM СтатьиЗатрат WHERE КодСтатьиЗатрат="+_ID,dt);
			if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
			else props[ strPropUnavailable ] = strValTrue;
		}


		static ExpenseItem()
		{
			defaultMapping=new StringDictionary();
			defaultMapping.Add("КодСтатьиЗатрат","id");
			defaultMapping.Add("СтатьяЗатрат","name");
			defaultMapping.Add("КодВидаРасходовНУ","nu");
			defaultMapping.Add("Parent","parent");
			defaultMapping.Add("L","l");
			defaultMapping.Add("R","r");
			defaultMapping.Add("Изменил","editor");
			defaultMapping.Add("Изменено","edited");
		}


		public ExpenseItem(string id):base(id,"ExpenseItem",Kesco.Lib.Web.DataObjectModel.Env.Persons)
		{
		}
	}
}
