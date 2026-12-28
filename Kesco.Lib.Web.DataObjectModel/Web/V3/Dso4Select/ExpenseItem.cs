using System.Data;
using System.Web;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class ExpenseItem : IDso4Select
	{
		public bool HasEnabledNotFixedOptions()
		{
			return true;
		}


		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = Kesco.Lib.Web.DataObjectModel.Env.ExpenseItemsParameters[ "expenseitem_form" ];
			advSearchUrl = Kesco.Lib.Web.DataObjectModel.Env.ExpenseItemsParameters[ "expenseitem_search" ];
		}


		public DataTable GetData( string searchText, int maxRecords )
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.ExpenseItems.FindСтатьиЗатрат( dt, searchText, maxRecords );
			return dt;
		}


		public DataTable GetData( string id )
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.ExpenseItems.FillСтатьиЗатратByID( dt, int.Parse( id ) );
			return dt;
		}


		public void RenderHeader( System.IO.TextWriter w, ref int h )
		{
		}


		public void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{
			w.Write( "<td>" );
			HttpUtility.HtmlEncode( (string) row[ "СтатьяЗатрат" ], w );
			w.Write( "</td>" );
		}


		public string GetID( DataRow row )
		{
			return row[ "КодСтатьиЗатрат" ].ToString();
		}


		public string GetName( DataRow row )
		{
			return row.IsNull( "СтатьяЗатрат" ) ? "" : (string) row[ "СтатьяЗатрат" ];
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
    }
}