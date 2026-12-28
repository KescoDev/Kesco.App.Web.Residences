var v3DateCheckStatus = 0;

function v3_date2str(d)
{
	return (d.getFullYear()*100 + d.getMonth()+1)*100 + d.getDate();
}

function v3_str2date(s)
{
	var arr = /^(\d\d\d\d)(\d\d)(\d\d)/.exec(s);
	if (arr!=null&&arr.length==4) return new Date(arr[1],arr[2]-1,arr[3]);
	return new Date();
}

function date_onkeydown(nm)
{
	var ctrl=document.all(nm+'Inp'); var el=getControlElement(nm);
	var newVal = '';

	switch(event.keyCode)
	{
		case 13:
			event.keyCode=9;
			break;
		case 38: //UP
			if (newVal==el.getAttribute('value'))
				if (ctrl.value!='')
				{
					newVal=v3_date2str(v3ParseDate(ctrl.value));
					doSrvCmd('ButtonUP',nm,ctrl.value);
				}
			break;
		case 40: //down
			if (newVal==el.getAttribute('value'))
				if (ctrl.value!='')
				{
						newVal=v3_date2str(v3ParseDate(ctrl.value));
						doSrvCmd('ButtonDOWN',nm,ctrl.value);
				}
			break;
	}
}

function dateNext(nm, back)
{
	var ctrl=document.all(nm+'Inp');
	var el=getControlElement(nm);

	var d=v3ParseDate(ctrl.value);
	if (back)
		d.setDate(d.getDate()-1);
	else
		d.setDate(d.getDate()+1);

	var x0=el.getAttribute('value');

	ctrl.value = v3DateToString(d);
	el.setAttribute('value',v3_date2str(d));

	var flags=parseInt(el.getAttribute('flags'));
	if((flags&0x1000)>0)
		doSrvCmd('V3EV_Control',nm,'Changed',x0,el.getAttribute('value'));
}


function date_onBeforeDeactivate(nm)
{
	var ctrl=document.all(nm+'Inp');
	var el=getControlElement(nm);

	if (event.toElement!=null)
		if(event.toElement.id==nm+'Inp'||event.toElement.id==nm+'Btn') return;

	if (ctrl.value==el.getAttribute('value')) return;

	var flags=parseInt(el.getAttribute('flags'));

	var d=v3ParseDate(ctrl.value);
	var newVal;

	switch (v3DateCheckStatus)
	{
		case 0:
			ctrl.value='';
			newVal='';
			break;
		case 1:
			ctrl.value=v3DateToString(d);
			newVal=v3_date2str(d);
			break;
		default:
			event.returnValue=false;
			return false;
	}

	if (newVal==el.getAttribute('value')) return;

	var x0=el.getAttribute('value');
	el.setAttribute('value',newVal);
	if((flags&0x1000)>0)
	{
		frmXml.documentElement.setAttribute('aep',event.toElement?event.toElement.id:'');
		doSrvCmd('V3EV_Control',nm,'Changed',x0,el.getAttribute('value'));
	}
}

