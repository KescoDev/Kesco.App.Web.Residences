using System.Data;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
	public class DsoLicenseType : Kesco.Lib.Web.DBManager.DSO
	{
		#region  лассы опций

		public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0. од“ипаЋицензировани€" );
			}


			public IDsOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код типа лицензировани€";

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
				ds.w.Write( "T0.“ипЋицензировани€" );
			}


			public SearchTextOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "“ип лицензировани€ похож на ...";

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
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
			w.Write( "SELECT" );
			if( maxRecords > 0 ) w.Write( " TOP {0}", startRecord + maxRecords );
			w.WriteLine( " * FROM “ипыЋицензировани€ T0" );
		}


		public override string GetID( DataRow row )
		{
			return row[ " од“ипаЋицензировани€" ].ToString();
		}


		public override string GetName( DataRow row )
		{
			return row.IsNull( "“ипЋицензировани€" ) ? "" : (string) row[ "“ипЋицензировани€" ];
		}


		public DsoLicenseType() : base( Kesco.Lib.Web.DataObjectModel.Env.Corporate )
		{
			ids = new IDsOption( this, "id" );
			searchText = new SearchTextOption( this, "search" );
		}
	}
}