function setCookie(name, value)
{
	document.cookie = name + "=" + escape(value) + ";";
}

function getCookie(name) 
{
	var prefix = name + "="
	var cookieStartIndex = document.cookie.indexOf(prefix)
	if (cookieStartIndex == -1)
			return null
	var cookieEndIndex = document.cookie.indexOf(";", cookieStartIndex + prefix.length)
	if (cookieEndIndex == -1)
			cookieEndIndex = document.cookie.length
	return unescape(document.cookie.substring(cookieStartIndex + prefix.length, cookieEndIndex))
}

function tree_reinit(nm)
{
	var tree= document.all(nm);
	var el=getControlElement(tree.id);
	if(tree.el==el) return;
	
	tree.el=el;
	tree.status=document.all(tree.id+'$status');
	
	//tree.onkeydown = tree_onkeydown;
	document.onkeydown = tree_onkeydown;
	//tree.oncontextmenu = tree_oncontextmenu;

	tree.exploreDOM = tree_ExploreDOM;
	tree.setCurrentNode = tree_setCurrentNode;
	tree.expandNode = tree_expandNode;
	tree.collapseNode = tree_collapseNode;
	tree.selectNode = tree_selectNode;
	
	tree.currentNode=null;		//текущий узел (для навигации)
	tree.currentNodeID=tree.el.getAttribute('current');	//используется только при инициализации дерева
	
	tree.downedNode=null;		//узел, на который нажали мышкой, но ещё не потащили
	tree.draggedNode=null;		//узел, который начали перетаскивать
	
	tree.firstNode=null;		//первый корневой узел
	tree.lastNode=null;			//последний корневой узел 

	var nodes=document.all(tree.id+'$nodes').childNodes;

	var contextMenuID=document.all(tree.id+'$nodes').contextMenu;
	tree.contextMenu = contextMenuID?document.all(contextMenuID):null;
	
	var prev=null;
	var current=null;
	
	
	for(var i=0;i<nodes.length;i++)
	{
		if(tree.firstNode==null) tree.firstNode=nodes[i];
		current=nodes[i];
		if(prev) prev.next=current;
		current.prev = prev;
		current.parent = null;
		
		tree.exploreDOM(current);
		
		prev=current;
	}
	tree.lastNode=current;
}

function tree_ExploreDOM(node)
{

	node.expanded = document.all(node.id+'$nodes').expanded=='1';
	node.tree=this;
	node.onmouseover = treenode_onmouseover;
	node.onmouseout = treenode_onmouseout;
	
	try{
		node.content = document.all(node.id+'$content');
		node.content.node=node;
		node.content.style.cursor='default';
		//node.content.ondblclick = treenodecontent_ondblclick;
		node.content.onclick = treenodecontent_ondblclick;
		if(this.allowMoving=='1'){
			node.content.onmousedown = treenodecontent_onmousedown;
			node.content.onmousemove = treenodecontent_onmousemove;
			node.content.onmouseup = treenodecontent_onmouseup;
			node.content.ondragstart = treenodecontent_ondragstart;
			node.content.ondragover = treenodecontent_ondragover;
			node.content.ondragenter = treenodecontent_ondragenter;
			node.content.ondrop = treenodecontent_ondrop;
		}
		
		
		
		
		if(node.id==this.currentNodeID) this.setCurrentNode(node);
		node.firstNode=null;
		
		var nodes=document.all(node.id+'$nodes').childNodes;
		var prev=null;
		var current=null;
		
		for(var i=0;i<nodes.length;i++)
		{
			if(node.firstNode==null) node.firstNode=nodes[i];
			current=nodes[i];
			if(prev) prev.next=current;
			current.prev = prev;
			current.parent = node;
			this.exploreDOM(current);
			
			prev=current;
		}
		node.lastNode=current;
	}
	catch(e){}
}


