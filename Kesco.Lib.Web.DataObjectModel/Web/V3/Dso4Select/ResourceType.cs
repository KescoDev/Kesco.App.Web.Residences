using System.Web;
using System.Data;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Resources;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class ResourceType : DsoResourceType, IDso4Select
	{
		public ResourceType() : base()
		{
		}


		public DataTable GetData( string searchText, int maxRecords )
		{
			this.MaxRows = maxRecords;
			this.SearchText = searchText;
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Resources.Find( this, dt );
			return dt;
		}


		public DataTable GetData( string id )
		{
			DataTable dt = new DataTable();
			string query;
			query = string.Format( "SELECT ТР.КодТипаРесурса, ТР.ТипРесурса, ТР.КодКатегорииТипаРесурса, КТР.КатегорияТипаРесурса FROM ТипыРесурсов ТР " +
				"INNER JOIN КатегорииТиповРесурсов КТР ON (ТР.КодКатегорииТипаРесурса = КТР.КодКатегорииТипаРесурса) " +
				"WHERE (ТР.КодТипаРесурса = {0})", id );

			Env.Resources.Find( query, dt );
			return dt;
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


		public override string GetName( DataRow row )
		{
			return string.Format( "{0} ({1})", row["ТипРесурса"], row["КатегорияТипаРесурса"] );
		}


		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			advSearchUrl = string.Empty;
			detailsUrl = string.Empty;
		}


		public override string GetID( DataRow row )
		{
			return row["КодТипаРесурса"].ToString();
		}
	}
}