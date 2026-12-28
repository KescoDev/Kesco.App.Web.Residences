using System;
using System.Data;
using System.Collections.Specialized;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
	public class Equipment : Kesco.Lib.Web.Entities.Entity
	{

		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping	{get{return defaultMapping;}}


		public string _TypeEquipment{get{return GetProp("typeEq");}}
		public string _ModelEquipment{get{return GetProp("modelEq");}}
		public string _SN			{get{return GetProp("sn");}}
		public string _DateIn		{get{return GetProp("datein");}}
		public DateTime DateIn		{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateIn);}}
		public string _Edited		{get{return GetProp("edited");}}
		public string _Resource		{get{return GetProp("resource");}}

		public override void Load()
		{
			string sql=@"
SELECT t.*,ТипыОборудования.ТипОборудования, МоделиОборудования.МодельОборудования,МоделиОборудования.КодРесурса,r.От Оприходовано 
FROM vwОборудование t
INNER JOIN МоделиОборудования ON МоделиОборудования.КодМоделиОборудования = t.КодМоделиОборудования
INNER JOIN ТипыОборудования ON ТипыОборудования.КодТипаОборудования = МоделиОборудования.КодТипаОборудования
LEFT OUTER JOIN dbo.ОборудованиеРасположение r ON t.КодОборудования = r.КодОборудования
WHERE ( r.От =(SELECT MIN(От) FROM ОборудованиеРасположение _MIN WHERE _MIN.КодОборудования = t.КодОборудования) OR r.От IS NULL)
AND t.КодОборудования="+_ID;
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find(sql,dt);
			if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
			else props[ strPropUnavailable ] = strValTrue;
		}


		public Equipment(string id):base(id,"Equipment",Kesco.Lib.Web.DataObjectModel.Env.Corporate){}

		static Equipment()
		{
			defaultMapping=new StringDictionary();
			defaultMapping.Add("КодОборудования","id");
			defaultMapping.Add("ТипОборудования","typeEq");
			defaultMapping.Add("МодельОборудования","modelEq");
			defaultMapping.Add("SN","sn");
			defaultMapping.Add("Оприходовано","datein");
			defaultMapping.Add("Изменено","edited");
			defaultMapping.Add("КодРесурса","resource");
		}
	}
}
