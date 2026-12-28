using System.Web;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class NalogType : V2.Persons.DsoNalogType, IDso4Select
	{
		private V2.Persons.NalogType nt;


		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = Kesco.Lib.Web.DataObjectModel.Env.PersonsParameters[ "NalogType" ] + "/form.aspx";
			advSearchUrl = Kesco.Lib.Web.DataObjectModel.Env.PersonsParameters[ "NalogType" ] + "/default.aspx";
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
			V2.Persons.DsoNalogType dso = new V2.Persons.DsoNalogType();
			dso.IDs.Add( id );
			dso.IDs.Enabled = true;
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( dso.CmdText, dt );

			return dt;
		}


		public void RenderHeader( System.IO.TextWriter w, ref int h )
		{
			h += 18;
			w.Write( "<td>Наименование</td><td>КБК</td>" );
		}


		public override string GetID( DataRow row )
		{
			return row[ 0 ].ToString();
		}


		public override string GetName( DataRow row )
		{
			return (string) row[ 1 ];
		}


		public void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{
			nt = new V2.Persons.NalogType( row[ 0 ].ToString() );
			nt.Populate( row, V2.Persons.NalogType.DefaultMapping );

			w.Write( "<td>" );
			HttpUtility.HtmlEncode( nt._Name, w );
			w.Write( "</td>" );

			w.Write( "<td>" );
			Page.RenderStringMasked( w, nt._KBK, V2.Persons.NalogType.KBKMask );
			w.Write( "</td>" );
		}


		protected override void RenderSqlOrderByClause()
		{
			w.WriteLine( " ORDER BY КБК" );
		}


		public NalogType()
		{
		}
	}
}