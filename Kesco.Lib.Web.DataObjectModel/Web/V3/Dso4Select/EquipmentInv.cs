using System;
using System.Web;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class EquipmentInv : V2.Corporate.DsoEquipmentInv, IDso4Select
	{
		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = Kesco.Lib.Web.DataObjectModel.Env.CorporateParameters[ "Equipment_form" ];
			advSearchUrl = ""; //Kesco.Lib.Web.DataObjectModel.Env.CorporateParameters["Equipment_search"];
		}


		public DataTable GetData( string searchText, int maxRecords )
		{
			this.startRecord = 0;
			this.maxRecords = maxRecords;

			this.SearchText.Text = searchText;
			this.SearchText.Enabled = ( searchText.Length > 0 );

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find( this.GetSqlCommand().CommandText, dt );
			return dt;
		}


		public DataTable GetData( string id )
		{
			EquipmentInv dso = (EquipmentInv) Activator.CreateInstance( GetType() );

			dso.IDs.Add( id );
			dso.IDs.Enabled = true;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find( dso.GetSqlCommand().CommandText, dt );
			dt.DefaultView.Sort = "КодОборудования";

			return dt;
		}


		public void RenderHeader( System.IO.TextWriter w, ref int h )
		{
		}


		private string GenerateHighlightString( string source, string search )
		{
			int start = source.ToLower().IndexOf( search.ToLower() );
			if( search.Length > 0 && start >= 0 )
			{
				string s = source.Substring( start, search.Length );
				string slice = "<span style='background-color:yellow'>" + HttpUtility.HtmlEncode( s ) + "</span>";
				return HttpUtility.HtmlEncode( source.Replace( s, "hjklgfdsa" ) ).Replace( "hjklgfdsa", slice );
			}

			return HttpUtility.HtmlEncode( source );
		}


		public void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{
			w.Write( "<td>" );
			string sn = row[ "SN" ].ToString();
			string inv = row[ "ИнвентарныйНомер" ].ToString();
			if( row[ "КодОборудования" ].ToString().Equals( this.SearchText.Text ) )
				w.Write( "<div>Код: {0}</div>", row[ "КодОборудования" ] );

			if( sn.ToLower().IndexOf( this.SearchText.Text.ToLower() ) >= 0 )
			{
				w.Write( "<div>" );
				w.Write( "SN: {0}", GenerateHighlightString( sn, this.SearchText.Text ) );
				w.Write( "</div>" );
			}

			if( row[ "ИнвентарныйНомер" ].ToString().ToLower().IndexOf( this.SearchText.Text.ToLower() ) >= 0 )
			{
				w.Write( "<div>" );
				w.Write( "Инв №: {0}", GenerateHighlightString( inv, this.SearchText.Text ) );
				w.Write( "</div>" );
			}

			w.Write( "</td>" );
			w.Write( "<td>" );

			DataTable tbl = new DataTable();
			Env.Corporate.Find( "SELECT МодельОборудования FROM vwОборудованиеСотрудников WHERE КодОборудования=" + row[ "КодОборудования" ], tbl );

			if( tbl.Rows.Count == 0 )
				w.Write( "#" + row[ "КодОборудования" ] );
			else
				HttpUtility.HtmlEncode( (string) tbl.Rows[ 0 ][ 0 ], w );

//			//HttpUtility.HtmlEncode((string)row["МодельОборудования"],w);
//			if(row["SN"].ToString().Length>0)
//			{
//				w.Write(" SN:");
//				HttpUtility.HtmlEncode((string)row["SN"],w);
//			}
			w.Write( "</td>" );
		}


		protected override void RenderSqlOrderByClause()
		{
			//w.WriteLine(" ORDER BY ТипОборудования, МодельОборудования");
		}

	}
}