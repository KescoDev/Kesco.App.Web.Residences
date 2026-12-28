function editor_filter(d) //передаем сюда объект document
{
var el;
var re = /^on\w+$/ig;
var reImgSrc = /\w+(\.\w+){0,}(\?.*)|$/ig
var r;

for(var i=d.all.length-1;i>=0;i--){
	el=d.all(i);
	switch(el.tagName){
		case 'SCRIPT':
		case 'IFRAME':
		case 'FRAME':
		case 'LINK':
		case 'OBJECT':
		case 'IMG': //если ссылка наша не убираем (если чужая можем сохранить на сервере как статику и подменить url)
					if(r=reImgSrc.exec(el.src))el.src=r[0];
					else el.src='';
					el.dynsrc='';
					el.lowsrc='';
					break; 
				
						
		case 'A':	
					el.href='#';	//убираем ссылку
		default:
			if(el.attributes)
			for(var j=el.attributes.length-1;j>=0;j--) //долгий скрипт !!!!
				if(re.test(el.attributes[j].name))
					el.removeAttribute(el.attributes[j].name);
			
			  break;
	}
}

return d.body.innerHTML;
}