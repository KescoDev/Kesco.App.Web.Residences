using System;
using System.Web;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class VoipPool : V2.Corporate.DsoVoipPool, IDso4Select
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
			this.SearchText.Enabled = ( searchText.Length > 0 );

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find( this.GetSqlCommand().CommandText, dt );
			return dt;
		}


		public DataTable GetData( string id )
		{
            VoipPool dso = (VoipPool) Activator.CreateInstance( GetType() );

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
            w.Write("<td>");
            HttpUtility.HtmlEncode((string)row["ПулТелефона"], w);
            w.Write("</td>");
        }

        protected override void RenderSqlOrderByClause()
        {
            w.WriteLine(" ORDER BY ПулТелефона");
        }
    }
}