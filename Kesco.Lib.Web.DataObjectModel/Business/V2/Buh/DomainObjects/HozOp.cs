using System.Data;
using System.Data.SqlClient;
using System.Collections.Specialized;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Buh
{
	public class HozOp : Kesco.Lib.Web.Entities.Entity
	{
		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping
		{
			get{return defaultMapping;}
		}

		public string _Name				{get{return GetProp("name");}	set{SetProp("name",value);}}
		public string _VremyaUcheta		{get{return GetProp("vu");}		set{SetProp("vu",value);}}
		public string _Type				{get{return GetProp("t");}		set{SetProp("t",value);}}
		public string Name	{get{return _Name;}}

		public string _Children
		{
			get
			{
				string _ret = "";
				SqlCommand cm =  new SqlCommand("SELECT  од’озќперации FROM ’озќперации WHERE Parent="+this._ID, new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_Buh));
				cm.Connection.Open();
				SqlDataReader dr = null;
				try
				{
					dr = cm.ExecuteReader();
					while(dr.Read())
						_ret += (_ret.Length>0?",":"")+dr[0].ToString();
				}
				finally
				{
					if (dr!=null) dr.Close();
					cm.Connection.Close();
				}
				return _ret;
			}
		}


		public bool IsFoodHO {get{return (_Type.Length!=0&&_Type.Equals("1"));}}


		public override void Load()
		{
			DataTable dt = new DataTable();
			module.Find("SELECT * FROM ’озќперации WHERE  од’озќперации="+_ID,dt);
			if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
			else props[ strPropUnavailable ] = strValTrue;
		}


		static HozOp()
		{
			defaultMapping=new StringDictionary();
			defaultMapping.Add(" од’озќперации","id");
			defaultMapping.Add("’озќпераци€","name");
			defaultMapping.Add("¬рем€”чЄта","vu");
			defaultMapping.Add("“ипЅухгалтерии","t");
		}


		public HozOp(string id):base(id,"HozOp",Kesco.Lib.Web.DataObjectModel.Env.Buh)
		{
		}
	}
}
