using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.TreeViewer
{
    public class TreeViewModule : DBModule
    {
        public TreeViewModule()
            : base(Settings.DS_person)
        {
        }

        public TreeViewModule(string connectionString) : base(connectionString)
        {
        }

        protected override void Init()
        {
            base.Init();

            parameters.Add("tree_strategy_search", Settings.tree_strategy_search);
        }
    }
}