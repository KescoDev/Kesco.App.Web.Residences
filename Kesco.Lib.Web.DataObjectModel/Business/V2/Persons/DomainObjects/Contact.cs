using System.Collections.Specialized;
using System.Data;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{
	public class Contact: Kesco.Lib.Web.Entities.Entity
	{
		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping	{get{return defaultMapping;}}
	
		public string _TypeId			{get{return GetProp("typeid");}			set{SetProp("typeid",value);}}
		public string _PersonId			{get{return GetProp("personid");}		set{SetProp("personid",value);}}
		public string _Name				{get{return GetProp("name");}			set{SetProp("name",value);}}
		public string _NameRL			{get{return GetProp("namerl");}			set{SetProp("namerl",value);}}
		public string _Description		{get{return GetProp("description");}	set{SetProp("description",value);}}
		public string _Editor			{get{return GetProp("editor");}			set{SetProp("editor",value);}}
		public string _Edited			{get{return GetProp("edited");}			set{SetProp("edited",value);}}
	

		public V2.Person PersonId		{get{return _PersonId.Length>0?new V2.Person(_PersonId):null;}}
		public V2.Persons.ContactType	TypeId		{get{return _TypeId.Length>0?new V2.Persons.ContactType(_TypeId):null;}}
		

		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find("SELECT * FROM vwКонтакты WHERE КодКонтакта="+_ID,dt);
			if (dt.Rows.Count==1) Populate(dt.Rows[0],defaultMapping);
			else props[ strPropUnavailable ] = strValTrue;
		}


		static Contact()
		{
			defaultMapping=new StringDictionary();
			defaultMapping.Add("КодКонтакта","id");
			defaultMapping.Add("КодТипаКонтакта","typeid");
			defaultMapping.Add("КодЛица","personid");
			defaultMapping.Add("Контакт","name");
			defaultMapping.Add("КонтактRL","namerl");
			defaultMapping.Add("Примечание","description");
			defaultMapping.Add("Изменил","editor");
			defaultMapping.Add("Изменено","edited");
		}

		public Contact(string id):base(id,"Contact",Kesco.Lib.Web.DataObjectModel.Env.Persons)
		{
		}
	}


	public class ContactAdv: Kesco.Lib.Web.Entities.Entity
	{
		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping	{get{return defaultMapping;}}

		public string _PersonId			{get{return GetProp("personid");}		set{SetProp("personid",value);}}
		public string _Name				{get{return GetProp("name");}			set{SetProp("name",value);}}

		public V2.Person PersonId		{get{return _PersonId.Length>0?new V2.Person(_PersonId):null;}}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(string.Format(@"
IF {0}<1000000
	SELECT {0} КодКонтакта, Контакт, КодЛица FROM vwКонтакты WHERE КодКонтакта={0}
ELSE
BEGIN
	SELECT {0} КодКонтакта, АдресЮридический Контакт, КодЛица FROM vwКарточкиЮрЛиц WHERE КодКарточкиЮрЛица={0}-1000000
	UNION
	SELECT {0} КодКонтакта, АдресЮридический Контакт, КодЛица FROM vwКарточкиФизЛиц WHERE КодКарточкиФизЛица={0}-2000000
END"
				,_ID),dt);
			if (dt.Rows.Count==1) Populate(dt.Rows[0],defaultMapping);
			else props[ strPropUnavailable ] = strValTrue;
		}


		static ContactAdv()
		{
			defaultMapping=new StringDictionary();
			defaultMapping.Add("КодКонтакта","id");
			defaultMapping.Add("КодЛица","personid");
			defaultMapping.Add("Контакт","name");
		}


		public ContactAdv(string id):base(id,"ContactAdv",Kesco.Lib.Web.DataObjectModel.Env.Persons)
		{
		}
	}
	
}
