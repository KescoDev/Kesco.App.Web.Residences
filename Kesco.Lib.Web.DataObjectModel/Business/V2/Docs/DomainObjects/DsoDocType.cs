using Kesco.Lib.Web.DataObjectModel.Business.V2;
using System.Data;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs
{
	public class DsoDocType : Kesco.Lib.Web.DBManager.DSO
	{
		public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодТипаДокумента" );
			}


			public IDsOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код типа документа";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
			}
		}


		private IDsOption ids;

		public IDsOption IDs
		{
			get { return ids; }
		}


		protected override void RenderSqlSelectClause()
		{
			w.Write( "SELECT" );
			if( maxRecords > 0 ) w.Write( " TOP {0}", startRecord + maxRecords );
			w.WriteLine( @" * FROM (SELECT * FROM ТипыДокументов WHERE ТипДокумента IS NOT NULL) T0 " );
		}


		public override string GetID( System.Data.DataRow row )
		{
			return row[ "КодТипаДокумента" ].ToString();
		}


		public override string GetName( System.Data.DataRow row )
		{
			return row.IsNull( "ТипДокумента" ) ? "" : row[ "ТипДокумента" ].ToString();
		}


		public DataTable GetData()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find( GetSqlCommand().CommandText, dt );
			return dt;
		}


		public DsoDocType() : base( Kesco.Lib.Web.DataObjectModel.Env.Docs )
		{
			ids = new IDsOption( this, "id" );
		}
	}
}