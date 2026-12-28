using System;
using System.Web;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class LicenseType : V2.Corporate.DsoLicenseType, IDso4Select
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
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find( this, dt );
			return dt;
		}


		public DataTable GetData( string id )
		{
			LicenseType dso = (LicenseType) Activator.CreateInstance( GetType() );

			dso.IDs.Add( id );
			dso.IDs.Enabled = true;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find( dso.GetSqlCommand().CommandText, dt );

			return dt;
		}


		public virtual void RenderHeader( System.IO.TextWriter w, ref int h )
		{
		}


		public virtual void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{
			w.Write( "<td>" );
			HttpUtility.HtmlEncode( row[ "ТипЛицензирования" ].ToString() + " (" + row[ "Компания" ].ToString() + ")", w );
			w.Write( "</td>" );
		}


		protected override void RenderSqlOrderByClause()
		{
			w.WriteLine( " ORDER BY КодТипаЛицензирования" );
		}

	}
}