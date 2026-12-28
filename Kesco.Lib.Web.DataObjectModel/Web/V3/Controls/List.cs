using System;
using System.Xml;
using System.Collections.Specialized;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class List1 : Select
	{
		private new NameValueCollection items = new NameValueCollection();


		public System.Collections.Specialized.NameValueCollection Items
		{
			get { return items; }
		}


		public List1()
		{
			dataSource = new Dso4Select.Static( items );
		}
	}


	public class List : KescoControl
	{
		private bool js0setValue = false;
		private System.Collections.Specialized.NameValueCollection items = new System.Collections.Specialized.NameValueCollection();

		public event System.EventHandler V3EV_KeyPressed_Enter;

		private int size = 1;

		public int Size
		{
			get { return size; }
			set { size = value; }
		}

		public System.Collections.Specialized.NameValueCollection Items
		{
			get { return items; }
		}

		public int ValueInt
		{
			get
			{
				if( this.ValueIsUndefined ) throw new Exception( "Control " + ID + " has undefined value" );
				return int.Parse( value );
			}
			set { this.value = value.ToString(); }
		}

		public object ValueInt_
		{
			get { return ValueIsUndefined ? DBNull.Value : (object) ValueInt; }
			set { this.value = value.Equals( DBNull.Value ) ? "" : value.ToString(); }
		}

		public override object V3Value
		{
			get { return ValueInt_; }
			set { ValueInt_ = value; }
		}


		/// <summary>
		/// обновляет содержимое списка на клиенте
		/// </summary>
		public void RefreshItems()
		{
			refreshRequered = true;
		}


		public override void V3_ProcessClientCommand( string name )
		{
			switch( name )
			{
				case "V3EV_KeyPressed_Enter":
					if( V3EV_KeyPressed_Enter != null ) V3EV_KeyPressed_Enter( this, new System.EventArgs() );
					break;
				default:
					base.V3_ProcessClientCommand( name );
					break;
			}
		}


		public override void V3_SaveState()
		{
			XmlElement elItem;

			foreach( string key in items.AllKeys )
			{
				El.AppendChild( elItem = El.OwnerDocument.CreateElement( "Item" ) );
				elItem.SetAttribute( "value", key );
				elItem.SetAttribute( "text", System.Web.HttpUtility.HtmlEncode( items[ key ] ) );
			}

			if( V3EV_KeyPressed_Enter != null ) flags |= ControlFlags.SSH_KeyPressed_Enter;

			base.V3_SaveState();

			//надо как-то разобраться каким должен быть HTML у SELECT чтоб убрать это уродство
			if( js0setValue ) Page.JS0.Write( "if(document.all('{0}Inp'))document.all('{0}Inp').value='';", ID, value );
		}


		public override void V3_LoadState()
		{
			XmlNodeList list = El.SelectNodes( "Item" );
			foreach( XmlElement elItem in list )
			{
				items.Add( elItem.GetAttribute( "value" ), System.Web.HttpUtility.HtmlDecode( elItem.GetAttribute( "text" ) ) );
				El.RemoveChild( elItem );
			}
			//for(int i=list.Count-1;i>=0;i--) El.RemoveChild(list[i]);

			base.V3_LoadState();
		}


		public override void RenderClientCodeShared( System.IO.TextWriter writer, System.Collections.ArrayList keys )
		{
			base.RenderClientCodeShared( writer, keys );

			if( keys.Contains( "LIST" ) ) return;
			keys.Add( "LIST" );

			writer.WriteLine(@"
function list_onkeydown(nm)
{
	switch(event.keyCode)
	{
		case 27:
			break;
		case 13:
			var ctrl = document.all(nm+'Inp'); var el = getControlElement(nm);
			//el.setAttribute('value')=ctrl.value;
			//var flags=parseInt(el.getAttribute('flags'));

			if(ctrl.nextCtrl)
				if(ctrl.nextCtrl=='DefaultAction')
				{
					el.setAttribute('value',ctrl.value);
					doSrvCmd('DefaultAction');
				}
				else document.all(ctrl.nextCtrl).focus();

			else event.keyCode=9;
			//if((flags&0x2000)>0) doSrvCmd('V3EV_Control',nm,'V3EV_KeyPressed_Enter');

			break;
	}
}
var list_changedIndex=0;
function list_onchange(nm)
{
	list_changedIndex++;
	var aep=event.toElement?event.toElement.id:'';
	window.setTimeout(""list_onchange1('""+nm+""',""+list_changedIndex+"",'""+aep+""');"",150);
}
function list_onchange1(nm,index,aep)
{
	if(index!=list_changedIndex) return;

	var ctrl = document.all(nm+'Inp');
	var el = getControlElement(nm);
	var oldValue = el.getAttribute('value');

	if(oldValue==ctrl.value) return;

	el.setAttribute('value',ctrl.value);
	var flags=parseInt(el.getAttribute('flags'));

	if((flags&0x1000)>0)
	{
		frmXml.documentElement.setAttribute('aep',aep);
		doSrvCmd('V3EV_Control',nm,'Changed',oldValue,ctrl.value);
	}
}
");
		}

		
		#region ContentRendering

		protected override void RenderInput( System.IO.TextWriter w )
		{
			w.Write( "<SELECT id=\"{0}Inp\" class=\"v3inp\"", ID );
			if( size > 1 ) w.Write( " size=\"{0}\"", size );

			if( nextControl != null && nextControl is string ) w.Write( " nextCtrl=\"{0}\"", nextControl );

			RenderInputStyle( w );

			RenderInputDisabledOrHandlers( w );

			w.Write( ">" );

			foreach( string key in items.AllKeys )
			{
                if (items[ key ]==null) continue;
				w.Write( "<OPTION value=\"{0}\"", key );
				if( key.Equals( value ) ) w.Write( " SELECTED" );
				w.Write( ">" );
				if( items[ key ].LastIndexOf( "	" ) == 0 )
					w.Write( "&nbsp;&nbsp;&nbsp;&nbsp;" + items[ key ] );
				else
					System.Web.HttpUtility.HtmlEncode( items[ key ], w );

				w.Write( "</OPTION>" );
			}

			w.Write( "</SELECT>" );

			if( value.Length == 0 )
				if( Page.Request.HttpMethod.Equals( "GET" ) ) w.Write( "<script>document.all('{0}Inp').value='';</script>", ID );
				else js0setValue = true;

		}


		protected override void RenderInputHandlers( System.IO.TextWriter w )
		{
			if( size > 1 )
				w.Write( "  ondblclick=\"doSrvCmd('DefaultAction');\"" );

			w.Write( " tabIndex={0}", TabIndex );
			w.Write( " onchange=\"list_onchange('{0}');\"", ID );
			w.Write( " onkeydown=\"list_onkeydown('{0}');\"", ID );
		}


		protected override void RenderValueText( System.IO.TextWriter w )
		{
			if( value.Length == 0 ) return;
			if( items[ value ] == null ) w.Write( "#" + value );
			System.Web.HttpUtility.HtmlEncode( items[ value ], w );
		}

		#endregion
	}
}