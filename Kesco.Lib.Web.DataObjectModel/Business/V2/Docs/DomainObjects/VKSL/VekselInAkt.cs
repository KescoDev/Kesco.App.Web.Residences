using System.Collections.Specialized;
using System.Data;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.VKSL
{
	public class VekselInAkt: Kesco.Lib.Web.Entities.Entity
	{
		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping{get{return defaultMapping;}}

		public string _Akt		{get{return GetProp("akt");} set{ SetProp("akt",value);}}
		public string _Veksel	{get{return GetProp("veksel");} set{ SetProp("veksel",value);}}
		public string _Summa	{get{return GetProp("summa");} set{ SetProp("summa",value);}}
		public string _Order	{get{return GetProp("order");} set{ SetProp("order",value);}}

		public V2.Docs.VKSL.AktVekseley Akt {get{return new V2.Docs.VKSL.AktVekseley(_Akt);}}
		public V2.Docs.VKSL.Veksel Veksel {get{return new V2.Docs.VKSL.Veksel(_Veksel);}}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwВекселяВАктах WHERE КодВекселяВАкте="+_ID,dt);
			if (dt.Rows.Count==1) Populate(dt.Rows[0],defaultMapping);
			else props[ strPropUnavailable ] = strValTrue;
		}


		static VekselInAkt()
		{
			defaultMapping=new StringDictionary();
			defaultMapping.Add("КодВекселяВАкте","id");
			defaultMapping.Add("КодАкта","akt");
			defaultMapping.Add("КодВекселя","veksel");
			defaultMapping.Add("СуммаЗаВексель","summa");
			defaultMapping.Add("порядок","order");
		}


		public VekselInAkt(string id):base(id,"VekselInAkt",Kesco.Lib.Web.DataObjectModel.Env.Docs)
		{
		}
	}
}
