using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using System.Xml;
using System.IO;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Kesco.Lib.Web.DataObjectModel.Web.Handlers
{
	public class Export1SDictPage : V3.Page
	{
		protected V3.List filter;

		private XmlDocument xmlDoc = new XmlDocument();


		public static string GetReference(int id, int dirou)
		{
			return GetReference(id, dirou, 0);
		}


		public static string GetReference(int id, int dirou, int dir1s)
		{
			return string.Format("?_rc=export1sdict&id={0}&dirou={1}&dir1s={2}", id, dirou, dir1s);
		}


		private int dirOU;

		private int id
		{
			get { return GetQueryStringIntParameter("id"); }
		}

		private int DirOU
		{
			get { return GetQueryStringIntParameter("DirOU"); }
		}

		private string Dir1S
		{
			get
			{
				string dir1S = null;
				GetQueryStringParameter("Dir1S", ref dir1S);
				return dir1S == "" ? "" : dir1S;
			}
		}

		private int PersonId
		{
			get { return GetQueryStringIntParameter("PersonId"); }
		}


		public override void RenderTitle(TextWriter w)
		{
			w.Write("Экспорт справочников в 1C...");
		}


		protected override void Render(System.Web.UI.HtmlTextWriter w)
		{
			base.Render2(w);
			w.Write("<LINK href=\"/STYLES/styles.css\" type=text/css rel=stylesheet >");
		}


		public override void RenderBody(TextWriter w)
		{
			dirOU = DirOU;
			bool ret = true;

			RenderMenu(w);

			ret = RenderHeader(w);
			if (!ret) return;

			ret = RenderFilter(w);
			if (!ret) return;

			w.Write("<div id=\"divData\">");
			RenderTable(w);
			w.Write("</div>");
		}


		protected override void V3_Init()
		{
			base.V3_Init();

			filter = new V3.List();
			filter.Width = new Unit("200px");
			filter.ID = "filter";
			filter.Page = this;
			filter.V3EV_Changed += new V3.ChangedEventHandler(filter_V3EV_Changed);
			v3Controls.Add(filter.ID, filter);
			if (!postRequest)
			{
				JS.Write("window.focus();");
				XmlElement root = xmlDoc.CreateElement("root");
				xmlDoc.AppendChild(root);
			}
		}


		protected override void V3_LoadState()
		{
			base.V3_LoadState();
			xmlDoc.LoadXml(El.GetAttribute("nabor"));
		}


		protected override void V3_SaveState()
		{
			base.V3_SaveState();
			El.SetAttribute("nabor", xmlDoc.OuterXml);
		}


		protected override void V3_ProcessClientCommand(string name)
		{
			switch (name)
			{
				case "Save1S":
					Save1S();
					break;
				case "PreSave1S":
					PreSave1S();
					break;
				case "Nabor":
					SaveNabor(ElCmd.GetAttribute("arg0"),
							   ElCmd.GetAttribute("arg1"),
							   ElCmd.GetAttribute("arg2"),
							   ElCmd.GetAttribute("arg3"),
							   ElCmd.GetAttribute("arg4"),
							   ElCmd.GetAttribute("arg5"),
							   ElCmd.GetAttribute("arg6"));
					break;
				default:
					base.V3_ProcessClientCommand(name);
					break;
			}

		}


		private void Save1S()
		{
			XmlElement root = (XmlElement)xmlDoc.SelectSingleNode("root");
			XmlElement elm;

			string _buhId = "";
			string _type = "";

			foreach (XmlNode node in root.ChildNodes)
			{
				elm = (XmlElement)node;
				_buhId = elm.GetAttribute("idBuh");
				_type = elm.GetAttribute("type1S");

				if (_buhId.Length == 0 || _type.Length == 0) continue;

				switch ((V2.Buh.Справочники1С)int.Parse(elm.GetAttribute("idDir1S")))
				{
					case V2.Buh.Справочники1С.КлассификаторСтранМира: Kesco.Lib.Web.DataObjectModel.Env._1s.Sync_Справочник_КлассификаторСтранМира(int.Parse(_buhId), id); break;//страны мира

					case V2.Buh.Справочники1С.БанковскиеСчета: Kesco.Lib.Web.DataObjectModel.Env._1s.Sync_Справочник_БанковскиеСчета(int.Parse(_buhId), id); break;//банковские счета
					case V2.Buh.Справочники1С.Склады: Kesco.Lib.Web.DataObjectModel.Env._1s.Sync_Справочник_Склады(int.Parse(_buhId), id); break;//склады
					case V2.Buh.Справочники1С.СкладыКомпании: Kesco.Lib.Web.DataObjectModel.Env._1s.Sync_Справочник_СкладыКомпании(int.Parse(_buhId), id); break;//склады компании
					case V2.Buh.Справочники1С.Номенклатура: Kesco.Lib.Web.DataObjectModel.Env._1s.Sync_Справочник_Номенклатура(int.Parse(_buhId), id, _type.Equals("1")); break;//номенклатура

					case V2.Buh.Справочники1С.СтатьиЗатрат: Kesco.Lib.Web.DataObjectModel.Env._1s.Sync_Справочник_СтатьиЗатрат(int.Parse(_buhId), id); break;//статьи затрат

					case V2.Buh.Справочники1С.Банки: Kesco.Lib.Web.DataObjectModel.Env._1s.Sync_Справочник_Банки(int.Parse(_buhId), id); break;//банки
					case V2.Buh.Справочники1С.Контрагенты: Kesco.Lib.Web.DataObjectModel.Env._1s.Sync_Справочник_Контрагенты(int.Parse(_buhId), id, _type.Equals("1")); break;//контрагенты
					case V2.Buh.Справочники1С.ФизическиеЛица: Kesco.Lib.Web.DataObjectModel.Env._1s.Sync_Справочник_ФизическиеЛица(int.Parse(_buhId), id); break;//физические лица
					case V2.Buh.Справочники1С.Валюты: Kesco.Lib.Web.DataObjectModel.Env._1s.Sync_Справочник_Валюты(int.Parse(_buhId), id); break;//физические лица
					case V2.Buh.Справочники1С.ДоговорыВзаиморасчетов: if (PersonId == 0) V3CS_Alert("Не указан контрагент!"); else Kesco.Lib.Web.DataObjectModel.Env._1s.Sync_Справочник_ДоговорыВзаиморасчетов(int.Parse(_buhId), PersonId, id); break;//договора общепит
					case V2.Buh.Справочники1С.ДоговорыКонтрагентов: if (PersonId == 0) V3CS_Alert("Не указан контрагент!"); Kesco.Lib.Web.DataObjectModel.Env._1s.Sync_Справочник_ДоговорыКонтрагентов(int.Parse(_buhId), PersonId, id); break;//договора бух
				}
			}

			dirOU = DirOU;
			try
			{
				//dir1S = int.Parse( filter.Value );
			}
			catch (Exception)
			{
				//dir1S = 0;
				filter.Value = "0";

			}
			Refresh("divData", new V3.RenderDelegate(RenderTable));

		}


		private void PreSave1S()
		{
			XmlElement root = (XmlElement)xmlDoc.SelectSingleNode("root");

			if (!root.HasChildNodes)
			{
				V3CS_Alert("Нет данных для сохранения");
				return;
			}

			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			System.Text.StringBuilder sbNew = new System.Text.StringBuilder();
			System.Text.StringBuilder sbUpd = new System.Text.StringBuilder();

			XmlElement elm;
			foreach (XmlNode node in root.ChildNodes)
			{
				elm = (XmlElement)node;
				if (elm.GetAttribute("cmdName").Equals("0")) sbNew.Append("\t\t\n" + elm.GetAttribute("buhName") + " в справочник '" + elm.GetAttribute("dir1SName") + "'");
				else if (elm.GetAttribute("cmdName").Equals("1")) sbUpd.Append("\t\t\n" + elm.GetAttribute("buhName") + " в справочнике '" + elm.GetAttribute("dir1SName") + "'");
			}

			if (sbNew.Length + sbUpd.Length == 0)
			{
				V3CS_Alert("Нет данных для сохранения");
				return;
			}
			System.IO.StringWriter w = new System.IO.StringWriter();
			GetName(w, false);

			sb.Append(w.ToString());

			if (sbNew.Length > 0)
			{
				sb.Append("\n\n - будет добавлен(о) в справочники для использования в бухгалтерском учёте организаций:");
				sb.Append(sbNew.ToString());
			}
			if (sbUpd.Length > 0)
			{
				sb.Append("\n\n - будут обновлены данные в справочниках в бухгалтерском учёте организаций:");
				sb.Append(sbUpd.ToString());
			}

			sb.Append("\n\nВнимание:\nДанная операция не сможет быть отменена в дальнейшем.\n\nПодтвердите правильность выполняемых действий!");

			//V3CS_Alert(xmlDoc.OuterXml);
			JS.Write("if (confirm({0})) doSrvCmdAsync(\"Save1S\");", AddJSArg(sb.ToString()));
		}


		private void SaveNabor(string _idBuh, string _buhName, string _idDir1S, string _dir1SName, string _type1S, string _cmdName, string _checked)
		{
			string pat = string.Format("root/row[@idBuh='{0}' and @idDir1S='{1}' and @type1S='{2}']", _idBuh, _idDir1S, _type1S);

			XmlElement dEl = (XmlElement)xmlDoc.SelectSingleNode(pat);
			if (dEl != null)
			{
				dEl.RemoveAll();
				return;
			}

			XmlElement root = (XmlElement)xmlDoc.SelectSingleNode("root");

			XmlElement el;

			el = xmlDoc.CreateElement("row");
			el.SetAttribute("idBuh", _idBuh);
			el.SetAttribute("buhName", _buhName);

			el.SetAttribute("idDir1S", _idDir1S);
			el.SetAttribute("dir1SName", _dir1SName);
			el.SetAttribute("type1S", _type1S);
			el.SetAttribute("cmdName", _cmdName);

			root.AppendChild(el);
		}


		private void ClearNabor()
		{
			XmlElement root = (XmlElement)xmlDoc.SelectSingleNode("root");
			root.RemoveAll();
		}


		private void RenderMenu(TextWriter w)
		{
			w.Write("<table cellSpacing=\"0\" cellPadding=\"0\" width=\"100%\" runat=server id=\"tblMenu\">");
			w.Write("<tbody>");
			w.Write("<tr class=menu>");
			w.Write("<td width=\"200\" height=\"26\" id=\"bSave\">");
			w.Write("<A class=\"unSelectedButton\"  onmouseover=\"this.style.cursor ='hand';this.className ='selectedButton'\"");
			w.Write("onmouseout=\"this.className ='unSelectedButton'\" onclick=\"doSrvCmd('PreSave1S');\">&nbsp;<IMG src=\"/styles/ok.gif\" align=\"absMiddle\">&nbsp;Добавить и обновить данные</A>");
			w.Write("</td>");
			w.Write("<td width=\"80\" height=\"26\" id=\"bCancel\">");
			w.Write("<A class=\"unSelectedButton\"  onmouseover=\"this.style.cursor ='hand';this.className ='selectedButton'\"");
			w.Write("onmouseout=\"this.className ='unSelectedButton'\" onclick=\"window.opener=this; window.close();\">&nbsp;<IMG src=\"/styles/cancel.gif\" align=\"absMiddle\">&nbsp;Закрыть</A>");
			w.Write("</td>");
			w.Write("<td>&nbsp;</td>");
			w.Write("</tr>");
			w.Write("</tbody>");
			w.Write("</table>");
		}


		private bool RenderHeader(TextWriter w)
		{
			if (id == 0)
			{
				w.WriteLine("<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>Не указан код элемента справочника ОУ!</font>");
				return false;
			}
			if (dirOU == 0)
			{
				w.WriteLine("<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>Не указан вид справочника ОУ!</font>");
				return false;
			}
			V2.Buh.DirOU DOU = new V2.Buh.DirOU(dirOU.ToString());
			if (DOU.Unavailable)
			{
				w.WriteLine("<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>Спраовочник ОУ не определен!</font>");
				return false;
			}

			bool ret = GetName(w, true);
			if (!ret) return false;
			w.Write("<br>");
			w.Write("используется в справочниках в бухгалтерском учёте следующих организаций:");

			return true;
		}


		private bool GetName(TextWriter w, bool bigName)
		{
			V2.Buh.DirOU DOU = new V2.Buh.DirOU(DirOU.ToString());
			switch ((V2.Buh.СправочникиОУ)DirOU)
			{
				case V2.Buh.СправочникиОУ.Лица:
					V2.Person p = new V2.Person(id.ToString());
					if (p.Unavailable)
					{
						w.WriteLine("<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>Лицо #{0} не доступно!</font>", id);
						return false;
					}
					if (bigName)
						w.Write((p._Type.Equals("1") ? "Юридическое" : "Физическое") + " лицо: <b>" + p._Name + "</b>");
					else
						w.Write((p._Type.Equals("1") ? "Юридическое" : "Физическое") + " лицо: " + p._Name);
					break;
				case V2.Buh.СправочникиОУ.Склады:
					V2.Persons.Sklad2 s = new V2.Persons.Sklad2(id.ToString());
					if (s.Unavailable)
					{
						w.WriteLine("<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>Склад #{0} не доступен!</font>", id);
						return false;
					}
					if (bigName)
						w.Write(s.Type._Name + ": <b>" + s.Name + "</b>");
					else
						w.Write(s.Type._Name + ": " + s.Name);
					break;
				case V2.Buh.СправочникиОУ.Ресурсы:
					V2.Resources.Resource r = new V2.Resources.Resource(id.ToString());
					if (r.Unavailable)
					{
						w.WriteLine("<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>Ресурс #{0} не доступен!</font>", id);
						return false;
					}
					if (bigName)
						w.Write("Ресурс: <b>" + r.Name + "</b>");
					else
						w.Write("Ресурс: " + r.Name);
					break;
				case V2.Buh.СправочникиОУ.СтатьиЗатрат:
					V2.expenseItems.ExpenseItem ei = new V2.expenseItems.ExpenseItem(id.ToString());
					if (ei.Unavailable)
					{
						w.WriteLine("<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>Статья затрат #{0} не доступна!</font>", id);
						return false;
					}
					if (bigName)
						w.Write("Статья затрат: <b>" + ei.Name + "</b>");
					else
						w.Write("Статья затрат: " + ei.Name);
					break;
				case V2.Buh.СправочникиОУ.СтраныМира:
					V2.Corporate.Area area = new V2.Corporate.Area(id.ToString());
					if (area.Unavailable)
					{
						w.WriteLine("<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>Территория #{0} не доступна!</font>", id);
						return false;
					}
					if (bigName)
						w.Write("Страна: <b>" + area.Name + "</b>");
					else
						w.Write("Страна: " + area.Name);
					break;
				case V2.Buh.СправочникиОУ.Договора:
					if (PersonId == 0)
					{
						w.WriteLine("<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>В строке запроса отсутствует код контрагента!</font>", id);
						return false;
					}
					V2.Docs.Doc d = new V2.Docs.Doc(id.ToString());
					if (d.Unavailable)
					{
						w.WriteLine("<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>Документ #{0} не доступен!</font>", id);
						return false;
					}
					V2.Person k = new V2.Person(PersonId.ToString());
					if (k.Unavailable)
					{
						w.WriteLine("<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>Контрагент #{0} не доступен!</font>", PersonId);
						return false;
					}
					if (bigName)
					{
						w.Write("Контрагент: <b>" + k._Name + "</b><br>");
						w.Write("<b>" + d.FullName + "</b>");
					}
					else
					{
						w.Write("Контрагент: " + k._Name + "<br>");
						w.Write(d.FullName);
					}
					break;
				default:
					w.WriteLine("<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>Интерфейс переноса для справочника ОУ:\"{0}\" не реализован!</font>", DOU._Name);
					return false;
			}

			return true;
		}


		private bool RenderFilter(TextWriter w)
		{
			DataTable dt = new DataTable();

			try
			{
				FilterDataBind(dt);
			}
			catch (Exception ex)
			{
				Kesco.Lib.Log.Logger.WriteEx(ex);

				w.WriteLine("<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>{0}</font>", ex.Message);

				if (ex.InnerException != null && !(ex.InnerException is SqlException)) return false;
			}

			w.Write("<br><br><table cellpadding=\"0\" cellspacing=\"0\">");
			w.Write("<tr>");
			w.Write("<td nowrap>Установить фильтр по справочникам 1С:</td>");
			w.Write("<td>");
			filter.Render(w);
			w.Write("</td>");
			w.Write("</tr>");
			w.Write("</table>");
			return true;
		}


		private void FilterDataBind(DataTable dt)
		{
			filter.Items.Clear();
			SqlCommand cmd;

			if (!String.IsNullOrEmpty(Dir1S))
				cmd = new SqlCommand(String.Format(@"SELECT КодТипа1С, Вид FROM Типы1С WHERE Вид<>'Организации' AND Вид NOT IN('Организации','НомераГТД','Процессинги') AND КодСправочникаОУ=@DirOU AND (КодТипа1С IN ({0}) OR '{0}' = '') ORDER BY Вид", Dir1S.Trim()));
			else
				cmd = new SqlCommand(String.Format(@"SELECT КодТипа1С, Вид FROM Типы1С WHERE Вид<>'Организации' AND Вид NOT IN('Организации','НомераГТД','Процессинги') AND КодСправочникаОУ=@DirOU ORDER BY Вид"));
			cmd.Parameters.Add("@DirOU", dirOU);
			Env.Buh.Find(cmd, dt);

			if (dt.Rows.Count == 1)
			{
				filter.Items.Add(dt.Rows[0]["КодТипа1С"].ToString(), dt.Rows[0]["Вид"].ToString());
				filter.Value = filter.Items.AllKeys[0];
			}
			else
			{
				filter.Items.Add("0", "<показывать все>");
				for (int i = 0; i < dt.Rows.Count; i++)
					filter.Items.Add(dt.Rows[i]["КодТипа1С"].ToString(), dt.Rows[i]["Вид"].ToString());
			}
		}

		private void RenderTable(TextWriter w)
		{
			ClearNabor();

			DataTable dt = new DataTable("LIST");
			DataView dv = new DataView();

			try
			{
				SqlCommand cmd = new SqlCommand("sp_1s_СписокЭкспортировано");
				cmd.CommandType = CommandType.StoredProcedure;
				cmd.Parameters.Add("@КодСправочникаОУ", dirOU);
				cmd.Parameters.Add("@Код", id);
				cmd.Parameters.Add("@КодСправочника1С", filter.Value == "0" || String.IsNullOrEmpty(filter.Value) ? System.DBNull.Value : (object)filter.Value);
				Env.Buh.Find(cmd, dt);

				dv.Table = dt;
				string _sql = "Вид NOT IN('Организации','НомераГТД','Процессинги')";

				if (!String.IsNullOrEmpty(Dir1S))
					_sql += String.Format("AND КодТипа1с IN ({0})", Dir1S);

				if (((V2.Buh.СправочникиОУ)DirOU).Equals(V2.Buh.СправочникиОУ.Договора))
				{
					_sql += " AND КодЛица<>" + PersonId;
					V2.Docs.Doc d = new V2.Docs.Doc(id.ToString());
					if (!d.Unavailable)
					{
						_sql += " AND КодЛица IN(" + d._Persons + ")";
					}
				}
				dv.RowFilter = _sql;
				dv.Sort = "Cnt DESC,Бухгалтерия";

				RenderTableContent(w, dv);
			}
			catch (Exception ex)
			{
				Kesco.Lib.Log.Logger.WriteEx(ex);

				w.WriteLine("<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>{0}</font>", ex.Message);
			}
			FilterDataBind(new DataTable());
		}


		private void RenderTableContent(TextWriter w, DataView dv)
		{
			if (dv.Count == 0)
			{
				w.WriteLine("<br><img src=\"/styles/ErrorHand.gif\" border=0><font color=red>Отсутствуют бухгалтерии, подходящие для экспорта!</font>", id);
				return;
			}
			w.Write("<br><table cellpadding=\"0\" cellspacing=\"0\" border=0 style=\"BACKGROUND-COLOR:white;\">");

			w.Write("<tr class=\"gridHeader gridFirstRow gridRow\">");
			w.Write("<td class=\"gridFirstCell gridCell\">&nbsp;</td>");
			w.Write("<td class=\"gridCell\">Бухгалтерия</td>");
			if (String.IsNullOrEmpty(Dir1S)) w.Write("<td class=\"gridCell\">Справочник 1С</td>");
			w.Write("<td class=\"gridCell\">Добавить</td>");
			w.Write("<td class=\"gridCell\">Обновить</td>");
			w.Write("</tr>");

			for (int i = 0; i < dv.Count; i++)
			{
				w.Write("<tr class=\"gridRow\">");
				w.Write("<td class=\"gridFirstCell gridCell\" align=\"center\">");
				w.Write("<img border=0 src=\"/styles/{0}.gif\">", dv[i]["Тип"].Equals(1) ? "1smr" : "1s");
				w.Write("</td>");
				w.Write("<td class=\"gridCell\">");
				w.Write(dv[i]["Бухгалтерия"]);
				w.Write("</td>");
				if (String.IsNullOrEmpty(Dir1S))
				{
					w.Write("<td class=\"gridCell\">");
					w.Write(dv[i]["Вид"]);
					w.Write("</td>");
				}
				w.Write("<td class=\"gridCell\" align=\"center\">");
				w.Write("<input onclick=\"doSrvCmd('Nabor','{0}','{1}','{2}','{3}','{4}','0', this.checked);\" type=\"checkbox\" {5} {6}>",
						 dv[i]["КодЛица"],
						 dv[i]["Бухгалтерия"],
						 dv[i]["КодТипа1С"],
						 dv[i]["Вид"],
						 dv[i]["Тип"],
						 dv[i]["Cnt"].Equals(1) ? "checked" : "",
						 dv[i]["Cnt"].Equals(1) ? "disabled" : "");
				w.Write("</td>");
				w.Write("<td class=\"gridCell\" align=\"center\">");
				w.Write("<input onclick=\"doSrvCmd('Nabor','{0}','{1}','{2}','{3}','{4}','1', this.checked);\" type=\"checkbox\" {5}>",
						 dv[i]["КодЛица"],
						 dv[i]["Бухгалтерия"],
						 dv[i]["КодТипа1С"],
						 dv[i]["Вид"],
						 dv[i]["Тип"],
						 dv[i]["Cnt"].Equals(1) ? "" : "disabled");
				w.Write("</td>");
				w.Write("</tr>");
			}

			w.Write("</table>");
		}


		private void filter_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			dirOU = DirOU;

			Refresh("divData", new V3.RenderDelegate(RenderTable));
		}
	}
}