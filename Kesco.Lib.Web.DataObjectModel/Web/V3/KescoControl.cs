using System;
using System.Collections;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Xml;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	//v - значение контрола, переданное IE с сервера, ie value for wich control was rendered
	//v нужно, чтобы узнать изменил клиент это значение или нет (если контрол не вызывает серверного события)


	/// <summary>
	/// 
	/// </summary>
	public class ChangedEventArgs : EventArgs
	{
		private string oldValue;
		private string newValue;
		public bool Shift = false;

		public string OldValue
		{
			get { return oldValue; }
		}

		public string NewValue
		{
			get { return newValue; }
			set { newValue = value; }
		}


		public ChangedEventArgs( string oValue, string nValue )
		{
			this.oldValue = oValue;
			this.newValue = nValue;
		}


		public ChangedEventArgs( string oValue, string nValue, bool sValue )
		{
			this.oldValue = oValue;
			this.newValue = nValue;
			this.Shift = sValue;
		}

	}


	public delegate void ChangedEventHandler( KescoControl sender, ChangedEventArgs e );


	public delegate bool NotFoundEventHandler( KescoControl sender, EventArgs e );


	[Flags]
	public enum ControlFlags :int
	{
		None = 0,
		Disabled = 0x10,
		ReadOnly = 0x20,
		Hide = 0x40,
		CheckBox = 0x100,
		Checked = 0x200,
		//ServeSideHandlers
		SSH_Changed = 0x1000,
		SSH_KeyPressed_Enter = 0x2000, //for String

		ReturnFlags = CheckBox | Checked | Disabled | ReadOnly | Hide
	}


	public abstract class KescoControl : System.Web.UI.WebControls.Label
	{
		/// <summary>
		/// Хранит значение цвета для нижней подписи контрола
		/// </summary>
		private string ntfColor = string.Empty;

		public bool refreshForbidden = false;


		public string recalculate;
		protected IValidator validator;
		protected object nextControl;

		public static Color EmergencyColor = Color.FromArgb( 0xFF, 0xFF, 0xB0 );


		protected bool preRendered = false;
		protected bool refreshRequered = false;


		private XmlElement el = null;
		protected ControlFlags flags = ControlFlags.None;

		private Binder binder = null;

		protected KescoControl master = null;

		private ArrayList ntf = new ArrayList();
		private ArrayList msg = new ArrayList();
		protected int tdCount = 1;
		protected string style = "";

		internal int index = 0;

		public event ChangedEventHandler V3EV_Changed;
		public event EventHandler Recalculate;

		// это может быть переменная, а может быть и ссылка на память Doc-1
		// fld.DataSource = new V2.Docs.Doc("-1"); fld.DataMember = "person1";

		private Binder textBinder = null;

		public Binder TextBinder
		{
			get { return textBinder; }
			set { textBinder = value; }
		}

		protected string _value = "";

		protected string value
		{
			get
			{
				if( binder != null ) return binder.Value;
				return _value;
			}
			set
			{
				if( binder != null ) binder.Value = value;
				else _value = value;

				if( value.Length == 0 && textBinder != null )
					textBinder.Value = "";
			}
		}

		public virtual object V3Value
		{
			get { return DBNull.Value; }
			set { ; }
		}

		/// <summary>
		/// Акксессор для цвета нижней подписи к контроллу
		/// </summary>
		public string NtfColor
		{
			get { return ntfColor; }
			set { ntfColor = value; }
		}

		public IValidator Validator
		{
			get { return validator; }
			set { validator = value; }

		}

		public object NextControl
		{
			get { return nextControl; }
			set { nextControl = value; }
		}

		public KescoControl Master
		{
			get { return master; }
			set { master = value; }
		}

		public bool RefreshRequired
		{
			get { return refreshRequered; }
			set { refreshRequered = value; }
		}

		public Binder Binder
		{
			get { return binder; }
			set { binder = value; }
		}

		public bool CheckBox
		{
			get { return ( flags & ControlFlags.CheckBox ) == ControlFlags.CheckBox; }
			set
			{
				if( value ) flags |= ControlFlags.CheckBox;
				else if( CheckBox )
				{
					flags ^= ControlFlags.CheckBox;
					refreshRequered = true;
				}
			}
		}

		public bool Checked
		{
			get { return ( flags & ControlFlags.Checked ) == ControlFlags.Checked; }
			set
			{
				if( value ) flags |= ControlFlags.Checked;
				else if( Checked )
				{
					flags ^= ControlFlags.Checked;
					refreshRequered = true;
				}
			}
		}

		public bool ReadOnly
		{
			get { return ( flags & ControlFlags.ReadOnly ) == ControlFlags.ReadOnly; }
			set
			{
				if( value ) flags |= ControlFlags.ReadOnly;
				else if( ReadOnly )
				{
					flags ^= ControlFlags.ReadOnly;
					refreshRequered = true;
				}
			}
		}

		public bool Hide
		{
			get { return ( flags & ControlFlags.Hide ) == ControlFlags.Hide; }
			set
			{
				if( value )
				{
					flags |= ControlFlags.Hide;
				}
				else if( Hide )
				{
					flags ^= ControlFlags.Hide;
					refreshRequered = true;
				}
				flags |= ControlFlags.Hide;
			}
		}

		public bool Disabled
		{
			get { return ( flags & ControlFlags.Disabled ) == ControlFlags.Disabled; }
			set
			{
				if( value ) flags |= ControlFlags.Disabled;
				else if( Disabled )
				{
					flags ^= ControlFlags.Disabled;
					refreshRequered = true;
				}
			}
		}

		public string Value
		{
			get { return this.value; }
			set
			{
				string _old = value;

				string x = NormalizeValue( value );
				if( this.value.Equals( x ) ) return;

				this.value = x;

				if( !value.Equals( _old ) ) RefreshRequired = true;
			}
		}


		public string Shift_Enter = ""; //Зачаток для записи скрипта исполняемого по shift_enter


		/// <summary>
		/// пережиток
		/// </summary>
		public bool V3ReadOnly
		{
			get { return ReadOnly; }
			set { ReadOnly = value; }
		}

		public new Page Page
		{
			get { return (Page) base.Page; }
			set { base.Page = value; }
		}

		public ArrayList Ntf
		{
			get { return ntf; }
		}
		public ArrayList Msg
		{
			get { return msg; }
		}

		public XmlElement El
		{
			get
			{
				if( el == null )
				{
					XmlDocument doc = Page.El.OwnerDocument;
					el = (XmlElement) doc.SelectSingleNode( "Form/Ctrl[@id='" + ID + "']" );
					if( el == null )
					{
						doc.DocumentElement.AppendChild( el = doc.CreateElement( "Ctrl" ) );
						el.SetAttribute( "id", ID );
					}
				}
				return el;
			}
		}


		public bool ValueIsUndefined
		{
			get { return this.value.Equals( "" ); }
		}


		public void ValueSetUndefined()
		{
			this.value = "";
		}


		protected virtual void OnChanged( ChangedEventArgs e )
		{
			if( V3EV_Changed != null ) V3EV_Changed( this, e );

			RefreshRequired = true;
			SetFocusToProposedElementIfNecessary();
			Page.JS.Write( "document.popup.hide();" );
		}


		public virtual void OnRecalculate( EventArgs e )
		{
			if( Recalculate != null ) Recalculate( this, e );
		}


		protected void SetFocusToProposedElementIfNecessary()
		{
			Page.SetFocusToProposedElementIfNecessary( nextControl );
		}


		public bool V3EV_ChangedIsHandled
		{
			get { return V3EV_Changed != null; }
		}


		protected virtual string NormalizeValue( string v )
		{
			return v;
		}


		public bool Validate()
		{
			if( validator == null ) return true;
			return validator.Validate( this );
		}


		protected virtual void OnCheckedChanged( bool f )
		{
			this.Checked = f;
		}


		public virtual void V3_ProcessClientCommand( string name )
		{
			switch( name )
			{
				case "Changed":
					if( Page.ElCmd.GetAttribute( "arg4" ) == null || Page.ElCmd.GetAttribute( "arg4" ).Length == 0 )
						OnChanged( new ChangedEventArgs( Page.ElCmd.GetAttribute( "arg2" ), Page.ElCmd.GetAttribute( "arg3" ) ) );
					else
						OnChanged( new ChangedEventArgs( Page.ElCmd.GetAttribute( "arg2" ), Page.ElCmd.GetAttribute( "arg3" ), Page.ElCmd.GetAttribute( "arg4" ).Equals( "1" ) ) );
					break;
				case "Recalculate":
					OnRecalculate( EventArgs.Empty );
					break;
				case "CheckedChanged":
					OnCheckedChanged( Page.ElCmd.GetAttribute( "arg2" ).Equals( "1" ) );
					break;
			}
		}


		public virtual void ProcessCommand( string[] args, int index )
		{
			switch( args[ index++ ] )
			{
				case "Changed":
					OnChanged( new ChangedEventArgs( args[ index++ ], args[ index++ ] ) );
					break;
					//case "Recalculate": OnRecalculate(EventArgs.Empty); break;
					//	case "CheckedChanged" : 
					//		OnCheckedChanged(Page.ElCmd.GetAttribute("arg2").Equals("1"));	break;
			}
		}


		public virtual void SetFocus()
		{
			Page.V3CS_SetFocus( ID + "Inp" );
		}


		public void GetAttribute( string name, ref decimal value )
		{
			string val = "";
			GetAttribute( name, ref val );
			val = val.Replace( " ", "" ).Replace( ".", "," );
			if( val.Length > 0 ) value = decimal.Parse( val );
			value = decimal.MinValue;
		}


		public void GetAttribute( string name, ref bool value )
		{
			string val = "";
			GetAttribute( name, ref val );
			value = Regex.IsMatch( val, "^true$", RegexOptions.IgnoreCase );
		}


		public void GetAttribute( string name, ref string value )
		{
			value = El.GetAttribute( name );
		}


		public void GetAttribute( string name, ref int value )
		{
			value = int.Parse( El.GetAttribute( "name" ) );
		}


		public void SetAttribute( string name, int value )
		{
			SetAttribute( name, value.ToString() );
		}


		public void SetAttribute( string name, bool value )
		{
			SetAttribute( name, value ? "true" : "false" );
		}


		public void SetAttribute( string name, string value )
		{
			if( El.HasAttribute( name ) && El.GetAttribute( name ).Equals( value ) ) return;
			El.SetAttribute( name, value );
			RefreshRequired = true;
		}


		public virtual void V3_SaveState()
		{
			SetAttribute( "value", value );

			//обновление контрола на клиенте
			if( Page.Request.HttpMethod.Equals( "POST" ) && Visible )
			{
				if( !value.Equals( El.GetAttribute( "v" ) ) ) refreshRequered = true;
				if( master != null && master.RefreshRequired ) refreshRequered = true;

				if( refreshRequered && !refreshForbidden )
					Page.JS0.Write( "if(document.all('{0}'))document.all('{0}').innerHTML={1};", ID, Page.AddJSArg( GetContent() ) );
			}

			//все остальные атрибуты элемента контрола должны добавляться здесь
			//El.SetAttribute("v0",value);
			if( V3EV_Changed != null ) flags |= ControlFlags.SSH_Changed;
			El.SetAttribute( "flags", ( (int) flags ).ToString() );
		}


		public virtual void V3_LoadState()
		{
            if (El.GetAttribute("flags") != string.Empty)
			flags = (ControlFlags) int.Parse( El.GetAttribute( "flags" ) ) & ControlFlags.ReturnFlags; //Получаем флаги от клиента и очищаем лишнее

			//XmlNodeList list = El.SelectNodes("Ntf");
			//foreach(XmlElement elNtf in list)
			//{
			//	ntf.Add(elNtf.InnerText);
			//	El.RemoveChild(elNtf);
			//}

			value = NormalizeValue( El.GetAttribute( "value" ) );

			//if (!value.Equals(El.GetAttribute("v0"))) refreshRequered=true;
		}


		public virtual void RenderClientCodeShared( TextWriter writer, ArrayList keys )
		{
			if( keys.Contains( "KescoControl" ) ) return;
			keys.Add( "KescoControl" );

			writer.WriteLine( @"
function ctrl_setFlag(nm, f, set)
{
	var el=getControlElement(nm);
	var flags=el.getAttribute('flags');
	if(set) flags|=f; else if((flags&f)>0) flags^=f;
	el.setAttribute('flags',flags);
}


function ctrl_refresh(nm)
{
	var ctrl = document.all(nm); 
	var el = getControlElement(nm);
	var flags=parseInt(el.getAttribute('flags'));

	var readonly = (flags&0x20)>0;
	var hide = (flags&0x40)>0;

	if(hide)
	{
		document.all(nm+'RWTR').style.display= 'none';
		document.all(nm+'ROTR').style.display= 'none';
		document.all(nm+'Label').innerHTML='';
	}
	else
	{
		document.all(nm+'RWTR').style.display= readonly?'none':'block';
		document.all(nm+'ROTR').style.display= readonly?'block':'none';

		//document.all(nm+'Label').innerHTML=el.getAttribute('text');
		document.all(nm+'Label').innerHTML = 'asdas';

		document.all(nm+'_Ntf').innerHTML=el.getAttribute('ntf');
		document.all(nm+'_Ntf').style.display=el.getAttribute('ntf').length>0?'block':'none';

		document.all(nm+'_Msg').innerHTML=el.getAttribute('msg');
		document.all(nm+'_Msg').style.display=el.getAttribute('msg').length>0?'block':'none';

		document.all(nm).disabled= (flags&0x10)>0||((flags&0x100)>0&&(flags&0x200)==0);
		if((flags&0x100)>0)
		{
			document.all(nm+'Cb').checked=(flags&0x200)>0;
			document.all(nm+'Cb').disabled=(flags&0x10)>0;
		}
	}
}
" );
		}


		//	public virtual void RenderClientCode(System.IO.TextWriter writer){}
		public bool IsLoadedFromXml
		{
			get { return el != null; }
		}

		#region ContentRendering

		protected override void OnPreRender( EventArgs e )
		{
			base.OnPreRender( e );
			if( validator != null && !Validate() ) BackColor = EmergencyColor;

			El.SetAttribute( "v", value ); //ViewValue

			preRendered = true;
		}


		protected override void Render( HtmlTextWriter w )
		{
			w.Write( "<SPAN id=\"{0}\">", ID );
			RenderContent( w );
			w.Write( "</SPAN>" );
		}


		public void Render( TextWriter w )
		{
			w.Write( "<SPAN id=\"{0}\">", ID );
			RenderContent( w );
			w.Write( "</SPAN>" );
		}


		public virtual void RenderContent( TextWriter w )
		{
			if( !preRendered ) OnPreRender( new EventArgs() );

			if( !Hide )
			{
				if( Page.IsPrintVersion || ReadOnly )
				{
					RenderValueHTML( w );
					RenderMsg( w );
					RenderNtf( w );
					
				}
				else
				{
					RenderTable( w );
				}
			}
		}


		protected virtual void RenderTable( TextWriter w )
		{
			int ntfСolspan = 0;
			w.Write( "<TABLE id=\"{0}Tbl\" class=\"v3ctrl\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"", ID );
			if( !this.Width.IsEmpty ) w.Write( "width=\"{0}\"", this.Width );
			if( !this.Height.IsEmpty ) w.Write( "height=\"{0}\"", this.Height );
			w.Write( ">" );

			w.Write( "<tr>" );

			if( CheckBox )
			{
				ntfСolspan++;
				w.Write( "<td>" );
				RenderCheckBox( w );
				w.Write( "</td>" );
			}
			if( recalculate != null )
			{
				ntfСolspan++;
				w.Write( "<td>" );
				RenderRecalculateButton( w );
				w.Write( "</td>" );
			}

			ntfСolspan++;
			w.Write( "<td width=\"100%\">" );
			RenderInputBlock( w );
			w.Write( "</td>" );
			w.Write( "</tr>" );

			if( TextBinder != null )
			{
				w.Write( "<tr><td" );
				if( ntfСolspan > 1 ) w.Write( " colspan=\"{0}\"", ntfСolspan );
				w.Write( ">" );
				RenderRealTextValue( w );
				w.Write( "</td></tr>" );
			}

			if( Msg.Count > 0 )
			{
				w.Write( "<tr><td" );
				if( ntfСolspan > 1 ) w.Write( " colspan=\"{0}\"", ntfСolspan );
				w.Write( ">" );
				RenderMsg( w );
				w.Write( "</td></tr>" );
			}

			if( Ntf.Count > 0 )
			{
				w.Write( "<tr><td" );
				if( ntfСolspan > 1 ) w.Write( " colspan=\"{0}\"", ntfСolspan );
				w.Write( ">" );
				RenderNtf( w );
				w.Write( "</td></tr>" );
			}

			w.Write( "</TABLE>" );
		}


		protected virtual void RenderRealTextValue( TextWriter w )
		{
		}


		protected void RenderCheckBox( TextWriter w )
		{
			w.Write( "<INPUT type=\"checkbox\" id=\"{0}Cb\" ", ID );

			if( Disabled ) w.Write( " disabled" );
			else
			{
				w.Write( " onclick=\"" );
				w.Write( "if(document.activeElement==this) doSrvCmd('V3EV_Control','{0}','CheckedChanged',this.checked?'1':'0');", ID );
				w.Write( "else event.returnValue=false;" );
				w.Write( "\"" );
				if( Checked ) w.Write( " checked" );
			}
			w.WriteLine( ">" );
		}


		protected virtual void RenderRecalculateButton( TextWriter w )
		{
			w.Write( "<a href=\"javascript:doSrvCmd('V3EV_Control','{0}','Recalculate')\" title=\"{1}\">R</a>", ID, HttpUtility.HtmlEncode( recalculate ) );
		}


		protected virtual void RenderInputBlock( TextWriter w )
		{
			RenderInput( w );
		}


		protected virtual void RenderInput( TextWriter w )
		{
			w.Write( "<INPUT id=\"{0}Inp\" type=\"text\" class='v3inp' tabIndex={1} {2}", ID, TabIndex, Shift_Enter.Length > 0 ? "shift_enter=\"" + Shift_Enter + "\"" : "" );

			RenderInputStyle( w );

			w.Write( " value=\"" );
			RenderValueText( w );
			w.Write( "\"" );

			RenderInputDisabledOrHandlers( w );
			w.Write( ">" );
		}


		protected void RenderInputStyle( TextWriter w )
		{
			w.Write( " style=\"" );
			RenderInputStyleContent( w );
			w.Write( "\"" );
		}


		protected virtual void RenderInputStyleContent( TextWriter w )
		{
			if( BackColor.A != 0 )
				w.Write( "background-color:#{0:x}{1:x}{2:x};", BackColor.R, BackColor.G, BackColor.B );
		}


		protected void RenderInputDisabledOrHandlers( TextWriter w )
		{
			if( Disabled || ( CheckBox && !Checked ) ) w.Write( " disabled" );
			else RenderInputHandlers( w );
		}


		protected virtual void RenderInputHandlers( TextWriter w )
		{
		}


		protected virtual void RenderValueHTML( TextWriter w )
		{
			RenderValueText( w );
		}


		protected virtual void RenderValueText( TextWriter w )
		{
			w.Write( value );
		}


		protected void RenderNtf( TextWriter w )
		{
			if( NtfColor.Equals( string.Empty ) )
			{
				Page.RenderNtf( w, Ntf );
			}
			else
			{
				Page.RenderNtf( w, Ntf, NtfColor );
			}
		}

		protected void RenderMsg( TextWriter w )
		{
			Page.RenderMsg( w, Msg );
			
		}

		public string GetContent()
		{
			StringWriter w = new StringWriter();
			RenderContent( w );
			return w.ToString();
		}

		#endregion
	}
}