using System;
using System.Web;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class Dictionary1S : V2.Docs.DSODictionary1S, IDso4Select
	{
		private V2._1s.Types1S Type;
		private string _buhID;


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
			module.Find( this, dt );
			return dt;
		}


		public DataTable GetData( string id )
		{
			Dictionary1S dso = (Dictionary1S) Activator.CreateInstance( GetType(), new object[] {Type._ID, _buhID} );

			dso.IDs.Add( id, false);
			dso.IDs.Enabled = true;

			DataTable dt = new DataTable();
			module.Find( dso.GetSqlCommand().CommandText, dt );
			return dt;
		}


		public void RenderHeader( System.IO.TextWriter w, ref int h )
		{
			w.Write( "<td>{0}</td>", Type._Vid );
		}


		public void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{
			w.Write( "<td>" );
			HttpUtility.HtmlEncode( GetName( row ), w );
			w.Write( "</td>" );
		}


		public Dictionary1S( string type, string buhID ) : base( type, buhID )
		{
			Type = new Business.V2._1s.Types1S( type );
			_buhID = buhID;
		}

	}
}