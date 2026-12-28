using System;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Kesco.Lib.Web.DataObjectModel.Web.V4
{
	

	public class Literal:Control
	{

		string  content="";
		
		public string Content
		{
			get{return content;}
			set{content=value;}
		}
		protected override void Render(HtmlTextWriter w)
		{
			w.Write(content);
		}


	
		public Literal()
		{
		}
		public Literal(string content)
		{
			this.content=content;
		}
		
	}
}
