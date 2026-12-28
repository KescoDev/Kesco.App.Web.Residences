using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Resources;
using System.Threading;
using System.Web;
using Kesco.Lib.Web.Config;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class AvailablePhone : IDso4Select
	{
		public static ResourceManager rc4Page = new ResourceManager( typeof( AvailablePhone ) );
		protected Thread th;

		protected string culture = "ru";

		private string detailsUrl = "";
		private string searchUrl = "";
		private string clientName = "";

		public string ClientName
		{
			get { return clientName; }
			set { clientName = value; }
		}

		#region IDso4Select Members

		public bool HasEnabledNotFixedOptions()
		{
			return false;
		}


		public string GetID( DataRow row )
		{
			return row[ "КодОборудования" ].ToString();
		}


		public string GetName( DataRow row )
		{
			return row.IsNull( "ТелефонныйНомер" ) ? "" : (string) row[ "ТелефонныйНомер" ] + ( (char) 160 ) + (string) row[ "Тип" ] + ( (char) 160 ) + (string) row[ "Оборудование" ];
		}


		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = this.detailsUrl;
			advSearchUrl = this.searchUrl;
		}


		public DataTable GetData( string searchText, int maxRecords )
		{
			DataTable dt = new DataTable( "AllData" );

			SqlCommand cmd = new SqlCommand( "sp_ДоступныеТелефоны" );
			cmd.CommandType = CommandType.StoredProcedure;
			cmd.Parameters.Add( "@СетевоеИмя", clientName );
			Env.Corporate.Find( cmd, dt );

			if( searchText.Length == 0 ) return dt;

			dt.DefaultView.RowFilter = "ТелефонныйНомер LIKE '" + searchText + "'";
			if( dt.DefaultView.Count == 0 ) return dt;

            return Kesco.Lib.Web.DataObjectModel.Extention.CreateTable(dt.DefaultView);
		}


		public DataTable GetData( string id )
		{
			DataTable dt = new DataTable( "AllData" );

			SqlCommand cmd = new SqlCommand( "sp_ДоступныеТелефоны" );
			cmd.CommandType = CommandType.StoredProcedure;
			cmd.Parameters.Add( "@СетевоеИмя", clientName );
			Env.Corporate.Find( cmd, dt );

			dt.DefaultView.RowFilter = "КодОборудования = " + id;
			if( dt.DefaultView.Count == 0 ) return dt;

			return Kesco.Lib.Web.DataObjectModel.Extention.CreateTable( dt.DefaultView );
		}


		public void RenderHeader( TextWriter w, ref int h )
		{
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			if( p._CurrentEmployee.Length > 0 && !p.CurrentEmployee.Unavailable )
				culture = p.CurrentEmployee._Language;

			Thread.CurrentThread.CurrentCulture = Thread.CurrentThread.CurrentUICulture = CorporateCulture.GetCorporateCulture( culture );
			th = Thread.CurrentThread;

			w.Write( "<td>" + rc4Page.GetString( "ColumnPhone" ) + "</td>" );
			w.Write( "<td>" + rc4Page.GetString( "ColumnType" ) + "</td>" );
			w.Write( "<td>" + rc4Page.GetString( "ColumnEquipment" ) + "</td>" );
			w.Write( "<td>" + rc4Page.GetString( "ColumnLocation" ) + "</td>" );
		}


		public void RenderCurrentItem( TextWriter w, DataRow row, ref int h )
		{
			w.Write( "<td nowrap>" );
			HttpUtility.HtmlEncode( row[ "ТелефонныйНомер" ].ToString(), w );
			w.Write( "</td>" );

			w.Write( "<td nowrap>" );
			HttpUtility.HtmlEncode( row[ "Тип" ].ToString(), w );
			w.Write( "</td>" );

			w.Write( "<td nowrap>" );
			HttpUtility.HtmlEncode( row[ "Оборудование" ].ToString(), w );
			w.Write( "</td>" );

			w.Write( "<td nowrap>" );
			HttpUtility.HtmlEncode( row[ "Расположение" ].ToString(), w );
			w.Write( "</td>" );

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
    }
}