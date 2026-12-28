function string_onKeyDown(nm) {    
	var ctrl = document.all( nm + 'Inp' );
    var el = getControlElement(nm);
    var flags = 0;
    if (el == null) return;
    flags = parseInt( el.getAttribute('flags') );

	var x0 = el.getAttribute( 'value' );
	var x=ctrl.value.replace(/[\x0D]/ig,'');
	
	switch( event.keyCode )
	{
        case 27:
            if (ctrl.value != el.getAttribute('value') )
			{
				ctrl.value = el.getAttribute( 'value' );
				event.cancelBubble = true;
				event.returnValue = false;
			}
			break;
		case 13:
			if( ( flags & 0x2000 ) > 0 ){
				el.setAttribute('value',ctrl.value);
				frmXml.documentElement.setAttribute('aep','Next');
				doSrvCmd('V3EV_Control',nm,'V3EV_KeyPressed_Enter');
			}
			else if(ctrl.tagName=='INPUT') event.keyCode = 9;
			break;
		case 38: //UP
			if (x==x0) doSrvCmd('ButtonUP',nm,ctrl.value);
			break;
		case 40: //down
			if (x==x0) doSrvCmd('ButtonDOWN',nm,ctrl.value);
			break;
	}
}

function string_onBeforeDeactivate(nm) {
    
    var ctrl = document.all(nm + 'Inp'); 
    var el = getControlElement(nm);
    if (el == null) return;
	var x0 = el.getAttribute('value');
	var x = ctrl.value.replace(/[\x0D]/ig,''); //Q:215020

	if (x == x0) return; 

	el.setAttribute('value', x);

	var flags = parseInt(el.getAttribute('flags'));
	if (flags&0x1000)
	{
		//frmXml.documentElement.setAttribute('aep','Next');
		frmXml.documentElement.setAttribute('aep', event.toElement ? event.toElement.id : '');
		doSrvCmd('V3EV_Control', nm, 'Changed', x0, x);
	}
}

