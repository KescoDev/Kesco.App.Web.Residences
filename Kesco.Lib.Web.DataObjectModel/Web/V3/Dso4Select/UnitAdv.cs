using System;
using System.Data;
using System.IO;
using System.Web;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Resources;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	public class UnitAdv : DsoUnitAdv, IDso4Select
	{
		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			detailsUrl = string.Empty;
			advSearchUrl = string.Empty;
		}


		public DataTable GetData( string searchText, int maxRecords )
		{
			this.startRecord = 0;
			this.maxRecords = maxRecords;

			//this.SearchText.Text=searchText;
			//this.SearchText.Enabled=true;

			DataTable dt = new DataTable();
			Env.Persons.Find( this, dt );
			return dt;
		}


		public DataTable GetData( string id )
		{
			UnitAdv dso = (UnitAdv) Activator.CreateInstance( GetType() );

			dso.IDs.Add( id );
			dso.IDs.Enabled = true;

			DataTable dt = new DataTable();
			Env.Persons.Find( dso.GetSqlCommand().CommandText, dt );

			return dt;
		}


		public virtual void RenderHeader( TextWriter w, ref int h )
		{
		}


		public virtual void RenderCurrentItem( TextWriter w, DataRow row, ref int h )
		{
			if( Resource.Count == 0 ) return;

			bool fl = row[ "Код" ].ToString().Equals( Business.V2.Resources.Unit.SysIdOsnUnit );

			//w.Write("<td noWrap>");
			//	if(fl)	RenderBoldText(w,row["Описание"].ToString());
			//	else	HttpUtility.HtmlEncode(row["Описание"].ToString(),w);
			//w.Write("</td>");

			w.Write( "<td noWrap>" );
			if( fl ) RenderBoldText( w, row[ "ЕдиницаРус" ].ToString() );
			else
			{
				w.Write( "&nbsp;" );
				HttpUtility.HtmlEncode( row[ "ЕдиницаРус" ].ToString(), w );
			}
			w.Write( "</td>" );

			w.Write( "<td noWrap>" );
			if( !fl && this.Resource.Enabled )
			{
				w.Write( "[" );
				Page.RenderNumber( w, row[ "Коэффициент" ].ToString(), 0, 6, " " );
				//HttpUtility.HtmlEncode(row["Коэффициент"].ToString(),w);
				HttpUtility.HtmlEncode( " " + row[ "ЕдиницаРусОсн" ].ToString(), w );
				w.Write( "]" );
			}
			else w.Write( "&nbsp;" );
			w.Write( "</td>" );
		}


		private void RenderBoldText( TextWriter w, string text )
		{
			w.Write( "<b>" );
			HttpUtility.HtmlEncode( text, w );
			w.Write( "</b>" );
		}


		protected override void RenderSqlOrderByClause()
		{
			w.WriteLine( " ORDER BY Порядок, Описание, Коэффициент" );
		}

	}
}