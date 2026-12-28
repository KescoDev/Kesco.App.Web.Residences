using System.Data;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.TreeViewer.Strategy
{
    public class DsoStrategy : DSO
    {
        #region Классы опций

        #region Nested type: IDsOption

        public class IDsOption : FOptInt
        {
            public IDsOption(DSO filter, string id) : base(filter, id)
            {
                description = "код стратегии";

                flags = FOptFlags.MatchAnyItem;
                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
                itemFlagsDefault = FOptItemFlags.Equals;
                itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
            }

            protected override void RenderSqlLValue()
            {
                ds.w.Write("T0.КодСтратегии");
            }
        }

        #endregion

        #region Nested type: SearchTextOption

        public class SearchTextOption : FOptText
        {
            private const int maxWordsCount = 5;
            private readonly string[] sepwords = new string[maxWordsCount];
            private bool checkID;
            private int wordsCount;

            public SearchTextOption(DSO filter, string id) : base(filter, id)
            {
                description = "Стратегия похожа на ...";

                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
            }

            protected override void RenderSqlLValue()
            {
                ds.w.Write("T0.Стратегия");
            }

            public override bool RenderSqlPrepClause()
            {
                MatchCollection m = wordPattern.Matches(Text);

                for (wordsCount = 0; wordsCount < m.Count && wordsCount < maxWordsCount; wordsCount++)
                    sepwords[wordsCount] = m[wordsCount].Value;

                checkID = wordsCount == 1 && Regex.IsMatch(sepwords[0], "^\\d{1,6}$");
                return base.RenderSqlPrepClause();
            }

            public override void RenderSqlWhereClause()
            {
                if (checkID) ds.w.Write("\n(T0.КодСтратегии = {0} OR ", sepwords[0]);
                base.RenderSqlWhereClause();
                if (checkID) ds.w.Write(")");
            }
        }

        #endregion

        #endregion

        private readonly IDsOption ids;
        private readonly SearchTextOption searchText;

        public DsoStrategy() : base(Env.DBM_TreeView)
        {
            ids = new IDsOption(this, "id");
            searchText = new SearchTextOption(this, "search");
        }

        public IDsOption IDs
        {
            get { return ids; }
        }

        public SearchTextOption SearchText
        {
            get { return searchText; }
        }

        protected override void RenderSqlSelectClause()
        {
            w.Write("SELECT");
            if (maxRecords > 0) w.Write(" TOP {0}", startRecord + maxRecords);
            w.WriteLine(" * FROM Стратегии T0");
        }

        public override string GetID(DataRow row)
        {
            return row["КодСтратегии"].ToString();
        }

        public override string GetName(DataRow row)
        {
            return row.IsNull("Стратегия") ? "" : (string) row["Стратегия"];
        }
    }
}