
var commandId = 0;	
var el=null;
var elC;
var elV;
var elD;
function assignELs()
{
	elV=frmXml.selectSingleNode('Form/View');
	elD=frmXml.selectSingleNode('Form/Data');
	elC=frmXml.selectSingleNode('Form/Command[@id="'+commandId+'"]');
}
assignELs();

function getControlElement(nm){return frmXml.selectSingleNode('Form/Ctrl[@id="'+nm+'"]');}
function getJSArg(i){var ssn = frmXml.selectSingleNode('Form/Arg[@id="'+i+'"]'); return (ssn==null ? "": ssn.text);} 


var http = null;

function prepareRequest(cmd,args)
{
	if (document.body) document.body.style.cursor = 'wait';
	commandId++;

	var list=frmXml.selectNodes('//Command');
	for(var i=list.length-1;i>=0;i--) list[i].parentNode.removeChild(list[i]);
	list=frmXml.selectNodes('Form/Arg');
	for(var i=list.length-1;i>=0;i--) list[i].parentNode.removeChild(list[i]);

	el = frmXml.documentElement;

	if (args.length>0) //добавляем серверную команду с произвольным числом параметров
	{
		frmXml.documentElement.appendChild(el=frmXml.createElement('Command'));

		el.setAttribute('name',cmd);
		el.setAttribute('id',commandId);
		for(var i=1;i<args.length;i++) el.setAttribute('arg'+(i-1),args[i]);
	}
	setClientInfo();
	frmXml.documentElement.setAttribute('aec',document.activeElement==null?'':document.activeElement.id);
}

function processResponse()
{
	if(http.status!=200)
	{
		alert('Сервер вернул:\n'+http.status+' '+http.statusText);
		return;
	}

	if(!frmXml.loadXML(http.responseText))
	{
		alert('Ошибка протокола взаимодействия с сервером.\nСервер вернул некорректный XML.');
		window.opener=this;
		window.close();
	};

	http=null;
	assignELs();
	try {
		el=frmXml.selectSingleNode('//Command[@id="'+commandId+'"]');
		if (elC != null && elC.getAttribute('script') != null) window.execScript(elC.getAttribute('script'));


			var script = frmXml.documentElement.getAttribute('script');
			if (script)
				try {
					window.execScript(script);
				} catch (e) {
					/*alert(script + '\n\n' + getJSArg(0) + '\n\n' + e.description + '\n' + e.message + '\n' + e.name + '\n' + e.number);*/
					doSrvCmdAsync('RegisterScriptException', "" + (e.description || e), "" + script);
					return;
				}
	} catch (e) { }
	//if(document.all('trc'))document.all('trc').innerHTML=frmXml.documentElement.getAttribute('trc');
	window.setTimeout(function(){
		try{
			document.all(frmXml.documentElement.getAttribute('aec')).focus();
		}catch(e){}
	},0);
	
	if (document.body)	document.body.style.cursor = 'default';
}

function getHTTPObject()
{
	var xmlhttp;
	try { xmlhttp = new ActiveXObject("Msxml2.XMLHTTP"); }
	catch (e) { try { xmlhttp = new ActiveXObject("Microsoft.XMLHTTP"); }
		catch (e) { try { xmlhttp = new XMLHttpRequest(); }
			catch (e) { xmlhttp = null; }
		}
	}
	return xmlhttp;
}

function doSrvCmd(cmd,arg)
{
	if(http!=null){window.status='doSrvCmd processing'; return;}
	prepareRequest(cmd,arguments);
	http = getHTTPObject();
	http.open('POST', httpUrl, false);
	http.send(frmXml.xml);
	processResponse();
}
function doSrvCmdAsync(cmd,arg)
{
	if(http!=null){window.status='doSrvCmd processing'; return;}
	prepareRequest(cmd,arguments);
	http = getHTTPObject();
	http.open('POST', httpUrl, true);
	http.onreadystatechange = function(){if(http.readyState==4)processResponse();}
	http.send(frmXml.xml);
}