function v3ParseDate(str)
{
	var A=new Array(0,0,0);
	var j=0;

	str=str.replace(RegExp('[^0-9]{1,}','ig'),' ');
	str=str.replace(RegExp('^[ ]|[ ]$','ig'),'');
	if (str.length==0) {v3DateCheckStatus=0; return null;}

	var arr=str.split(' ');

	for(var i=0;(j<3)&&(i<arr.length);i++)
	{
		if (j==2)
		{
			A[j]=parseFloat(arr[i].substr(0,4));
			if (A[j]!=0) j++;
		}

		switch (arr[i].length)
		{
			case 1:
			case 2:
				A[j]=parseFloat(arr[i]);
				if (A[j]!=0) j++;
				break;
			case 3:
				arr[i]='0'+arr[i];
			case 4:
				A[j]=parseFloat(arr[i].substr(0,2));
				if (A[j]!=0) j++;
				A[j]=parseFloat(arr[i].substr(2));
				if (A[j]!=0) j++;
				break;
			case 5:
				arr[i]='0'+arr[i];
			case 6:
			case 8:
				A[j]=parseFloat(arr[i].substr(0,2));
				if (A[j]!=0) j++;
				A[j]=parseFloat(arr[i].substr(2,2));
				if (A[j]!=0) j++;
				A[j]=parseFloat(arr[i].substr(4));
				if (A[j]!=0) j++;
				break;
		}
	}
	var d = new Date();
	if (A[0]==0) A[0]=d.getDate();
	if (A[1]==0) A[1]=d.getMonth()+1;
	if (A[2]==0) A[2]=d.getFullYear();

	if (A[2]<100) A[2]=(A[2]>50)?1900+A[2]:2000+A[2];
	if ((A[2]<1900)||(A[2]>2078))
	{
		v3DateCheckStatus=-1;
		alert('Дата указана некорректно. Проверьте год.');
		return null;
	}
	if (A[1]>12)
	{
		v3DateCheckStatus=-1;
		alert('Дата указана некорректно. Проверьте месяц.');
		return null;
	}
	d=new Date(A[2], A[1]-1, A[0]);
	if (A[0]!=d.getDate())
	{
		v3DateCheckStatus=-1;
		alert('Дата указана некорректно. Проверьте день.');
		return null;
	}

	v3DateCheckStatus=1;
	return new Date(A[2], A[1]-1, A[0]);
}

function v3DateToString(d)
{
	if (d==null) return '';

	var dd=d.getDate();
	var MM=d.getMonth()+1;
	var yyyy=d.getFullYear();
	dd=(dd<10)?'0'+dd:''+dd;
	MM=(MM<10)?'0'+MM:''+MM;
	return dd+'.'+MM+'.'+yyyy;
}


rusWeekDays=[6,0,1,2,3,4,5];
daysInMonth=[31,28,31,30,31,30,31,31,30,31,30,31];
monthNames=['Январь','Февраль','Март','Апрель','Май','Июнь',
			'Июль','Август','Сентябрь','Октябрь','Ноябрь','Декабрь'];

// Returns the number of days in the month in a given year (January=0)
function getDaysInMonth(month,year){
	if ((month==1)&&(year%4==0)&&((year%100!=0)||(year%400==0))){
		return 29;
	}else{
		return daysInMonth[month];
	}
}

