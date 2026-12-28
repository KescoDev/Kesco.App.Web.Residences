using System;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	/// Summary description for DropDownPanel.
	/// </summary>
	public class DropDownPanel:Control,V4.ICliendCommandProcessor
	{
		V3.Page page = null;
		Control header;
		Control content;
		
		System.Web.UI.WebControls.Unit width = System.Web.UI.WebControls.Unit.Empty;

		System.Drawing.Color borderColor= System.Drawing.Color.FromArgb(115,148,224);
		

		public Control Header {get{return header;} set{header=value;}}
		public Control Content {get{return content;} set{content=value;}}
		public bool Expanded
		{
			get
			{
				return Page.El.GetAttribute("L"+ListenerIndex).Equals("1");
			}
			set
			{
				Page.El.SetAttribute("L"+ListenerIndex,value?"1":"0");
			}
		}
		public new V3.Page Page
		{
			get
			{
				if(page==null) page = (V3.Page)System.Web.HttpContext.Current.Handler;
				return page;
			}
		}
		
		public System.Web.UI.WebControls.Unit Width{get{return width;}set{width=value;}}
		
		int ListenerIndex
		{
			get
			{
				return Page.listeners.IndexOf(this);
			}
		}

	
		protected override void OnInit(EventArgs e)
		{
			if(!Page.listeners.Contains(this)) Page.listeners.Add(this);
			base.OnInit (e);
			
		}


		protected override void Render(HtmlTextWriter w)
		{
			w.Write("<span id=\"{0}\">",ID);
			RenderChildren(w);
			w.Write("</span>");
		}
		protected void RenderChildren4Delegate(TextWriter w)
		{
			HtmlTextWriter hw = new HtmlTextWriter(w);
			RenderChildren(hw);
		}
		protected override void RenderChildren(HtmlTextWriter w)
		{
			w.Write("<table cellspacing=\"0\" style=\"margin-top:5px;margin-bottom:2px;\"cellpadding=\"0\" border=\"0\"");
			if(width!=System.Web.UI.WebControls.Unit.Empty) w.Write(" width=\"{0}\"",width.ToString());
			w.Write(">");
			
			if(Page.IsPrintVersion)
			{
				w.Write("<tr><td >");
				foreach(Control ctrl in	FindControl("header").Controls) ctrl.RenderControl(w);
				w.Write("</td></tr>");
			
				w.Write("<tr><td style=\"padding:0px;\">");
				foreach(Control ctrl in	FindControl("content").Controls) ctrl.RenderControl(w);
				w.Write("</td></tr>");
			}
			else
			{
				string borderBottom="";
				if(!Expanded)borderBottom="border-bottom:1px solid #7394E0;";

				w.Write("<tr><td style=\"{0}background-color:#D6DFF7;\">",borderBottom);
				foreach(Control ctrl in	FindControl("header").Controls) ctrl.RenderControl(w);
				w.Write("</td><td align=\"right\" style=\"{0}background-color:#D6DFF7;\">",borderBottom);
				RenderButton(w);
				w.Write("</td></tr>");

				if(Expanded)
				{
					w.Write("<tr><td colspan=\"2\" style=\"padding-left:0px;padding-bottom:2px;padding-top:2px;border-bottom:1px solid #7394E0;\">");
					foreach(Control ctrl in	FindControl("content").Controls) ctrl.RenderControl(w);
					w.Write("</td></tr>");
				}
			}
			w.Write("</table>");
		}
		protected void RenderButton(HtmlTextWriter w)
		{
			w.Write("<img ");
			w.Write(" tabindex=\"0\"");
			if(Expanded)
				w.Write(" src=\"?_rc=icon&src=DropDownPanelExpanded.gif\"");
			else
				w.Write(" src=\"?_rc=icon&src=DropDownPanelCollapsed.gif\"");
			w.Write(" onclick=\"if(document.activeElement==this)doSrvCmd('Listener','{0}','changed');\"",ListenerIndex);
			w.Write(" onkeydown=\"if(document.activeElement==this&&event.keyCode==32)checkbox_onclick('Listener','{0}','changed');\"",ListenerIndex);
			w.Write("/>");
		}
	
		public void ProcessClientCommand(string name)
		{
			switch(name)
			{
				case "changed": 
					Expanded=!Expanded;
					Page.Refresh(ID,new RenderDelegate(RenderChildren4Delegate));
					break;
					//default: base.ProcessClientCommand (name); break;
			}
		}

		
	}
}
