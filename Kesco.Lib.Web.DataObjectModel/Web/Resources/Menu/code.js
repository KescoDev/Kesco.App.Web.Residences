function menu_display(menu){
   //whichDiv=event.srcElement;
   menu.style.leftPos+=10;
   menu.style.posLeft=event.clientX;
   menu.style.posTop=event.clientY;
   menu.style.display="";
   menu.setCapture();
}

function menu_onmouseover(itemClientID)
{
	var div=document.all(itemClientID+'_divItems');
	div.style.display='block';
}

function menu_onmouseout(item)
{
}







function menu_reinit(id)
{
	var menu=document.all(id);
	
	
	
	menu.onactivate=menu_onactivate;
	menu.onkeydown=menu_onkeydown;
	
	//menu.items
	
	//menu.items = new Array();
	
	//menu.ondectivate=function(){window.status='menu deactivated';};
}

function menu_onactivate()
{
	

}
function menu_onkeydown()
{
	
}
