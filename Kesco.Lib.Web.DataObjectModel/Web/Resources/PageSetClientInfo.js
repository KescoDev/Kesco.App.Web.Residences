function setClientInfo()
{
	var el=frmXml.selectSingleNode('Form/ClientInfo');
	if (el==null) frmXml.documentElement.appendChild(el=frmXml.createElement('ClientInfo'));

	el.setAttribute('rect',window.screenLeft+','+window.screenTop+','+window.dialogWidth+','+window.dialogHeight);

	if (event)
	{
		el.setAttribute('event_altKey',event.altKey);
		el.setAttribute('event_altLeft',event.altLeft);
		el.setAttribute('event_ctrlKey',event.ctrlKey);
		el.setAttribute('event_ctrlLeft',event.ctrlLeft);
		el.setAttribute('event_shiftKey',event.shiftKey);
		el.setAttribute('event_shiftLeft',event.shiftLeft);
	}
}
