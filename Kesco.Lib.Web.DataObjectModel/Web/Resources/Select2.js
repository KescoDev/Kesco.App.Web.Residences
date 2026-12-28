/*
Клиентский скрипт для контрола Select



*/

function x_select_initialize(tbl)
{
	//кнопка
	tbl.btn=tbl.all('55197d6f-8ced-45cd-abac-44fe788c8ced');
	tbl.btn.tbl=tbl;
	tbl.btn.onclick=function(){this.tbl.doDropDown();}
	
	//поле
	tbl.div=tbl.all('152cb56c-274d-43b0-85a3-4dfa04150633');
	tbl.div.tbl=tbl;
	tbl.div.onkeydown=x_select_div_onkeydown;
	
	//
	
	
	
	//td с выпадающим списком
	tbl.dd=tbl.all('66d7a160-ffd8-4963-aa31-cd637d6f812a');
	tbl.dd.tbl = tbl;
	
	
	
	tbl.ondeactivate=x_select_ondeactivate;
	tbl.doDropDown=x_select_doDropDown;
	
	
	tbl.initialized=true;
}

function x_select_onactivate(tbl)
{
	if(!tbl.initialized) x_select_initialize(tbl);
	tbl.style.borderColor='blue';
	
	
}
function x_select_ondeactivate()
{
	var p=document.activeElement;
	while(p){
		if(p==this) return;
		p=p.parentElement;
	}
	
	this.style.borderColor='gray';
	
	this.dd.innerHTML='';
}



function x_select_doDropDown()
{
	doSrvCmd(this.sid,'DropDown',this.arg0,this.div.innerHTML,this.arg2,this.arg3,this.arg4);
	
}

function x_select_div_onkeydown()
{
	
}

