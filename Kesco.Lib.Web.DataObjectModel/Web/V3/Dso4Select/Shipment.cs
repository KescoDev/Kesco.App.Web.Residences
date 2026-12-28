using System;
using System.Data;
using System.IO;
using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class Shipment : DSOShipment, IDso4Select
	{
		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = Kesco.Lib.Web.Config.Settings.shipment_form;
			advSearchUrl = Kesco.Lib.Web.Config.Settings.shipment_search;
		}


		public DataTable GetData( string searchText, int maxRecords )
		{
			this.startRecord = 0;
			this.maxRecords = maxRecords;

			this.SearchText.Text = searchText;
			this.SearchText.Enabled = true;

			DataTable dt = new DataTable();
			Env.Docs.Find( this, dt );
			return dt;
		}


		public DataTable GetData( string id )
		{
			Shipment dso = (Shipment) Activator.CreateInstance( GetType() );

			dso.IDs.Add( id );
			dso.IDs.Enabled = true;

			DataTable dt = new DataTable();
			Env.Docs.Find( dso.GetSqlCommand().CommandText, dt );

			return dt;
		}


		public void RenderHeader( TextWriter w, ref int h )
		{
			h += 18;
			w.Write( "<td>Отправка</td>" );
		}


		public void RenderCurrentItem( TextWriter w, DataRow row, ref int h )
		{
			w.Write( "<td nowrap>{0}</td>", row[ "ОтправкаВагона" ].ToString() );
		}
	}
}