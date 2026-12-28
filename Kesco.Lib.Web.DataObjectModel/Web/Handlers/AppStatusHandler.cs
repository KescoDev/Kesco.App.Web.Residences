using System;
using System.Web;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Globalization;
using Kesco.Lib.Web.Config;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class AppStatusHandler:IHttpHandler
	{
		static ResourceManager smgr=new ResourceManager(typeof(AppStatusHandler));
		ResourceManager imgr=new ResourceManager(typeof(AppStatusHandler));
		
		public virtual void ProcessRequest(HttpContext context)
		{
			TextWriter w = context.Response.Output;
			if(context.Request.Params["culture"]!=null)
				System.Threading.Thread.CurrentThread.CurrentCulture = System.Threading.Thread.CurrentThread.CurrentUICulture = CorporateCulture.GetCorporateCulture( context.Request.Params["culture"] );

			w.Write("Domain:");
			AppDomain domain = AppDomain.CurrentDomain;
			w.Write("BaseDirectory: {0}<br>",domain.BaseDirectory);
			w.Write("DynamicDirectory: {0}<br>",domain.DynamicDirectory);
			w.Write("FriendlyName: {0}<br>",domain.FriendlyName);
			w.Write("RelativeSearchPath: {0}<br>",domain.RelativeSearchPath);
			w.Write("ShadowCopyFiles: {0}<br>",domain.ShadowCopyFiles);
			w.Write("<hr>");


			w.Write("AppDomainSetup:");
			AppDomainSetup setup = AppDomain.CurrentDomain.SetupInformation;
			w.Write("ApplicationBase: {0}<br>",setup.ApplicationBase);
			w.Write("ApplicationName: {0}<br>",setup.ApplicationName);
			w.Write("CachePath: {0}<br>",setup.CachePath);
			w.Write("ConfigurationFile: {0}<br>",setup.ConfigurationFile);
			w.Write("DynamicBase: {0}<br>",setup.DynamicBase);
			w.Write("PrivateBinPath: {0}<br>",setup.PrivateBinPath);
			w.Write("PrivateBinPathProbe: {0}<br>",setup.PrivateBinPathProbe);
			w.Write("ShadowCopyDirectories: {0}<br>",setup.ShadowCopyDirectories);
			w.Write("ShadowCopyFiles: {0}<br>",setup.ShadowCopyFiles);
			w.Write("<hr>");
		
			
		
			w.Write("CurrentUICulture: {0}<br>",System.Threading.Thread.CurrentThread.CurrentUICulture);

			w.Write("static resource manager: {0}<br>", smgr.GetString("test"));
			w.Write("shared instance resource manager: {0}<br>", smgr.GetString("test"));
			w.Write("inproc resource manager: {0}<br>", smgr.GetString("test"));

			try
			{
				Assembly stAsm = typeof(AppStatusHandler).Assembly.GetSatelliteAssembly(System.Threading.Thread.CurrentThread.CurrentUICulture);
				w.Write("SatelliteAssembly: {0}<br>",stAsm==null?"undefined":stAsm.CodeBase);
			}
			catch(Exception ex)
			{
				w.Write("<span style=\"color:red\">");
				w.Write(ex.ToString().Replace("\n","<br>\n"));
				w.Write("</span>");
			
			}
			w.Write("<hr>");



			


			foreach(Assembly asm in	AppDomain.CurrentDomain.GetAssemblies())
			{
				w.Write(asm.FullName+"<br>");
			}

			
			w.Write("bin/ru({0})",System.IO.Directory.GetFiles(domain.BaseDirectory+@"bin/ru").Length);


			

		}
		

		public bool IsReusable	{get{return true;}}
	}
}
