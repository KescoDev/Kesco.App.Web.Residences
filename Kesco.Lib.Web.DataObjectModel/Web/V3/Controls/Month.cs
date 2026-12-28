using System;
using System.IO;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	/// Контрол выбора месяца
	/// </summary>
	//TO DO: Контрол сырой - изменение не работает. Требует доработки.
	public class Month : KescoControl
	{
		public string ValueText
		{
			get
			{
				if( value.Length == 0 ) return "";
				return  Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( value ).ToString( "MMMM yyyyг." );
			}
		}

		new public object V3Value
		{
			get
			{
				if( value.Length == 0 ) return DBNull.Value;
				return  Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( value );
			}
			set
			{
			}
		}


		/// <summary>
		/// Ширина таблицы с INPUT-ами
		/// </summary>
		public int WidthInput = 0;


		public override void V3_ProcessClientCommand( string name )
		{
			switch( name )
			{
				//case "Changed": if(V3EV_Changed!=null) V3EV_Changed(this,new System.EventArgs()); break;
				default:
					base.V3_ProcessClientCommand( name );
					break;
			}
		}


		public override void V3_SaveState()
		{
			El.SetAttribute( "text", ValueText );
			base.V3_SaveState();
		}


		// TO DO: разобраться с контролом и вызывать изменение правильным способом
		// текущее (старое) значение можно сохранять, например, в дополнительном атрибуте.
		public override void RenderClientCodeShared( System.IO.TextWriter writer, System.Collections.ArrayList keys )
		{
			base.RenderClientCodeShared( writer, keys );

			if( keys.Contains( "Month" ) ) return;
			keys.Add( "Month" );

			writer.WriteLine( @"

function v3Month_oncontrolselect(nm)
{
	var ctrl=document.all(nm+'Inp');
	var tr = ctrl.createTextRange();
	tr.moveStart('character', 0 );
	tr.moveEnd('character', ctrl.value.length  );
	tr.select();
}

function v3Month_onkeyup(nm)
{
	var el=getControlElement(nm);

	switch(event.keyCode)
	{
		case 40: v3Month_add(nm,-1);break;	//down
		case 39: v3Month_add(nm,12);break;	//right
		case 38: v3Month_add(nm,1);break;	//up
		case 37: v3Month_add(nm,-12);break;	//left
		case 8 :
		case 46: el.setAttribute('value','');
				 el.setAttribute('text',document.all(nm+'Inp').value='');
				 event.cancelBubble=true;
				 break; //delete 
	}
	v3Month_oncontrolselect(nm);
}

function v3btnUp_onMouseUp(nm)
{
	v3Month_add(nm,1);
	v3Month_oncontrolselect(nm);
}

function v3btnDown_onMouseUp(nm)
{
	v3Month_add(nm,-1);
	v3Month_oncontrolselect(nm);
}

var v3Month_names = new Array('Январь','Февраль','Март','Апрель',
					'Май','Июнь','Июль','Август',
					'Сентябрь','Октябрь','Ноябрь','Декабрь');


function v3Month_add(nm, i)
{
	var ctrl=document.all(nm+'Inp'); var el=getControlElement(nm);

	var y;
	var m;

	var r = /^((\d\d\d\d)(\d\d))?/;
	var arr = r.exec(el.getAttribute('value'))
	if(arr[1])
	{
		y=parseInt(arr[2]);
		m=parseInt(arr[3].replace(/^0+/,''))-1;

		var z=y*12+m;
		z=z+i;
		if (z<1900*12) z=2050*12;
		if (z>2050*12) z=1900*12;
		m=z%12;
		y=(z-m)/12;
	}
	else
	{
		var d=new Date();
		y=d.getFullYear();
		m=d.getMonth();
	}

	var _m=(m<9?'0':'')+(m+1);

	el.setAttribute('value',''+y+_m+'01');
	el.setAttribute('text',document.all(nm+'Inp').value=v3Month_names[m]+' '+y+' г.');
}

function month_onbeforedeactivate(nm)
{
	if (event.toElement!=null)
		if(event.toElement.id==nm+'Inp'||event.toElement.id==nm+'BtnUp'||event.toElement.id==nm+'BtnDown') return;

	try{
		var ctrl = document.all(nm+'Inp');
		var el = getControlElement(nm);
		var ctrl_value = el.getAttribute('value');

		
		var flags=parseInt(el.getAttribute('flags'));

		if((flags&0x1000)>0)
		{
			frmXml.documentElement.setAttribute('aep',event.toElement?event.toElement.id:'');
			doSrvCmd('V3EV_Control',nm,'Changed',ctrl_value,ctrl_value);
		}
	}
	catch(e){}
}
" );

		}

		#region RenderingContent

		protected override void RenderInputBlock( TextWriter w )
		{
			w.Write( "<Table cellspacing=\"0\" cellpadding=\"0\" border=\"0\" {0}>",
				( WidthInput == 0 ? "" : "width=\"" + WidthInput + "\"" ) );
			w.Write( "<TR><TD width=\"100%\" rowspan=\"2\">" );

			RenderInput( w );

			w.Write( "</TD><TD height=\"10px\">" );

			w.Write( "<INPUT id=\"{0}BtnUp\" type=\"button\" tabindex=\"-1\" style=\"BACKGROUND: url(\\Styles\\ScrollUpEnabled.gif) buttonface no-repeat center center; HEIGHT: 10px\"", ID );
			if( Disabled || ( CheckBox && !Checked ) ) w.Write( " disabled" );
			w.Write( " onclick=\"v3btnUp_onMouseUp('{0}');\"", ID );
			w.Write( " onbeforedeactivate=\"month_onbeforedeactivate('{0}');\"", ID );
			w.Write( "/>" );

			w.Write( "</TD></TR><TR><TD height=\"10px\">" );

			w.Write( "<INPUT id=\"{0}BtnDown\" type=\"button\" tabindex=\"-1\" style=\"BACKGROUND: url(\\Styles\\ScrollDownEnabled.gif) buttonface no-repeat center center; HEIGHT: 10px\"", ID );
			if( Disabled || ( CheckBox && !Checked ) ) w.Write( " disabled" );
			w.Write( " onclick=\"v3btnDown_onMouseUp('{0}');\"", ID );
			w.Write( " onbeforedeactivate=\"month_onbeforedeactivate('{0}');\"", ID );
			w.Write( "/>" );

			w.Write( "</TD></TR></Table>" );
		}


		protected override void RenderInput( System.IO.TextWriter w )
		{
			w.Write( "<INPUT id=\"{0}Inp\" type=\"text\" readonly class=\"v3inp\"", ID );

			RenderInputStyle( w );

			w.Write( " value=\"" );
			RenderValueText( w );
			w.Write( "\"" );

			RenderInputDisabledOrHandlers( w );
			w.Write( ">" );
		}


		protected override void RenderInputHandlers( System.IO.TextWriter w )
		{
			w.Write( " oncontrolselect=\"v3Month_oncontrolselect('{0}');\"", ID );
			w.Write( " onkeydown=\"v3Month_onkeyup('{0}');\"", ID );
			w.Write( " onbeforedeactivate=\"month_onbeforedeactivate('{0}');\"", ID );
		}


		protected override void RenderValueText( TextWriter w )
		{
			if( value.Length == 0 ) return;

			w.Write(  Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( value ).ToString( "MMMM yyyyг." ) );
		}

		#endregion
	}
}