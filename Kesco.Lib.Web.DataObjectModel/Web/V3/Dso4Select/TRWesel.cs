using System;
using System.Web;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class TRWesel : V2.Persons.DSOTRWesel, IDso4Select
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
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( this, dt );
			return dt;
		}


		public DataTable GetData( string id )
		{
			TRWesel dso = (TRWesel) Activator.CreateInstance( GetType() );

			dso.IDs.Add( id );
			dso.IDs.Enabled = true;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( dso.GetSqlCommand().CommandText, dt );

			return dt;
		}


		public void RenderHeader( System.IO.TextWriter w, ref int h )
		{
			h += 18;

			w.Write( "<td>Код</td>" );
			w.Write( "<td>Название</td>" );
			w.Write( "<td>Транспорт</td>" );
		}


		public void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{
			if( row[ "КодВидаТранспорта" ].Equals( 1 ) )
			{
				w.Write( "<td nowrap>" );
				HttpUtility.HtmlEncode( row[ "КодТранспортногоУзла" ].ToString().PadLeft( 6, '0' ), w );
				w.Write( "</td>" );
			}
			else
			{
				w.Write( "<td nowrap>" );
				HttpUtility.HtmlEncode( row[ "КодТранспортногоУзла" ].ToString(), w );
				w.Write( "</td>" );
			}

			w.Write( "<td nowrap>" );
			HttpUtility.HtmlEncode( row[ "Название" ].ToString(), w );
			w.Write( "</td>" );

			w.Write( "<td nowrap>" );
			HttpUtility.HtmlEncode( row[ "Транспорт" ].ToString(), w );
			w.Write( "</td>" );
		}


		protected override void RenderSqlSelectClause()
		{
			w.Write( "SELECT" );
			if( maxRecords > 0 ) w.Write( " TOP {0}", startRecord + maxRecords );
			w.WriteLine( @"
 T0.КодТранспортногоУзла, T0.Название+ISNULL('['+ЖД.ЖелезнаяДорога +']','') Название, ВТ.ВидТранспорта Транспорт, T0.КодЖелезнойДороги,T0.КодВидаТранспорта		
	FROM ТранспортныеУзлы	T0
		LEFT OUTER JOIN ЖелезныеДороги ЖД ON T0.КодЖелезнойДороги=ЖД.КодЖелезнойДороги
		INNER JOIN ВидыТранспорта ВТ ON  T0.КодВидаТранспорта=ВТ.КодВидаТранспорта	
" );
		}


		protected override void RenderSqlOrderByClause()
		{
			w.WriteLine( " ORDER BY T0.Название,T0.КодВидаТранспорта" );
		}
	}
}