function v3_date_renderCalendar(y,m,nm)
{
	var el=getControlElement(nm);

	var cur = v3_str2date(el.getAttribute('value'));

	//var m = dt.getMonth();
	//var y = dt.getFullYear();
	var f = rusWeekDays[new Date(y,m,1).getDay()]; // first day of month;

	var s='';
	s+='<div id="mainDiv" style="background-color:white;padding:2px;"><table cellspacing="0" cellpadding="0" border="0" height="100%" style="background-color:white;"><tr><td valign="top"><table cellspacing="0" cellpadding="0" border="0">';
	//dt=new Date(y,m,1-f);

	//dt--;
	//alert(dt);
	//&&rusWeekDays[dt.getDay()]==6
	var color='';
	s+='<tr>';

	var y0 = y;
	var y1 = y;
	var m0 = m-1;
	var m1 = m+1;
	if(m0<0) {y0--;m0=11;}
	if(m1>11) {y1++;m1=0;}

	s+='<td style="cursor:default;padding-left:3pt;padding-right:3pt;padding-top:1pt;padding-bottom:1pt;font-family:Arial;font-size:8pt;" popup_cmd="v3_date_showCalendar(\''+nm+'\','+y0+','+m0+');" ><<</td>';
	s+='<td colspan="3" align="center" style="padding-left:3pt;padding-right:3pt;padding-top:1pt;padding-bottom:1pt;font-family:Arial;font-size:8pt;" >'+monthNames[m]+'</td>';
	s+='<td colspan="2" align="center" style="padding-left:3pt;padding-right:3pt;padding-top:1pt;padding-bottom:1pt;font-family:Arial;font-size:8pt;" >'+y+'</td>';
	s+='<td style="cursor:default;padding-left:3pt;padding-right:3pt;padding-top:1pt;padding-bottom:1pt;font-family:Arial;font-size:8pt;" popup_cmd="v3_date_showCalendar(\''+nm+'\','+y1+','+m1+');" >>></td>';
	s+='</tr>'

	s+='<tr>';
	s+='<td style="padding-left:3pt;padding-right:3pt;padding-top:1pt;padding-bottom:1pt;font-family:Arial;font-size:8pt;color:gray;">пн</td>';
	s+='<td style="padding-left:3pt;padding-right:3pt;padding-top:1pt;padding-bottom:1pt;font-family:Arial;font-size:8pt;color:gray;">вт</td>';
	s+='<td style="padding-left:3pt;padding-right:3pt;padding-top:1pt;padding-bottom:1pt;font-family:Arial;font-size:8pt;color:gray;">ср</td>';
	s+='<td style="padding-left:3pt;padding-right:3pt;padding-top:1pt;padding-bottom:1pt;font-family:Arial;font-size:8pt;color:gray;">чт</td>';
	s+='<td style="padding-left:3pt;padding-right:3pt;padding-top:1pt;padding-bottom:1pt;font-family:Arial;font-size:8pt;color:gray;">пт</td>';
	s+='<td style="padding-left:3pt;padding-right:3pt;padding-top:1pt;padding-bottom:1pt;font-family:Arial;font-size:8pt;color:pink;">сб</td>';
	s+='<td style="padding-left:3pt;padding-right:3pt;padding-top:1pt;padding-bottom:1pt;font-family:Arial;font-size:8pt;color:pink;">вс</td>';
	s+='</tr>'

	s+='<tr>';
	for (var dt = new Date(Date.UTC(y, m, 1 - f)); !((dt.getUTCFullYear() > y || (dt.getUTCMonth() > m && dt.getUTCFullYear() == y)) && rusWeekDays[dt.getUTCDay()] == 0); dt.setUTCDate(dt.getUTCDate() + 1))
	{
		if(dt.getMonth() == m)
			if (rusWeekDays[dt.getDay()] == 5 || rusWeekDays[dt.getDay()]==6) color='red';
			else color='black';
		else
			if (rusWeekDays[dt.getDay()]==5 || rusWeekDays[dt.getDay()]==6) color='pink';
			else color='gray';

		s+='<td align="center" style="cursor:default;padding-left:3pt;padding-right:3pt;padding-top:1pt;padding-bottom:1pt;font-family:Arial;font-size:8pt;color:'+color+';';

		if(v3_date2str(dt)==v3_date2str(cur))  s+='border:1px solid black;';
		s+='" popup_cmd="v3_date_setformpopup(\''+nm+'\',\''+v3_date2str(dt)+'\');">'+dt.getDate()+'</td>';
		if (rusWeekDays[dt.getDay()] == 6) s += '</tr><tr>';
	}
	s+='</tr>';
	s+='<tr><td colspan="7" align="center" style="cursor:default;padding-left:3pt;padding-right:3pt;padding-top:1pt;padding-bottom:1pt;font-family:Arial;font-size:8pt;" popup_cmd="v3_date_setformpopup(\''+nm+'\',v3_date2str(new Date()));">сегодня</td></tr>';

	s+='</table></td></tr></table></div>';
	return s;
}

function v3_date_showCalendar0(nm)
{
	var el=getControlElement(nm);
	var cur = v3_str2date(el.getAttribute('value'));
	v3_date_showCalendar(nm,cur.getFullYear(),cur.getMonth());
}

function v3_date_showCalendar(nm, y, m)
{
	var cnt = document.all(nm+'Inp');
	document.popup_init(v3_date_renderCalendar(y,m,nm));
	document.popup.show(0, cnt.offsetHeight-2, 148, 154,cnt);
}

function v3_date_setformpopup(nm,newVal)
{
	document.popup.hide();
	var ctrl=document.all(nm+'Inp');
	var el=getControlElement(nm);
	var flags=parseInt(el.getAttribute('flags'));

	if (newVal==el.getAttribute('value')) return;
	var x0=el.getAttribute('value');
	el.setAttribute('value',newVal);
	if((flags&0x1000)>0) doSrvCmd('V3EV_Control',nm,'Changed',x0,el.getAttribute('value'));
	else ctrl.value=newVal.length==0?'':v3DateToString(v3_str2date(newVal));
}