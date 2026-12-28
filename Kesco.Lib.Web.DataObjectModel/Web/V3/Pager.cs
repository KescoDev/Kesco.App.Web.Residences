using System;
using System.IO;
using System.Web.UI;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	/// 
	/// </summary>
	public class Pager : KescoControl
	{
		private int pageSize = 40;
		private int pagerSize = 10;
		private int recordCount = 0;
		private int pageIndex = 0;


		public int RecordIndex
		{
			get { return pageIndex * pageSize; }
		}

		public int RecordCount
		{
			get { return recordCount; }
			set { recordCount = value; }
		}

		public int PageSize
		{
			get { return pageSize; }
			set { pageSize = value; }
		}

		public int PageIndex
		{
			get { return pageIndex; }
			set { pageIndex = value; }
		}

		public int PageCount
		{
			get { return ( recordCount / pageSize ) + ( recordCount % pageSize > 0 ? 1 : 0 ); }
		}

		public int PagerSize
		{
			get { return pagerSize; }
			set { pagerSize = value; }
		}


		private string GetHtml()
		{
			StringWriter w = new StringWriter();
			RenderHtml( w );
			return w.ToString();
		}


		private void RenderHtml( TextWriter w )
		{
			//w.Write("записей {0},страниц {1}, страница {2}",RecordCount,PageCount,PageIndex);

			if( PageCount < 2 )
			{
				w.Write( "&nbsp;" );
				return;
			}

			int min = ( pageIndex / pagerSize ) * pagerSize;
			int max = min + pagerSize;

			w.Write( "<DIV class='pager'>" );

			if( min > 0 )
			{
				w.Write( "<A href=\"javascript:;\" onclick=\"if(document.activeElement==this){" );
				w.Write( "getControlElement('{0}').setAttribute('pageIndex','{1}');doSrvCmd('V3EV_Control','{0}','Changed');", ID, min - 1 );
				w.Write( "}\">...</A>" );

			}
			for( int i = min; i < Math.Min( PageCount, max ); i++ )
			{
				if( i > 0 ) w.Write( " " );
				if( i == pageIndex )
				{
					w.Write( "<SPAN class='pager_current'>" );
					w.Write( i + 1 );
					w.Write( "</SPAN>" );

				}
				else
				{
					w.Write( "<A href=\"#\" onclick=\"if(document.activeElement==this){" );
					w.Write( "getControlElement('{0}').setAttribute('pageIndex','{1}');doSrvCmd('V3EV_Control','{0}','Changed');", ID, i );
					w.Write( "}\">" );
					w.Write( i + 1 );
					w.Write( "</A>" );
				}
			}

			if( max < PageCount )
			{
				w.Write( "<A href=\"javascript:;\" onclick=\"if(document.activeElement==this){" );
				w.Write( "getControlElement('{0}').setAttribute('pageIndex','{1}');doSrvCmd('V3EV_Control','{0}','Changed');", ID, max );
				w.Write( "}\">...</A>" );

			}
			w.Write( "</DIV>" );
		}


		public override void V3_ProcessClientCommand( string name )
		{
			switch( name )
			{
				default:
					base.V3_ProcessClientCommand( name );
					break;
			}
		}


		protected override void OnChanged( ChangedEventArgs e )
		{
			base.OnChanged( e );
			RefreshRequired = true;
		}


		public override void V3_SaveState()
		{
			SetAttribute( "pageSize", pageSize.ToString() );
			SetAttribute( "pagerSize", pagerSize.ToString() );
			SetAttribute( "recordCount", recordCount.ToString() );
			SetAttribute( "pageIndex", pageIndex.ToString() );

			base.V3_SaveState();

			if( RefreshRequired )
				Page.JS.Write( "document.all('{0}').innerHTML={1};", ID, Page.AddJSArg( GetHtml() ) );
		}


		public override void V3_LoadState()
		{
			base.V3_LoadState();

			pageSize = int.Parse( El.GetAttribute( "pageSize" ) );
			pagerSize = int.Parse( El.GetAttribute( "pagerSize" ) );
			recordCount = int.Parse( El.GetAttribute( "recordCount" ) );
			pageIndex = int.Parse( El.GetAttribute( "pageIndex" ) );
		}


		protected override void Render( HtmlTextWriter writer )
		{
			writer.Write( "<span id=\"{0}\"></span>", ID );
		}
	}
}