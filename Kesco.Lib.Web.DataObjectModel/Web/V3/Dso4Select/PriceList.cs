using System;
using System.Web;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class PriceList : V2.Docs.DsoPriceList, IDso4Select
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

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find( this, dt );
			return dt;
		}


		public DataTable GetData( string id )
		{
			DocType dso = (DocType) Activator.CreateInstance( GetType() );

			dso.IDs.Add( id );
			dso.IDs.Enabled = true;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find( dso.GetSqlCommand().CommandText, dt );

			return dt;
		}


		public void RenderHeader( System.IO.TextWriter w, ref int h )
		{
			h += 18;
			w.Write( "<td nowrap>Тип документа</td>" );
		}


		public void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{
			w.Write( "<td nowrap>" );
			HttpUtility.HtmlEncode( row[ "ТипДокумента" ].ToString(), w );
			w.Write( "</td>" );
		}


		protected override void RenderSqlOrderByClause()
		{
			w.WriteLine( " ORDER BY T0.ТипДокумента" );
		}

	}
}