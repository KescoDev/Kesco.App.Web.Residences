using System.Data;
using System.Collections.Specialized;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{
	public class ContactType : Kesco.Lib.Web.Entities.Entity
	{
		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping	{get{return defaultMapping;}}

		public string _Name			{get{return GetProp("name");} set{SetProp("name",value);}}
		public string _Kategoriya	{get{return GetProp("kategoriya");} set{SetProp("kategoriya",value);}}
		public static void FillItems(NameValueCollection items)
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find("SELECT * FROM ТипыКонтактов ORDER BY ТипКонтакта",dt);

			ContactType ct;
			foreach(DataRow row in dt.Rows)
			{
				ct=new ContactType(row["КодТипаКонтакта"].ToString());
				ct.Populate(row,defaultMapping);
				items.Add(ct._ID,ct._Name);
			}
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find("SELECT * FROM ТипыКонтактов WHERE КодТипаКонтакта="+_ID,dt);
			if (dt.Rows.Count==1) Populate(dt.Rows[0],defaultMapping);
			else props[ strPropUnavailable ] = strValTrue;
		}

		static ContactType()
		{
			defaultMapping=new StringDictionary();
			defaultMapping.Add("КодТипаКонтакта","id");
			defaultMapping.Add("ТипКонтакта","name");
			defaultMapping.Add("Категория","kategoriya");
			
		}

		public ContactType(string id):base(id,"ContactType",Kesco.Lib.Web.DataObjectModel.Env.Persons)
		{
			ContextLiver = true;
		}

	}
}
