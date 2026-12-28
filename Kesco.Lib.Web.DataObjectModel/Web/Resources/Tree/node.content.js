// здесь собрана функциональность переноса узлов дерева
function treenodecontent_ondblclick()
{
	this.node.tree.selectNode(this.node);
	this.node.tree.downedNode=null;
	this.node.tree.draggedNode=null;
}
function treenodecontent_onmousedown()
{
	if(event.button!=1) return;
	this.node.tree.downedNode=this.node;
}
function treenodecontent_onmousemove()
{
	if(this.node.tree.downedNode==this.node){
		this.node.tree.draggedNode=this.node.tree.downedNode;
		this.node.tree.downedNode=null;
		event.srcElement.dragDrop();
	}
}
function treenodecontent_onmouseup()
{
	this.node.tree.downedNode=null;
	this.node.tree.draggedNode=null;
}
function treenodecontent_ondragstart()
{
	event.dataTransfer.setData('Text',this.node.id);
	event.dataTransfer.effectAllowed='move';
	
	//this.node.tree.status.innerHTML='DS'+this.node.id+' ';
}
function treenodecontent_ondragenter()
{
	if (event.dataTransfer.effectAllowed!='uninitialized')
		event.returnValue = false; 

}
function treenodecontent_ondragover()
{
	//this.node.tree.status.innerHTML='DO'+this.node.id+' ';||!this.node.tree.draggedNode
	if(event.dataTransfer.effectAllowed!='uninitialized')
		event.returnValue=false;
}
function treenodecontent_ondrop()
{
	if(this.node.tree.draggedNode!=this.node)
		doSrvCmd('Listener',
				this.node.tree.listenerIndex,
				'move',
				this.node.tree.draggedNode.nodeKey,
				this.node.nodeKey,
				event&&event.ctrlKey?'1':'0');
	
	this.node.tree.draggedNode=null;
}