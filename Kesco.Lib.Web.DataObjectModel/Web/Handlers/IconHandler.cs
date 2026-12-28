using System;
using System.Web;
using System.Drawing;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class IconHandler : ResourceHandler
	{
		public static string GetReference( string icon )
		{
			return "?_rc=icon&src=" + icon;
		}


		public override void ProcessRequest( HttpContext context )
		{
			if( IsNotModified( context ) ) return;
			context.Response.ContentType = "image/gif";
			string resourceName = resourceRoot + context.Request.QueryString[ "src" ];
			try
			{
				Image icon = Image.FromStream( asm.GetManifestResourceStream( resourceName ) );
				icon.Save( context.Response.OutputStream, System.Drawing.Imaging.ImageFormat.Gif );
			}
			catch( Exception ex )
			{
				throw new Exception( "Couldn't find resource '" + resourceName + "' from assembly '" + asm.FullName + "'", ex );
			}
		}
	}
}