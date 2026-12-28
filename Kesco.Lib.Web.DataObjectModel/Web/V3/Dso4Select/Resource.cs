using System;
using System.Web;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class Resource : V2.Resources.DsoResource, IDso4Select
	{
		public Resource() : base()
		{
			IsShortSelect = false;
		}


		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = Kesco.Lib.Web.DataObjectModel.Env.ResourcesParameters[ "resource_form" ];
			advSearchUrl = Kesco.Lib.Web.DataObjectModel.Env.ResourcesParameters[ "resource_search" ];
		}


		public DataTable GetData( string searchText, int maxRecords )
		{
			this.startRecord = 0;
			this.maxRecords = maxRecords;

			this.SearchText.Text = searchText;
			this.SearchText.Enabled = true;

			IsShortSelect = true;
			// ищем 'И'
			IsCriteriaAnd = 1;
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Resources.Find( this, dt );
			if( dt.Rows.Count != 0 )
				return dt;

			// ищем 'Или'
			IsCriteriaAnd = 0;
			dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Resources.Find( this, dt );
			if( dt.Rows.Count != 0 )
				return dt;

			// ищем 'все'
			IsCriteriaAnd = -1;
			dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Resources.Find( this, dt );
			return dt;
		}


		public DataTable GetData( string id )
		{
			Resource dso = (Resource) Activator.CreateInstance( GetType() );

			dso.IDs.Add( id );
			dso.IDs.Enabled = true;

			if(Math.Abs(Int32.Parse(id)) > V2.Resources.ResourceSlanci.ID_SHIFT )
				dso.IsSlanciResource = true;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Resources.Find( dso.GetSqlCommand().CommandText, dt );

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
			if(IsSlanciResource)
				w.Write( "<td><i>{0}</i></td>", row[ "IsKesco" ].Equals(1) ? "Кеско" : "Сланцы" );
		}


		protected override void RenderSqlOrderByClause()
		{
			w.WriteLine( " ORDER BY РесурсРус" );
		}

	}
}