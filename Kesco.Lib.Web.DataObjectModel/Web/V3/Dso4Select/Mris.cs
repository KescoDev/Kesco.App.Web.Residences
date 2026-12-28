using System;
using System.Data;
using System.Web;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class Mris : V2.Docs.DsoMris, IDso4Select
	{
		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = "";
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
			Mris dso = (Mris) Activator.CreateInstance( GetType() );

			dso.IDs.Add( id );
			dso.IDs.Enabled = true;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find( dso.GetSqlCommand().CommandText, dt );

			return dt;
		}


		public void RenderHeader( System.IO.TextWriter w, ref int h )
		{
			h += 18;

			if( MrisDoc.Count == 0 )
				w.Write( "<td>Документ</td>" );
			w.Write( "<td>Продукт</td>" );
		}


		public void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{
			if( MrisDoc.Count == 0 )
			{
				w.Write( "<td>" );
				HttpUtility.HtmlEncode( row[ "Документ" ].ToString(), w );
				w.Write( "</td>" );
			}

			w.Write( "<td>" );
			HttpUtility.HtmlEncode( row[ "РесурсРус" ].ToString() + " [" + ( (double) row[ "Количество" ] ).ToString( "N3" ) + "]", w );
			w.Write( "</td>" );
		}


		protected override void RenderSqlOrderByClause()
		{
			w.WriteLine( " ORDER BY T0.РесурсРус" );
		}

	}
}