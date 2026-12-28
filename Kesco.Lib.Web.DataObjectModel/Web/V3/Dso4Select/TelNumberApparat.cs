using System;
using System.Web;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class TelNumberApparat : V2.Corporate.DsoTelNumberApparat, IDso4Select
	{
		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = "";			
            advSearchUrl = string.IsNullOrEmpty(Config.Settings.tel_finder) ? "/inventoryv3/default/findertel.aspx" : Config.Settings.tel_finder;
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
			TelNumber dso = (TelNumber) Activator.CreateInstance( GetType() );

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
           
            w.Write( "<td width='1%'>" );
				HttpUtility.HtmlEncode(row[ "ПолныйНомер" ].ToString(), w);
                if (row["ПолныйНомер"].ToString() != row["ТелефонныйНомер"].ToString())
                    HttpUtility.HtmlEncode("[" + row["ТелефонныйНомер"].ToString() + "]", w);
            w.Write( "</td>" );
           
            w.Write( "<td noWrap>" );
				HttpUtility.HtmlEncode(row[ "Абонент" ].ToString(), w );
			w.Write( "</td>" );
			w.Write( "<td>" );
				HttpUtility.HtmlEncode(row[ "КодОборудованияПодключения" ].ToString(), w );
			w.Write( "</td>" );
            if (row.Table != null && row.Table.Columns.Contains("Ведомый"))
            {
                w.Write("<td>");
                HttpUtility.HtmlEncode(row["Ведомый"].ToString(), w);
                w.Write("</td>");
            }
            else
            {
                w.Write("<td>&nbsp;</td>");               
            }
		}
		

	}
}