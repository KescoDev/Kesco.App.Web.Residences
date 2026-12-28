using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.BProjects
{
    /// <summary>
    /// </summary>
    public class BProjectsModule : DBModule
    {
        public BProjectsModule()
            : base(Settings.DS_person)
        {
        }

        public BProjectsModule(string connectionString) : base(connectionString)
        {
        }

        protected override void Init()
        {
            base.Init();


            parameters.Add("bproject_search", Settings.business_project_search);
            parameters.Add("bproject_form", Settings.business_project_form);
        }
    }
}