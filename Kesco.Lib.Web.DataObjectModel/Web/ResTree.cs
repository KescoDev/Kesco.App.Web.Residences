using System;
using System.Data;
using System.Text;
using System.Collections;
using System.Collections.Specialized;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.IO;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;

namespace Kesco.Lib.Web.DataObjectModel.Web.V4
{
	/// <summary>
	/// Определяет интерфейс элемента дерева ресурсов
	/// </summary>
	public interface IResourceTreeNode : ITreeNode
	{
		// Возвращет L - значение заданного узла
		int GetLValue();
	}

	/// <summary>
	/// Summary description for Tree.
	/// </summary>
	public class ResTree:Tree
	{
		Hashtable ht = new Hashtable();
		Hashtable allSet = new Hashtable();
		string selectedPerson;
		bool isCriteriaAnd;
		bool isPersonsEnable;

		public string SelectedPerson
		{
			get
			{
				return selectedPerson;
			}
			set
			{
				selectedPerson = value;
			}
		}

		public bool IsCriteriaAnd
		{
			get
			{
				return isCriteriaAnd;
			}
			set
			{
				isCriteriaAnd = value;
			}
		}

		public Hashtable FoundedNodes 
		{
			get
			{
				return ht;
			}
			set
			{
				ht = value;
			}
		}

		public bool IsPersonsEnable
		{
			get
			{
				return isPersonsEnable;
			}
			set
			{
				isPersonsEnable = value;
			}
		}

		public Hashtable AllNodes 
		{
			get
			{
				return allSet;
			}
			set
			{
				allSet = value;
			}
		}

		protected override void OnInit(EventArgs e)
		{
			base.OnInit (e);
			Page.LoadStateFromXml	+= new EventHandler(Page_LoadFromXml);
			Page.SaveStateToXml		+= new EventHandler(Page_SaveStateToXml);
		}

		private void Page_LoadFromXml(object sender, EventArgs e)
		{
			XmlElement el = (XmlElement)Page.El.SelectSingleNode("Ctrl[@id='"+ClientID+"']");
			if(el == null)
				return;
			
			nodes =  Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(el.GetAttribute("nodes"));
			expanded =  Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(el.GetAttribute("expanded"));
			selected =  Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(el.GetAttribute("selected"));
			currentNodeID = el.GetAttribute("current");
			ht=Str2HashT(el.GetAttribute("ht"));
			allSet=Str2HashT(el.GetAttribute("allSet"));
		}

		private void Page_SaveStateToXml(object sender, EventArgs e)
		{
			XmlElement el = (XmlElement)Page.El.SelectSingleNode("Ctrl[@id='"+ClientID+"']");
			if(el == null) 
			{
				el = Page.El.OwnerDocument.CreateElement("Ctrl");
				Page.El.AppendChild(el);
				el.SetAttribute("id", ClientID);
			}
			el.SetAttribute("nodes",  Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(nodes));
			el.SetAttribute("expanded",  Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(expanded));
			el.SetAttribute("selected",  Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(selected));
			el.SetAttribute("current", currentNodeID);
			el.SetAttribute("ht",HashT2Str(ht));
			el.SetAttribute("allSet",HashT2Str(allSet));	
		}

		// дебильный вьюстейт
		private Hashtable Str2HashT(string hashStr)
		{
			Hashtable table = new Hashtable();
			if (hashStr != string.Empty)
			{
				string[] dataArr = hashStr.Split(',');
				for(int i = 0; i < dataArr.Length; i = i + 2)
					if (!table.Contains(dataArr[i]))
						table.Add(dataArr[i], dataArr[i + 1]);
			}

			return table;
		}

		private string HashT2Str(Hashtable table)
		{
			string resStr = string.Empty;
			foreach(string key in table.Keys)
			{
				resStr += (resStr != string.Empty) ? "," : string.Empty;
				resStr += string.Format("{0},{1}", key, table[key]);
			}

			return resStr;
		}

		public void UpdateNode(string nodeID)
		{
			CollapseNode(nodeID);
			ExpandeNode(nodeID);
			expanded.Add(nodeID);
		}

		public void ExpandeNode(string nodeID)
		{
			DataTable dt = GetChildForOrg(nodeID);
			foreach(DataRow row in dt.Rows)
			{
				string _rc = row[0].ToString();
				if (!ht.Contains(_rc))
					ht.Add(_rc, nodesFactory.Create(_rc));
			}
		}

