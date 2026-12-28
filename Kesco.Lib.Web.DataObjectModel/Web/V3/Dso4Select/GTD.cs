using System;
using System.Web;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class GTD : V2.Docs.DsoGTD, IDso4Select
	{
		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = "runatserver";
			advSearchUrl = "";

		}


		public DataTable GetData( string searchText, int maxRecords )
		{
			this.startRecord = 0;
			this.maxRecords = maxRecords;

			this.SearchText.Text = searchText;
			this.SearchText.Enabled = true;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find( this, dt );
			return dt;
		}


		public DataTable GetData( string id )
		{
			GTD dso = (GTD) Activator.CreateInstance( GetType() );

			dso.IDs.Add( id );
			dso.IDs.Enabled = true;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find( dso.GetSqlCommand().CommandText, dt );

			return dt;
		}


		public void RenderHeader( System.IO.TextWriter w, ref int h )
		{
			h += 18;

			w.Write( "<td>Номер</td>" );
			w.Write( "<td>Дата</td>" );
		}


		public void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{
			w.Write( "<td nowrap>" );
			HttpUtility.HtmlEncode( (string) row[ "НомерДокумента" ], w );
			w.Write( "</td>" );

			w.Write( "<td nowrap>" );
			if( !row.IsNull( "ДатаДокумента" ) )
				w.Write( ( (DateTime) row[ "ДатаДокумента" ] ).ToString( "dd.MM.yyyy" ) );
			w.Write( "</td>" );
		}


		protected override void RenderSqlOrderByClause()
		{
			w.WriteLine( " ORDER BY T0.ДатаДокумента DESC,T0.НомерДокумента" );
		}
	}
}