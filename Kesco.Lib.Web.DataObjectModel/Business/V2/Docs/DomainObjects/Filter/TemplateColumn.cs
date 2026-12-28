using System;
using System.Data.SqlClient;
using System.IO;
using Kesco.Lib.Web.DocTypes;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Filter
{
	public class Column
	{
		public string key;
		public string caption;
		public bool visible;


		public virtual void RenderDataCaption( TextWriter w )
		{
			w.Write( "<td noWrap>" );
			w.Write( "<a href='#' onclick=\"doSrvCmd('Sort','{0}');\">{1}</a>", key, caption );

			//	w.Write("<nobr>"+caption+
			//			@"	<img src='/styles/ScrollUpEnabled.gif' onmouseover=""this.style.cursor='hand'"" border=0 title='по возрастанию' onclick=""doSrvCmd('Sort','ASC',{0})"" >
			//				<img src='/styles/ScrollDownEnabled.gif' onmouseover=""this.style.cursor='hand'"" border=0 title='по убыванию' onclick=""doSrvCmd('Sort','DESC',{0})"" >						  
			//			</nobr>",key);
			w.Write( "</td>" );
		}


		public virtual void RenderData( V3.Page page, TextWriter w, SqlDataReader r )
		{
			w.Write( "<td noWrap>" );
			if( !r[ key ].Equals( DBNull.Value ) && !r[ key ].ToString().Trim().Equals( "" ) )
				w.Write( r[ key ] );
			else
				w.Write( "&nbsp;" );
			w.Write( "</td>" );
		}


		public Column( string key, string caption )
		{
			this.key = key;
			this.caption = caption;
		}


		public Column( string key, string caption, bool visible ) : this( key, caption )
		{
			this.visible = visible;
		}
	}


	public class Column_IDDoc : Column
	{
		public override void RenderData( V3.Page page, TextWriter w, SqlDataReader r )
		{
			w.Write( "<td>" );
			if( !r[ key ].Equals( DBNull.Value ) && !r[ key ].ToString().Trim().Equals( "" ) )
			{
				if( page != null ) page.RenderLinkDoc( w, r[ key ].ToString() );
				w.Write( r[ key ] );
				if( page != null ) page.RenderLinkEnd( w );
			}
			else
				w.Write( "&nbsp;" );
			w.Write( "</td>" );
		}


		public Column_IDDoc( string key, string caption ) : base( key, caption )
		{
		}
	}


	public class Column_EFDoc : Column
	{
		public override void RenderData( V3.Page page, TextWriter w, SqlDataReader r )
		{
			w.Write( "<td align='center'>" );
			if( !r[ key ].Equals( DBNull.Value ) && !r[ key ].ToString().Trim().Equals( "" ) )
			{
				if( page != null ) page.RenderLinkDoc( w, r[ key ].ToString() );
				w.Write( "<img src='/styles/DocEForm.gif' border=0>" );
				if( page != null ) page.RenderLinkEnd( w );
			}
			else
				w.Write( "&nbsp;" );
			w.Write( "</td>" );
		}


		public Column_EFDoc( string key, string caption ) : base( key, caption )
		{
		}
	}


	public class Column_Doc : Column
	{
		private string link;


		public override void RenderData( V3.Page page, TextWriter w, SqlDataReader r )
		{
			w.Write( "<td noWrap>" );
			if( !r[ key ].Equals( DBNull.Value ) && !r[ key ].ToString().Trim().Equals( "" ) )
			{
				if( page != null ) page.RenderLinkDoc( w, r[ link ].ToString() );
				w.Write( r[ key ] );
				if( page != null ) page.RenderLinkEnd( w );
			}
			else
				w.Write( "&nbsp;" );

			w.Write( "</td>" );
		}


		public Column_Doc( string key, string caption, bool visible, string link ) : base( key, caption, visible )
		{
			this.link = link;
		}


		public Column_Doc( string key, string caption, string link ) : base( key, caption )
		{
			this.link = link;
		}
	}


	public class Column_Delivery : Column
	{
		private string link;
		private string hrefid;


		public override void RenderData( V3.Page page, TextWriter w, SqlDataReader r )
		{
			w.Write( "<td noWrap>" );
			if( !r[ key ].Equals( DBNull.Value ) && !r[ key ].ToString().Trim().Equals( "" ) )
			{
				if( page != null ) page.RenderLinkDelivery( w, r[ hrefid ].ToString() );
				w.Write( r[ link ] );
				if( page != null ) page.RenderLinkEnd( w );
			}
			else
				w.Write( "&nbsp;" );

			w.Write( "</td>" );
		}


		public Column_Delivery( string key, string caption, bool visible, string link, string hrefid ) : base( key, caption, visible )
		{
			this.link = link;
			this.hrefid = hrefid;
		}
	}


	public class Column_Resource : Column
	{
		private string link;


		public override void RenderData( V3.Page page, TextWriter w, SqlDataReader r )
		{
			w.Write( "<td noWrap>" );
			if( !r[ key ].Equals( DBNull.Value ) && !r[ key ].ToString().Trim().Equals( "" ) )
			{
				if( page != null ) page.RenderLinkResource( w, r[ link ].ToString() );
				w.Write( r[ key ] );
				if( page != null ) page.RenderLinkEnd( w );
			}
			else
				w.Write( "&nbsp;" );

			w.Write( "</td>" );
		}


		public Column_Resource( string key, string caption, bool visible, string link ) : base( key, caption, visible )
		{
			this.link = link;
		}
	}


	public class Column_Empl : Column
	{
		private string link;
		private string dataId;


		public override void RenderData( V3.Page page, TextWriter w, SqlDataReader r )
		{
			w.Write( "<td noWrap>" );
			if( !r[ dataId ].Equals( DBNull.Value ) && !r[ dataId ].ToString().Trim().Equals( "" ) )
			{
				if( page != null ) page.RenderLinkEmployee( w, r[ dataId ].ToString() );
				w.Write( r[ link ] );
				if( page != null ) page.RenderLinkEnd( w );
			}
			else
				w.Write( "&nbsp;" );

			w.Write( "</td>" );
		}


		public Column_Empl( string key, string caption, string link, string dataId ) : base( key, caption )
		{
			this.link = link;
			this.dataId = dataId;
		}
	}


	public class Column_DocFaktura : Column
	{
		private string link;


		public override void RenderData( V3.Page page, TextWriter w, SqlDataReader r )
		{
			w.Write( "<td noWrap>" );
			if( !r[ key ].Equals( DBNull.Value ) && !r[ key ].ToString().Trim().Equals( "" ) )
			{
				if( page != null ) page.RenderLinkDoc( w, r[ link ].ToString() );
				w.Write( r[ key ] );
				if( page != null ) page.RenderLinkEnd( w );
			}
			else
			{
				if( !r[ "КодДокумента" ].Equals( DBNull.Value ) && !r[ "КодДокумента" ].ToString().Trim().Equals( "" ) && page != null )
				{
					DocType dt = new Kesco.Lib.Web.DocTypes.DocType( Kesco.Lib.Web.DocTypes.DocType._SchetFaktura );
					if( !dt.Unavailable && dt._Url.Length > 0 )
						w.Write( "<a href='{0}?docid={1}' title='создать счет-фактуру' target='_blank'><img src='/styles/new.gif' border=0></a>", dt._Url, r[ "КодДокумента" ] );
					else w.Write( "&nbsp;" );
				}
				else w.Write( "&nbsp;" );
			}
			w.Write( "</td>" );
		}


		public Column_DocFaktura( string key, string caption, string link ) : base( key, caption )
		{
			this.link = link;
		}
	}


	public class Column_DocInvoice : Column
	{
		private string link;


		public override void RenderData( V3.Page page, TextWriter w, SqlDataReader r )
		{
			string _space = "&nbsp;";

			w.Write( "<td noWrap>" );
			if( !r[ key ].Equals( DBNull.Value ) && !r[ key ].ToString().Trim().Equals( "" ) )
			{
				if( page != null ) page.RenderLinkDoc( w, r[ link ].ToString() );
				w.Write( r[ key ] );
				if( page != null ) page.RenderLinkEnd( w );
			}
			else
			{
				if( !r[ "КодДокумента" ].Equals( DBNull.Value ) && !r[ "КодДокумента" ].ToString().Trim().Equals( "" ) && page != null )
				{
					string firstPerson = r[ "КодЛица1" ].ToString();
					string secondPerson = r[ "КодЛица2" ].ToString();

					V2.Person p1 = new Person( firstPerson );
					V2.Person p2 = new Person( secondPerson );
					if( !p1.Unavailable && !p2.Unavailable )
					{
						if( p1.NotRusResident || p2.NotRusResident )
						{
							DocType dt = new Kesco.Lib.Web.DocTypes.DocType( Kesco.Lib.Web.DocTypes.DocType._Invoice );
							if( !dt.Unavailable && dt._Url.Length > 0 )
								w.Write( "<a href='{0}?docid={1}' title='создать инвойс' target='_blank'><img src='/styles/new.gif' border=0></a>", dt._Url, r[ "КодДокумента" ] );
							else w.Write( _space );
						}
						else w.Write( _space );
					}
					else w.Write( _space );
				}
				else w.Write( _space );
			}
			w.Write( "</td>" );
		}


		public Column_DocInvoice( string key, string caption, string link ) : base( key, caption )
		{
			this.link = link;
		}
	}


	public class Column_Person : Column
	{
		public override void RenderData( V3.Page page, TextWriter w, SqlDataReader r )
		{
			w.Write( "<td noWrap>" );
			if( !r[ key ].Equals( DBNull.Value ) && !r[ key ].ToString().Trim().Equals( "" ) )
			{
				if( page != null ) page.RenderLinkPerson( w, r[ key ].ToString() );
				V2.Person p = new Person( r[ key ].ToString() );
				if( !p.Unavailable ) w.Write( p._Name );
				else w.Write( "#" + r[ key ] );
				if( page != null ) page.RenderLinkEnd( w );
			}
			else
				w.Write( "&nbsp;" );

			w.Write( "</td>" );
		}


		public Column_Person( string key, string caption ) : base( key, caption )
		{
		}
	}


	public class Column_TRWesel : Column
	{
		public override void RenderData( V3.Page page, TextWriter w, SqlDataReader r )
		{
			w.Write( "<td noWrap>" );
			if( !r[ key ].Equals( DBNull.Value ) && !r[ key ].ToString().Trim().Equals( "" ) )
			{
				V2.TRWesel ws = new TRWesel( r[ key ].ToString() );
				if( !ws.Unavailable )
				{
					if( ws._Type.Equals( "1" ) )
						w.Write( ws._Name );
					if( ws._Type.Equals( "1" ) )
					{
						w.Write( " [" + ws._ID + "] " );
						if( ws._RW.Length > 0 && !ws.RW.Unavailable ) w.Write( "- " + ws.RW._Name + " ж.д." );
					}
				}

				else w.Write( "#" + r[ key ] );

			}
			else
				w.Write( "&nbsp;" );

			w.Write( "</td>" );
		}


		public Column_TRWesel( string key, string caption ) : base( key, caption )
		{
		}
	}


	public class Column_Date : Column
	{
		public override void RenderData( V3.Page page, TextWriter w, SqlDataReader r )
		{
			w.Write( "<td noWrap>" );
			if( !r[ key ].Equals( DBNull.Value ) && !r[ key ].ToString().Trim().Equals( "" ) )
				w.Write( ( (DateTime) r[ key ] ).ToString( "dd.MM.yyyy" ) );
			else
				w.Write( "&nbsp;" );

			w.Write( "</td>" );
		}


		public Column_Date( string key, string caption ) : base( key, caption )
		{
		}
	}


	public class Column_Change : Column
	{
		string idField;
		public override void RenderData( V3.Page page, TextWriter w, SqlDataReader r )
		{
			w.Write( "<td noWrap id='chgClm{0}'>", r[idField].ToString() );
			if( !r[ key ].Equals( DBNull.Value ) && !r[ key ].ToString().Trim().Equals( "" ) )
				w.Write( ( (DateTime) r[ key ] ).ToString("yyyy-MM-dd HH:mm:ss" ) );
			else
				w.Write( "&nbsp;" );

			w.Write( "</td>" );
		}


		public Column_Change( string key, string caption, string idField) : base( key, caption )
		{
			this.idField = idField;
		}
	}


	public class Column_Number : Column
	{
		private int skale = 2;


		public override void RenderData( V3.Page page, TextWriter w, SqlDataReader r )
		{
			w.Write( "<td noWrap align='right'>" );
			if( !r[ key ].Equals( DBNull.Value ) && !r[ key ].ToString().Trim().Equals( "" ) )
			{
				if( page != null )
					V3.Page.RenderNumber( w, r[ key ].ToString(), skale );
				else
					V3.Page.RenderNumber( w, r[ key ].ToString(), skale, "" );
			}
			else
				w.Write( "&nbsp;" );

			w.Write( "</td>" );
		}


		public Column_Number( string key, string caption, int skale ) : base( key, caption )
		{
			this.skale = skale;
		}


		public Column_Number( string key, string caption ) : base( key, caption )
		{
		}
	}


	public class Column_Amount : Column
	{
		private int skale = 3;

		public override void RenderData( V3.Page page, TextWriter w, SqlDataReader r )
		{
			w.Write( "<td noWrap align='right'>" );
			if( !r[ key ].Equals( DBNull.Value ) && !r[ key ].ToString().Trim().Equals( "" ) )
			{
				//V3.Page.RenderNumber( w, r[ key ].ToString(), skale);
				w.Write(((double)r[ key ]).ToString("N"+skale.ToString()));
			}
			else
				w.Write( "&nbsp;" );

			w.Write( "</td>" );
		}


		public Column_Amount( string key, string caption, bool visible, int skale ) : base( key, caption, visible )
		{
			this.skale = skale;
		}


		public Column_Amount( string key, string caption ) : base( key, caption )
		{
		}
	}


	public class Column_Number_Product : Column
	{
		public override void RenderData( V3.Page page, TextWriter w, SqlDataReader r )
		{
			w.Write( "<td noWrap align='right'>" );
			if( !r[ key ].Equals( DBNull.Value ) && !r[ key ].ToString().Trim().Equals( "" ) )
			{
				if( !r[ key ].ToString().Equals( "0" ) && page != null )
				{
					w.Write( "<div ><nobr>" );
					V3.Page.RenderNumber( w, r[ key ].ToString(), 2 );
					w.Write( "<img src='/styles/Detail.gif' border=0 onclick='ShowDetailsProduct({0});'>", r[ "КодДокумента" ].ToString() );
					w.Write( "<div id='div{0}' onmousedown='Move(this);' style='DISPLAY: none; WIDTH: 400px; POSITION: absolute; HEIGHT: 150px; BACKGROUND-COLOR: white'></div>", r[ "КодДокумента" ].ToString() );

					w.Write( "</nobr></div>" );
				}
				else if( page != null )
					V3.Page.RenderNumber( w, r[ key ].ToString(), 2 );
				else
					V3.Page.RenderNumber( w, r[ key ].ToString(), 2, "" );
			}
			else
				w.Write( "&nbsp;" );

			w.Write( "</td>" );
		}


		public Column_Number_Product( string key, string caption ) : base( key, caption )
		{
		}
	}


	public class Column_Number_Usl : Column
	{
		public override void RenderData( V3.Page page, TextWriter w, SqlDataReader r )
		{
			w.Write( "<td noWrap align='right'>" );
			if( !r[ key ].Equals( DBNull.Value ) && !r[ key ].ToString().Trim().Equals( "" ) )
			{
				if( !r[ key ].ToString().Equals( "0" ) && page != null )
				{
					w.Write( "<div ><nobr>" );
					V3.Page.RenderNumber( w, r[ key ].ToString(), 2 );
					w.Write( "<img src='/styles/Detail.gif' border=0 onclick='ShowDetailsUsl({0});'>", r[ "КодДокумента" ].ToString() );
					w.Write( "<div id='divUsl{0}' onmousedown='Move(this);' style='DISPLAY: none; WIDTH: 400px; POSITION: absolute; HEIGHT: 150px; BACKGROUND-COLOR: white'></div>", r[ "КодДокумента" ].ToString() );

					w.Write( "</nobr></div>" );
				}
				else if( page != null )
					V3.Page.RenderNumber( w, r[ key ].ToString(), 2 );
				else
					V3.Page.RenderNumber( w, r[ key ].ToString(), 2, "" );
			}
			else
				w.Write( "&nbsp;" );

			w.Write( "</td>" );
		}


		public Column_Number_Usl( string key, string caption ) : base( key, caption )
		{
		}
	}


	public class Column_Currency : Column
	{
		private string kurs;


		public override void RenderData( V3.Page page, TextWriter w, SqlDataReader r )
		{
			w.Write( "<td noWrap>" );
			if( !r[ key ].Equals( DBNull.Value ) && !r[ key ].ToString().Trim().Equals( "" ) )
			{
				if( page != null ) page.RenderLinkResource( w, r[ key ].ToString() );

				if( !r[ kurs ].Equals( DBNull.Value ) )
					w.Write( "у.е." );
				else
				{
					V2.Resources.Currency v = new V2.Resources.Currency( r[ key ].ToString() );
					if( !v.Unavailable ) w.Write( v.CurrencySymbol );
					else w.Write( "#" + r[ key ] );
					if( page != null ) page.RenderLinkEnd( w );
				}
			}
			else
				w.Write( "&nbsp;" );

			w.Write( "</td>" );
		}


		public Column_Currency( string key, string caption, string kurs ) : base( key, caption )
		{
			this.kurs = kurs;
		}
	}


	public class HTML_TCell : System.Web.UI.WebControls.TableCell
	{
		public HTML_TCell( string innerHTML, bool first, System.Web.UI.WebControls.HorizontalAlign align )
		{
			Text = innerHTML;
			if( first ) CssClass = "GridFirstCell GridCell";
			else CssClass = "GridCell";
			HorizontalAlign = align;
		}


		public HTML_TCell( string innerHTML, bool first, int colspan )
		{
			Text = innerHTML;
			if( colspan > 0 ) ColumnSpan = colspan;
			if( first ) CssClass = "GridFirstCell GridCell";
			else CssClass = "GridCell";
		}


		public HTML_TCell( string innerHTML, bool first )
		{
			Text = innerHTML;
			if( first ) CssClass = "GridFirstCell GridCell";
			else CssClass = "GridCell";
		}
	}


	public class HTML_TCell_Num : HTML_TCell
	{
		public HTML_TCell_Num( string innerHTML, bool first ) : base( innerHTML, first )
		{
			if( innerHTML.Length == 0 )
				Text = "#double";
			else
				Text =  Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( innerHTML ).ToString( "N3" );
			if( first ) CssClass = "GridFirstCell GridCell";
			else CssClass = "GridCell";
			HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Right;
		}


		public HTML_TCell_Num( string innerHTML, bool first, int scale ) : base( innerHTML, first )
		{
			if( innerHTML.Length == 0 )
				Text = "#double";
			else
				Text =  Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( innerHTML ).ToString( "N" + scale );
			Wrap = false;
			if( first ) CssClass = "GridFirstCell GridCell";
			else CssClass = "GridCell";
			HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Right;
		}
	}


	public class HTML_TCell_Vert : HTML_TCell
	{
		public HTML_TCell_Vert( string innerHTML, bool first, int rowSpan ) : base( innerHTML, first )
		{
			Text = innerHTML;
			if( first ) CssClass = "GridFirstCell GridCell verticalText";
			else CssClass = "GridCell verticalText";
			RowSpan = rowSpan;
			HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center;
		}
	}


	public class HTML_TCell_Month : HTML_TCell
	{
		public HTML_TCell_Month( string innerHTML, bool first, int month, int year ) : base( innerHTML, first )
		{
			Text = Kesco.Lib.Web.DataObjectModel.Env.Month[ month - 1 ] + " " + year;
			Wrap = false;
			if( first ) CssClass = "GridFirstCell GridCell";
			else CssClass = "GridCell";
			HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center;
		}
	}

}