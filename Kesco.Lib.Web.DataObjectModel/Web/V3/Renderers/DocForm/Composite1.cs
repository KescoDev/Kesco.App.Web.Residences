using System;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	/// Summary description for Composite1.
	/// </summary>
	public class Composite1:WebControl
	{
		CheckBox cb;

		protected override void Render(HtmlTextWriter w)
		{
			w.Write("<span id=\"{0}\">",ID);
			RenderChildren(w);
			w.Write("</span>");
		}
		protected override void RenderChildren(HtmlTextWriter w)
		{
			cb.RenderControl(w);
			w.Write(cb.Checked?"Checked":"Unchecked");
		}

		protected override void OnInit(EventArgs e)
		{
			base.OnInit (e);
			cb=new CheckBox();
			cb.Changed+=new EventHandler(cb_Changed);
		}



		public Composite1()
		{
			//
			// TODO: Add constructor logic here
			//
		}

		private void cb_Changed(object sender, EventArgs e)
		{
			
		}
	}
}
