using System.Collections.Specialized;

namespace Kesco.Lib.Web.TreeViewer
{
    public class Env
    {
        public static TreeViewModule DBM_TreeView = new TreeViewModule();
        private static NameValueCollection treeViewParameters;

        public static NameValueCollection TreeViewParameters
        {
            get
            {
                if (treeViewParameters == null) treeViewParameters = DBM_TreeView.GetParameters();
                return treeViewParameters;
            }
        }
    }
}