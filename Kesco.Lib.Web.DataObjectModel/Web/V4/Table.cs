using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using V3=Kesco.Lib.Web.DataObjectModel.Web.V3;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
using System.IO;
using System.Xml;
using System.Text.RegularExpressions;

namespace Kesco.Lib.Web.DataObjectModel.Web.V4
{
	/// <summary>
	/// Summary description for Table.
	/// </summary>
	public class Table:Control
	{
		public Table()
		{
			headerClass = string.Empty;
			gridItem = string.Empty;
			gridItemA = string.Empty;
		}

		IEnumerable datasource;	//delegate retrieve data
		public event EventHandler PreRenderItem;
		bool renderHeader = true;
		
		public IEnumerable DataSource
		{
			get{return datasource;}
			set{datasource=value;}
		}
		ArrayList columns = new ArrayList();
		System.Web.UI.WebControls.Unit itemHeight = System.Web.UI.WebControls.Unit.Empty;
		System.Web.UI.WebControls.Unit headerHeight = System.Web.UI.WebControls.Unit.Empty;
		

		public ArrayList Columns {get{return columns;}}
		

		public System.Web.UI.WebControls.Unit ItemHeight {get{return itemHeight;}set{itemHeight=value;}}
		public System.Web.UI.WebControls.Unit HeaderHeight {get{return headerHeight;}set{headerHeight=value;}}
		


		public bool RenderHeader {get{return renderHeader;} set{renderHeader=value;}}

		protected void OnPreRenderItem(EventArgs e)
		{
			if(PreRenderItem!=null) PreRenderItem(this,e);
		}
		
		protected override void Render(HtmlTextWriter w)
		{
			w.Write("<span id=\"{0}\">",ClientID);
			RenderContent(w);
			w.Write("</span>");
		}

		protected void RenderContent(TextWriter w)
		{
			HtmlTextWriter hw = new HtmlTextWriter(w);
			w.Write("<table cellspacing=\"0\" cellpadding=\"1\" border=\"0\">");

			if(renderHeader) RenderHeader1(w);

			IEnumerator it = datasource.GetEnumerator();
			int itemIndex = 0;
			while(it.MoveNext())
			{
				OnPreRenderItem(EventArgs.Empty);
				RenderItem(hw, itemIndex);
				itemIndex++;
			}
			w.Write("</table>");
		}

		public void RefreshContent()
		{
			((V3.Page)Page).Refresh(ClientID,new V3.RenderDelegate(RenderContent));
		}

		private string headerClass;
		private string gridItem;
		private string gridItemA;

		public string GridItem
		{
			get
			{
				return gridItem;
			}
			set
			{
				gridItem = value;
			}
		}

		public string GridItemA
		{
			get
			{
				return gridItemA;
			}
			set
			{
				gridItemA = value;
			}
		}

		public string HeaderClass
		{
			get
			{
				return headerClass;
			}
			set
			{
				headerClass = value;
			}
		}
		
		protected virtual void RenderHeader1(TextWriter w)
		{
			if (headerClass.Length == 0)
				w.Write("<tr>");
			else
				w.Write(string.Format("<tr style=\"HEIGHT:20px\" class=\"{0}\">", headerClass));

			foreach(TableColumn col in Columns)
			{
				w.Write("<td");

				if(col.Width!=System.Web.UI.WebControls.Unit.Empty)
					w.Write(" width=\"{0}\"",col.Width);

			
				
				if(col.Styles.Count+col.HeaderStyles.Count>0) 
				{
					w.Write(" style=\"");
					foreach(DictionaryEntry de in col.Styles)
						w.Write("{0}:{1};",de.Key,de.Value);
					foreach(DictionaryEntry de in col.HeaderStyles)
						w.Write("{0}:{1};",de.Key,de.Value);
					w.Write("\"");
				}

				w.Write(">");
				HtmlTextWriter hw = new HtmlTextWriter(w);
				col.HeaderContent.RenderControl(hw);
				w.Write("</td>");

			}
			w.Write("</tr>");
		}
		public virtual void RenderItem(HtmlTextWriter w, int itemIndex)
		{
			int i=0;
			
			w.Write("<tr>");
			foreach(TableColumn col in Columns)
			{
				w.Write("<td");

				if (gridItem.Length != 0 && itemIndex % 2 == 0)
					w.Write(string.Format(" class=\"{0}\"", gridItem));
				if (gridItemA.Length != 0 && itemIndex % 2 != 0)
					w.Write(string.Format(" class=\"{0}\"", gridItemA));

				if(!renderHeader&&i==0)
					if(col.Width!=System.Web.UI.WebControls.Unit.Empty)
						w.Write(" width=\"{0}\"",col.Width);

				if(col.HorizontalAlign!=HorizontalAlign.NotSet)
					w.Write(" align=\"{0}\"",col.HorizontalAlign);


				if(col.Styles.Count+col.ItemStyles.Count>0) 
				{
					w.Write(" style=\"");
					foreach(DictionaryEntry de in col.Styles)
						w.Write("{0}:{1};",de.Key,de.Value);
					foreach(DictionaryEntry de in col.ItemStyles)
						w.Write("{0}:{1};",de.Key,de.Value);
					w.Write("\"");
				}
				w.Write(">");

				col.ItemContent.RenderControl(w);
				w.Write("</td>");

				i++;
			}
			w.Write("</tr>");
		}
	}
}
