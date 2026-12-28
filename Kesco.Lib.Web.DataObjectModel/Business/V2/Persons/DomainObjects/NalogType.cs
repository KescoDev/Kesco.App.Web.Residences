using System;
using System.Collections.Specialized;
using System.Data;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{
	public class NalogType: Kesco.Lib.Web.Entities.Entity
	{
		public const string KBKMask = "### # ## ##### ## #### ###";

		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping	{get{return defaultMapping;}}

		public string _Name				{get{return GetProp("name");}	set{SetProp("name",value);}}
		public string _KBK				{get{return GetProp("kbk");}	set{SetProp("kbk",value);}}
		public string _Periodical		{get{return GetProp("p");}		set{SetProp("p",value);}}
		public string _Editor			{get{return GetProp("editor");}	set{SetProp("editor",value);}}
		public string _Edited			{get{return GetProp("edited");}	set{SetProp("edited",value);}}

		public bool Periodical					{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2Bool(_Periodical);}}
		public Kesco.Lib.Web.Corporate.Employee Editor		{get{return _Editor.Length>0?new Kesco.Lib.Web.Corporate.Employee(_Editor):null;}}
		public DateTime Edited					{get{return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_Edited,DateTime.UtcNow);}}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find("SELECT * FROM ВидыНалогов WHERE КодВидаНалога="+_ID,dt);
			if (dt.Rows.Count==1) Populate(dt.Rows[0],defaultMapping);
			else props[ strPropUnavailable ] = strValTrue;
		}

		protected override void RenderCmdTextInsert(System.IO.StringWriter w)
		{
			RenderCmdTextInsert(w,"ВидыНалогов");
		}
		protected override void RenderCmdTextUpdate(System.IO.StringWriter w)
		{
			RenderCmdTextUpdate(w,"ВидыНалогов","КодВидаНалога");
		}
		protected override void RenderCmdTextInsertUpdateParameters(System.IO.StringWriter w, ref int colpos, ref int n)
		{
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			if(IsPropModified("name"))	RenderCmdTextParameter(w,ref colpos,ref n,	"ВидНалога",_Name,"st");
			if(IsPropModified("kbk"))	RenderCmdTextParameter(w,ref colpos,ref n,	"КБК",_KBK,"st");
			if(IsPropModified("p"))		RenderCmdTextParameter(w,ref colpos,ref n,	"Периодический",_Periodical);
			if(New)						RenderCmdTextParameter(w,ref colpos,ref n,	"ВГруппеЕСН","0");
			
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменил",p._CurrentEmployee); //добавляем всегда
			RenderCmdTextParameter(w,ref colpos,ref n,	"Изменено","GetUTCDate()");	   //добавляем всегда

			n-=2;
		}


		static NalogType()
		{
			defaultMapping=new StringDictionary();
			defaultMapping.Add("КодВидаНалога","id");
			defaultMapping.Add("ВидНалога","name");	
			defaultMapping.Add("КБК","kbk");	
			defaultMapping.Add("Периодический","p");
			defaultMapping.Add("Изменил","editor");
			defaultMapping.Add("Изменено","edited");
		}


		public NalogType(string id):base(id,"NalogType",Kesco.Lib.Web.DataObjectModel.Env.Persons)
		{
			ContextLiver = true;
		}
	}
}
