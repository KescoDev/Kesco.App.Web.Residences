using System.Data;
using System.Data.SqlClient;
using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.Corporate;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Errors
{
    public class ErrorModule : DBModule
    {
        public ErrorModule()
            : this(Settings.DS_errors)
        {
        }

        public ErrorModule(string connectionString) : base(connectionString)
        {
            Lib.Web.Corporate.Env.DBM_Corporate = new CorporateModule();
        }

        protected override void Init()
        {
            base.Init();

            parameters.Add("error_search", Settings.error_search);
        }
    }
}