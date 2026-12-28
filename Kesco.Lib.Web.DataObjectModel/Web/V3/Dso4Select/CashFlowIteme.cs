using System.Web;
using System.IO;
using System.Data;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class CashFlowItem : IDso4Select
	{
		private int _Root = 0;


		public bool HasEnabledNotFixedOptions()
		{
			return true;
		}

		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = Kesco.Lib.Web.DataObjectModel.Env.CashFlowItemsParameters[ "cashflowitem_form" ];
			advSearchUrl = Kesco.Lib.Web.DataObjectModel.Env.CashFlowItemsParameters[ "cashflowitem_search" ] + "?root=" + _Root.ToString();
        }


		public DataTable GetData( string searchText, int maxRecords )
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.CashFlowItems.Find—татьиƒвижени€ƒенежных—редств( dt, searchText, maxRecords, _Root );
			return dt;
		}


		public DataTable GetData( string id )
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.CashFlowItems.Fill—татьиƒвижени€ƒенежных—редствByID( dt, int.Parse( id ) );
			return dt;
		}


		public void RenderHeader( System.IO.TextWriter w, ref int h )
		{
		}


		public void RenderCurrentItem( TextWriter w, DataRow row, ref int h )
		{
			w.Write( "<td>" );
			HttpUtility.HtmlEncode( (string) row[ "fullPath" ], w );
			w.Write( "</td>" );
		}


		public string GetID( DataRow row )
		{
			return row[ " од—татьиƒвижени€ƒенежных—редств" ].ToString();
		}


		public string GetName( DataRow row )
		{
			//return row.IsNull("—тать€ƒвижени€ƒенежных—редств")?"":(string)row["—тать€ƒвижени€ƒенежных—редств"];
			return row.IsNull( "fullPath" ) ? "" : (string) row[ "fullPath" ];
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

        public CashFlowItem( int root )
		{
			_Root = root;
        }

	}
}