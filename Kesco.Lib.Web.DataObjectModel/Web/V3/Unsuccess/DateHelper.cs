using System;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{

	public class DateHelper: ControlHelper	
	{
		
		public override void RenderClientCode(System.IO.TextWriter writer)
		{
			base.RenderClientCode (writer);
			writer.WriteLine("document.all('"+Name+"').onbeforedeactivate=function(){onBeforeDeactivate('"+Name+"')};");
		
		}

		public DateHelper(string name):base(name)
		{
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
