using System.Data;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.DBManager;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
    public class DsoContractSim : Kesco.Lib.Web.DBManager.DSO
    {
        #region Классы опций

        public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
        {
            protected override void RenderSqlLValue()
            {
                ds.w.Write("T0.КодДоговора");
            }


            public IDsOption(Kesco.Lib.Web.DBManager.DSO filter, string id) : base(filter, id)
            {
                description = "код договора";

                flags = FOptFlags.MatchAnyItem;
                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
                itemFlagsDefault = FOptItemFlags.Equals;
                itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
            }
        }

        public class SearchTextOption : FOptText
        {
            private int wordsCount;
            private const int maxWordsCount = 6;

            public override void RenderSqlWhereClause()
            {
               
                var m = wordPattern.Matches(Text);

                ds.w.Write("(");
                for (wordsCount = 0; wordsCount < m.Count && wordsCount < maxWordsCount; wordsCount++)
                {
                    if (wordsCount > 0) ds.w.Write(" AND ");
                    ds.w.Write("(T0.Заказчик LIKE '%" + SqlEscape(m[wordsCount].Value) + "%' OR T0.НомерДоговора LIKE '" + SqlEscape(m[wordsCount].Value)  + "%')");
                }

                ds.w.Write(")");
               
            }


            public SearchTextOption(Kesco.Lib.Web.DBManager.DSO filter, string id) : base(filter, id)
            {
                description = "Договор на ...";

                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.WordsBeginWith | FOptFlags.WordsContain;
            }
        }

        #endregion

        private IDsOption ids;
        private SearchTextOption searchText;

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
            
            w.WriteLine(@"
SELECT * FROM   (SELECT	КодДоговора, Заказчик, Договор НомерДоговора
FROM	vwrpSIMкартыНеПодключеныОбязательныеУслугиБилайн
GROUP BY КодДоговора, Заказчик, Договор) T0");
        }


        public override string GetID(DataRow row)
        {
            return row["КодДоговора"].ToString();
        }


        public override string GetName(DataRow row)
        {
            return row.IsNull("НомерДоговора") ? "" : (string)row["Заказчик"] + " №" + (string)row["НомерДоговора"];
        }


        public DsoContractSim() : base( Kesco.Lib.Web.DataObjectModel.Env.Corporate )
        {
            ids = new IDsOption(this, "id");
            searchText = new SearchTextOption(this, "search");
        }
    }
}
