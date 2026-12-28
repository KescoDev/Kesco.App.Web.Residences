using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.BudgetLines
{
    /// <summary>
    /// </summary>
    public class BudgetLineModule : DBModule
    {
        public BudgetLineModule()
            : base(Settings.DS_document)
        {
        }

        public BudgetLineModule(string connectionString) : base(connectionString)
        {
        }

        protected override void Init()
        {
            base.Init();

            parameters.Add("budgetline_search", Settings.budgetline_search);
            parameters.Add("budgetline_form", Settings.budgetline_form);
        }
    }
}