using System.Web;


namespace Kesco.Lib.Web.DataObjectModel.Web.Handlers
{
	public class ConfigHandler : IHttpHandler
	{
		public void ProcessRequest( HttpContext context )
		{
			context.Response.Write( "<pre>" );
			context.Response.Write( Kesco.Lib.Web.DataObjectModel.Env.GetConfigInfo() );
			context.Response.Write( "</pre>" );
		}


		public bool IsReusable
		{
			get
			{
				// TODO:  Add _1CInteropHttpHeader.IsReusable getter implementation
				return false;
			}
		}
	}
}


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class ConfigHttpHandler : Handlers.ConfigHandler
	{
	} //для обратной совместимости
}