		private DataTable GetChildForOrg(string nodeID)
		{
			DataTable dt = new DataTable();
			StringBuilder sQuery = new StringBuilder();

            sQuery.Append(" SELECT T1.КодРесурса  ");
            sQuery.Append(" FROM Ресурсы T1 (nolock) ");
            sQuery.AppendFormat(" WHERE T1.Parent = {0} ", nodeID);

			if (IsPersonsEnable)
			{
				if (selectedPerson.Length != 0)
				{
                    StringCollection persons = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(selectedPerson);
                    sQuery = new StringBuilder();

                    sQuery.AppendFormat(@"
CREATE TABLE #Tmp (Код int PRIMARY KEY IDENTITY(1,1), КодРесурса int, КодЛица int)
INSERT #Tmp
SELECT Parent.КодРесурса, РесурсыЛица.КодЛица 
					FROM Ресурсы Child (nolock)
							INNER JOIN РесурсыЛица (nolock) ON Child.КодРесурса = РесурсыЛица.КодРесурса AND КодЛица IN({0})
							INNER JOIN Ресурсы Parent (nolock) ON Parent.L <= Child.L AND Parent.R >= Child.R                    
", selectedPerson);

                    //if (nodeID.Length > 0)
                    //    sQuery.AppendFormat(" WHERE Child.Parent = {0}", nodeID);

                    if (!IsCriteriaAnd)
                        sQuery.Append(@" 
SELECT * FROM Ресурсы (nolock) WHERE КодРесурса IN(SELECT КодРесурса FROM #Tmp)");
                    else
                        sQuery.AppendFormat(@" 
SELECT * FROM Ресурсы (nolock) WHERE КодРесурса IN(SELECT КодРесурса FROM #Tmp GROUP BY КодРесурса HAVING COUNT(DISTINCT КодЛица)={0})", persons.Count);

                    sQuery.Append(@"
DROP TABLE #Tmp");

                    //if (!IsCriteriaAnd)
                    //{


                    //    sQuery.Append(" SELECT DISTINCT T2.* FROM Ресурсы T2 INNER JOIN ( ");
                    //    sQuery.Append(" SELECT T0.* ");
                    //    sQuery.Append(" FROM Ресурсы T0 ");
                    //    sQuery.Append(" WHERE EXISTS ( SELECT * FROM РесурсыЛица T1  ");
                    //    sQuery.Append(string.Format(" WHERE T0.КодРесурса = T1.КодРесурса AND T1.КодЛица IN({0}))) T1 ON T2.L <= T1.L AND T2.R >= T1.R ", selectedPerson));
                    //}
                    //else
                    //{
                    //    sQuery.Append("DECLARE @Persons TABLE(PersonID int) ");
                    //    sQuery.Append("DECLARE @Resources TABLE(ResourceID int, PersonID int) ");

                    //    sQuery.Append("INSERT @Persons ");
                    //    sQuery.Append("");
						
                    //    for(int i = 0; i < persons.Count; i++)
                    //    {
                    //        if (i != 0)
                    //            sQuery.Append(" UNION ");

                    //        sQuery.Append(string.Format(" SELECT {0} ", persons[i]));
                    //    }

                    //    sQuery.Append("INSERT @Resources ");
                    //    sQuery.Append("SELECT T2.КодРесурса, Лица.PersonID ");
                    //    sQuery.Append("FROM @Persons Лица  ");
                    //    sQuery.Append("LEFT JOIN [Справочники]..[РесурсыЛица] T1 ON Лица.PersonID = T1.[КодЛица] ");
                    //    sQuery.Append("LEFT JOIN (SELECT * FROM [Справочники]..[Ресурсы] T0 ");
                    //    sQuery.Append(") T2 ON  T2.[КодРесурса] = T1.[КодРесурса] ");

                    //    sQuery.Append("SELECT DISTINCT T3.* FROM Ресурсы T3 INNER JOIN ( "); 
                    //    sQuery.Append("SELECT T0.* "); 
                    //    sQuery.Append("FROM [Справочники]..[Ресурсы] T0 ");
                    //    sQuery.Append("LEFT JOIN @Resources T2 ON T0.КодРесурса = T2.ResourceID ");
                    //    sQuery.Append("WHERE T0.КодРесурса IN (SELECT ResourceID FROM @Resources) ");
                    //    sQuery.Append("GROUP BY T0.[КодРесурса], T0.[РесурсРус], T0.[РесурсЛат], T0.[РесурсRL], T0.[КодЕдиницыИзмерения], T0.[Точность], ");
                    //    sQuery.Append("T0.[СпецНДС], T0.[КодВидаПодакцизногоТовара], T0.Parent, T0.L, T0.R, T0.[Изменил], T0.[Изменено] ");
                    //    sQuery.Append(string.Format(" HAVING COUNT(T2.ResourceID) = {0}", persons.Count));
                    //    sQuery.Append(") T1 ON T3.L <= T1.L AND T3.R >= T1.R ");
                    //}
				}
                else
                    sQuery.Append(" AND NOT EXISTS( SELECT * FROM РесурсыЛица T2 (nolock) WHERE T1.КодРесурса = T2.КодРесурса )");
			}
				
			Kesco.Lib.Web.DataObjectModel.Env.Resources.Find(sQuery.ToString(), dt);

			return dt;
			
		}

		/// <summary>
		/// Выполняет отображение дополнительной информационной таблицы с типами ресурсов
		/// </summary>
		/// <param name="resourceId">Исходный идентификатор ресурса</param>
		protected void ShowResourceLookup(int resourceId, int left, int top)
		{
			Page.JS.Write("nodeLookupDiv.style.display = 'block';");
			Page.JS.Write("nodeLookupDiv.style.top = {0};", top);
			Page.JS.Write("nodeLookupDiv.style.left = {0};", left);
			Page.JS.Write("nodeLookup.innerHTML = '{0}';", BuildResourceTypeTable(resourceId));
		}

		/// <summary>
		/// Производит рендеринг контролла
		/// </summary>
		/// <param name="writer">Исходный Text Writer</param>
		protected override void Render(HtmlTextWriter writer)
		{
			base.Render(writer);
			writer.Write("<div id=\"nodeLookupDiv\" style=\"POSITION: absolute; BACKGROUND-COLOR: #ffffff; FILTER: alpha(opacity=100); Z-INDEX: 1000; display:block; \">");
			writer.Write("<span id=\"nodeLookup\"></span>");
			writer.Write("</div>");
		}

		/// <summary>
		/// Производит построение таблицы с перечислением типов заданного ресурса
		/// </summary>
		/// <param name="resourceId">Идентификатор исходного ресурса, для которого строится таблица</param>
		/// <returns>Результирующая разметка таблицы</returns>
		private string BuildResourceTypeTable(int resourceId)
		{
			string result = string.Empty;
			V2.Resources.Resource res = new V2.Resources.Resource(resourceId.ToString());
			DataTable sourceTable = res.GetResourceTypesList();

			DataGrid sourceGrid = new DataGrid();
			
			sourceGrid.Page = Page;
			sourceGrid.ID = "TypesLookupGrid";
			sourceGrid.PagerStyle.Visible = false;
			sourceGrid.BorderWidth = 1;
			sourceGrid.CellPadding = 3;
			sourceGrid.AutoGenerateColumns = false;

			BoundColumn colResourceType = new BoundColumn();
			colResourceType.ReadOnly = true;
			colResourceType.DataField = "ТипРесурса";
			colResourceType.HeaderText = "<b>Тип</b>";

			BoundColumn colResourceCategory = new BoundColumn();
			colResourceCategory.ReadOnly = true;
			colResourceCategory.DataField = "КатегорияТипаРесурса";
			colResourceCategory.HeaderText = "<b>Категория</b>";

			sourceGrid.Columns.Add(colResourceType);
			sourceGrid.Columns.Add(colResourceCategory);

			sourceGrid.ShowHeader = (sourceTable.Rows.Count > 0);
			sourceGrid.DataSource = sourceTable;
			sourceGrid.DataBind();

			TextWriter stringWriter = new StringWriter();
			HtmlTextWriter htmlWriter = new HtmlTextWriter(stringWriter);
			sourceGrid.RenderControl(htmlWriter);

			result = stringWriter.ToString().Replace("\n", "").Replace("\r", "").Replace("\t", "").Replace("'", "\\'");
			return result;
		}


		public override void ProcessClientCommand(string name)
		{
			XmlElement el = Page.ElCmd;
			if (name == "expand")
			{
				ExpandeNode(el.GetAttribute("arg2"));
			}
			else if (name == "showResourceLookup")
			{
				int x = int.Parse(el.GetAttribute("arg3")) + 10;
				int y = int.Parse(el.GetAttribute("arg4")) + 10;
				ShowResourceLookup(int.Parse(el.GetAttribute("arg2")), x, y);
			}

			base.ProcessClientCommand (name);
			Page.JS.Write("if (document.all('{0}')) document.all('{0}').style.cursor = 'default';", ClientID);
		}

		protected override void RenderNodeContent(HtmlTextWriter w, ITreeNode node, int shift)
		{
			string nodeKey = node.GetID();
			bool isExpanded = expanded.Contains(nodeKey);
			bool isSelected = selected.Contains(nodeKey);
			
			//w.Write("<nobr>");
			string _shift= System.Convert.ToString(shift,2);
			for(int i=1;i<_shift.Length-1;i++)
				w.Write("<img src=\"?_rc=icon&src=Tree.{0}.gif\" style=\"vertical-align:middle;\"/>", _shift[i]=='1'?"V":"N");

			string img = string.Empty;
			if(!node.HasChildren()) 
				img += "_";
			else if(expanded.Contains(node.GetID()))
				img += "M";
			else
				img += "P";

			if(shift < 4)
				img += "S"; //корневые узлы
			else if((shift&1) > 0) 
				img += "M";
			else 
				img += "L";

			img+=".gif";
			
			w.Write("<img src=\"?_rc=icon&src=Tree.{0}\"",img);			
			
			w.Write(" onclick=\"");

			w.Write("if (document.all('{4}')) document.all('{4}').style.cursor = 'wait'; doSrvCmdAsync('Listener','{0}','{1}','{2}','{3}');",
				new object[]{
								listenerIndex,
								isExpanded?"collapse":"expand",
								nodeKey,
								shift,
								ClientID});

			w.Write("\">");

			w.Write("<span id=\"{0}$N{1}$content\"",ClientID,nodeKey);
			if(isSelected)w.Write(" class=\"selected\" ");
			else
				w.Write(" class=\"node\"");
			
			if(contextMenu!=null)
				w.Write(" oncontextmenu=\"ShowMenu('contextMenu',{0}, event);\"", nodeKey);

            //w.Write(" onclick=\"doSrvCmd('Listener', '{0}', 'showResourceLookup', '{1}', window.event.clientX, window.event.clientY + document.body.scrollTop)\" onmouseout=\"nodeLookupDiv.style.display = 'none';nodeLookup.innerHTML = '';\" ",
            //    listenerIndex, nodeKey);

            w.Write(" onmouseout=\"nodeLookupDiv.style.display = 'none'; nodeLookup.innerHTML = '';\" ");

			w.Write(">");

			//node.
			node.RenderText(w);
			
			w.Write("</span>"); //..$I..
			
			
			
			//w.Write("</nobr><br/>");
			w.Write("<br/>");

			w.Write("<span id=\"{0}$N{1}$nodes\" expanded=\"{2}\">",ClientID,nodeKey,isExpanded?"1":"0");
			if(isExpanded)
			{
				IEnumerator it = node.GetEnumerator();

				ITreeNode ch;
				ArrayList chList = new ArrayList();

				bool last = !it.MoveNext();
				while(!last)
				{
					ch = (ITreeNode)it.Current;
					
					last = !it.MoveNext();
					if (!FoundedNodes.Contains(ch.GetID()))
						continue;
					chList.Add(ch);
				}

				chList.Sort(new ResTreeNodeComparer());

				for(int i = 0; i < chList.Count; i++)
					RenderNode(w, (ITreeNode)chList[i], (shift << 1) + (i == (chList.Count - 1) ? 0 : 1));
			}
			w.Write("</span>");
		}

		/// <summary>
		/// Класс ответственный за сравнение двух элементов дерева ресурсов
		/// </summary>
		public class ResTreeNodeComparer : IComparer
		{
			int IComparer.Compare(object v1, object v2)
			{
				if (v1 is IResourceTreeNode && v2 is IResourceTreeNode)
				{
					int iVal1 = ((IResourceTreeNode)v1).GetLValue();
					int iVal2 = ((IResourceTreeNode)v2).GetLValue();
					if (iVal1 < iVal2)
					{
						return -1;
					}
					else if (iVal1 == iVal2)
					{
						return 0;
					}
					else
					{
						return 1;
					}
				}
				else
				{
					return 0;
				}
			}
		}
	}
}