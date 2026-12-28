using System;
using System.Web;
using System.IO;
using Kesco.Lib.Log;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class PageScriptHandler:ResourceHandler
	{
		public override void ProcessRequest(HttpContext context)
		{
			if(IsNotModified(context)) return;

			//System.Text.Encoding enc = System.Text.Encoding.GetEncoding(context.Request.QueryString["charset"]);

			//context.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1251");
			//context.Response.ContentEncoding = System.Text.Encoding.UTF8;
			context.Response.ContentType = "application/x-javascript";

            RenderPart(context, "Extention.js");

			RenderPart(context,"Silverlight.js");
			RenderPart(context,"PageSrvCmd.js");
			RenderPart(context,"PageSrv4js.js");
			RenderPart(context,"PageSetClientInfo.js");
			RenderPart(context,"CheckBox.js");
			RenderPart(context,"Select.js");
			RenderPart(context,"Select2.js");
			RenderPart(context,"Date.js");
			RenderPart(context,"Time.js");
			RenderPart(context,"String.js");
			RenderPart(context,"Number.js");

			RenderPart(context,"v4state.js");

			RenderPart(context,"Tree.code.js");
			RenderPart(context,"Tree.node.content.js");
			RenderPart(context,"Menu.code.js");

			RenderPart(context,"Editor.filter.js");

			RenderPart(context,"Employee.js");
			RenderPart(context,"CookieReturn.js");

			//RenderPart(context,"prototype.js");
		}


		void RenderPart(HttpContext context, string resourceName)
		{
			try
			{
				StreamReader reader =new StreamReader(asm.GetManifestResourceStream(resourceRoot+resourceName),System.Text.Encoding.GetEncoding("windows-1251"));
				context.Response.Output.Write(reader.ReadToEnd());
			}
			catch( Exception ex )
			{
				throw new DetailedException( ex.Message, ex, "Resource name: " + resourceName );
			}
		}
	}
}

