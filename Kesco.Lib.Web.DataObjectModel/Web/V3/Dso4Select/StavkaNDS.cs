using System.Web;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class StavkaNDS : V2.Persons.DsoStavkaNds, IDso4Select
	{
		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = null;
			advSearchUrl = null;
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


		DataTable IDso4Select.GetData( string id )
		{
			V2.Persons.DsoStavkaNds dso = new V2.Persons.DsoStavkaNds();
			dso.IDs.Add( id );
			dso.IDs.Enabled = true;
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( dso.CmdText, dt );

			return dt;
		}


		public override string GetID( DataRow row )
		{
			return row[ 0 ].ToString();
		}


		public override string GetName( DataRow row )
		{
			return (string) row[ 1 ];
		}


		public void RenderHeader( System.IO.TextWriter w, ref int h )
		{
		}


		public void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{
			w.Write( "<td>" );
			HttpUtility.HtmlEncode( GetName( row ), w );
			w.Write( "</td>" );
		}
	}
}