using System;
using System.Web;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class ResourceHandler : IHttpHandler
	{
		protected static System.Reflection.Assembly asm = typeof( IconHandler ).Assembly;
		protected static readonly DateTime startDate = DateTime.ParseExact( DateTime.Now.ToString( "R" ), "R", null );
        protected static readonly string resourceRoot = "Kesco.Lib.Web.DataObjectModel.Web.Resources.";


		public virtual void ProcessRequest( HttpContext context )
		{
		}


		public bool IsReusable
		{
			get { return true; }
		}


		protected bool IsNotModified( HttpContext context )
		{
			string _ims = context.Request.Headers[ "If-Modified-Since" ];
			bool isNotModified = false;

			try
			{
				isNotModified = ( _ims != null && _ims.Length >= 29 && DateTime.Parse( _ims.Substring( 0, 29 ) ) >= startDate );
			}
			catch( Exception ex )
			{
				Kesco.Lib.Log.Logger.WriteEx( new Kesco.Lib.Log.DetailedException( ex.Message, ex, "Incorrect If-Modified-Since: " + _ims ) );
			}

			if( isNotModified )
				context.Response.StatusCode = 304;
			else
			{
				context.Response.Cache.SetCacheability( HttpCacheability.Private );
				context.Response.Cache.SetLastModified( startDate );
			}
			return isNotModified;
		}
	}
}