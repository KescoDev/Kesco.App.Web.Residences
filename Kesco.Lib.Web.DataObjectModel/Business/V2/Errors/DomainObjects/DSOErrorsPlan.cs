using System;
using System.Collections.Generic;
using System.Text;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Errors.DomainObjects
{
    public class DSOErrorsPlan : Kesco.Lib.Web.DBManager.DSO
    {
        #region OptionClasses

		public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодЗаявки" );
			}


			public IDsOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код роли";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
			}
		}
        public class SearchTextOption : Kesco.Lib.Web.DBManager.FOptText
		{
            protected override void RenderSqlLValue()
            {
                ds.w.Write("CONVERT(varchar, T0.КодЗаявки)");
            }


            public SearchTextOption(Kesco.Lib.Web.DBManager.DSO filter, string id)
                : base(filter, id)
            {
                description = "Тип лицензирования похож на ...";

                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
            }
		}
        public class DatePlanFromOption : FOptDateTime
        {
            public DatePlanFromOption(Kesco.Lib.Web.DBManager.DSO ds, string id)
                : base(ds, id)
			{
				description = "Дата плана от";

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
                itemFlagsDefault = FOptItemFlags.Equals;
                itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More | FOptItemFlags.EqualsOrLess | FOptItemFlags.EqualsOrMore;
			}


			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.От" );
			}
        }
        public class ResUserOption : Kesco.Lib.Web.DBManager.FOptInt
        {
            protected override void RenderSqlLValue()
            {
                ds.w.Write("T0.КодОтветственногоСотрудника");
            }


            public ResUserOption(Kesco.Lib.Web.DBManager.DSO filter, string id)
                : base(filter, id)
            {
                description = "код роли";

                flags = FOptFlags.MatchAnyItem;
                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
                itemFlagsDefault = FOptItemFlags.Equals;
                itemFlagsMask = FOptItemFlags.Equals;
            }
        }
        public class PlanIdOption : Kesco.Lib.Web.DBManager.FOptInt
        {
            protected override void RenderSqlLValue()
            {
                ds.w.Write("T0.КодПланаРаботы");
            }


            public PlanIdOption(Kesco.Lib.Web.DBManager.DSO filter, string id)
                : base(filter, id)
            {
                description = "код плана работ";

                flags = FOptFlags.MatchAnyItem;
                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
                itemFlagsDefault = FOptItemFlags.Equals;
                itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
            }
        }

        public class OrderIdOption : Kesco.Lib.Web.DBManager.FOptInt
        {
            protected override void RenderSqlLValue()
            {
                ds.w.Write("T0.КодЗаявки");
            }


            public OrderIdOption(Kesco.Lib.Web.DBManager.DSO filter, string id)
                : base(filter, id)
            {
                description = "код заявки";

                flags = FOptFlags.MatchAnyItem;
                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
                itemFlagsDefault = FOptItemFlags.Equals;
                itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
            }
        }

        public class PriorityOption : Kesco.Lib.Web.DBManager.FOptInt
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


            public PriorityOption(Kesco.Lib.Web.DBManager.DSO filter, string id)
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
        private DatePlanFromOption datePlan;
        private ResUserOption resUser;
        private PlanIdOption planId;
        private OrderIdOption orderId;
        private PriorityOption priority;


		public IDsOption IDs
		{
			get { return ids; }
		}


		public SearchTextOption SearchText
		{
			get { return searchText; }
		}

        public DatePlanFromOption DatePlan
        {
            get { return datePlan; }
        }

        public ResUserOption ResUser
        {
            get { return resUser; }
        }

        public PlanIdOption PlanId
        {
            get { return planId; }
        }

        public OrderIdOption OrderId
        {
            get { return orderId; }
        }

        public PriorityOption Priority
        {
            get { return priority; }
        }


		protected override void RenderSqlSelectClause()
		{
		    var sql = string.Format(@"
SELECT {0} * FROM (SELECT  КодПланаРаботы, Пиктограмма, ПланыРабот.КодЗаявки, Заявки.КодОтветственногоСотрудника, '№'+convert(varchar,ПланыРабот.КодЗаявки)+' ('+convert(varchar,ПланыРабот.От,104)+')' Заявка, От, До, Заявки.Задания Описание, Заявки.РаботаЗавершена, ПланыРабот.РабочихДней
FROM ПланыРабот 
		INNER JOIN Заявки ON ПланыРабот.КодЗаявки = Заявки.КодЗаявки
        INNER JOIN Приоритеты ON Заявки.КодПриоритета = Приоритеты.КодПриоритета
) T0
WHERE T0.РаботаЗавершена = 0 AND T0.РабочихДней > 0 AND NOT EXISTS(SELECT * FROM ПланыРабот X WHERE X.КодЗаявки = T0.КодЗаявки AND X.От > T0.От)
", maxRecords > 0 ? string.Format("TOP {0}", startRecord + maxRecords) : "");


            w.Write(sql);
			
		}


		public override string GetID( System.Data.DataRow row )
		{
			return row[ "КодЗаявки" ].ToString();
		}


		public override string GetName( System.Data.DataRow row )
		{
            return row.IsNull("Заявка") ? "" : (string)row["Заявка"];
		}


        public DSOErrorsPlan()
            : base(Kesco.Lib.Web.DataObjectModel.Env.Errors)
		{
			ids = new IDsOption( this, "id" );
			searchText = new SearchTextOption( this, "search" );
            datePlan = new DatePlanFromOption(this, "datePlan");
            resUser = new ResUserOption(this, "resUser");
            planId = new PlanIdOption(this, "planId");
            orderId = new OrderIdOption(this, "orderId");
            priority = new PriorityOption(this, "priority");

		}
    }
}
