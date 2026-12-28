using System;
using System.Data;
using System.Data.SqlClient;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
using System.Text;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs
{
	public class Holiday: Doc
	{
		public DataTable GetCalDays()
		{
			DataTable dt=new DataTable();
			SqlCommand cmd = new SqlCommand( "SELECT dbo.fn_РабочиеДни(@ДатаОт,@ДатаДо, @КодТерритории) РД, DATEDIFF(d, @ДатаОт, @ДатаДо) КД" );
			cmd.Parameters.AddWithValue("@ДатаОт", DateBegin);
			cmd.Parameters.AddWithValue("@ДатаДо", DateExit);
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

SELECT	 @Сотрудник=Я.Сотрудник,
		@ДолжностьСотрудника=МояДолжн.Должность,
		@LСотрудника=МояДолжн.L,
		@RСотрудника=МояДолжн.R,
		@КодСотрудникаРуководителя=Рук.КодСотрудника,
		@КодЛицаРуководителя=Рук.КодЛица,
		@Руководитель=Рук.ФИО,
		@ДолжностьРуководителя=РукДолжн.Должность
FROM		 Сотрудники Я
		INNER JOIN vwДолжности МояДолжн ON Я.КодСотрудника = МояДолжн.КодСотрудника
		INNER JOIN vwДолжности РукДолжн ON МояДолжн.Parent = РукДолжн.КодДолжности
		LEFT OUTER JOIN Сотрудники Рук ON РукДолжн.КодСотрудника = Рук.КодСотрудника
WHERE	 (Я.КодСотрудника = " + _OrganizationEmployee + @") AND (МояДолжн.Совместитель = 0)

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


			sb.Append("<table cellpadding='0' cellspacing='0' style=\"PADDING-TOP:1.5cm;MARGIN-LEFT: 15mm; FONT-SIZE: 10pt; WIDTH: 17cm; FONT-FAMILY: 'Times New Roman'; BORDER-COLLAPSE: collapse;\">");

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
					MainFooter_TD(sb);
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


			sb.Append("<table cellpadding='0' cellspacing='0' style=\"PADDING-TOP:1.5cm;MARGIN-LEFT: 15mm; WIDTH: 17cm; FONT-FAMILY: 'Times New Roman'; BORDER-COLLAPSE: collapse;\">");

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
				MainFooterFull_TD(sb);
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
				sb.Append("<td colspan=2 align='center' style='PADDING-TOP: 70px; FONT-SIZE:14pt;'>");
					sb.Append("<b>ЗАЯВЛЕНИЕ</b>");
				sb.Append("</td>");
		}

		void Body_TD(StringBuilder sb)
		{
			sb.Append("<td colspan=2 style='PADDING-TOP:10px'>");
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
						sb.Append("20");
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
			sb.Append("<td colspan=2 style='PADDING-TOP:10px'>");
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
								sb.Append(_Duration);
								//DataTable dt=GetCalDays();

								//if (_KindHoliday.Equals("3"))
							//		sb.Append(int.Parse(dt.Rows[0]["РД"].ToString())<1?"&nbsp;":dt.Rows[0]["РД"].ToString());
							//	else
							//		sb.Append(int.Parse(dt.Rows[0]["КД"].ToString())<1?"&nbsp;":dt.Rows[0]["КД"].ToString());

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
					sb.Append("<td width='20' style='PADDING-TOP:60px;' valign='bottom'>");
						sb.Append("&lt;&lt;");
					sb.Append("</td>");
					sb.Append("<td style='WIDTH:50px;BORDER-BOTTOM:black 1px solid'>&nbsp;</td>");
					sb.Append("<td width='20' valign='bottom'>");
						sb.Append("&gt;&gt;");
					sb.Append("</td>");
					sb.Append("<td style='WIDTH:150px;BORDER-BOTTOM:black 1px solid'>&nbsp;</td>");
					sb.Append("<td width='20' valign='bottom'>");
						sb.Append("20");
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
						sb.Append("<td width='20' style='PADDING-TOP:60px;' valign='bottom'>");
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


		void MainFooter_TD(StringBuilder sb)
		{
			sb.Append("<td colspan=2>");
			sb.Append("<table width='100%'>");
				sb.Append("<tr>");
					sb.Append("<td style='PADDING-TOP:40px'>");
						sb.Append("<table width='100%'>");
							sb.Append("<tr>");
								sb.Append("<td style='FONT-SIZE:14pt;'>СОГЛАСОВАНО:</td>");
							sb.Append("</tr>");
							sb.Append("<tr>");
								sb.Append("<td style='BORDER-BOTTOM:black 1px solid'>&nbsp;</td>");
							sb.Append("</tr>");
							sb.Append("<tr>");
								sb.Append("<td align=center style='FONT-SIZE:7pt'>");
									sb.Append("(Наименование должности руководителя отдела, где работает сотрудник)");
								sb.Append("</td>");
							sb.Append("</tr>");
						sb.Append("</table>");
						sb.Append("<table width='100%'>");
							sb.Append("<tr>");
								sb.Append("<td style='PADDING-BOTTOM:25px;WIDTH:40%;BORDER-BOTTOM:black 1px solid'>&nbsp;</td>");
								sb.Append("<td style='PADDING-BOTTOM:25px;WIDTH:10%'>&nbsp;</td>");
								sb.Append("<td style='PADDING-BOTTOM:25px;WIDTH:50%;BORDER-BOTTOM:black 1px solid'>&nbsp;</td>");
							sb.Append("</tr>");
							sb.Append("<tr>");
								sb.Append("<td align=center style='FONT-SIZE:7pt'>");
									sb.Append("(Подпись)");
								sb.Append("</td>");
								sb.Append("<td align=center style='FONT-SIZE:7pt'>");
									sb.Append("&nbsp;");
								sb.Append("</td>");
								sb.Append("<td align=center style='FONT-SIZE:7pt'>");
									sb.Append("(ФИО)");
								sb.Append("</td>");
							sb.Append("</tr>");
							sb.Append("<tr>");
								sb.Append("<td colspan=3>");
									sb.Append("_____._____.20__г.");
								sb.Append("</td>");
							sb.Append("</tr>");
							sb.Append("<tr>");
								sb.Append("<td align=center style='FONT-SIZE:7pt'>");
									sb.Append("(Дата)");
								sb.Append("</td>");
								sb.Append("<td colspan=2 align=center style='FONT-SIZE:7pt'>");
									sb.Append("&nbsp;");
								sb.Append("</td>");
							sb.Append("</tr>");
						sb.Append("</table>");
					sb.Append("</td>");
					sb.Append("<td width='50%'>&nbsp;</td>");
				sb.Append("</tr>");
			sb.Append("</table>");
			sb.Append("</td>");
		}

		void MainFooterFull_TD(StringBuilder sb)
		{
			DataTable dt=GetPostSupervisor();
			string _postS="&nbsp;";
			string _fioS="&nbsp;";
			if (dt.Rows.Count>0&&!_Head.Equals(dt.Rows[0]["КодЛица"].ToString()))
			{
				_postS=(dt.Rows[0]["ДолжностьРуководителя"].Equals(System.DBNull.Value)||dt.Rows[0]["ДолжностьРуководителя"].Equals(""))?_postS:dt.Rows[0]["ДолжностьРуководителя"].ToString();
				_fioS=(dt.Rows[0]["Руководитель"].Equals(System.DBNull.Value)||dt.Rows[0]["Руководитель"].Equals(""))?_fioS:dt.Rows[0]["Руководитель"].ToString();

			}
			sb.Append("<td colspan=2>");
				sb.Append("<table width='100%'>");
					sb.Append("<tr>");
						sb.Append("<td style='PADDING-TOP:40px'>");
							sb.Append("<table width='100%'>");
								sb.Append("<tr>");
									sb.Append("<td style='FONT-SIZE:12pt;'>СОГЛАСОВАНО:</td>");
								sb.Append("</tr>");
								sb.Append("<tr>");
									sb.Append("<td align='center' style='BORDER-BOTTOM:black 1px solid'>");
										sb.Append(_postS);
									sb.Append("</td>");
								sb.Append("</tr>");
								sb.Append("<tr>");
									sb.Append("<td align=center style='FONT-SIZE:7pt'>");
									sb.Append("(Наименование должности руководителя отдела, где работает сотрудник)");
									sb.Append("</td>");
								sb.Append("</tr>");
							sb.Append("</table>");
						sb.Append("<table width='100%'>");
								sb.Append("<tr>");
									sb.Append("<td style='PADDING-BOTTOM:25px;WIDTH:40%;BORDER-BOTTOM:black 1px solid'>&nbsp;</td>");
									sb.Append("<td style='PADDING-BOTTOM:25px;WIDTH:10%'>&nbsp;</td>");
									sb.Append("<td align='PADDING-BOTTOM:25px;center' style='WIDTH:50%;BORDER-BOTTOM:black 1px solid'>");
										sb.Append(_fioS);
									sb.Append("</td>");
								sb.Append("</tr>");
								sb.Append("<tr>");
									sb.Append("<td align=center style='FONT-SIZE:7pt'>");
									sb.Append("(Подпись)");
									sb.Append("</td>");
									sb.Append("<td align=center style='FONT-SIZE:7pt'>");
									sb.Append("&nbsp;");
									sb.Append("</td>");
									sb.Append("<td align=center style='FONT-SIZE:7pt'>");
									sb.Append("(ФИО)");
									sb.Append("</td>");
								sb.Append("</tr>");
								sb.Append("<tr>");
									sb.Append("<td colspan=3>");
									sb.Append("_____._____.20__г.");
									sb.Append("</td>");
								sb.Append("</tr>");
								sb.Append("<tr>");
									sb.Append("<td align=center style='FONT-SIZE:7pt'>");
									sb.Append("(Дата)");
									sb.Append("</td>");
									sb.Append("<td colspan=2 align=center style='FONT-SIZE:7pt'>");
									sb.Append("&nbsp;");
									sb.Append("</td>");
								sb.Append("</tr>");
							sb.Append("</table>");
						sb.Append("</td>");
						sb.Append("<td width='50%'>&nbsp;</td>");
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


		public Kesco.Lib.Web.DocTypes.Field   DurationField	{get{return new Kesco.Lib.Web.DocTypes.Field("1442");}}  //продолжительность
		public string _Duration				{get{return GetPropData(DurationField);}		set{SetProp(DurationField,value);}}


		public Kesco.Lib.Web.DocTypes.Field   DateBeginField			{get{return new Kesco.Lib.Web.DocTypes.Field("1278");}}  //Дата начала отпуска
		public string _DateBegin	{get{return GetPropData(DateBeginField);}		set{SetProp(DateBeginField,value);}}
		public DateTime DateBegin	{get{ return _DateBegin.Length==0?DateTime.Today:  Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateBegin);}}


		public Kesco.Lib.Web.DocTypes.Field   DateExitField			{get{return new Kesco.Lib.Web.DocTypes.Field("1279");}}  //Дата выхода на работу
		public string _DateExit	{get{return GetPropData(DateExitField);}		set{SetProp(DateExitField,value);}}
		public DateTime DateExit	{get{ return _DateExit.Length==0?DateTime.Today:  Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateExit);}}


		public string _DateExitForWork				{get{return GetPropData("defw");}		set{SetProp("defw",value);}}
		public DateTime DateExitForWork	{get{ return _DateExitForWork.Length==0?DateTime.Today:  Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateExitForWork);}}

		public Kesco.Lib.Web.DocTypes.Field   OrganizationField			{get{return new Kesco.Lib.Web.DocTypes.Field("1275");}}  //Организация
		public string _Organization	{get{return GetPropData(OrganizationField);}		set{SetProp(OrganizationField,value);}}
		public V2.Person Organization	{get{ return _Organization.Length==0?null:new V2.Person(_Organization);}}


		public Kesco.Lib.Web.DocTypes.Field   HeadField			{get{return new Kesco.Lib.Web.DocTypes.Field("1276");}}  //Руководитель
		public string _Head	{get{return GetPropData(HeadField);}		set{SetProp(HeadField,value);}}
		public V2.Person Head	{get{ return _Head.Length==0?null:new V2.Person(_Head);}}


		public Kesco.Lib.Web.DocTypes.Field   OrganizationEmployeeField			{get{return new Kesco.Lib.Web.DocTypes.Field("1277");}}  //работник
		public string _OrganizationEmployee	{get{return GetPropData(OrganizationEmployeeField);}		set{SetProp(OrganizationEmployeeField,value);}}
		public Kesco.Lib.Web.Corporate.Employee OrganizationEmployee	{get{ return _OrganizationEmployee.Length==0?null:new Kesco.Lib.Web.Corporate.Employee(_OrganizationEmployee);}}


		public Kesco.Lib.Web.DocTypes.Field   PersonEmployeeField			{get{return new Kesco.Lib.Web.DocTypes.Field("1479");}}  //лицо работника
		public string _PersonEmployee	{get{return GetPropData(PersonEmployeeField);}		set{SetProp(PersonEmployeeField,value);}}

		public Kesco.Lib.Web.DocTypes.Field   KindHolidayField			{get{return new Kesco.Lib.Web.DocTypes.Field("1280");}}  //Вид отпуска
		public string _KindHoliday	{get{return GetPropData(KindHolidayField);}		set{SetProp(KindHolidayField,value);}}
		public V2.Corporate.KindOfHoliday KindHoliday	{get{ return _KindHoliday.Length==0?null:new V2.Corporate.KindOfHoliday(_KindHoliday);}}


		public Holiday(string id):base(id)
		{
			_Type = Kesco.Lib.Web.DocTypes.DocType._Holiday;
		}
	}
}