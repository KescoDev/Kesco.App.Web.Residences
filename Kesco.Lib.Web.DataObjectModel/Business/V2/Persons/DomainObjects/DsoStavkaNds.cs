using System;
using System.Data.SqlClient;
using Kesco.Lib.Web.DataObjectModel.Business.V2;
using System.Data;
using System.Text;
using System.Collections.Specialized;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{
	/// <summary>
	/// Summary description for DsoStavkaNds.
	/// </summary>
	public class DsoStavkaNds : Kesco.Lib.Web.DBManager.DSO
	{
		public class IDsOption : FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодСтавкиНДС");
			}


			public IDsOption(Kesco.Lib.Web.DBManager.DSO filter, string id) : base(filter, id)
			{
				description = "код ставки ндс";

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
					ds.w.Write(" T0.КодСтавкиНДС {1} IN ({0})", Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col), (((FOptItem)items[0]).flags & FOptItemFlags.NotEquals) == FOptItemFlags.NotEquals ? "NOT" : "");
			}
		}


		public class SearchTextOption : FOptText
		{

			protected override void RenderSqlLValue()
			{
				//ds.w.Write("CONVERT(varchar,T0.Величина*100)");
				ds.w.Write("T0.СтавкаНДС");
			}


			public SearchTextOption(Kesco.Lib.Web.DBManager.DSO ds, string id) : base(ds, id)
			{
				description = "СтавкаНДС";

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}


		

		public class ValidDateFromOption : FOptDateTime
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("  ДействуетС");
			}


			public ValidDateFromOption(Kesco.Lib.Web.DBManager.DSO ds, string id)
			    : base(ds, id)
			{
				description = "Ставка ндс действует с";

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.EqualsOrLess;
				itemFlagsMask = FOptItemFlags.EqualsOrLess;
			}
		}

		public class ValidDateToOption : FOptDateTime
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("  ISNULL(DATEADD(month, 12, ДействуетДо),'20500101')");
			}


			public ValidDateToOption(Kesco.Lib.Web.DBManager.DSO ds, string id)
			    : base(ds, id)
			{
				description = "Ставка ндс действует с";

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.More;
				itemFlagsMask = FOptItemFlags.More;
			}
		}

		public class AreaIDOption : FOptInt
		{
			public override void RenderSqlWhereClause()
			{
				base.RenderSqlWhereClause();
			}

			protected override void RenderSqlLValue()
			{
				ds.w.Write("ISNULL(T0.КодТерритории,0)");
			}


			public AreaIDOption(Kesco.Lib.Web.DBManager.DSO filter, string id) : base(filter, id)
			{
				description = "код территории";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
			}
		}


		IDsOption ids;
		SearchTextOption searchText;
				
		ValidDateFromOption validDateFrom;
		ValidDateToOption validDateTo;
		AreaIDOption areaid;

		public DsoStavkaNds() : base(Kesco.Lib.Web.DataObjectModel.Env.Persons)
		{
			ids = new IDsOption(this, "id");
			searchText = new SearchTextOption(this, "Search");
			areaid = new AreaIDOption(this, "areaid");			
			validDateFrom = new ValidDateFromOption(this, "validDateFrom");
			validDateTo = new ValidDateToOption(this, "validDateTo");
		}


		public IDsOption IDs
		{
			get
			{
				return ids;
			}
		}
		

		public ValidDateFromOption ValidDateFrom
		{
			get
			{
				return validDateFrom;
			}
		}
		public ValidDateToOption ValidDateTo
		{
			get
			{
				return validDateTo;
			}
		}

		public SearchTextOption SearchText
		{
			get
			{
				return searchText;
			}
		}
		public AreaIDOption Areaid
		{
			get
			{
				return areaid;
			}
		}

		protected override void RenderSqlSelectClause()
		{
			w.Write("SELECT");
			if (maxRecords > 0)
				w.Write(" TOP {0}", startRecord + maxRecords);
			w.Write(" * FROM СтавкиНДС T0");
		}

		protected override void RenderSqlOrderByClause()
		{
			w.Write("\nORDER BY Приоритет");
		}



	}
}
