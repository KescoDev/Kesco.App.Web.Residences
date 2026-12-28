function select_ondblclick(nm)
{
	var ctrl = document.all(nm+'Inp');
	var el = getControlElement(nm);
	if (el.getAttribute('value')=='') return;

	ctrl.style.borderStyle="dotted";
}

function select_onbeforedeactivate(nm)
{
	var ctrl = document.all(nm+'Inp');
	var el = getControlElement(nm);

	if (event.toElement!=null)
		if(event.toElement.id==nm+'Inp'||event.toElement.id==nm+'Btn') return;

	try {
		if ((ctrl.value == el.getAttribute('text') || (ctrl.getAttribute('textEditable') && ctrl.value == ctrl.getAttribute('textEditable'))) && ctrl.style.borderStyle != 'dotted') return;

		frmXml.documentElement.setAttribute('aep', event.toElement ? event.toElement.id : '');

		var edit = (ctrl.style.borderStyle == 'dotted')

		ctrl.style.borderStyle = '';

		if (ctrl.value != el.getAttribute('text') && edit) {
			if (ctrl.value == ctrl.getAttribute('textEditable')) return;
			if (ctrl.value == '') {
				alert('Текстовое поле в режиме редактирования неможет стать пустым!');
				ctrl.style.borderStyle = 'dotted';
				ctrl.value = ctrl.getAttribute('textEditable');
				ctrl.focus();
				return;
			}
			ctrl.setAttribute('textEditable', ctrl.value);
			doSrvCmd('V3EV_Control', nm, 'Refresh', ctrl.value);
		}
		else if (ctrl.value != el.getAttribute('text'))
			doSrvCmd('V3EV_Control', nm, 'TextChanged', ctrl.value);
	}
	catch (e) { }
}

function select_onkeydown(nm)
{
	var ctrl = document.all(nm+'Inp'); var el = getControlElement(nm);

	switch(event.keyCode)
	{
		case 27:
			if (ctrl.value!=el.getAttribute('text'))
			{
				ctrl.value=el.getAttribute('text');
				event.cancelBubble=true;
				event.returnValue=false;
			}
			break;
		case 13:

			if (ctrl.value=='show xml'){alert(el.xml);ctrl.value=el.getAttribute('text');break}

			var edit = (ctrl.style.borderStyle=='dotted')

			if (ctrl.value!=el.getAttribute('text'))
			{
				if (!(document.popup!=null&&document.popup.isOpen&&ctrl.value==el.getAttribute('searchText'))&&!edit)
//				if (!(document.popup!=null&&document.popup.isOpen&&ctrl.value==el.getAttribute('searchText')))
				{
					event.cancelBubble=true;
					event.returnValue=false;
					frmXml.documentElement.setAttribute('aep','Next');
					doSrvCmd('V3EV_Control',nm,'TextChanged',ctrl.value);
				}
			}
			else
				event.keyCode=9;
			break;
		case 38: //UP
			if (ctrl.value==el.getAttribute('text')&&!document.popup.isOpen)
				doSrvCmd('ButtonUP',nm,ctrl.value);
			break;
		case 40: //down
			if (ctrl.value==el.getAttribute('text')&&!document.popup.isOpen)
				doSrvCmd('ButtonDOWN',nm,ctrl.value);
			break;
	}
}

function select_onpropertychanged(nm)
{
	switch(event.propertyName)
	{
		case 'value': select_refresh_buttons(nm); break;
	}
}

function select_btnDetailsOnClick(nm)
{
	var el = getControlElement(nm);

	if (el.getAttribute('detailsUrl')=='runatserver')
		doSrvCmd('V3EV_Control',nm,'Details');
	else
        Kesco.windowOpen(el.getAttribute('detailsUrl')+'?id='+el.getAttribute('value'),'_blank', null, 'details');
}

function select_refresh_buttons(nm)
{
	if(document.all(nm+'BtnDetails')==null) return;
	if (document.all(nm+'Inp').style.borderStyle=='dotted') return;

	var el = getControlElement(nm);

	var details = el.getAttribute('value')!=''
	&& el.getAttribute('text')==document.all(nm+'Inp').value;

	document.all(nm+'Btn').style.display=details?'none':'block';
	document.all(nm+'BtnDetails').style.display=details?'block':'none';
}

function select_refresh(nm)
{
	return;
	ctrl_refresh(nm);

	var el = getControlElement(nm);

	document.all(nm+'Label').innerHTML=el.getAttribute('html');

	document.all(nm).value=el.getAttribute('text');
	select_refresh_buttons(nm);
}
