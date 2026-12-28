using System;
using System.Web;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class Equipment : V2.Corporate.DsoEquipment, IDso4Select
	{
		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = Kesco.Lib.Web.DataObjectModel.Env.CorporateParameters[ "Equipment_form" ];
			advSearchUrl = Kesco.Lib.Web.DataObjectModel.Env.CorporateParameters[ "Equipment_search" ];
			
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
			Equipment dso = (Equipment) Activator.CreateInstance( GetType() );

			dso.IDs.Add( id );
			dso.IDs.Enabled = true;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find( dso.GetSqlCommand().CommandText, dt );

			return dt;
		}


		public void RenderHeader( System.IO.TextWriter w, ref int h )
		{
		}


		public void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{
			w.Write( "<td>" );
			w.Write( "[" + row[ " одќборудовани€" ].ToString() + "] " );
			HttpUtility.HtmlEncode( row[ "“ипќборудовани€" ].ToString(), w );
			w.Write( " " );
			HttpUtility.HtmlEncode( row[ "ћодельќборудовани€" ].ToString(), w );
			if( row[ "SN" ].ToString().Length > 0 )
			{
				w.Write( " SN:" );
				HttpUtility.HtmlEncode( row[ "SN" ].ToString(), w );
			}
			w.Write( "</td>" );
		}


		protected override void RenderSqlOrderByClause()
		{
			w.WriteLine( " ORDER BY “ипќборудовани€, ћодельќборудовани€" );
		}

	}
}