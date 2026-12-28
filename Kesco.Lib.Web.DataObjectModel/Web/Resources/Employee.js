var employeeDiv=null;
function employee_onmouseenter(a,id)
{

	if(employeeDiv&&employeeDiv.id==id) return; //здесь можно его двигать за мышкой?
	employee_onmouseout();
	employeeDiv=document.createElement('span');
	employeeDiv.id=id;
	
	employeeDiv.style.position='relative';
	employeeDiv.style.left=-a.offsetWidth;
	employeeDiv.style.top=a.offsetHeight-2;
	
	//employeeDiv.style.left=event.x;
	//employeeDiv.style.top=event.y;
	
	
	a.appendChild(employeeDiv);
	doSrvCmd('FillEmployeeDiv',id);
	//event.cancelBubble=false;

}

function employee_onmouseout()
{
	if(!employeeDiv) return;
	var p;
	for(p=event.toElement;p;p=p.parentElement)
		if(p==employeeDiv){
			event.returnValue=true;
			return true;
		}
		
	p=employeeDiv.parentElement;
	p.removeChild(employeeDiv);
	employeeDiv=null;
}