function tree_onkeydown()
{
	var treeObj = document.all('resourceTree');
	if (!treeObj)
	{
		return;
	}
	var node = treeObj.currentNode;
	var n;
	switch(event.keyCode)
	{
		case 40: //down
			//если есть правый брат, переходим не него
			//если раскрыт и есть потомки, переходим на первого потомка
			event.returnValue=false;
			event.cancelBubble=true;
			if(!node) {treeObj.setCurrentNode(treeObj.firstNode); break;}
			else if(node.expanded&&node.firstNode) treeObj.setCurrentNode(node.firstNode);
			else{
				n=node;
				while(n){
					if(n.next){
						treeObj.setCurrentNode(n.next);
						break;
					}
					n=n.parent;
				}
			}
			break;
		
		case 38://up
			//если есть левый брат, переходим на него
			//если он закрыт
			event.returnValue=false;
			event.cancelBubble=true;
			
			if(!node) {treeObj.setCurrentNode(treeObj.lastNode); break;}
			n=node.prev;
			if(n)
			{
				while(n.lastNode) n=n.lastNode;
				treeObj.setCurrentNode(n);
			}
			else if (node.parent) treeObj.setCurrentNode(node.parent);
			
			break;
		
		case 39://right
			if(!node) break;
			else if(!node.expanded) treeObj.expandNode(node);
			else if(node.firstNode) treeObj.setCurrentNode(node.firstNode);
			event.returnValue=false;
			break;
		
		case 37://left
			//если раскрыт, закрываем
			//если закрыт и есть родитель, переходим на родителя
			if(!node) break;
			else if(node.expanded) treeObj.collapseNode(node);
			else if(node.parent) treeObj.setCurrentNode(node.parent);
			event.returnValue=false;
			break;

	
		
		
		//case 8: break;// del 
		//если есть родитель, переходим на родителя
		
		case 32: //blank
		case 13: //enter
		
			if(node) treeObj.selectNode(node);
			break; 
			//select | unselect
	
	}
	
}

function tree_oncontextmenu()
{
	event.returnValue=false;
	if(this.contextMenu&&this.currentNode)
	{
		
		var menu = document.createElement('div');
		this.currentNode.appendChild(menu);
		this.currentNode.menu=menu;
		
		menu.style.position='absolute';
		//menu.style.leftPos+=10;
		menu.style.posLeft=this.offsetTop+event.clientX;
        menu.style.posTop=this.offsetLeft+event.clientY;
        menu.innerHTML='123<br>456<br>789';
        menu.setCapture();
		
		//this.contextMenu.arg=this.currentNode.nodeKey;
		//menu_display(this.contextMenu);
	}
}



function tree_setCurrentNode(node)
{

	if(node)
	{
		node.content.className = 'current';
		
		//var t = node.content.offsetTop;
		//var b = node.content.offsetHeight+node.content.offsetTop;
		
		// //var vt=0;for(p=this;p;p.parentElement)if(p.scrollTop)vt+=p.scrollTop;
		// //var vb=vt+this.clientHeight;
		
		//var vt=this.scrollTop;
		//var vb=vt+this.clientHeight;
		
		//if(b>vb) this.scrollTop=this.scrollTop+b-vb;
		//if(t<vt) this.scrollTop=this.scrollTop-(vt-t);
	}
	if(this.currentNode)this.currentNode.content.className='';
	this.currentNode=node;
	this.el.setAttribute('current',node?node.id:'');
	
	setCookie('scroll', document.body.scrollTop);
}

function tree_expandNode(node)
{
	doSrvCmd('Listener',this.listenerIndex,'expand',node.nodeKey,node.shift); 
}
function tree_collapseNode(node)
{
	doSrvCmd('Listener',this.listenerIndex,'collapse',node.nodeKey,node.shift); 
}
function tree_selectNode(node)
{
	if(node)
	{
		var s =	this.el.getAttribute('selected');
		
		//if(tree.multipleValues=='1')
		//{
		//	if(s.contains(node.nodeKey)) 
		
		if(this.srvNodeSelected=='1')
			doSrvCmd('Listener',this.listenerIndex,'select',node.nodeKey); 
	}
}







function treenode_onmouseover()
{
	this.tree.setCurrentNode(this);
	event.cancelBubble=true;
}
function treenode_onmouseout()
{
	this.tree.setCurrentNode(null)
	event.cancelBubble=true;
}



