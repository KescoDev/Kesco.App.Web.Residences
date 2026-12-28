using System;
using System.Web.UI;

namespace Kesco.Lib.Web.DataObjectModel.Web.Controls
{
	/// <summary>
	/// Summary description for DocLink.
	/// </summary>
	public class DocLink:Control
	{
		public int docID;
		
		protected override void RenderChildren(HtmlTextWriter w)
		{
			w.AddAttribute("href","javascript:docView_show("+docID+");");
			w.RenderBeginTag("a");
			base.RenderChildren(w);
			w.RenderEndTag();
		}

		public DocLink()
		{
		
		}
	}
}
