using System;
using System.Web;
using System.Data;
using Kesco.Lib.Web.TreeViewer.Strategy;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	/// <summary>
	/// Summary description for Strategy.
	/// </summary>
	public class Strategy: DsoStrategy, IDso4Select
	{
		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = "";
			advSearchUrl = TreeViewer.Env.TreeViewParameters[ "tree_strategy_search" ];
		}

		public DataTable GetData( string searchText, int maxRecords )
		{
			this.startRecord = 0;
			this.maxRecords = maxRecords;

			this.SearchText.Text = searchText;
			this.SearchText.Enabled = true;

			DataTable dt = new DataTable();
			TreeViewer.Env.DBM_TreeView.Find( this, dt );
			return dt;
		}

		public DataTable GetData( string id )
		{
			Strategy dso = (Strategy) Activator.CreateInstance( GetType() );

			dso.IDs.Add( id );
			dso.IDs.Enabled = true;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( dso.GetSqlCommand().CommandText, dt );
			return dt;
		}

		public void RenderHeader( System.IO.TextWriter w, ref int h )
		{
		}
		public void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{
			w.Write( "<td>" );
			HttpUtility.HtmlEncode( row[ "Стратегия" ].ToString(), w );
			w.Write( "</td>" );
		}
		protected override void RenderSqlOrderByClause()
		{
			w.WriteLine( " ORDER BY Стратегия" );
		}


	}
}
