using System;
using System.Data;
using System.Web;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class BudgetLine : V2.BudgetLines.DsoBudgetLine, IDso4Select
	{
		public new bool HasEnabledNotFixedOptions()
		{
			return true;
		}


		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = Kesco.Lib.Web.DataObjectModel.Env.BudgetLineParameters[ "budgetline_form" ];
			advSearchUrl = Kesco.Lib.Web.DataObjectModel.Env.BudgetLineParameters[ "budgetline_search" ];
		}


		public DataTable GetData( string searchText, int maxRecords )
		{
			this.startRecord = 0;
			this.maxRecords = maxRecords;

			this.SearchText.Text = searchText;
			this.SearchText.Enabled = true;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find( this, dt );
			return dt;
		}


		public DataTable GetData( string id )
		{
			BudgetLine dso = (BudgetLine) Activator.CreateInstance( GetType() );

			dso.IDs.Add( id );
			dso.IDs.Enabled = true;

			DataTable dt = new DataTable();
			if( id.Equals( "0" ) )
			{
				dt.Columns.Add( "КодСтатьиБюджета" );
				dt.Columns.Add( "СтатьяБюджета" );
				object[] rowVals = new object[2];
				rowVals[ 0 ] = 0;
				rowVals[ 1 ] = "<Все статьи>";
				dt.Rows.Add( rowVals );
			}
			else
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find( dso.GetSqlCommand().CommandText, dt );

			return dt;
		}


		public void RenderHeader( System.IO.TextWriter w, ref int h )
		{
		}


		public void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{
			w.Write( "<td>" );
			HttpUtility.HtmlEncode( (string) row[ "СтатьяБюджета" ], w );
			w.Write( "</td>" );
		}
	}
}