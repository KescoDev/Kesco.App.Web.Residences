using System;
using System.Web;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class Theme : V2.Themes.DsoTheme, IDso4Select
	{
		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = Kesco.Lib.Web.DataObjectModel.Env.ThemesParameters[ "theme_form" ];
			advSearchUrl = Kesco.Lib.Web.DataObjectModel.Env.ThemesParameters[ "theme_search" ];
		}


		public DataTable GetData( string searchText, int maxRecords )
		{
			this.startRecord = 0;
			this.maxRecords = maxRecords;

			this.SearchText.Text = searchText;
			this.SearchText.Enabled = true;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( this, dt );
			return dt;
		}


		public DataTable GetData( string id )
		{
			Theme dso = (Theme) Activator.CreateInstance( GetType() );

			dso.IDs.Add( id );
			dso.IDs.Enabled = true;

			DataTable dt = new DataTable();
			if( id.Equals( "0" ) )
			{
				dt.Columns.Add( "КодТемыЛица" );
				dt.Columns.Add( "ТемаЛица" );
				object[] rowVals = new object[2];
				rowVals[ 0 ] = 0;
				rowVals[ 1 ] = "<Все типы>";
				dt.Rows.Add( rowVals );
			}
			else
				Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( dso.GetSqlCommand().CommandText, dt );

			return dt;
		}


		public void RenderHeader( System.IO.TextWriter w, ref int h )
		{
		}


		public void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{
			w.Write( "<td>" );
			HttpUtility.HtmlEncode( row[ "ТемаЛица" ].ToString(), w );
			w.Write( "</td>" );
		}


		protected override void RenderSqlOrderByClause()
		{
			w.WriteLine( " ORDER BY ТемаЛица" );
		}
	}
}