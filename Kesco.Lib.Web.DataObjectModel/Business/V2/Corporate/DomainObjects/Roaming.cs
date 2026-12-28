using System.Collections.Specialized;
using System.Data;
using System.IO;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
	/// <summary>
	/// Роуминг
	/// </summary>
	public class Roaming: Kesco.Lib.Web.Entities.Entity
	{
		public const string _tableName="vwРоуминг";
		public const string _pkName="КодРоуминга";

		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping	{get{return defaultMapping;}}
		
		public string _Phone		{get{return GetProp("phone");} set{ SetProp("phone", value);}}
		public string _TRoam		{get{return GetProp("troam");} set{ SetProp("troam", value);}}
		public string _DateFrom		{get{return GetProp("dfr");} set{ SetProp("dfr", value);}}
		public string _DateTo		{get{return GetProp("dto");} set{ SetProp("dto", value);}}
		public string _Include		{get{return GetProp("include");} set{ SetProp("include", value);}}
		public string _Area			{get{return GetProp("area");} set{ SetProp("area", value);}}
		public string _Empl			{get{return GetProp("empl");} set{ SetProp("empl", value);}}
		public string _Descr		{get{return GetProp("descr");} set{ SetProp("descr", value);}}

		public string _Minute		{get{return GetProp("minute");} set{ SetProp("minute", value);}}
		public string _Kb			{get{return GetProp("kb");} set{ SetProp("kb", value);}}

		public string _CreateBy		{get{return GetProp("createBy");}}
		public string _Create		{get{return GetProp("create");}}
		public string _ChangeBy		{get{return GetProp("changeBy");}}
		public string _Change		{get{return GetProp("change");}}

		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find("SELECT * FROM vwРоуминг WHERE КодРоуминга="+_ID,dt);
			if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
			else props[ strPropUnavailable ] = strValTrue;
		}

	
		private NameValueCollection typesRoaming = null;

		public NameValueCollection TypesRoaming
		{
			get
			{
				if( typesRoaming == null )
				{
					typesRoaming = new NameValueCollection();
					typesRoaming.Add( "1", "национальный Россия");
					typesRoaming.Add( "2", "международный");
				}
				return typesRoaming;
			}
		}
		
		protected override void RenderCmdTextSave(StringWriter w)
		{
			w.Write("\nDECLARE  @id int");

			if(New)
				RenderCmdTextInsert(w);
			else
			{
				w.Write("\nSET  @id={0}",_ID);
				RenderCmdTextUpdate(w);
			}
			w.Write("\n\nSELECT @id");
		}

		public override void RenderCmdTextDelete(StringWriter w)
		{
			w.Write("DELETE {0} WHERE {1}={2}",_tableName, _pkName, _ID);
		}

		protected override void RenderCmdTextInsert(StringWriter w)
		{
			RenderCmdTextInsert (w, _tableName);
		}
		protected override void RenderCmdTextUpdate(StringWriter w)
		{
			RenderCmdTextUpdate(w, _tableName, _pkName);
		}

		protected override void RenderCmdTextInsertUpdateParameters(StringWriter w, ref int colpos, ref int n)
		{
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
			
			if(IsPropModified("phone"))				RenderCmdTextParameter(w, ref colpos, ref n, "НомерТелефона", _Phone, "st");
			if(IsPropModified("troam"))				RenderCmdTextParameter(w, ref colpos, ref n, "ТипРоуминга", _TRoam);
			if(IsPropModified("dfr"))				RenderCmdTextParameter(w, ref colpos, ref n, "От", _DateFrom, "dt");
			if(IsPropModified("dto"))				RenderCmdTextParameter(w, ref colpos, ref n, "До", _DateTo, "dt");
			if(IsPropModified("include"))			RenderCmdTextParameter(w, ref colpos, ref n, "КодСостояния", _Include);
			if(IsPropModified("area"))				RenderCmdTextParameter(w, ref colpos, ref n, "КодТерритории", _Area);
			if(IsPropModified("empl"))				RenderCmdTextParameter(w, ref colpos, ref n, "КодСотрудника", _Empl);
			if(IsPropModified("descr"))				RenderCmdTextParameter(w, ref colpos, ref n, "Примечание", _Descr, "st");

			if(IsPropModified("minute"))			RenderCmdTextParameter(w, ref colpos, ref n, "ЦенаМинВхЗвонка", _Minute);
			if(IsPropModified("kb"))				RenderCmdTextParameter(w, ref colpos, ref n, "ЦенаКбGPRS", _Kb);

			if(IsPropModified("createBy"))	 RenderCmdTextParameter(w,ref colpos,ref n,	"Создал",p._CurrentEmployee);	//добавляем всегда
			if(IsPropModified("create"))	 RenderCmdTextParameter(w,ref colpos,ref n,	"Создано","GetUTCDate()");		//добавляем всегда
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee);	//добавляем всегда
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");		//добавляем всегда
		
			n-=2;
		}


		public void SetEmployeeIdByPhoneNumber()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find(string.Format(@"
SELECT vwОборудованиеСотрудников.КодСотрудника FROM vwОборудованиеСотрудников INNER JOIN
 vwSIMКарты ON vwОборудованиеСотрудников.КодОборудования = vwSIMКарты.КодОборудования
WHERE vwSIMКарты.НомерТелефона = N'{0}'",_Phone),dt);

            if (dt.Rows.Count ==1) _Empl = dt.Rows[0][0].ToString();
		}

		public string GetDogovorByPhoneNumber()
		{
			string ret = "";
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find(string.Format(@"
SELECT TOP 1 ДоговорыСвязи.Исполнитель + ' - ' + ДоговорыСвязи.Заказчик + ISNULL(' №' + NULLIF(ДоговорыСвязи.НомерДокумента,''),'') Договор
FROM vwSIMКарты INNER JOIN ДоговорыСвязи ON vwSIMКарты.КодДоговора = ДоговорыСвязи.КодДокумента
WHERE vwSIMКарты.НомерТелефона = N'{0}'
", _Phone),dt);

			if (dt.Rows.Count ==1) ret = dt.Rows[0][0].ToString();
			return ret;
		}

		
		public string GetIdEquipmentByPhoneNumber()
		{
			if (_Phone.Length==0) return "";
			
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find(string.Format(@"
SELECT КодОборудования FROM vwSIMКарты WHERE НомерТелефона = N'{0}'",_Phone),dt);

			if (dt.Rows.Count==1) return  dt.Rows[0]["КодОборудования"].ToString();

			return "";
		}

		static Roaming()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add("КодРоуминга", "id");
			defaultMapping.Add("НомерТелефона", "phone");
			defaultMapping.Add("ТипРоуминга", "troam");
			defaultMapping.Add("От", "dfr");
			defaultMapping.Add("До", "dto");
			defaultMapping.Add("КодСостояния", "include");
			defaultMapping.Add("КодТерритории", "area");
			defaultMapping.Add("КодСотрудника", "empl");
			defaultMapping.Add("Примечание", "descr");
			defaultMapping.Add("Создал", "createBy");
			defaultMapping.Add("Создано", "create");

			defaultMapping.Add("ЦенаМинВхЗвонка", "minute");
			defaultMapping.Add("ЦенаКбGPRS", "kb");

			defaultMapping.Add("Изменил", "changeBy");
			defaultMapping.Add("Изменено", "change");
		}

		public Roaming(string id): base( id, "Roaming", Env.Corporate )
		{
			ContextLiver = true;
		}
	}
}
