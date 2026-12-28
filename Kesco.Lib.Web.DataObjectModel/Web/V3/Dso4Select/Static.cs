using System.Web;
using System.Data;
using System.Collections.Specialized;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class Static : IDso4Select
	{
		private NameValueCollection items;


		private DataTable GetItemsTable()
		{
			DataTable dt = new DataTable();
			dt.Columns.Add( "id", typeof( int ) );
			dt.Columns.Add( "name", typeof( string ) );

			foreach( string key in items.AllKeys )
				dt.Rows.Add( new object[] {int.Parse( key ), items[ key ]} );
			return dt;
		}

		#region IDso4Select Members

		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = null;
			advSearchUrl = null;
		}


		public DataTable GetData( string searchText, int maxRecords )
		{
			DataTable dt = GetItemsTable();
			//	" LIKE '%" + System.Text.RegularExpressions.Regex.Replace(Sql,"[ ]{1,}","%' AND " + str + " LIKE '%") +  "%'";

			DataView dv = new DataView( dt, "name like '" + searchText.Replace( "'", "''" ) + "%'", "", DataViewRowState.CurrentRows );
			DataTable dt1 = dt.Clone();
			foreach( System.Data.DataRowView rv in dv )
				dt1.Rows.Add( rv.Row.ItemArray );

			return dt1;
		}


		DataTable IDso4Select.GetData( string id )
		{
			DataTable dt = GetItemsTable();
			DataView dv = new DataView( dt, "id=" + id, "", DataViewRowState.CurrentRows );
			DataTable dt1 = dt.Clone();
			foreach( System.Data.DataRowView rv in dv )
				dt1.Rows.Add( rv.Row.ItemArray );

			return dt1;
		}


		public string GetID( DataRow row )
		{
			return row[ "id" ].ToString();
		}


		public string GetName( DataRow row )
		{
			return (string) row[ "name" ];
		}


		public void RenderHeader( System.IO.TextWriter w, ref int h )
		{
		}


		public void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{
			w.Write( "<td nowrap>" );
			HttpUtility.HtmlEncode( row[ "name" ].ToString(), w );
			w.Write( "</td>" );
		}


		public bool HasEnabledNotFixedOptions()
		{
			return false;
		}


		public void SaveToUrl( ref string url )
		{
		}


		public void UseOrderBy( bool use )
		{
		}

        public void SetSearchText(string searchText)
        {
           
        }

        #endregion

        public Static( NameValueCollection items )
		{
			this.items = items;
		}
	}
}