using System;
using System.IO;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class ListPage : Page
	{
		protected string _pageIndex = "0";
		protected string _search = "";


		protected event EventHandler PageIndexChanged;

		public int PageIndex
		{
			get { return int.Parse( _pageIndex ); }
			set { _pageIndex = value.ToString(); }
		}


		protected override void V3_Init()
		{
			base.V3_Init();
			if( postRequest )
			{
				_pageIndex = El.GetAttribute( "pageIndex" );

			}
			else
			{
				GetQueryStringParameter( "search", ref _search );

				Styles.Parse( @"
.pager
{
	padding-right: 4px;
	padding-left: 4px;
	padding-bottom: 4px;
	padding-top: 4px;
	background-color: #dedede;
}
.pager A:hover
{
	border-right: #996600 1px solid;
	padding-right: 8px;
	border-top: #996600 1px solid;
	padding-left: 8px;
	padding-bottom: 2px;
	border-left: #996600 1px solid;
	color: #000000;
	padding-top: 2px;
	border-bottom: #996600 1px solid;
	background-color: sandybrown;
	text-decoration: none;
}
.pager A
{
	border-right: moccasin 1px solid;
	padding-right: 8px;
	border-top: moccasin 1px solid;
	padding-left: 8px;
	padding-bottom: 2px;
	border-left: moccasin 1px solid;
	color: #000000;
	padding-top: 2px;
	border-bottom: moccasin 1px solid;
	background-color: burlywood;
	text-decoration: none;
}
.pager .pager_current
{
	border-right: palegreen 1px solid;
	padding-right: 8px;
	border-top: palegreen 1px solid;
	padding-left: 8px;
	padding-bottom: 2px;
	border-left: palegreen 1px solid;
	color: #000000;
	padding-top: 2px;
	border-bottom: palegreen 1px solid;
	background-color: darkseagreen;
	text-decoration: none;
}
" );
			}
		}


		protected override void V3_SaveState()
		{
			base.V3_SaveState();

			El.SetAttribute( "pageIndex", _pageIndex );
		}


		protected override void V3_ProcessClientCommand( string name )
		{
			switch( name )
			{
				case "PageIndexChanged":
					_pageIndex = ElCmd.GetAttribute( "arg0" );
					if( PageIndexChanged != null ) PageIndexChanged( null, new EventArgs() );
					break;
				default:
					base.V3_ProcessClientCommand( name );
					break;
			}
		}


		public virtual void RenderMainMenu( TextWriter w )
		{
			w.Write( "menu" );
		}


		protected void RenderPages( TextWriter w, int records, int pageSize, int index )
		{
			RenderPages( w, records, pageSize, index, 10 );
		}


		protected void RenderPages( TextWriter w, int records, int pageSize, int index, int pagerSize )
		{
			int pages = ( records / pageSize ) + ( records % pageSize > 0 ? 1 : 0 );

			if( pages < 2 ) return;

			int min = ( index / pagerSize ) * pagerSize;
			int max = min + pagerSize;

			w.Write( "<DIV class='pager'>" );

			if( min > 0 )
				w.Write( "<A href=\"#\" onclick=\"if(document.activeElement==this)doSrvCmd('PageIndexChanged','{0}');\">...</A>", min - 1 );

			for( int i = min; i < Math.Min( pages, max ); i++ )
			{
				if( i > 0 ) w.Write( " " );
				if( i == index ) w.Write( "<SPAN class='pager_current'>{0}</SPAN>", i + 1 );
				else w.Write( "<A href=\"#\" onclick=\"if(document.activeElement==this)doSrvCmd('PageIndexChanged','{0}');\">{1}</A>", i, i + 1 );
			}

			if( max < pages )
				w.Write( " <A href=\"#\" onclick=\"if(document.activeElement==this)doSrvCmd('PageIndexChanged','{0}');\">...</A>", max );

			w.Write( "</DIV>" );
		}
	}
}