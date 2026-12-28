using System.Collections.Specialized;
using System.Data;
using Kesco.Lib.Web.Entities;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
	public class Post: Kesco.Lib.Web.Entities.Entity
	{
		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping	{get{return defaultMapping;}}

		public string _Name				{get{return GetProp("name");}}
		public string _Dept				{get{return GetProp("dept");}}
		public string _PersonId			{get{return GetProp("personid");}}
		public string _EmployeeId		{get{return GetProp("employeeid");}}

		public V2.Person PersonId		{get{ return _PersonId.Length==0?null:new V2.Person(_PersonId);}}
		public Kesco.Lib.Web.Corporate.Employee EmployeeId	{get{ return _EmployeeId.Length==0?null:new Kesco.Lib.Web.Corporate.Employee(_EmployeeId);}}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find("SELECT * FROM vwДолжности WHERE КодДолжности="+_ID,dt);
			if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
			else props[ strPropUnavailable ] = strValTrue;
		}


		static Post()
		{
			defaultMapping=new StringDictionary();
			defaultMapping.Add("КодДолжности","id");
			defaultMapping.Add("Должность","name");
			defaultMapping.Add("Подразделение","dept");
			defaultMapping.Add("КодЛица","personid");
			defaultMapping.Add("КодСотрудника","employeeid");
		}

		public Post(string id):base(id,"Post",Kesco.Lib.Web.DataObjectModel.Env.Corporate){}
	}
}

