using System;
using System.Web;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class Unit : V2.Resources.DsoUnit, IDso4Select
	{
		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = string.Empty;
			advSearchUrl = string.Empty;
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
			Unit dso = (Unit) Activator.CreateInstance( GetType() );

			dso.IDs.Add( id );
			dso.IDs.Enabled = true;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( dso.GetSqlCommand().CommandText, dt );

			return dt;
		}


		public virtual void RenderHeader( System.IO.TextWriter w, ref int h )
		{
		}


		public virtual void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{
			w.Write( "<td>" );
			HttpUtility.HtmlEncode( row[ "ќписание" ].ToString(), w );
			w.Write( "</td>" );

			w.Write( "<td>" );
			HttpUtility.HtmlEncode( row[ "≈диница–ус" ].ToString(), w );
			w.Write( "</td>" );
		}


		protected override void RenderSqlOrderByClause()
		{
			w.WriteLine( " ORDER BY  од√руппы≈диниц, ќписание" );
		}

	}
}