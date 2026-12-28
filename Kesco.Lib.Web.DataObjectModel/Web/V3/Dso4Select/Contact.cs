using System;
using System.Web;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class Contact : V2.Persons.DSOContact, IDso4Select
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
			Contact dso = (Contact) Activator.CreateInstance( GetType() );

			dso.IDs.Add( id );
			dso.IDs.Enabled = true;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( dso.GetSqlCommand().CommandText, dt );

			return dt;
		}


		public void RenderHeader( System.IO.TextWriter w, ref int h )
		{
			h += 18;

			w.Write( "<td>Контакт</td>" );
			w.Write( "<td>Тип</td>" );
		}


		public void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{
			w.Write( "<td nowrap>" );
			HttpUtility.HtmlEncode( (string) row[ "Контакт" ], w );
			w.Write( "</td>" );

			w.Write( "<td nowrap>" );
			HttpUtility.HtmlEncode( (string) row[ "ТипКонтакта" ], w );
			w.Write( "</td>" );
		}


		protected override void RenderSqlSelectClause()
		{
			w.Write( "SELECT TOP 10" );
			w.WriteLine( @"
 * FROM
(
	SELECT КодКонтакта,КодЛица, Контакт, КонтактRL, K.КодТипаКонтакта, ТипКонтакта, Примечание
	FROM vwКонтакты K 
		INNER JOIN ТипыКонтактов T ON K.КодТипаКонтакта =T.КодТипаКонтакта
	WHERE K.КодТипаКонтакта<20
) T0
" );
		}


		protected override void RenderSqlOrderByClause()
		{
			w.WriteLine( " ORDER BY T0.КодТипаКонтакта,T0.Контакт" );
		}
	}
}