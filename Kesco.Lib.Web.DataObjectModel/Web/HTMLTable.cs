using System;
using System.Text;

namespace Kesco.Lib.Web.DataObjectModel.Web
{
	public class Column
	{
		protected RenderHTMLDelegate renderHeaderDelegate;
		protected RenderHTMLDelegate renderItemDelegate;
		protected string caption;


		#region ACCESSORS
		public string Caption
		{
			get
			{
				return caption;
			}
		}
		public RenderHTMLDelegate RenderItemDelegate
		{
			get
			{
				return renderItemDelegate;
			}
		}
		public RenderHTMLDelegate RenderHeaderDelegate
		{
			get
			{
				return renderHeaderDelegate;
			}
		}
		#endregion


		
		void RenderHeader(StringBuilder b)
		{
			b.Append(caption);
		}
		protected Column()
		{
		
		}
		
		public Column(string caption, RenderHTMLDelegate renderItemDelegate)
		{
			this.caption=caption;
			this.renderItemDelegate=renderItemDelegate;
			this.renderHeaderDelegate=new RenderHTMLDelegate(RenderHeader);
			
		}
		public Column(string caption, RenderHTMLDelegate renderItemDelegate, RenderHTMLDelegate renderHeaderDelegate):this(caption,renderItemDelegate)
		{
			this.renderHeaderDelegate=renderHeaderDelegate;
		}
	}

	public abstract class HTMLTable:HTMLGenerator
	{
		protected Column[] cols;
		protected string itemStyle="background-color: #eeeeee;";
		protected string alternateItemStyle="background-color: #aaaaaa;";
		protected string headerStyle;
		protected string footerStyle;
		protected string name;
		protected int rowIndex;
		protected RenderHTMLDelegate renderFooterDelegate;

		protected abstract int RowCount
		{
			get;
		}

		
		public override void RenderHTML(StringBuilder b)
		{
			b.Append("<table cellspacing=0 cellpadding=2 border=0 class='Grid8' >");
			RenderHeader(b);
			
			for(rowIndex=0; rowIndex<RowCount;rowIndex++)
				RenderRow(b);
		
			if (renderFooterDelegate!=null) renderFooterDelegate(b);
			
			b.Append("</table>");
		}
		
		public void RenderHeader(StringBuilder b)
		{
			b.Append("<tr class='GridHeader'>");
			for(int i=0;i<cols.Length;i++)
			{
				b.Append("<td>");
				if (cols[i].RenderHeaderDelegate!=null) cols[i].RenderHeaderDelegate(b);
				b.Append("</td>");
			}
			b.Append("</tr>");
		}
		public void RenderRow(StringBuilder b)
		{
			b.Append("<tr class='"+(rowIndex%2==0?"GridItem":"GridItemA") +"'>");
			for(int i=0;i<cols.Length;i++)
			{
				b.Append("<td >");
				if (cols[i].RenderItemDelegate!=null) cols[i].RenderItemDelegate(b);
				b.Append("</td>");
			}
			b.Append("</tr>");
		}
		public void RenderFooter(StringBuilder b)
		{
			b.Append("<tr>");
			b.Append("<td colspan="+cols.Length+">");
			b.Append("<input type=\"button\" value=\"добавить позицию\" onclick=\"new"+name+"();\">");
			b.Append("</tr>");
		}
		
		
		//шаблоны
		protected void RenderItem_EditButton(StringBuilder b)
		{
			b.Append("<input type=\"button\" value=\"...\" onclick=\"edit"+name+"("+rowIndex+");\">");
		}
		protected void RenderItem_UpButton(StringBuilder b)
		{
			b.Append("<input type=\"button\" style=\"background:url('\\styles\\ScrollUpEnabled.gif') buttonface no-repeat center center\" onclick=\"up"+name+"("+rowIndex+");\">");	
		}
		protected void RenderItem_DownButton(StringBuilder b)
		{
			b.Append("<input type=\"button\" style=\"background:url('\\styles\\ScrollDownEnabled.gif') buttonface no-repeat center center\" onclick=\"down"+name+"("+rowIndex+");\">");	
		}

		protected void RenderFooter_AddPositionButton(StringBuilder b)
		{
			b.Append("<tr class='"+(RowCount%2==0?"GridItem":"GridItemA")+"'><td colspan="+cols.Length+">");
			b.Append("<input type=\"button\" value=\"добавить позицию\" onclick=\"newPosition(0);\">");
			b.Append("</td></tr>");
		}


		
	}
}
