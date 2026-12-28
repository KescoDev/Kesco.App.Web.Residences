function flag_onclick(nm)
{
	var img = document.all(nm+'Inp');
	var el = getControlElement(nm);
	var flags=parseInt(el.getAttribute('flags'));
	var nv = img.src.indexOf('CheckBoxEnabledChecked.gif')>0?'0':'1';
	if (nv==el.getAttribute('value')) return;

	el.setAttribute('value',nv);

	if(flags&0x1000) doSrvCmdAsync('V3EV_Control',nm,'Changed');
	else
	{
		if(nv=='1') img.src='?_rc=icon&src=CheckBoxEnabledChecked.gif';
		else img.src='?_rc=icon&src=CheckBoxEnabledUnchecked.gif';
	}
}

function flag_onkeypress(nm)
{
	switch(event.keyCode)
	{
		case 13:	// Enter
			frmXml.documentElement.setAttribute('aep','Next');
			doSrvCmdAsync('V3EV_Control', nm, 'Changed');
			break;
	}
}

function checkbox_onclick(clientID,key,img,listenerIndex,onchanged)
{
	var checked = img.src.indexOf('CheckBoxEnabledChecked.gif')>0;

	checked=!checked;

	if(onchanged=='1') doSrvCmd('Listener',listenerIndex,'onchanged',key,clientID,checked?'1':'0');
	else
	{
		if(checked) img.src='?_rc=icon&src=CheckBoxEnabledChecked.gif';
		else img.src='?_rc=icon&src=CheckBoxEnabledUnchecked.gif';
	}
}

function nNotExists_swap( clientID )
{
	var img = document.all( clientID );
	var checked = img.src.indexOf('CheckBoxEnabledChecked.gif')>0;
	if( checked )
	{
		img.src = '?_rc=icon&src=CheckBoxEnabledUnchecked.gif';
		doSrvCmd('SetNumberNotExists',0);
	}
	else
	{
		img.src = '?_rc=icon&src=CheckBoxEnabledChecked.gif';
		doSrvCmd('SetNumberNotExists',1);
		if (document.all('docNumberInp')) document.all('docNumberInp').value='';
	}
}
