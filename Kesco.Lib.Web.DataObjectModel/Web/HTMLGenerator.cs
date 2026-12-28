using System;
using System.Text;
namespace Kesco.Lib.Web.DataObjectModel.Web
{
	public delegate void RenderHTMLDelegate(StringBuilder b);
	
	public abstract class HTMLGenerator
	{
		public string GetHTML()
		{
			StringBuilder b = new StringBuilder();
			RenderHTML(b);
			return b.ToString();
		}
		
		public abstract void RenderHTML(StringBuilder b);
				
		public HTMLGenerator()
		{
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
