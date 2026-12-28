using System;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Errors.DomainObjects
{
    public class DSOErrors : DSO
    {
        #region OptionClasses

		public class IDsOption : FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодЗаявки" );
			}

            public IDsOption( DSO filter, string id ) : base( filter, id )
			{
				description = "код заявки";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
			}
		}

        public class SearchTextOption : FOptText
		{
            protected override void RenderSqlLValue()
            {
                ds.w.Write("CONVERT(varchar, T0.КодЗаявки)");
            }


            public SearchTextOption(DSO filter, string id) : base(filter, id)
            {
                description = "Заявка";

                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
            }
		}

        public class DatePlanFromOption : FOptDateTime
        {
            public DatePlanFromOption(DSO ds, string id) : base(ds, id)
			{
				description = "Дата заявки";

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
                itemFlagsDefault = FOptItemFlags.Equals;
                itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More | FOptItemFlags.EqualsOrLess | FOptItemFlags.EqualsOrMore;
			}


			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.ДатаЗаявки");
			}
        }
        public class ResUserOption : FOptInt
        {
            protected override void RenderSqlLValue()
            {
                ds.w.Write("T0.КодОтветственногоСотрудника");
            }

            public ResUserOption(DSO filter, string id) : base(filter, id)
            {
                description = "Код ответственного сотрудника";

                flags = FOptFlags.MatchAnyItem;
                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
                itemFlagsDefault = FOptItemFlags.Equals;
                itemFlagsMask = FOptItemFlags.Equals;
            }

        }

        public class OrderIdOption : FOptInt
        {
            protected override void RenderSqlLValue()
            {
                ds.w.Write("T0.КодЗаявки");
            }

            public OrderIdOption(DSO filter, string id) : base(filter, id)
            {
                description = "код заявки";

                flags = FOptFlags.MatchAnyItem;
                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
                itemFlagsDefault = FOptItemFlags.Equals;
                itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
            }

            public override void RenderSqlWhereClause()
            {

                StringCollection col = new StringCollection();
                for (int i = 0; i < items.Count; i++)
                    col.Add(((FOptItem)items[i]).value);

                if (items.Count > 0)
                    ds.w.Write(@" T0.Заявки.КодОтветственногоСотрудника={0}", (FOptItem)items[0]);
            }

        }

        public class PriorityOption : FOptInt
        {
            public override void RenderSqlWhereClause()
            {
                if (items.Count > 0)
                {
                    if (Inverse) ds.w.Write("NOT ");
                    ds.w.Write(
                        "EXISTS (SELECT * FROM Заявки TI (nolock) WHERE TI.КодЗаявки=T0.КодЗаявки AND ");

                        ds.w.Write("TI.КодПриоритета IN (");
                        RenderCSVList();
                        ds.w.Write(")");
                    
                    ds.w.Write(")");
                }
            }


            public PriorityOption(DSO filter, string id)
                : base(filter, id)
            {
                description = "приоритет заявки";

                flags = FOptFlags.MatchAnyItem;
                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
                itemFlagsDefault = FOptItemFlags.Equals;
                itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
            }
        }

        #endregion

        private IDsOption ids;
		private SearchTextOption searchText;
        private OrderIdOption orderId;
        private ResUserOption resUser;

        public IDsOption IDs
		{
			get { return ids; }
		}

		public SearchTextOption SearchText
		{
			get { return searchText; }
		}

        public ResUserOption ResUser
        {
            get { return resUser; }
        }

        public OrderIdOption OrderId
        {
            get { return orderId; }
        }

		protected override void RenderSqlSelectClause()
		{           
            var sql = string.Format(@"
SELECT {0} * FROM  (SELECT  Заявки.КодЗаявки, Пиктограмма, Заявки.КодОтветственногоСотрудника, Заявки.Задания, Заявки.РаботаЗавершена, Заявки.ДатаЗаявки, Заявки.КодЛицаЗаказчика, Заявки.Создал 
FROM Заявки INNER JOIN Приоритеты ON Заявки.КодПриоритета = Приоритеты.КодПриоритета
WHERE Заявки.РаботаЗавершена=0
) T0
", maxRecords > 0 ? string.Format("TOP {0}", startRecord + maxRecords) : "");

            w.Write(sql);
			
		}

        public override string GetID( DataRow row )
		{
			return row[ "КодЗаявки" ].ToString();
		}


		public override string GetName(DataRow row)
		{
			return "Заявка № " + row["КодЗаявки"] + " от " + ((DateTime)row["ДатаЗаявки"]).ToString("dd.MM.yy");
		}

        public DSOErrors() : base(Env.Errors)
		{
			ids = new IDsOption( this, "id" );
			searchText = new SearchTextOption( this, "search" );
            orderId = new OrderIdOption(this, "orderId");
            resUser = new ResUserOption(this, "resUser");
        }
    }
}
