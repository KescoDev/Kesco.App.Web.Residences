function v3_parseNumber(s) {
    if (s == null) s = "";
    s = s.toString().replace(/[^-0-9.,]/ig, '');
	if( s.length == 0 )
		return '';

	return parseFloat(s.replace(',','.'));
}

function v3_formatNumber(s, minScale, maxScale, groupSeparator) {

    if (s == null) s = "";
	var f = '' + s.toString().replace('.', ',');
	var f0 = f.substr(f.length - maxScale, maxScale);
	f = f.substring(0, f.length - maxScale);

	if(groupSeparator.length>0)
	{
		r = new RegExp('(\\d)(\\d\\d\\d)(\\D|$)');
		var arr;
		while(arr = r.exec(f))
			f = RegExp.leftContext + RegExp.$1 + groupSeparator + RegExp.$2 + RegExp.$3 + RegExp.rightContext;
	}

	// убираем нули до minScale
	r = new RegExp('[0]{0,' + (maxScale - minScale) + '}$');
	f = f + f0.replace(r, '');

	// убираем последнюю зап€тую
	r = new RegExp(',$');
	f = f.replace(r, '');

	return f;
}

function number_onkeydown(nm)
{
	var ctrl = document.all(nm+'Inp');
	var el = getControlElement(nm);

	x = '' + v3_parseNumber(ctrl.value);
	var x0 = el.getAttribute('value');
	switch(event.keyCode)
	{
		case 13:
			if( event.shiftKey )
			{
				if( __scr = document.all(nm+'Inp').getAttribute('shift_enter') )
				{
					event.keyCode = 9;
					window.execScript( __scr );
				}
			}
			else
				event.keyCode = 9;
			break;
		case 38: //UP
			if( x == x0 )	doSrvCmd('ButtonUP',nm,ctrl.value);
			break;
		case 40: //down
			if( x == x0 )	doSrvCmd('ButtonDOWN',nm,ctrl.value);
			break;
	}
}

function number_onkeypress(nm)
{
	var ctrl = document.all(nm+'Inp');
	var el = getControlElement(nm);

	switch(event.keyCode)
	{
		case 27:	// Escape
			if (ctrl.value!=el.getAttribute('value'))
			{
				ctrl.value=el.getAttribute('value');
				event.cancelBubble=true;
				event.returnValue=false;
			}
			break;
		case 46:	// .
		case 47:	// / (русска€ .)
		case 39:	// , 
		case 44:	// ,
			if(event.srcElement.value.indexOf(',')>-1)
				event.returnValue=false;

			else event.keyCode=44
			break;

		case 45:	//минус
			if(event.srcElement.value.indexOf('-')>-1)
				event.returnValue=false;

			var rng = document.selection.createRange().duplicate();
			rng.collapse();
			rng.moveStart( 'sentence', -1 );
			if( rng.text.length > 0 )
				event.returnValue=false;
			break;

		//digits
		case 48:
		case 49:
		case 50:
		case 51:
		case 52:
		case 53:
		case 54:
		case 55:
		case 56:
		case 57:
			break;

		default:
			//alert(event.keyCode);
			event.returnValue=false;
		break;
	}
}

function number_onBeforeDeactivate(nm)
{
	var ctrl = document.all(nm+'Inp');
	var el = getControlElement(nm);

	var minValue=el.getAttribute('minValue');
	var maxValue=el.getAttribute('maxValue');
	var maxScale=el.getAttribute('maxScale');
	var d=''+v3_parseNumber(ctrl.value);
	var x = d;

	if(d.length>0)
	{
		if(maxScale.length>0) d=parseFloat(d).toFixed(parseInt(maxScale));
		if(minValue.length>0&&parseFloat(d)<parseFloat(minValue)) {alert('„исло должно быть больше или равно '+minValue); event.returnValue=false; return;}
		if(maxValue.length>0&&parseFloat(d)>parseFloat(maxValue)) {alert('„исло должно быть меньше или равно '+maxValue); event.returnValue=false; return;}
		ctrl.value=v3_formatNumber(d,el.getAttribute('minScale'),maxScale,el.getAttribute('groupSeparator'));
	}
	else
		ctrl.value='';

	x=''+v3_parseNumber(ctrl.value);
	var x0 = el.getAttribute('value');

	if (x==x0) return;

	el.setAttribute('value',x); 
	var flags=parseInt(el.getAttribute('flags'));
	
	if((flags&0x1000)>0)
	{
		//frmXml.documentElement.setAttribute('aep','Next');

		frmXml.documentElement.setAttribute('aep',event.toElement?event.toElement.id:'');
		doSrvCmd('V3EV_Control',nm,'Changed',x0,x, event.shiftKey?"1":"0");
	}
}

// ¬ыделение содержимого текстовых контроллов на страницах
var focusedElement;

function selectInputText(element) {
	if (focusedElement == element) return;
		focusedElement = element;

		setTimeout(function () {
		    try {
		        var range, selection;
		        if (document.body.createTextRange) {
		            range = document.body.createTextRange();
		            range.moveToElementText(element);
		            range.select();
		        } else if (window.getSelection) {
		            selection = window.getSelection();
		            range = document.createRange();
		            range.selectNodeContents(element);
		            selection.removeAllRanges();
		            selection.addRange(range);
		        }
		        if (focusedElement) focusedElement.select();
		    } catch (e) { }
		}, 50);
}

