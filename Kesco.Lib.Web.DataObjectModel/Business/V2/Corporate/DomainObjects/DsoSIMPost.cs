using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
    public class DsoSIMPost : DSO
    {
        #region OptionClasses

        public class IDsOption : FOptInt
        {
            protected override void RenderSqlLValue()
            {
                ds.w.Write("КодДолжности");
            }


            public IDsOption(DSO filter, string id) : base(filter, id)
            {
                description = "код должности";

                flags = FOptFlags.MatchAnyItem;
                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
                itemFlagsDefault = FOptItemFlags.Equals;
                itemFlagsMask = FOptItemFlags.Equals;
            }
        }

        public class SearchTextOption : FOptText
        {
            private int wordsCount;
            private const int maxWordsCount = 4;

            public override void RenderSqlWhereClause()
            {

                var m = wordPattern.Matches(Text);

                ds.w.Write("(");
                for (wordsCount = 0; wordsCount < m.Count && wordsCount < maxWordsCount; wordsCount++)
                {
                    if (wordsCount > 0) ds.w.Write(" AND ");
                    ds.w.Write("(T0.Название LIKE '% " + SqlEscape(m[wordsCount].Value) + "%')");
                }

                ds.w.Write(")");

            }


            public SearchTextOption(DSO filter, string id) : base(filter, id)
            {
                description = "Название";
                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
            }
        }

        #endregion

        private IDsOption ids;
        private SearchTextOption searchText;
        public IDsOption IDs { get { return ids; } }

        public SearchTextOption SearchText
        {
            get { return searchText; }
        }

        protected override void RenderSqlSelectClause()
        {
            w.Write("SELECT");
            if (maxRecords > 0) w.Write(" TOP {0}", startRecord + maxRecords);

            w.WriteLine(@" 
     * FROM (
        SELECT 	КодДолжности, ЛицаЗаказчики.КодЛица, ЛицаЗаказчики.Кличка Компания, 
	            vwДолжности.Подразделение, vwДолжности.Должность, 
	            vwДолжности.КодСотрудника, ISNULL(Сотрудники.ФИО,'') Сотрудник,
	            SIMКартаНомер, L, R, 
	            ' ' + ЛицаЗаказчики.Кличка + ' ' + vwДолжности.Должность + ISNULL(' ' + Сотрудники.ФИО,'') + ISNULL(' ' + NULLIF(SIMКартаНомер,''),'') Название   
FROM	vwДолжности INNER JOIN 
	    ЛицаЗаказчики ON ЛицаЗаказчики.КодЛица = vwДолжности.КодЛица LEFT JOIN
	    Сотрудники ON vwДолжности.КодСотрудника = Сотрудники.КодСотрудника
WHERE	НеобходимаSIMКарта=1) T0
");
        }

        public override string GetID(DataRow row)
        {
            return row["КодДолжности"].ToString();
        }

        public override string GetName(DataRow row)
        {

            var sb = new StringBuilder();
            
            if (!row["Компания"].Equals(string.Empty))
                sb.Append(row["Компания"]);
            
            if (!row["Должность"].Equals(string.Empty))
            {
                if (sb.Length > 0) sb.Append(" ");
                sb.Append(row["Должность"]);
            }

            if (!row["Сотрудник"].Equals(string.Empty))
            {
                if (sb.Length > 0) sb.Append(" ");
                sb.Append(row["Сотрудник"]);
            }

            if (!row["SIMКартаНомер"].Equals(string.Empty))
            {
                if (sb.Length > 0) sb.Append(" ");

                sb.Append("[");
                sb.Append(row["SIMКартаНомер"]);
                sb.Append("]");
            }

            return sb.ToString();
        }

        public DsoSIMPost() : base( Env.Corporate )
		{
            ids = new IDsOption(this, "id");
            searchText = new SearchTextOption(this, "search");
        }
    }
}
