using System.Collections.Specialized;
using System.Data;
using Kesco.Lib.Web.Entities;

namespace Kesco.Lib.Web.TreeViewer.Strategy
{
    public class Strategy : Entity
    {
        private static readonly StringDictionary defaultMapping;

        public int root;


        static Strategy()
        {
            defaultMapping = new StringDictionary();
            defaultMapping.Add("КодСтратегии", "id");
            defaultMapping.Add("Стратегия", "name");
            defaultMapping.Add("СтратегияRL", "namerl");
            defaultMapping.Add("Parent", "parent");
            defaultMapping.Add("L", "l");
            defaultMapping.Add("R", "r");
            defaultMapping.Add("Изменил", "editor");
            defaultMapping.Add("Изменено", "edited");
            defaultMapping.Add("fullPath", "fpath");
        }


        public Strategy(string id) : base(id, "Strategy", Env.DBM_TreeView)
        {
        }

        public static StringDictionary DefaultMapping
        {
            get { return defaultMapping; }
        }

        public string _Name
        {
            get { return GetProp("name"); }
            set { SetProp("name", value); }
        }

        public string Name
        {
            get { return _Name; }
        }

        public override void Load()
        {
            var dt = new DataTable();
            Env.DBM_TreeView.Find(
                @"
SELECT *, 
[dbo].[fn_Tree_Стратегии_FullPath](КодСтратегии,0) fullPath 
FROM Стратегии WHERE КодСтратегии=" +
                _ID, dt);
            if (dt.Rows.Count == 1) Populate(dt.Rows[0], DefaultMapping);
            else props[strPropUnavailable] = strValTrue;
        }
    }
}