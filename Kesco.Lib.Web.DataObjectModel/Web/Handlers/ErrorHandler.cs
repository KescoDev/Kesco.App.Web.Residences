using System.Web;
using Kesco.Lib.Log;
using System.Reflection;

namespace Kesco.Lib.Web.DataObjectModel.Web.Handlers
{
	/// <summary>
	/// Handler регистрации клиентских ошибок
	/// </summary>
	public class ErrorHandler : IHttpHandler
	{
		public void ProcessRequest(HttpContext context)
		{
			//context.Request.UserHostName;

			string message = context.Request["message"];
			int type = int.Parse(context.Request["type"] ?? "1");
			Priority p = (Priority)type;

			Logger.WriteEx(new LogicalException
				(message,
				"Message: " + message + ";\n" +
				(context.Request["linenumber"].Length > 0 ? "Line: " + context.Request["linenumber"] + ";\n" : "") +
				(context.Request["errorUrl"].Length > 0 ? "Url: " + context.Request["errorUrl"] : ""),
				Assembly.GetExecutingAssembly().GetName(),
				"window.onError",
				p));
		}

		public bool IsReusable
		{
			get { return true; }
		}
	}
}
