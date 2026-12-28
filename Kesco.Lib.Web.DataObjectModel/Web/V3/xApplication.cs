using System;
using System.Web;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	/// 
	/// </summary>
	public class xApplication : HttpApplication
	{
		public xApplication()
		{
			this.PreRequestHandlerExecute += new EventHandler( xApplication_PreRequestHandlerExecute );
		}


		private void xApplication_PreRequestHandlerExecute( object sender, EventArgs e )
		{
			//if(Request.HttpMethod.Equals("POST"))

			//Context.Response.Write("fuck");
			//Context.Response.End();
		}
	}
}
