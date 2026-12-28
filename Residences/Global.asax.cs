using System;
using System.Web;
using Kesco.Lib.Log;
using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.Corporate;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Persons;
using Env = Kesco.Lib.Web.Config.Env;

namespace RESIDENCES
{
    public class Global : HttpApplication
    {
        public static string domain
        {
            get
            {
                var d = Settings.domain;
                if (d == null || d.Length == 0) d = "kescom.com";
                return d;
            }
        }

        protected void Application_Start(Object sender, EventArgs e)
        {
            //первоначальная инициализация приложения
            var log = new LogModule(Settings.appName);
            log.Init(Settings.smtpServer, Settings.email_Support);
            log.OnDispose += log_OnDispose;
            Logger.Init(log);

            Env.DBM_Config = new ConfigModule();
            Kesco.Lib.Web.Corporate.Env.DBM_Corporate = new CorporateModule();

            Kesco.Lib.Web.DataObjectModel.Env.Persons = new PersonsModule();
        }

        private void log_OnDispose(LogModule sender)
        {
            sender.Init(Settings.smtpServer, Settings.email_Support);
        }

        protected void Session_Start(Object sender, EventArgs e)
        {
        }

        protected void Application_BeginRequest(Object sender, EventArgs e)
        {
            if (Request.Url.Host.IndexOf(domain) == -1)
            {
                var uriBuilder = new UriBuilder(Request.Url);
                uriBuilder.Host = Server.MachineName + "." + domain;
                Response.Redirect(uriBuilder.Uri.ToString());
            }
        }

        protected void Application_EndRequest(Object sender, EventArgs e)
        {
        }

        protected void Application_AuthenticateRequest(Object sender, EventArgs e)
        {
        }

        protected void Application_Error(Object sender, EventArgs e)
        {
            var ex = Server.GetLastError();
            Logger.WriteEx(ex);
        }

        protected void Session_End(Object sender, EventArgs e)
        {
        }

        protected void Application_End(Object sender, EventArgs e)
        {
        }
    }
}