function Kesco_GetCookie(name)
{ 
	var bikky = document.cookie;
	var index = bikky.indexOf(name + "=");
	if (index == -1) return null;
	index = bikky.indexOf("=", index) + 1; 
	var endstr = bikky.indexOf(";", index);
	if (endstr == -1) endstr = bikky.length; 
	return unescape(bikky.substring(index, endstr));
}


function Kesco_ClearCookie(currentDomain)
{ 
	document.cookie="DlgRez=0;domain=" + currentDomain + ";path=/";
	document.cookie="RetVal='';domain=" + currentDomain + ";path=/";
	document.cookie="ParentAction=0;domain=" + currentDomain + ";path=/";
}
