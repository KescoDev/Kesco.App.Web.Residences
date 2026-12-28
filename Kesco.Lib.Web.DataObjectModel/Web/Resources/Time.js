function time_onBeforeDeactivate(nm)
{
	var ctrl=document.all(nm+'Inp'); var el=getControlElement(nm);
	
	var x=''+ctrl.value;
	
	var x0 = el.getAttribute('value');
	
	if (x==x0) return;
	
	el.setAttribute('value',x); 
	var flags=parseInt(el.getAttribute('flags'));
	
	if((flags&0x1000)>0)
	{
		
		//frmXml.documentElement.setAttribute('aep','Next');
		
		frmXml.documentElement.setAttribute('aep',event.toElement?event.toElement.id:'');		
		doSrvCmd('V3EV_Control',nm,'Changed',x0,x);
	}


}


function time_onPaste(nm)
{
    var el = event.srcElement;
    var textToPaste = '';
    if (window.clipboardData && window.clipboardData.getData && window.clipboardData.getData("Text"))
	    textToPaste = window.clipboardData.getData("Text");
	
	//опредилим текст до начала выделени€
	var tr2=document.selection.createRange().duplicate();
	tr2.collapse();
	tr2.moveStart('sentence',-1);
	var text1=tr2.text;
	
	//опредилим текст после конца выделени€
	tr2=document.selection.createRange().duplicate();
	tr2.collapse(false);
	tr2.moveEnd('sentence',1);
	var text2=tr2.text;
	
	var rez=text1+textToPaste+text2;
	if (rez.length!=8) 
	{
		alert('Ќедопустимое значение');
		event.returnValue=false;
		return;
	}
	//проверим на допустимость вставки
	var hours=parseInt(rez.substr(0,2),10);
	var minutes=parseInt(rez.substr(3,2),10);
	var seconds=parseInt(rez.substr(6,2),10);

	if(hours>=0 && hours<24 && minutes>=0 && minutes<60 && seconds>=0 && seconds<60)
	{
	}	
	else
	{
		alert('Ќедопустимое значение');
		event.returnValue=false;
	}
}
function time_onKeyDown(nm)
{
    var el=event.srcElement;
	var tr1=document.selection.createRange();

	//опредилим позицию курсора
	var tr2=document.selection.createRange().duplicate();
	tr2.collapse();
	tr2.moveStart("sentence",-1);
	var pos=tr2.text.length;
	//-------------------------

	if((event.keyCode>=48 && event.keyCode<=57) || (event.keyCode>=96 && event.keyCode<=105)  )
	{
		event.returnValue=false;

		//если был выделен текст,то заполним его нул€ми
		if(tr1.text.length>0)
		{
			var tr3=document.selection.createRange().duplicate();
			re=/[1-9]/g;
			tr1.text=tr1.text.replace(re,"0");
			tr1.setEndPoint("EndToStart",tr3);
			tr1.collapse();
			tr1.select();
		}
		//--------------------------------------------
		
		
		tr1.moveEnd("character",1);
		if(tr1.text=="") return;
		if(tr1.text==":") 
		{
			pos++;
			tr1.moveStart("character",1);
			tr1.select();
			tr1.moveEnd("character",1);
		}
		//проверка на допустимость значени€
		var char_input=String.fromCharCode(event.keyCode>57?event.keyCode-48:event.keyCode);

		switch(pos)
		{
			case 0:
				var hours=parseInt(char_input+el.value.substr(1,1),10);
				if (hours>23) return;
				break;
			case 1:
				var hours=parseInt(el.value.substr(0,1)+char_input,10);
				if (hours>23) return;
				break;
			break;

			case 3:
				var minutes=parseInt(char_input+el.value.substr(4,1),10);
				if (minutes>59) return;
				break;
			case 4:
				var minutes=parseInt(el.value.substr(3,1)+char_input,10);
				if (minutes>59) return;
				break;
			break;

			case 6:
				var seconds=parseInt(char_input+el.value.substr(7,1),10);
				if (seconds>59) return;
				break;
			case 7:
				var seconds=parseInt(el.value.substr(6,1)+char_input,10);
				if (seconds>59) return;
				break;
			break;
		}
		
		tr1.text=char_input;
	}
	else if(event.keyCode==8) //backspace
	{
		event.returnValue=false;

		//если был выделен текст,то заполним его нул€ми
		if(tr1.text.length>0)
		{
			var tr3=document.selection.createRange().duplicate();
			re=/[1-9]/g;
			tr1.text=tr1.text.replace(re,"0");
			tr1.setEndPoint("EndToStart",tr3);
			tr1.collapse();
			tr1.select();
			return;
		}

		tr1.moveStart("character",-1);
		if(tr1.text=="") return;
		if(tr1.text==":") 
		{
			tr1.move("character",-1);
			tr1.select();
			tr1.moveEnd("character",1);
		}
		tr1.text='0';
		tr1.move("character",-1);
		tr1.select();
		
	}
	else if(event.keyCode==46) //delete
	{
		event.returnValue=false;

		//если был выделен текст,то заполним его нул€ми
		if(tr1.text.length>0)
		{
			re=/[1-9]/g;
			tr1.text=tr1.text.replace(re,"0");
			tr1.collapse();
			tr1.select();
			return;
		}
		
		tr1.moveEnd("character",1);
		if(tr1.text=="") return;
		if(tr1.text==":") 
		{
			tr1.moveStart("character",1);
			tr1.select();
			tr1.moveEnd("character",1);
		}
		tr1.text='0';
	}
	else if(event.keyCode==38 || event.keyCode==40) //стрелка вверх, вниз
	{
		switch(pos)
		{
			case 0:
			case 1:
			case 2:
				var hours=parseInt(el.value.substr(0,2),10);
				
				if(event.keyCode==38) {if (hours>=23) return; hours++;}
				else {if (hours<=0) return; hours--;}
				
				var tr1=el.createTextRange();
				tr1.collapse();
				tr1.moveEnd("character",2);
				tr1.text=hours>9?hours:('0'+hours);
				break;
			break;

			case 3:
			case 4:
			case 5:
				var minutes=parseInt(el.value.substr(3,2),10);

				if(event.keyCode==38) {if (minutes>=59) return; minutes++;}
				else {if (minutes<=0) return; minutes--;}

				var tr1=el.createTextRange();
				tr1.moveStart("character",3);
				tr1.collapse();
				tr1.moveEnd("character",2);
				tr1.text=minutes>9?minutes:('0'+minutes);
				break;
			break;

			case 6:
			case 7:
			case 8:
				var seconds=parseInt(el.value.substr(6,2),10);

				if(event.keyCode==38) {if (seconds>=59) return; seconds++;}
				else {if (seconds<=0) return; seconds--;}

				var tr1=el.createTextRange();
				tr1.moveStart("character",6);
				tr1.collapse();
				tr1.moveEnd("character",2);
				tr1.text=seconds>9?seconds:('0'+seconds);
				break;
		}
	}
	else if(event.keyCode==32) //пробел нам не нужет
	{
		event.returnValue=false;
	}
	else if(event.keyCode<48){} //—лужебные команды выполн€ем
	else
		event.returnValue=false;


}

function time_refresh(nm)
{
	ctrl_refresh(nm);
	var el=getControlElement(nm);
	
	document.all(nm+'Label').innerHTML=el.getAttribute('value');
	document.all(nm).value=el.getAttribute('value');
}
