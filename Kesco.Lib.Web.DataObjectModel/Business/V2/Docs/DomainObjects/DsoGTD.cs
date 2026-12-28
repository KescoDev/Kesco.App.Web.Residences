using System;
using System.Data;
using Kesco.Lib.Web.DataObjectModel.Business.V2;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs
{
	public class DsoGTD : Kesco.Lib.Web.DBManager.DSO
	{
		#region классы опций

		public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодДокумента" );
			}


			public IDsOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код КодДокумента";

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
				ds.w.Write( " T0.НомерДокумента" );
			}


			public SearchTextOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Номер документа";
				rl = true;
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
            w.WriteLine(" * FROM vw_Д_ГТД T0");
		}


		public override string GetID( System.Data.DataRow row )
		{
			return row[ "КодДокумента" ].ToString();
		}


		public override string GetName( System.Data.DataRow row )
		{
			return row[ "НомерДокумента" ] + ( row.IsNull( "ДатаДокумента" ) ? "" : " от " + ( (DateTime) row[ "ДатаДокумента" ] ).ToString( "dd.MM.yyyy г." ) );
		}


		public DataTable GetData()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find( GetSqlCommand().CommandText, dt );
			return dt;
		}


		public DsoGTD() : base( Kesco.Lib.Web.DataObjectModel.Env.Persons )
		{
			ids = new IDsOption( this, "id" );
			searchText = new SearchTextOption( this, "Search" );
		}
	}
}