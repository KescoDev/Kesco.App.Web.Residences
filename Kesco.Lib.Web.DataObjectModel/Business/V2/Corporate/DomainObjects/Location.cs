using System.Collections.Specialized;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
	public class Location: Kesco.Lib.Web.Entities.Entity
	{
		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping	{get{return defaultMapping;}}
		
		public string _Name			{get{return GetProp("name");}}
		public string _Keys			{get{return GetProp("keys");}}
		public string _Office		{get{return GetProp("office");}}
		public string _Closed		{get{return GetProp("closed");}}
		public string _WorkPlace	{get{return GetProp("workplace");}}

		public bool Closed			{get{return (_Closed.Equals("0")?false:true);}}
		public bool WorkPlace		{get{return (_WorkPlace.Equals("0")?false:true);}}
        public bool ComputeredWorkPlace { get { return (_WorkPlace.Equals("1") ? true: false); } }
        public bool GuestWorkPlace { get { return (_WorkPlace.Equals("5") ? true : false); } }

		public string FullName
		{
			get
			{
				DataTable dt=new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find("SELECT dbo.fn_Tree_Расположения_FullPath("+ID+",1) Расположение",dt); 

				if (dt.Rows.Count==1) return dt.Rows[0][0].ToString();
				return "";
			}
		}

		public bool IsOffice
		{
			get
			{
				DataTable dt=new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find(@"
SELECT Parent.КодРасположения, Parent.Расположение
FROM 	vwРасположения Parent 
		INNER JOIN vwРасположения Child ON Parent.L<=Child.L AND Parent.R>=Child.R
WHERE Child.КодРасположения=" + _ID + " AND Parent.Офис<>0",dt);
				return (dt.Rows.Count>0);
			}
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find("SELECT * FROM vwРасположения WHERE КодРасположения="+_ID,dt);
			if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
			else props[ strPropUnavailable ] = strValTrue;
		}


		static Location()
		{
			defaultMapping=new StringDictionary();
			defaultMapping.Add("КодРасположения","id");
			defaultMapping.Add("Расположение","name");
			defaultMapping.Add("Ключи","keys");
			defaultMapping.Add("Офис","office");
			defaultMapping.Add("РабочееМесто","workplace");
			defaultMapping.Add("Закрыто","closed");
		}

		public Location(string id):base(id,"Location",Kesco.Lib.Web.DataObjectModel.Env.Corporate){}
	}
}

