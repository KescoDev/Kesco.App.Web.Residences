using System;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
using System.Text;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs
{
	public class VacationOrder: Doc
	{
		public class Position: Kesco.Lib.Web.Entities.Entity
		{
			static StringDictionary defaultMapping;
			public static StringDictionary DefaultMapping{get{return defaultMapping;}}

			public string _VAC	{get{return GetProp("vac");} set{ SetProp("vac",value);}}
			public string _KindVacation	{get{return GetProp("kindvacation");} set{ SetProp("kindvacation",value);}}
			public string _DateStart	{get{return GetProp("datestart");} set{ SetProp("datestart",value);}}
			public string _DateEnd	{get{return GetProp("dateend");} set{ SetProp("dateend",value);}}
			public string _VacationDays	{get{return GetProp("vacationdays");} set{ SetProp("vacationdays",value);}}
			public string _Order	{get{return GetProp("order");} set{ SetProp("order",value);}}

			public VacationOrder VAC {get{return _VAC.Length==0?null:new VacationOrder(_VAC);}}

			public DateTime DateStart	 {get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateStart);}}
			public DateTime DateEnd	 {get {return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateEnd);}}

			public KindOfHoliday KindVacation	 {get{return _KindVacation.Length==0?null:new KindOfHoliday(_KindVacation);}}
			public int VacationDays	{get {return int.Parse(_VacationDays);}}

			public int Order	 {get {return int.Parse(_Order);}}

			public override void Load()
			{
				DataTable dt = new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwПозицииПриказаНаОтпуск WHERE КодПозицииПриказаНаОтпуск="+_ID,dt);
				if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
				else props[ strPropUnavailable ] = strValTrue;
			}

			static Position()
			{
				defaultMapping=new StringDictionary();
				defaultMapping.Add("КодПозицииСлужебокНаИнвойс","id");
				defaultMapping.Add("КодДокумента","vac");
				defaultMapping.Add("ВидОтпуска","kindvacation");
				defaultMapping.Add("ДатаНачалаОтпуска","datestart");
				defaultMapping.Add("ДатаОкончанияОтпуска","dateend");
				defaultMapping.Add("Порядок","order");
			}

			public Position(string id):base(id,"Position",Kesco.Lib.Web.DataObjectModel.Env.Docs)
			{
			}
		}

		#region Позиции Служебки

		public string _Positions {get{return GetProp("positions",new Kesco.Lib.Web.Entities.LoadDelegate(LoadPositions));}set{SetProp("positions",value);}}

		public Kesco.Lib.Web.DocTypes.Field   PositionField	{get{return new Kesco.Lib.Web.DocTypes.Field("10032");}}  //Позиции

		public Position[] Positions
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);
				Position[] arr = new Position[col.Count];
				for(int i=0;i<col.Count;i++) arr[i] = new Position(col[i]);
				return arr;
			}
		}

		public void LoadPositions()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwПозицииПриказаНаОтпуск WHERE КодДокумента="+_ID,dt);

			Position pos;
			StringCollection col=new StringCollection();

			for(int i=0;i<dt.Rows.Count;i++)
			{
				pos=new Position(dt.Rows[i]["КодПозицииПриказаНаОтпуск"].ToString());
				pos.Populate(dt.Rows[i],Position.DefaultMapping);
				col.Add(pos._ID);
			}

			props["positions"]= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}
		#endregion


		public DataTable GetCalDays()
		{
			DataTable dt=new DataTable();
			SqlCommand cmd = new SqlCommand("SELECT dbo.fn_РабочиеДни(@ДатаОт,@ДатаДо, @КодТерритории) РД, DATEDIFF(d, @ДатаОт, @ДатаДо) КД");
			cmd.Parameters.AddWithValue("@ДатаОт", DateBegin );
			cmd.Parameters.AddWithValue("@ДатаДо", DateExit );
            cmd.Parameters.AddWithValue("@КодТерритории", 188);
            Env.Corporate.Find( cmd, dt );

			return dt;
		}


		public DataTable GetPostSupervisor()
		{
			DataTable dt=new DataTable();
			if (_OrganizationEmployee.Length==0) return dt;
			string sql=@"
DECLARE @Сотрудник nvarchar(300), @ДолжностьСотрудника nvarchar(300),
	@LСотрудника int, @RСотрудника int,
	@КодЛицаРуководителя int, @КодСотрудникаРуководителя int, @Руководитель nvarchar(300), @ДолжностьРуководителя nvarchar(300)

SELECT	@Сотрудник=Я.Сотрудник,
		@ДолжностьСотрудника=МояДолжн.Должность,
		@LСотрудника=МояДолжн.L,
		@RСотрудника=МояДолжн.R,
		@КодСотрудникаРуководителя=Рук.КодСотрудника,
		@КодЛицаРуководителя=Рук.КодЛица,
		@Руководитель=Рук.ФИО,
		@ДолжностьРуководителя=РукДолжн.Должность
FROM	Сотрудники Я
		INNER JOIN vwДолжности МояДолжн ON Я.КодСотрудника = МояДолжн.КодСотрудника
		INNER JOIN vwДолжности РукДолжн ON МояДолжн.Parent = РукДолжн.КодДолжности
		LEFT OUTER JOIN Сотрудники Рук ON РукДолжн.КодСотрудника = Рук.КодСотрудника
WHERE	 (Я.КодСотрудника = " + _OrganizationEmployee  + @") AND (МояДолжн.Совместитель = 0)

IF @@ROWCOUNT>0 AND @КодСотрудникаРуководителя IS NULL
	SELECT TOP 1  @КодЛицаРуководителя=S.КодЛица, @КодСотрудникаРуководителя=S.КодСотрудника,
				  @Руководитель=S.Сотрудник, @ДолжностьРуководителя=Должность
	FROM vwДолжности D
				INNER JOIN Сотрудники S ON D.КодСотрудника=S.КодСотрудника
	WHERE L<@LСотрудника AND R>@RСотрудника AND D.КодСотрудника IS NOT NULL
	ORDER BY L DESC

SELECT @Сотрудник Я, @ДолжностьСотрудника МояДолжность, @КодСотрудникаРуководителя КодСотрудникаРуководителя,
		 @КодЛицаРуководителя КодЛица, @Руководитель Руководитель, @ДолжностьРуководителя ДолжностьРуководителя
";

			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find(sql,dt);

			return dt;
		}

		#region GenerateText

		public string GetText()
		{
			StringBuilder sb=new StringBuilder();


			sb.Append("<table cellpadding='0' cellspacing='0' style=\"PADDING-TOP:50px;MARGIN-LEFT: 15mm; FONT-SIZE: 10pt; WIDTH: 17cm; FONT-FAMILY: 'Times New Roman'; BORDER-COLLAPSE: collapse;\">");

			sb.Append("<tr>");
			sb.Append("<td>&nbsp;");
			sb.Append("</td>");
			MainHeader_TD(sb);
			sb.Append("</tr>");
			sb.Append("<tr>");
			Header_TD(sb);
			sb.Append("</tr>");
			sb.Append("<tr>");
			Body_TD(sb);
			sb.Append("</tr>");

			sb.Append("<tr>");
			Footer_TD(sb);
			sb.Append("</tr>");
			sb.Append("<tr>");
			BarCode_TD(sb);
			sb.Append("</tr>");


			sb.Append("</table>");
			return sb.ToString();

		}


		public string GetText_Full()
		{
			StringBuilder sb=new StringBuilder();


			sb.Append("<table cellpadding='0' cellspacing='0' style=\"PADDING-TOP:50px;MARGIN-LEFT: 15mm; WIDTH: 17cm; FONT-FAMILY: 'Times New Roman'; BORDER-COLLAPSE: collapse;\">");

			sb.Append("<tr>");
			sb.Append("<td>&nbsp;");
			sb.Append("</td>");
			MainHeader_TD(sb);
			sb.Append("</tr>");
			sb.Append("<tr>");
			Header_TD(sb);
			sb.Append("</tr>");
			sb.Append("<tr>");
			BodyFull_TD(sb);
			sb.Append("</tr>");
			sb.Append("<tr>");
			FooterFull_TD(sb);
			sb.Append("</tr>");
			sb.Append("<tr>");
			BarCode_TD(sb);
			sb.Append("</tr>");


			sb.Append("</table>");
			return sb.ToString();

		}


		void MainHeader_TD(StringBuilder sb)
		{
			sb.Append("<td style='WIDTH:40%' valign='top'>");
			sb.Append("<table width='100%' cellpadding='0' cellspacing='0'>");
			sb.Append("<tr>");
			sb.Append("<td style='FONT-SIZE:14pt;'>");
			if (_Head.Length>0&&!Head.Unavailable
				&&_Organization.Length>0&&_Date.Length>0)
				sb.Append(Head.PersonNP_GetPostDatelPadegHead(_Organization,_Date));
			sb.Append("&nbsp;");

			if (_Organization.Length>0&&!Organization.Unavailable)
			{
				V2.Person.Card crd=Organization.GetCard(_Date.Length==0?DateTime.Today:Date);
				if(crd!=null) sb.Append(crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat);
			}
			sb.Append("</td>");
			sb.Append("</tr>");
			sb.Append("<tr>");
			sb.Append("<td style='FONT-SIZE:14pt;'>");
			if (_Head.Length>0&&!Head.Unavailable)
				sb.Append(Head.PersonNP_GetFIODadelPareg(_Date.Length==0?DateTime.Today:Date));
			sb.Append("</td>");
			sb.Append("</tr>");
			sb.Append("</table>");
			sb.Append("<table width='100%'>");
			sb.Append("<tr>");
			sb.Append("<td style='FONT-SIZE:14pt;'>");
			sb.Append("от");
			sb.Append("</td>");
			sb.Append("<td style='WIDTH:100%;BORDER-BOTTOM:black 1px solid'>&nbsp;</td>");
			sb.Append("</tr>");
			sb.Append("<tr>");
			sb.Append("<td align=center colspan=2 style='FONT-SIZE: 9pt'>");
			sb.Append("(должность)");
			sb.Append("</td>");
			sb.Append("</tr>");
			sb.Append("<tr>");
			sb.Append("<td colspan=2 style='WIDTH:100%;BORDER-BOTTOM:black 1px solid'>&nbsp;</td>");
			sb.Append("</tr>");
			sb.Append("<tr>");
			sb.Append("<td colspan=2 style='WIDTH:100%;BORDER-BOTTOM:black 1px solid'>&nbsp;</td>");
			sb.Append("</tr>");
			sb.Append("<tr>");
			sb.Append("<td align=center colspan=2 style='FONT-SIZE: 9pt'>");
			sb.Append("(ФИО полностью)");
			sb.Append("</td>");
			sb.Append("</tr>");
			sb.Append("<tr>");
			sb.Append("<td colspan=2 style='WIDTH:100%;BORDER-BOTTOM:black 1px solid'>&nbsp;</td>");
			sb.Append("</tr>");
			sb.Append("<tr>");
			sb.Append("<td colspan=2 style='WIDTH:100%;BORDER-BOTTOM:black 1px solid'>&nbsp;</td>");
			sb.Append("</tr>");
			sb.Append("</table>");


			sb.Append("</td>");
		}


		void Header_TD(StringBuilder sb)
		{
			sb.Append("<td colspan=2 align='center' style='PADDING-TOP: 70px;PADDING-BOTTOM: 40px;FONT-SIZE:14pt;'>");
			sb.Append("<b>ЗАЯВЛЕНИЕ</b>");
			sb.Append("</td>");
		}

		void Body_TD(StringBuilder sb)
		{
			sb.Append("<td colspan=2>");
			sb.Append("<table width='100%'>");
			sb.Append("<tr>");
			sb.Append("<td nowrap style='FONT-SIZE:14pt;'>");
			sb.Append("&nbsp;&nbsp;Прошу предоставить мне");
			sb.Append("</td>");
			sb.Append("<td colspan=2 style='WIDTH:100%;BORDER-BOTTOM:black 1px solid'>&nbsp;</td>");
			sb.Append("</tr>");
			sb.Append("<tr>");
			sb.Append("<td align=center style='FONT-SIZE: 9pt'>");
			sb.Append("&nbsp;");
			sb.Append("</td>");
			sb.Append("<td align=center colspan=2 style='FONT-SIZE:9pt;WIDTH:100%'>");
			sb.Append("(Вид отпуска)");
			sb.Append("</td>");
			sb.Append("</tr>");
			sb.Append("</table>");
			sb.Append("<table width='100%'>");
			sb.Append("<tr>");
			sb.Append("<td style='WIDTH:100%;BORDER-BOTTOM:black 1px solid'>&nbsp;</td>");
			sb.Append("<td style='FONT-SIZE:14pt;'>");
			sb.Append("продолжительностью");
			sb.Append("</td>");
			sb.Append("</tr>");
			sb.Append("<tr>");
			sb.Append("<td align=center style='FONT-SIZE:9pt;WIDTH:100%'>");
			sb.Append("(Вид отпуска)");
			sb.Append("</td>");
			sb.Append("<td style='FONT-SIZE:9pt'>");
			sb.Append("&nbsp;");
			sb.Append("</td>");
			sb.Append("</tr>");
			sb.Append("</table>");
			sb.Append("<table>");
			sb.Append("<tr>");
			sb.Append("<td style='WIDTH:50px;BORDER-BOTTOM:black 1px solid'>&nbsp;</td>");
			sb.Append("<td nowrap style='FONT-SIZE:14pt;'>");
			sb.Append("календарных дней с ");
			sb.Append("</td>");
			sb.Append("<td>");
			sb.Append("&lt;&lt;");
			sb.Append("</td>");
			sb.Append("<td style='WIDTH:50px;BORDER-BOTTOM:black 1px solid'>&nbsp;</td>");
			sb.Append("<td width='20'>");
			sb.Append("&gt;&gt;");
			sb.Append("</td>");
			sb.Append("<td style='WIDTH:150px;BORDER-BOTTOM:black 1px solid'>&nbsp;</td>");
			sb.Append("<td width='20'>");
			sb.Append("200");
			sb.Append("</td>");
			sb.Append("<td style='WIDTH:20px;BORDER-BOTTOM:black 1px solid'>&nbsp;</td>");
			sb.Append("<td>");
			sb.Append("г.");
			sb.Append("</td>");
			sb.Append("</tr>");
			sb.Append("<tr>");
			sb.Append("<td style='FONT-SIZE:7pt' colspan=5>");
			sb.Append("&nbsp;");
			sb.Append("</td>");
			sb.Append("<td align=center style='FONT-SIZE:9pt'>");
			sb.Append("(Дата начала отпуска)");
			sb.Append("</td>");
			sb.Append("<td style='FONT-SIZE:9pt' colspan=3>");
			sb.Append("&nbsp;");
			sb.Append("</td>");
			sb.Append("</tr>");
			sb.Append("</table>");

			sb.Append("</td>");


		}

		void BodyFull_TD(StringBuilder sb)
		{
			sb.Append("<td colspan=2>");
			sb.Append("<table width='100%'>");
			sb.Append("<tr>");
			sb.Append("<td nowrap style='FONT-SIZE:14pt;'>");
			sb.Append("&nbsp;&nbsp;Прошу предоставить мне");
			sb.Append("</td>");
			sb.Append("<td align=center colspan=2 style='WIDTH:100%;BORDER-BOTTOM:black 1px solid'>");
			if (_KindHoliday.Length>0&&!KindHoliday.Unavailable)
				sb.Append(KindHoliday._Name);
			else sb.Append("&nbsp;");
			sb.Append("</td>");
			sb.Append("</tr>");
			sb.Append("<tr>");
			sb.Append("<td align=center style='FONT-SIZE: 9pt'>");
			sb.Append("&nbsp;");
			sb.Append("</td>");
			sb.Append("<td align=center colspan=2 style='FONT-SIZE:9pt;WIDTH:100%'>");
			sb.Append("(Вид отпуска)");
			sb.Append("</td>");
			sb.Append("</tr>");
			sb.Append("</table>");
			sb.Append("<table>");
			sb.Append("<tr>");
			sb.Append("<td style='FONT-SIZE:14pt;'>");
			sb.Append("продолжительностью");
			sb.Append("</td>");
			sb.Append("<td align='center' style='WIDTH:50px;BORDER-BOTTOM:black 1px solid'>");
			DataTable dt=GetCalDays();
			sb.Append(int.Parse(dt.Rows[0][1].ToString())<1?"&nbsp;":dt.Rows[0][1].ToString());
			sb.Append("</td>");
			sb.Append("<td nowrap style='FONT-SIZE:14pt;'>");
			sb.Append(" календарных дней с ");
			sb.Append("</td>");
			sb.Append("<td>");
			sb.Append("&lt;&lt;");
			sb.Append("</td>");
			sb.Append("<td  align='center' style='WIDTH:50px;BORDER-BOTTOM:black 1px solid'>");
			sb.Append(DateBegin.ToString("dd"));
			sb.Append("</td>");
			sb.Append("<td width='20'>");
			sb.Append("&gt;&gt;");
			sb.Append("</td>");
			sb.Append("<td  align='center' style='WIDTH:150px;BORDER-BOTTOM:black 1px solid'>");
			sb.Append(Kesco.Lib.Web.DataObjectModel.Env.MonthRP[DateBegin.Month-1]);
			sb.Append("</td>");
			sb.Append("<td  align='center' width='20'>");
			sb.Append(DateBegin.Year);
			sb.Append("</td>");
			sb.Append("<td>");
			sb.Append("г.");
			sb.Append("</td>");
			sb.Append("</tr>");
			sb.Append("<tr>");
			sb.Append("<td style='FONT-SIZE:9pt' colspan=6>");
			sb.Append("&nbsp;");
			sb.Append("</td>");
			sb.Append("<td align=center style='FONT-SIZE:9pt'>");
			sb.Append("(Дата начала отпуска)");
			sb.Append("</td>");
			sb.Append("<td style='FONT-SIZE:9pt' colspan=2>");
			sb.Append("&nbsp;");
			sb.Append("</td>");
			sb.Append("</tr>");
			sb.Append("</table>");
			sb.Append("</td>");


		}

		void Footer_TD(StringBuilder sb)
		{
			sb.Append("<td colspan=2>");
			sb.Append("<table>");
			sb.Append("<tr>");
			sb.Append("<td width='20' style='PADDING-TOP:150px;' valign='bottom'>");
			sb.Append("&lt;&lt;");
			sb.Append("</td>");
			sb.Append("<td style='WIDTH:50px;BORDER-BOTTOM:black 1px solid'>&nbsp;</td>");
			sb.Append("<td width='20' valign='bottom'>");
			sb.Append("&gt;&gt;");
			sb.Append("</td>");
			sb.Append("<td style='WIDTH:150px;BORDER-BOTTOM:black 1px solid'>&nbsp;</td>");
			sb.Append("<td width='20' valign='bottom'>");
			sb.Append("200");
			sb.Append("</td>");
			sb.Append("<td style='WIDTH:20px;BORDER-BOTTOM:black 1px solid'>&nbsp;</td>");
			sb.Append("<td valign='bottom'>");
			sb.Append("г.");
			sb.Append("</td>");
			sb.Append("<td width='50'>");
			sb.Append("&nbsp;");
			sb.Append("</td>");
			sb.Append("<td style='WIDTH:100px;BORDER-BOTTOM:black 1px solid'>&nbsp;</td>");
			sb.Append("<td width='50'>");
			sb.Append("&nbsp;");
			sb.Append("</td>");
			sb.Append("<td style='WIDTH:150px;BORDER-BOTTOM:black 1px solid'>&nbsp;</td>");
			sb.Append("</tr>");
			sb.Append("<tr>");
			sb.Append("<td style='FONT-SIZE:9pt' colspan=3>");
			sb.Append("&nbsp;");
			sb.Append("</td>");
			sb.Append("<td align=center style='FONT-SIZE:9pt'>");
			sb.Append("(Дата написания)");
			sb.Append("</td>");
			sb.Append("<td style='FONT-SIZE:9pt' colspan=4>");
			sb.Append("&nbsp;");
			sb.Append("</td>");
			sb.Append("<td align=center style='FONT-SIZE:9pt'>");
			sb.Append("(Подпись)");
			sb.Append("</td>");
			sb.Append("<td style='FONT-SIZE:9pt'>");
			sb.Append("&nbsp;");
			sb.Append("</td>");
			sb.Append("<td align=center style='FONT-SIZE:9pt'>");
			sb.Append("(ФИО)");
			sb.Append("</td>");
			sb.Append("</tr>");
			sb.Append("</table>");
			sb.Append("</td>");
		}

		void FooterFull_TD(StringBuilder sb)
		{
			sb.Append("<td colspan=2>");
			sb.Append("<table>");
			sb.Append("<tr>");
			sb.Append("<td width='20' style='PADDING-TOP:150px;' valign='bottom'>");
			sb.Append("&lt;&lt;");
			sb.Append("</td>");
			sb.Append("<td valign='bottom'align=center style='WIDTH:50px;BORDER-BOTTOM:black 1px solid'>");
			sb.Append(Date.ToString("dd"));
			sb.Append("</td>");
			sb.Append("<td width='20' valign='bottom'>");
			sb.Append("&gt;&gt;");
			sb.Append("</td>");
			sb.Append("<td valign='bottom' align=center style='WIDTH:150px;BORDER-BOTTOM:black 1px solid'>");
			sb.Append(Kesco.Lib.Web.DataObjectModel.Env.MonthRP[Date.Month-1]);
			sb.Append("</td>");
			sb.Append("<td width='20' align=center valign='bottom'>");
			sb.Append(Date.Year);
			sb.Append("</td>");
			sb.Append("<td valign='bottom'>");
			sb.Append("г.");
			sb.Append("</td>");
			sb.Append("<td width='50'>");
			sb.Append("&nbsp;");
			sb.Append("</td>");
			sb.Append("<td style='WIDTH:100px;BORDER-BOTTOM:black 1px solid'>&nbsp;</td>");
			sb.Append("<td width='50'>");
			sb.Append("&nbsp;");
			sb.Append("</td>");
			sb.Append("<td align='center' valign='bottom' style='WIDTH:150px;BORDER-BOTTOM:black 1px solid'>");
			if (_OrganizationEmployee.Length>0&&!OrganizationEmployee.Unavailable)
			{
                sb.Append(OrganizationEmployee.UserName(IsRusLocal));

			}
			else sb.Append("&nbsp;");


			sb.Append("</td>");
			sb.Append("</tr>");
			sb.Append("<tr>");
			sb.Append("<td style='FONT-SIZE:9pt' colspan=3>");
			sb.Append("&nbsp;");
			sb.Append("</td>");
			sb.Append("<td align=center style='FONT-SIZE:9pt'>");
			sb.Append("(Дата написания)");
			sb.Append("</td>");
			sb.Append("<td style='FONT-SIZE:7pt' colspan=3>");
			sb.Append("&nbsp;");
			sb.Append("</td>");
			sb.Append("<td align=center style='FONT-SIZE:9pt'>");
			sb.Append("(Подпись)");
			sb.Append("</td>");
			sb.Append("<td style='FONT-SIZE:9pt'>");
			sb.Append("&nbsp;");
			sb.Append("</td>");
			sb.Append("<td align=center style='FONT-SIZE:9pt'>");
			sb.Append("(ФИО)");
			sb.Append("</td>");
			sb.Append("</tr>");
			sb.Append("</table>");
			sb.Append("</td>");
		}


		void BarCode_TD(StringBuilder sb)
		{
			sb.Append("<td colspan=2 style='PADDING-TOP: 50px;' align='right'>");
			sb.Append("<img border=0 src='barcode.ashx?id="+_ID+"'>");
			sb.Append("<span style='WIDTH:25px'>&nbsp;</span>");
			sb.Append("</td>");
		}

		#endregion

		//Работник
		public Kesco.Lib.Web.DocTypes.Field   OrganizationEmployeeField			{get{return new Kesco.Lib.Web.DocTypes.Field("10024");}}
		public string _OrganizationEmployee	{get{return GetPropData(OrganizationEmployeeField);}		set{SetProp(OrganizationEmployeeField,value);}}
		public Kesco.Lib.Web.Corporate.Employee OrganizationEmployee	{get{ return _OrganizationEmployee.Length==0?null:new Kesco.Lib.Web.Corporate.Employee(_OrganizationEmployee);}}

		//Организация
		public Kesco.Lib.Web.DocTypes.Field   OrganizationField			{get{return new Kesco.Lib.Web.DocTypes.Field("10025");}}
		public string _Organization	{get{return GetPropData(OrganizationField);}		set{SetProp(OrganizationField,value);}}
		public V2.Person Organization	{get{ return _Organization.Length==0?null:new V2.Person(_Organization);}}

		//Руководитель
		public Kesco.Lib.Web.DocTypes.Field   HeadField			{get{return new Kesco.Lib.Web.DocTypes.Field("10026");}}
		public string _Head	{get{return GetPropData(HeadField);}		set{SetProp(HeadField,value);}}
		public V2.Person Head	{get{ return _Head.Length==0?null:new V2.Person(_Head);}}

		//Вид отпуска
		public Kesco.Lib.Web.DocTypes.Field   KindHolidayField			{get{return new Kesco.Lib.Web.DocTypes.Field("10027");}}
		public string _KindHoliday	{get{return GetPropData(KindHolidayField);}		set{SetProp(KindHolidayField,value);}}
		public V2.Corporate.KindOfHoliday KindHoliday	{get{ return _KindHoliday.Length==0?null:new V2.Corporate.KindOfHoliday(_KindHoliday);}}

		//Дата начала отпуска
		public Kesco.Lib.Web.DocTypes.Field   DateBeginField			{get{return new Kesco.Lib.Web.DocTypes.Field("10028");}}
		public string _DateBegin	{get{return GetPropData(DateBeginField);}		set{SetProp(DateBeginField,value);}}
		public DateTime DateBegin	{get{ return _DateBegin.Length==0?DateTime.Today:  Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateBegin);}}

		//Дата окончания отпуска
		public Kesco.Lib.Web.DocTypes.Field   DateExitField			{get{return new Kesco.Lib.Web.DocTypes.Field("10029");}}
		public string _DateExit	{get{return GetPropData(DateExitField);}		set{SetProp(DateExitField,value);}}
		public DateTime DateExit	{get{ return _DateExit.Length==0?DateTime.Today:  Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateExit);}}

		//Начальная дата отработанного периода
		public Kesco.Lib.Web.DocTypes.Field   StartPeriodField			{get{return new Kesco.Lib.Web.DocTypes.Field("10030");}}
		public string _StartPeriod	{get{return GetPropData(StartPeriodField);}		set{SetProp(StartPeriodField,value);}}
		public DateTime StartPeriod	{get{ return _StartPeriod.Length==0?DateTime.Today:  Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_StartPeriod);}}

		//Конечная дата отработанного периода
		public Kesco.Lib.Web.DocTypes.Field   EndPeriodField			{get{return new Kesco.Lib.Web.DocTypes.Field("10031");}}
		public string _EndPeriod	{get{return GetPropData(EndPeriodField);}		set{SetProp(EndPeriodField,value);}}
		public DateTime EndPeriod	{get{ return _EndPeriod.Length==0?DateTime.Today:  Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_EndPeriod);}}

		public VacationOrder(string id):base(id)
		{
		}
	}
}
