using System;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Kesco.Lib.Web.DataObjectModel.Web.V4
{
	/// <summary>
	/// Summary description for Popup.
	/// </summary>
	public class Popup:Control, ICliendCommandProcessor
	{
		protected override void Render(HtmlTextWriter w)
		{
			w.Write("<table ");

			w.Write(" style=\"display:inline;\"");
			
			w.Write(">");

			w.Write("<tr><td id=\"main\">");
			RenderMain(w);
			w.Write("</td></tr>");
			
			w.Write("<tr><td id=\"popup\">");
			RenderPopup(w);
			w.Write("</tr></td>");

			w.Write("</table>");
		}
		protected void RenderMain(HtmlTextWriter w)
		{
			w.Write("1234");
		}
		protected void RenderPopup(HtmlTextWriter w)
		{
			w.Write("<div style=\"position:absolute;background-color:yellow;\">");
			RenderPopupContent(w);
			w.Write("</div>");
		}
		protected void RenderPopupContent(HtmlTextWriter w)
		{
			w.Write("qweqwe");
		}
		
		public void ProcessClientCommand(string name)
		{
			
		}
		
		
		public Popup()
		{
		}
		
		

		
	}
}
