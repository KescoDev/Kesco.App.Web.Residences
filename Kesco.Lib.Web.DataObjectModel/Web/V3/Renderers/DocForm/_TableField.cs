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

namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	class WebControlContainer:Renderer
	{
		System.Web.UI.Control ctrl;
				
		public override void Render(TextWriter w)
		{
			HtmlTextWriter hw = new HtmlTextWriter(w);
			ctrl.RenderControl(hw);
		}

		public WebControlContainer(System.Web.UI.Control ctrl)
		{
			this.ctrl=ctrl;
		}

	}
}
namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Renderers.DocForm
{
	

	
	/// <summary>
	/// Summary description for DocFieldRenderer.
	/// </summary>
	public class _TableField:Renderer
	{
		public class Column
		{
			System.Web.UI.Control header;
			Renderer itemRenderer;
			System.Web.UI.WebControls.HorizontalAlign align=HorizontalAlign.NotSet;

			StringDictionary styles = new StringDictionary();		
			StringDictionary headerStyles = new StringDictionary();		
			StringDictionary itemStyles = new StringDictionary();		

			System.Web.UI.WebControls.Unit width = System.Web.UI.WebControls.Unit.Empty;
		

		
			
			public System.Web.UI.Control Header	{get{return header;}set{header = value;}}
			public Renderer ItemRenderer	{get{return itemRenderer;}set{itemRenderer = value;}}
			public StringDictionary	Styles	{get{return styles;}}
			public StringDictionary	ItemStyles	{get{return itemStyles;}}
			public StringDictionary	HeaderStyles	{get{return headerStyles;}}
			public System.Web.UI.WebControls.HorizontalAlign HorizontalAlign{get{return align;}set{align=value;}}
		
			public System.Web.UI.WebControls.Unit Width {get{return width;} set{width=value;}}
			

			public Column()
			{
				
			}
			public Column(System.Web.UI.Control header, Renderer itemRenderer)
			{
				
				this.header = header;
				this.itemRenderer = itemRenderer;
			}
			public Column(System.Web.UI.Control header, System.Web.UI.Control item)
			{
				this.header = header;
				this.itemRenderer = new V3.WebControlContainer(item);
			}
		}

		
		IEnumerable datasource;	//delegate retrieve data

		string id;
		string name;
		string desc;
		public event EventHandler PreRenderItem;
		bool renderHeader = true;
		ArrayList columns = new ArrayList();
		System.Web.UI.WebControls.Unit itemHeight = System.Web.UI.WebControls.Unit.Empty;
		System.Web.UI.WebControls.Unit headerHeight = System.Web.UI.WebControls.Unit.Empty;
		

		public V3.DocPage2 DocPage2 {get{return (V3.DocPage2)Page;}}
		public ArrayList Columns {get{return columns;}}
		

		public System.Web.UI.WebControls.Unit ItemHeight {get{return itemHeight;}set{itemHeight=value;}}
		public System.Web.UI.WebControls.Unit HeaderHeight {get{return headerHeight;}set{headerHeight=value;}}
		


		public bool RenderHeader {get{return renderHeader;} set{renderHeader=value;}}

		protected void OnPreRenderItem(EventArgs e)
		{
			if(PreRenderItem!=null) PreRenderItem(this,e);
		}
		public override void Render(TextWriter w)
		{
			w.Write("<tr>");
			
			w.Write("<td");
			w.Write(" colspan=\"2\"");
			if(desc!=null&&desc.Length>0) w.Write(" title=\"{0}\"",desc);
			
			w.Write(" nowrap>{0}:</td>",name);
			w.Write("</tr>");
			
			
			w.Write("<tr>");
			w.Write("<td id=\"{0}\"",id);
			w.Write(" colspan=\"2\"");
			w.Write(">");

			RenderContent(w);
			
			w.Write("</td>");
			w.Write("</tr>");
		}
	
		

		protected void RenderContent(TextWriter w)
		{
			w.Write("<table cellspacing=\"0\" cellpadding=\"1\" border=\"0\">");

			if(renderHeader) RenderHeader1(w);

			IEnumerator it = datasource.GetEnumerator();
			while(it.MoveNext())
			{
				OnPreRenderItem(EventArgs.Empty);
				RenderItem(w);
			}
			w.Write("</table>");
		}
		public void RefreshContent()
		{
			DocPage2.Refresh(id,new RenderDelegate(RenderContent));
		}
		
		protected virtual void RenderHeader1(TextWriter w)
		{
			w.Write("<tr>");
			foreach(Column col in Columns)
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
				col.Header.RenderControl(hw);
				w.Write("</td>");

			}
			w.Write("</tr>");
		}
		public virtual void RenderItem(TextWriter w)
		{
			int i=0;
			
			w.Write("<tr>");
			foreach(Column col in Columns)
			{
				w.Write("<td");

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

				col.ItemRenderer.Render(w);
				w.Write("</td>");

				i++;
			}
			w.Write("</tr>");
		}
		
		
		
		
		
		public _TableField(string id, IEnumerable datasource):base()
		{
			this.datasource = datasource;
			this.id = id;
		}
		
		
		public _TableField(Kesco.Lib.Web.DocTypes.Field fld, IEnumerable datasource):base()
		{
			this.datasource = datasource;
			id = "F"+fld._ID;
			name = fld.ToString("name",null);
			desc = fld._Description;
		}
	}
}
