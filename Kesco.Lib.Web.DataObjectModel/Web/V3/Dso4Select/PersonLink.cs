using System;
using System.Web;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class PersonLink : V2.Persons.DSOPersonLink, IDso4Select
	{
		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			advSearchUrl = "";
			detailsUrl = "";
		}


		public DataTable GetData( string searchText, int maxRecords )
		{
			this.startRecord = 0;
			this.maxRecords = maxRecords;

			if( Parent.Enabled )
			{
				this.ChildSearchText.Text = searchText;
				this.ChildSearchText.Enabled = true;

			}
			if( Child.Enabled )
			{
				this.ParentSearchText.Text = searchText;
				this.ParentSearchText.Enabled = true;
			}

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( this, dt );
			return dt;
		}


		public void RenderHeader( System.IO.TextWriter w, ref int h )
		{
			h += 50;
		}


		public DataTable GetData( string id )
		{
			PersonLink dso = (PersonLink) Activator.CreateInstance( GetType() );

			dso.IDs.Add( id );
			dso.IDs.Enabled = true;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( dso.GetSqlCommand().CommandText, dt );

			return dt;
		}


		public void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{
			if( !Parent.Enabled )
			{
				w.Write( "<td nowrap>" );
				HttpUtility.HtmlEncode( row[ "Родитель" ].ToString(), w );
				w.Write( "</td>" );
			}
			if( !Child.Enabled )
			{
				w.Write( "<td nowrap>" );
				HttpUtility.HtmlEncode( row[ "Потомок" ].ToString(), w );
				w.Write( "</td>" );
			}

			w.Write( "<td nowrap>" );
			HttpUtility.HtmlEncode( row[ "Описание" ].ToString(), w );
			w.Write( "</td>" );
		}

	}
}