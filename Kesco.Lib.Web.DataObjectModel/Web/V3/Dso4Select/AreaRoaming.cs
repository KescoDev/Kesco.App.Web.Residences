using System;
using System.Web;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class AreaRoaming : V2.Corporate.DsoArea, IDso4Select
	{
		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = Kesco.Lib.Web.DataObjectModel.Env.CorporateParameters[ "area_form" ];
			advSearchUrl = Kesco.Lib.Web.DataObjectModel.Env.CorporateParameters[ "area_search" ];
		}


		public DataTable GetData( string searchText, int maxRecords )
		{
			this.startRecord = 0;
			this.maxRecords = maxRecords;

			this.SearchText.Text = searchText;
			this.SearchText.Enabled = ( searchText.Length > 0 );

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find( this.GetSqlCommand().CommandText, dt );
			return dt;
		}


		public DataTable GetData( string id )
		{
			AreaRoaming dso = (AreaRoaming) Activator.CreateInstance( GetType() );

			dso.IDs.Add( id );
			dso.IDs.Enabled = true;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find( dso.GetSqlCommand().CommandText, dt );

			return dt;
		}


		
		protected override void RenderSqlSelectClause()
		{
			w.Write( "SELECT" );
			if( maxRecords > 0 ) w.Write( " TOP {0}", startRecord + maxRecords );
			w.Write( @" *
FROM 
(SELECT		-1 КодТерритории, 'Европа + СНГ' Территория, 2 КодТТерритории, '' Территория1,'' Caption,'' Caption1, '' Аббревиатура, NULL ТелефонныйКод,'' ТелКодВСтране, '' ТелКодСтраны
UNION SELECT Территории.КодТерритории, Территория, КодТТерритории, Территория1, Caption, Caption1, Аббревиатура, NULL ТелефонныйКод, '' ТелКодВСтране, ТелКодСтраны  
FROM Территории(nolock)) T0

" );
		}


		public void RenderHeader( System.IO.TextWriter w, ref int h )
		{
		}


		public void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{
			w.Write( "<td>" );
			HttpUtility.HtmlEncode( (string) row[ "Территория" ], w );
			w.Write( "</td>" );
		}


		protected override void RenderSqlOrderByClause()
		{
			w.WriteLine( " ORDER BY Территория" );
		}

	}
}