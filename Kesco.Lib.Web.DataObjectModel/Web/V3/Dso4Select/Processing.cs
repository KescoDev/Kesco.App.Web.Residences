using System;
using System.Web;
using System.Data;
using System.Text.RegularExpressions;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class Processing : V2.Persons.Processings.DsoProcessing, V3.IDso4Select
	{
		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = Kesco.Lib.Web.DataObjectModel.Env.PersonsParameters[ "processing_form" ];
			advSearchUrl = Kesco.Lib.Web.DataObjectModel.Env.PersonsParameters[ "processing_search" ];
		}


		public DataTable GetData( string searchText, int maxRecords )
		{
			this.startRecord = 0;
			this.maxRecords = maxRecords;

			searchText = searchText.Trim();

			if( this.Number.Enabled = Regex.IsMatch( searchText, "^\\d+$", RegexOptions.IgnoreCase ) )
				this.Number.Set( int.Parse( searchText ) );

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( this.GetSqlCommand().CommandText, dt );
			return dt;
		}


		public DataTable GetData( string id )
		{
			Processing dso = (Processing) Activator.CreateInstance( GetType() );

			dso.IDs.Add( id );
			dso.IDs.Enabled = true;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( dso.GetSqlCommand().CommandText, dt );

			return dt;
		}


		public void RenderHeader( System.IO.TextWriter w, ref int h )
		{
		}


		public void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{
			V2.Resources.Resource rs = new V2.Resources.Resource( row[ "КодСырья" ].ToString() );
			w.Write( "<td>" );
			HttpUtility.HtmlEncode( row[ "КодПроцессинга" ].ToString(), w );
			w.Write( "</td><td>" );
			w.Write( ( (DateTime) row[ "МесяцВыхода" ] ).ToString( "y" ) );
			w.Write( "</td><td>" );
			HttpUtility.HtmlEncode( rs._Name, w );
			w.Write( "</td>" );
		}


		protected override void RenderSqlSelectClause()
		{
			w.Write( "SELECT" );
			if( maxRecords > 0 ) w.Write( " TOP {0}", startRecord + maxRecords );
			w.Write( " * FROM Процессинги T0 ", maxRecords );
		}


		protected override void RenderSqlOrderByClause()
		{
			w.WriteLine( " ORDER BY T0.МесяцВыхода" );
		}
	}
}