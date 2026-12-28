using System.Collections.Specialized;
using System.Data;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Resources
{
	/// <summary>
	/// 
	/// </summary>
	public class DsoUnit : Kesco.Lib.Web.DBManager.DSO
	{
		#region  лассы опций

		public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0. од≈диницы»змерени€" );
			}


			public IDsOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код единицы измерени€";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
			}
		}


		public class ResourceOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			public override bool RenderSqlPrepClause()
			{
				if( !base.RenderSqlPrepClause() ) return false;

				return items.Count == 1;
			}


			public override void RenderSqlWhereClause()
			{
				FOptItem item = (FOptItem) items[ 0 ];

				Resource rc = new Resource( item.value );

				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( rc._Units );
				if( rc._Unit.Length > 0 ) col.Insert( 0, rc._Unit );

				if( col.Count > 0 ) ds.w.Write( " T0. од≈диницы»змерени€ IN ({0})", Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col ) );
				else ds.w.Write( " 0=1" );
			}


			public ResourceOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "дл€ ресурса";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals;
			}
		}


		public class SearchTextOption : FOptText
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.ќписание" );
			}


			public SearchTextOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "≈диница измерени€ похожа на ...";

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}

		#endregion

		private IDsOption ids;
		private SearchTextOption searchText;
		private ResourceOption resource;

		public IDsOption IDs
		{
			get { return ids; }
		}

		public SearchTextOption SearchText
		{
			get { return searchText; }
		}

		public ResourceOption Resource
		{
			get { return resource; }
		}


		protected override void RenderSqlSelectClause()
		{
			w.Write( "SELECT" );
			if( maxRecords > 0 ) w.Write( " TOP {0}", startRecord + maxRecords );
			w.WriteLine( " * FROM ≈диницы»змерени€ T0" );
		}


		public override string GetID( DataRow row )
		{
			return row[ " од≈диницы»змерени€" ].ToString();
		}


		public override string GetName( DataRow row )
		{
			return row.IsNull( "ќписание" ) ? "" : (string) row[ "ќписание" ];
		}


		public DsoUnit() : base( Env.Resources )
		{
			ids = new IDsOption( this, "id" );
			searchText = new SearchTextOption( this, "search" );
			resource = new ResourceOption( this, "resource" );
		}
	}
}