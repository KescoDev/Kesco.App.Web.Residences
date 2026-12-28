using System;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace Kesco.Lib.Web.DataObjectModel.Web.V4
{
	/// <summary>
	/// Summary description for String.
	/// </summary>
	public class InputText:Control
	{
		V3.Page page = null;
		public new V3.Page Page
		{
			get
			{
				if(page==null) page = (V3.Page)System.Web.HttpContext.Current.Handler;
				return page;
			}
		}

		protected override void Render(HtmlTextWriter w)
		{
			w.Write("<input type=\"text\" >");
		}
		

		public InputText()
		{
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
