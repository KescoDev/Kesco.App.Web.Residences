using System;
using System.Web;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class BazisPostavki : V2.Persons.DsoBazisPostavki, IDso4Select
	{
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
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( this, dt );
			return dt;
		}


		public DataTable GetData( string id )
		{
			BazisPostavki dso = (BazisPostavki) Activator.CreateInstance( GetType() );

			dso.IDs.Add( id );
			dso.IDs.Enabled = true;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( dso.GetSqlCommand().CommandText, dt );

			return dt;
		}


		private string prevTr = "";

		private string PrevTr
		{
			get { return prevTr; }
			set { prevTr = value; }
		}


		public void RenderHeader( System.IO.TextWriter w, ref int h )
		{
		}


		public void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{
			bool fl = !PrevTr.Equals( row[ "КодВидаТранспорта" ].ToString() );

			w.Write( "<td nowrap {0} >", ( ( fl ) ? "" : "" ) );
			if( fl )
				HttpUtility.HtmlEncode( row[ "ВидТранспорта" ].ToString(), w );
			else
				HttpUtility.HtmlEncode( "", w );

			w.Write( "</td>" );

			w.Write( "<td nowrap {0}>", ( ( fl ) ? "" : "" ) );
			HttpUtility.HtmlEncode( GetIncoterms( row ), w );
			w.Write( "</td>" );

			w.Write( "<td nowrap width='100%' {0}>", ( ( fl ) ? "" : "" ) );
			HttpUtility.HtmlEncode( row[ "Название" ].ToString(), w );
			w.Write( "</td>" );
			PrevTr = row[ "КодВидаТранспорта" ].ToString();
		}


		protected override void RenderSqlSelectClause()
		{
			w.WriteLine( @"SELECT T0.*, T1.ВидТранспорта FROM БазисыПоставок T0 INNER JOIN ВидыТранспорта T1 ON T0.КодВидаТранспорта=T1.КодВидаТранспорта " );
		}


		protected override void RenderSqlOrderByClause()
		{
			w.WriteLine( " ORDER BY T1.ВидТранспорта, T0.Инкотермс, T0.Название" );
		}

	}
}