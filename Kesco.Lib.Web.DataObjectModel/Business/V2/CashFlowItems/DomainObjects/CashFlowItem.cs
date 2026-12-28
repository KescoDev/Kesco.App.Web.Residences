using System.Data;
using System.Collections.Specialized;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.CashFlowItems
{
	public class CashFlowItem : Kesco.Lib.Web.Entities.Entity
	{
		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping
		{
			get{return defaultMapping;}
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Resources.Find(@"
SELECT *, 
[dbo].[fn_Tree_—татьиƒвижени€ƒенежных—редств_FullPath]( од—татьиƒвижени€ƒенежных—редств,0) fullPath 
FROM —татьиƒвижени€ƒенежных—редств WHERE  од—татьиƒвижени€ƒенежных—редств="+_ID,dt);
			if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
			else props[ strPropUnavailable ] = strValTrue;
		}

		public int root = 0;

		public string _Name		{get{return GetProp("name");}	set{SetProp("name",value);}}
		public string Name		{get{return _Name;}}
		

		static CashFlowItem()
		{
			defaultMapping=new StringDictionary();
			defaultMapping.Add(" од—татьиƒвижени€ƒенежных—редств","id");
			defaultMapping.Add("—тать€ƒвижени€ƒенежных—редств","name");
			defaultMapping.Add(" од¬идаƒвижени€ƒенежных—редств","type");
			defaultMapping.Add("Parent","parent");
			defaultMapping.Add("L","l");
			defaultMapping.Add("R","r");
			defaultMapping.Add("»зменил","editor");
			defaultMapping.Add("»зменено","edited");
			defaultMapping.Add("fullPath","fpath");
		}


		public CashFlowItem(string id):base(id,"CashFlowItem",Kesco.Lib.Web.DataObjectModel.Env.Persons)
		{
		}
	}
}
