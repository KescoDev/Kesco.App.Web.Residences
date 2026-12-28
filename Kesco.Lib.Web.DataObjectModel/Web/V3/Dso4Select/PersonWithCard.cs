using System;
using System.Data;
using System.IO;
using System.Web;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Persons;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class PersonWithCard : DsoPersonWithCard, IDso4Select
	{
		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = Env.PersonsParameters[ "person_form" ];
			advSearchUrl = Env.PersonsParameters[ "person_search" ];
		}


		public virtual DataTable GetData( string searchText, int maxRecords )
		{
			this.startRecord = 0;
			this.maxRecords = maxRecords;

			this.SearchText.Text = searchText;
			this.SearchText.Enabled = true;

			DataTable dt = new DataTable();
			Env.Persons.Find( this, dt );
			return dt;
		}


		public DataTable GetData( string id )
		{
			PersonWithCard dso = (PersonWithCard) Activator.CreateInstance( GetType() );

			dso.IDs.Add( id );
			dso.IDs.Enabled = true;

			DataTable dt = new DataTable();
			Env.Persons.Find( dso.GetSqlCommand().CommandText, dt );

			return dt;
		}


		public virtual void RenderHeader( TextWriter w, ref int h )
		{
		}


		public virtual void RenderCurrentItem( TextWriter w, DataRow row, ref int h )
		{
			w.Write( "<td>" );
			HttpUtility.HtmlEncode( GetName( row ), w );
			w.Write( "</td>" );
		}


		protected override void RenderSqlOrderByClause()
		{
			w.WriteLine( " ORDER BY Кличка" );
		}


	}
}