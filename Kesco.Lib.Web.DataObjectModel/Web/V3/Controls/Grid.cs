using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Kesco.Lib.Web.DataObjectModel.Business.V2;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public enum GridView
	{
		Data = 0,
		Schema = 1
	}


	public class Grid : KescoControl, IReaderListener
	{
		private Kesco.Lib.Web.DBManager.DSO dso;

		private TextWriter w;
		private IDataReader r;
		private int rowIndex = 0;
		private StringCollection order = new StringCollection();
		private Hashtable columns = new Hashtable();

		private bool gridHeader = true;

		public bool ShowGridHeader
		{
			get { return gridHeader; }
			set { gridHeader = value; }
		}


		public void AddColumn( Column column )
		{
			columns.Add( column.ID, column );
			order.Add( column.ID );
		}


		public Kesco.Lib.Web.DBManager.DSO DataSource
		{
			get { return dso; }
			set { dso = value; }
		}

		public TextWriter Writer
		{
			get { return w; }
		}

		public IDataReader DataReader
		{
			get { return r; }
		}


		private GridView view = GridView.Data;


		public class Column
		{
			private string id;
			protected string name;
			protected string field;
			protected int fieldIndex;
			protected bool visible;


			public string ID
			{
				get { return id; }
			}

			public string Name
			{
				get { return name; }
			}

			public bool Visible
			{
				get { return visible; }
				set { visible = value; }
			}


			public virtual void RenderTH( Grid grid )
			{
				TextWriter w = grid.w;

				w.Write( "<td" );

				w.Write( " onmousedown=\"this.dragDrop();return true;\"" );
				w.Write( " ondragover=\"if(event.dataTransfer.effectAllowed!='uninitialized')event.returnValue=false;\"" );
				w.Write( " ondragstart=\"event.dataTransfer.setData('Text','{0}');event.dataTransfer.effectAllowed='move';\"", ID );
				w.Write( " ondrop=\"doSrvCmd('V3EV_Control','{0}','SCDO','{1}',event.dataTransfer.getData('Text'));\"", grid.ID, ID );

				w.Write( " style=\"cursor:default;\" align=\"center\">" );
				w.Write( "<a href=\"alert(x);\">{0}</a></td>", name );
			}


			public virtual void RenderTD( Grid grid )
			{
			}


			public virtual void OnClick( string key )
			{
			}


			public Column( string id )
			{
				this.id = id;
				fieldIndex = -1;
				visible = true;
			}

		}


		public class ImageColumn : Column
		{
			protected string src;
			protected string cmd;


			public override void RenderTH( Grid grid )
			{
				grid.Writer.Write( "<td></td>" );
			}


			protected virtual void RenderImgSrc( Grid grid )
			{
				TextWriter w = grid.Writer;
				w.Write( src );
			}


			protected virtual void RenderScriptOnClick( Grid grid )
			{
			}


			public override void RenderTD( Grid grid )
			{
				TextWriter w = grid.Writer;
				IDataReader r = grid.DataReader;

				w.Write( "<td align=\"center\" width=\"20px\" >" );

				if( fieldIndex < 0 ) fieldIndex = r.GetOrdinal( field );
				if( !r.IsDBNull( fieldIndex ) )
				{
					w.Write( "<img src=\"/styles/{0}\"", src );

					w.Write( " onclick=\"doSrvCmd('{0}','{1}');\"", cmd, r[ fieldIndex ].ToString() );
					//	RenderScriptOnClick();
					w.Write( "\"" );

					w.Write( " tabindex=\"0\" >" );
				}

				w.Write( "</td>" );
			}


			public ImageColumn( string id, string src, string cmd ) : base( id )
			{
				this.src = src;
				this.cmd = cmd;
				fieldIndex = 0;
			}

		}


		public class ReturnColumn : ImageColumn
		{
			public override void RenderTD( Grid grid )
			{
				TextWriter w = grid.Writer;
				IDataReader r = grid.DataReader;
				w.Write( "<td>" );
				grid.Page.RenderButtonReturn( w, r[ 0 ].ToString() ); //при необходимости
				w.Write( "</td>" );
			}


			public ReturnColumn() : base( "Return", "backToList.gif", "" )
			{
			}
		}


		public class EditColumn : ImageColumn
		{
			public override void RenderTH( Grid grid )
			{
				grid.Writer.Write( "<td><img src=\"/styles/new.gif\" onclick=\"doSrvCmd('{0}','');\" tabindex=\"0\"></td>", cmd );
			}


			public EditColumn( string id ) : this( id, "Edit" )
			{
			}


			public EditColumn( string id, string cmd ) : base( id, "edit.gif", cmd )
			{
			}
		}


		public class CheckBoxColumn : Column
		{
			public static void RenderClientCodeShared( TextWriter w )
			{
				w.Write( @"
function v3grid1(nm,f)
{
	var obj=document.all(nm);
	if(obj.length) for(var i=0;i<obj.length;i++) obj[i].checked=f;
	else obj.checked=f;
}
function getCheckedRows(nm)
{
	var s='';
	var obj=document.all(nm);
	if(obj.length) for(var i=0;i<obj.length;i++) if(obj[i].checked) s+=' '+obj[i].key;
	else if(obj.checked) s+=' '+obj.key;
	return s;
}" );
			}


			public override void RenderTH( Grid grid )
			{
				TextWriter w = grid.w;
				w.Write( "<td>" );
				w.Write( "<input type=\"checkbox\" onclick=\"v3grid1('{0}',this.checked);\" />", ID );
				w.Write( "</td>" );
			}


			public override void RenderTD( Grid grid )
			{
				TextWriter w = grid.w;

				w.Write( "<td align=\"center\" width=\"20px\">" );
				w.Write( "<input type=\"checkbox\" id=\"{0}\" key=\"{1}\" />", ID, grid.DataReader[ 0 ] );
				w.Write( "</td>" );
			}


			public CheckBoxColumn( string id ) : base( id )
			{
			}
		}


		public class FlagColumn : Column
		{
			public override void RenderTD( Grid grid )
			{
				TextWriter w = grid.w;
				IDataReader r = grid.r;

				if( fieldIndex < 0 ) fieldIndex = r.GetOrdinal( field );

				w.Write( "<td align=\"center\" >" );

				if( r[ fieldIndex ].ToString().Equals( "1" ) ) w.Write( "v" );

				w.Write( "</td>" );
			}


			public FlagColumn( string id, string field ) : base( id )
			{
				this.field = field;
			}
		}


		public class TextColumn : Column
		{
			private string mask;


			public override void RenderTD( Grid grid )
			{
				TextWriter w = grid.w;
				IDataReader r = grid.r;

				w.Write( "<td>" );
				if( !r.IsDBNull( r.GetOrdinal( field ) ) )

					V3.Page.RenderStringMasked( w, (string) r[ field ], mask );

				w.Write( "</td>" );
			}


			public TextColumn( string id, string name, string field, string mask ) : base( id )
			{
				this.name = name;
				this.field = field;
				this.mask = mask;
			}


			public TextColumn( string id, string name, string field ) : this( id, name, field, "" )
			{
			}
		}


		public class DateTimeColumn : Column
		{
			private string format;
			private bool utc;


			public override void RenderTD( Grid grid )
			{
				TextWriter w = grid.w;
				IDataReader r = grid.r;

				if( fieldIndex < 0 ) fieldIndex = r.GetOrdinal( field );
				if( r.IsDBNull( fieldIndex ) ) w.Write( "<td></td>" );
				else
				{
					w.Write( "<td>" );
					// TO DO: узкое место - формат дл€ .Net-овской и клиентской функции отличаетс€
					if( utc )
						w.Write( "<script>document.write(Kesco_ClientToLocalTime('{0}','{1}'));</script>", r.GetDateTime( fieldIndex ).ToString( "yyyy-MM-dd HH:mm:ss" ), format );
					else w.Write( r.GetDateTime( fieldIndex ).ToString( format ) );
					w.Write( "</td>" );
				}
			}


			public DateTimeColumn( string id, string name, string field, string format, bool utc ) : base( id )
			{
				this.name = name;
				this.field = field;
				this.format = format;
				this.utc = utc;
			}
		}


		public override void V3_SaveState()
		{
			base.V3_SaveState();
			El.SetAttribute( "view", ( (int) view ).ToString() );

			StringBuilder vis = new StringBuilder();
			StringBuilder ord = new StringBuilder();

			vis.Append( " " );

			foreach( Column cl in columns.Values )
				if( cl.ID.Length > 0 && cl.Visible ) vis.Append( cl.ID + " " );

			foreach( string s in order ) ord.Append( s + " " );

			El.SetAttribute( "vis", vis.ToString() );
			El.SetAttribute( "ord", ord.ToString() );
		}


		public override void V3_LoadState()
		{
			base.V3_LoadState();
			view = (GridView) int.Parse( El.GetAttribute( "view" ) );

			string vis = El.GetAttribute( "vis" );
			string ord = El.GetAttribute( "ord" );

			order.Clear();
			foreach( Match m in Regex.Matches( ord, "\\w+" ) ) order.Add( m.Value );

			foreach( Column cl in columns.Values )
			{
				cl.Visible = Regex.IsMatch( vis, " " + cl.ID + " ", RegexOptions.IgnoreCase );
			}
		}


		public override void V3_ProcessClientCommand( string name )
		{
			switch( name )
			{
				case "SetView":
					SetView( Page.ElCmd.GetAttribute( "arg2" ) );
					break;
				case "SCV":
					SetColumnVisibility( Page.ElCmd.GetAttribute( "arg2" ), Page.ElCmd.GetAttribute( "arg3" ) );
					break;
				case "SCDO":
					SetColumnDisplayOrder( Page.ElCmd.GetAttribute( "arg2" ), Page.ElCmd.GetAttribute( "arg3" ) );
					break;
				case "C": //column
					XmlElement el = Page.ElCmd;
					Column col = (Column) columns[ el.GetAttribute( "arg2" ) ];
					switch( el.GetAttribute( "arg3" ) )
					{
						case "Click":
							col.OnClick( el.GetAttribute( "arg4" ) );
							break;
					}
					break;

				default:
					base.V3_ProcessClientCommand( name );
					break;
			}
		}


		private void SetView( string view )
		{
			this.view = (GridView) int.Parse( view );
			refreshRequered = true;
		}


		private void SetColumnVisibility( string id, string visible )
		{
			Column cl = (Column) columns[ id ];
			cl.Visible = visible.Equals( "1" );
			refreshRequered = true;
		}


		private void SetColumnDisplayOrder( string id1, string id2 )
		{
			if( !order.Contains( id1 ) || !order.Contains( id2 ) || id1.Equals( id2 ) ) return;

			order.Remove( id2 );
			order.Insert( order.IndexOf( id1 ), id2 );
			refreshRequered = true;
		}


		public override void RenderContent( TextWriter w )
		{
			this.w = w;
			if( gridHeader ) RenderGridHeader();
			switch( view )
			{
				case GridView.Data:
					RenderData();
					break;
				case GridView.Schema:
					RenderSchema();
					break;
			}
		}


		protected void RenderGridHeader()
		{
			w.Write( "<a href=\"javascript:doSrvCmd('V3EV_Control','{0}','SetView','0');\">Data</a>", ID );
			w.Write( "<a href=\"javascript:doSrvCmd('V3EV_Control','{0}','SetView','1');\">Schema</a>", ID );
		}


		protected void RenderData()
		{
			w.Write( "<table cellpadding=\"2\" cellspacing=\"0\" width=\"100%\" class=\"Grid8\" style=\"BORDER-COLLAPSE: collapse\">" );
			RenderDataHeader();

			if( dso != null ) dso.ExecuteReader( this );

			w.Write( "</table>" );
		}


		protected void RenderDataHeader()
		{
			w.Write( "<tr class=\"GridHeader\" style=\"text-align:center;color:white;background-color: dimgray;\">" );

			Column cl;
			foreach( string id in order )
			{
				cl = (Column) columns[ id ];
				if( cl.Visible ) cl.RenderTH( this );
			}
			w.Write( "</td>" );
		}


		protected void RenderDataRow()
		{
			w.Write( "<tr" );

			w.Write( " style=\"" );
			if( rowIndex % 2 > 0 ) w.Write( "background-color: white;" );
			else w.Write( "background-color: ghostwhite;" );
			w.Write( "\"" );

			w.Write( " >" );

			Column cl;
			foreach( string id in order )
			{
				cl = (Column) columns[ id ];
				if( cl.Visible ) cl.RenderTD( this );
			}
			w.Write( "</td>" );

			rowIndex++;
		}


		public void OnRead( IDataReader reader ) //IReaderListener
		{
			//надо добавить ограничение на страницу (если вывод постраничный)
			r = reader;
			RenderDataRow();
		}


		protected void RenderSchema()
		{
			w.Write( "Ќастройки" );
			w.Write( "<table>" );

			Column col;
			foreach( string id in order )
			{
				col = (Column) columns[ id ];
				w.Write( "<tr>" );
				w.Write( "<td" );

				w.Write( " onmousedown=\"this.dragDrop();\"" );
				w.Write( " ondragover=\"if(event.dataTransfer.effectAllowed!='uninitialized')event.returnValue=false;\"" );
				w.Write( " ondragstart=\"event.dataTransfer.setData('Text','{0}');event.dataTransfer.effectAllowed='move';\"", col.ID );
				w.Write( " ondrop=\"doSrvCmd('V3EV_Control','{0}','SCDO','{1}',event.dataTransfer.getData('Text'));\"", ID, col.ID );

				w.Write( " style=\"cursor:default;\">" );

				w.Write( col.Name );
				w.Write( "</td>" );

				w.Write( "<td>" );
				w.Write( "<input type=\"checkbox\" onclick=\"doSrvCmd('V3EV_Control','{0}','SCV','{1}',{2});\" ", ID, col.ID, col.Visible ? "0" : "1" );
				if( col.Visible ) w.Write( " checked" );
				w.Write( " />" );

				w.Write( "</td>" );

				w.Write( "</tr>" );
			}

			w.Write( "</table>" );

			w.Write( "отображать " );

			w.Write( " записей на страницу" );
		}


		public Grid()
		{
		}
	}
}