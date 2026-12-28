using System;
using System.Collections;
using System.Collections.Specialized;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;

namespace Kesco.Lib.Web.DataObjectModel.Web.V4
{
	
	public class TreeNodeMovedEventArgs:EventArgs
	{
		string whatNodeKey;
		string whereNodeKey;
		bool ctrlPressed;

		public string WhatNodeKey{get{return whatNodeKey;}}
		public string WhereNodeKey{get{return whereNodeKey;}}
		public bool CtrlPressed{get{return ctrlPressed;}}


		public TreeNodeMovedEventArgs(string whatNodeKey, string whereNodeKey, bool ctrlPressed)
		{
			this.whatNodeKey=whatNodeKey;
			this.whereNodeKey=whereNodeKey;
			this.ctrlPressed=ctrlPressed;
		}
	}
	public class TreeNodeEventArgs:EventArgs
	{
		string nodeKey;
	
		public string NodeKey {get{return nodeKey;}}

	
		public TreeNodeEventArgs(string nodeKey)
		{
			this.nodeKey=nodeKey;
		}
	}
	public delegate void TreeNodeMovedEventHandler(object sender, TreeNodeMovedEventArgs e);
	public delegate void TreeNodeEventHandler(object sender, TreeNodeEventArgs e);
	

	/// <summary>
	/// Summary description for Tree.
	/// </summary>
	/// 
	public class Tree:Control,ICliendCommandProcessor
	{
		protected StringCollection nodes = new StringCollection();
		protected StringCollection expanded = new StringCollection();
		protected StringCollection selected = new StringCollection();
		protected Menu contextMenu = null;


		protected TreeNodesFactory nodesFactory;

		protected string currentNodeID="";
		protected int listenerIndex;

		protected V3.Page page = null;
		public new V3.Page Page
		{
			get
			{
				if(page==null) page = (V3.Page)System.Web.HttpContext.Current.Handler;
				return page;
			}
		}
		
		


		public event TreeNodeMovedEventHandler NodeMoved;
		public event TreeNodeEventHandler NodeSelected;

		public StringCollection Nodes {get{return nodes;}}
		public StringCollection Expanded {get{return expanded;}}
		public StringCollection Selected {get{return selected;}}
	
		public TreeNodesFactory NodesFactory{get {return nodesFactory;} set{nodesFactory=value;}}
		
	
		public Menu ContextMenu {get{return contextMenu;} set{contextMenu=value;}}

		protected override void EnsureChildControls()
		{
			base.EnsureChildControls ();
			//if(!Page.listeners.Contains(this)) Page.listeners.Add(this);
		}
		
		protected override void OnInit(EventArgs e)
		{
			base.OnInit (e);
			Page.LoadStateFromXml	+= new EventHandler(Page_LoadFromXml);
			Page.SaveStateToXml		+= new EventHandler(Page_SaveStateToXml);
			Page.BeforeRenderScript	+= new EventHandler(Page_BeforeRenderScript);

			if(!Page.listeners.Contains(this)) 
				listenerIndex = Page.listeners.Add(this);
		}

		private void Page_LoadFromXml(object sender, EventArgs e)
		{
			XmlElement el = (XmlElement)Page.El.SelectSingleNode("Ctrl[@id='"+ClientID+"']");
			if(el == null)
				return;
			
			nodes =  Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(el.GetAttribute("nodes"));
			expanded =  Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(el.GetAttribute("expanded"));
			selected =  Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(el.GetAttribute("selected"));
			currentNodeID = el.GetAttribute("current");
		}

		private void Page_SaveStateToXml(object sender, EventArgs e)
		{
			XmlElement el = (XmlElement)Page.El.SelectSingleNode("Ctrl[@id='"+ClientID+"']");
			if(el == null) 
			{
				el = Page.El.OwnerDocument.CreateElement("Ctrl");
				Page.El.AppendChild(el);
				el.SetAttribute("id", ClientID);
			}
			el.SetAttribute("nodes",  Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(nodes));
			el.SetAttribute("expanded",  Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(expanded));
			el.SetAttribute("selected",  Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(selected));
			el.SetAttribute("current", currentNodeID);
		}
		


		protected void Page_BeforeRenderScript(object sender, EventArgs e)
		{
			Page.JS.Write("tree_reinit('{0}');",ClientID);
		}
		
		protected override void Render(HtmlTextWriter w)
		{
			w.Write("<div id=\"{0}\" ",ClientID);
			w.Write(" listenerIndex=\"{0}\" onselectstart=\"event.returnValue = false;\"",listenerIndex);
			w.Write(" allowMoving=\"{0}\"",NodeMoved!=null?"1":"0");
			w.Write(" srvNodeSelected=\"{0}\"",NodeSelected!=null?"1":"0");
			
			w.Write(" class=\"tree\"");
			w.Write(" style=\"overflow: auto; \"");
			//WIDTH: 400px; HEIGHT: 100%
			w.Write(">");

			RenderChildren(w);
			
			w.Write("</div>");
		}

		protected override void RenderChildren(HtmlTextWriter w)
		{
			w.Write("<span id=\"{0}$nodes\" expanded=\"1\"",ClientID);
			if(contextMenu!=null)
				w.Write(" contextMenu=\"{0}\"", contextMenu.ID);
			w.Write(">");
			RenderNodes(w);
			w.Write("</span>");
		}

		protected void RenderNodes(HtmlTextWriter w)
		{
			foreach(string node in nodes) 
				RenderNode(w,nodesFactory.Create(node), 2); //shift 10
		}

		protected virtual void RenderNode(HtmlTextWriter w, ITreeNode node, int shift)
		{
			if(node==null) 
				return;
			w.Write("\n<span id=\"{0}$N{1}\"", ClientID, node.GetID());	
			w.Write(" nodeKey=\"{0}\"", node.GetID());
			w.Write(" shift=\"{0}\"", shift);
			w.Write(" class=\"node\"");
			
			w.Write(">");

			RenderNodeContent(w, node, shift);
			
			w.Write("</span>");
		}

		protected virtual void RenderNodeContent(HtmlTextWriter w, ITreeNode node, int shift)
		{
			string nodeKey = node.GetID();
			bool isExpanded = expanded.Contains(nodeKey);
			bool isSelected = selected.Contains(nodeKey);
			
			//w.Write("<nobr>");
			string _shift = System.Convert.ToString(shift,2);
			for(int i = 1; i < _shift.Length-1; i++)
				w.Write("<img src=\"?_rc=icon&src=Tree.{0}.gif\" style=\"vertical-align:middle;\"/>", _shift[i]=='1' ? "V" : "N");

			string img = string.Empty;			
			if(!node.HasChildren()) 
				img += "_";
			else if(expanded.Contains(node.GetID()))
				img += "M";
			else
				img += "P";

			if(shift < 4)
				img += "S"; //корневые узлы
			else if((shift&1) > 0) 
				img += "M";
			else 
				img += "L";
	
			img += ".gif";
			w.Write("<img src=\"?_rc=icon&src=Tree.{0}\"", img);
			w.Write(" onclick=\"");
			w.Write("doSrvCmd('Listener','{0}','{1}','{2}','{3}');", 
				new object[]{
								listenerIndex,
								isExpanded ? "collapse" : "expand",
								nodeKey,
								shift});
			w.Write("\"");
			w.Write(">");

			w.Write("<span id=\"{0}$N{1}$content\"", ClientID, nodeKey);
			

			if(isSelected)w.Write(" class=\"selected\"");
			w.Write("\"");
			
			w.Write(">");
			
			node.RenderText(w);
			w.Write("</span>"); //..$I..
			//w.Write("</nobr><br/>");
			w.Write("<br/>");
			w.Write("<span id=\"{0}$N{1}$nodes\" expanded=\"{2}\">",ClientID,nodeKey,isExpanded?"1":"0");
			if(isExpanded)
			{
				IEnumerator it = node.GetEnumerator();
				ITreeNode ch;
				bool last=!it.MoveNext();
				while(!last)
				{
					ch = (ITreeNode)it.Current;
					last = !it.MoveNext();
					RenderNode(w, ch, (shift<<1)+ (last ? 0 : 1));
				}
			}
			w.Write("</span>");
		}

		public virtual void ProcessClientCommand(string name)
		{
			XmlElement el = Page.ElCmd;
			
			switch(name)
			{
				case "expand": 
					expanded.Add(el.GetAttribute("arg2"));
					RefreshNode(el.GetAttribute("arg2"), el.GetAttribute("arg3"));
					break;
				case "collapse": 
					CollapseNode(el.GetAttribute("arg2"));
					RefreshNode(el.GetAttribute("arg2"), el.GetAttribute("arg3"));
					break;
				case "select": 
					OnNodeSelected(new TreeNodeEventArgs(el.GetAttribute("arg2")));
					break;
				case "unselect": 
					UnselectNode(el.GetAttribute("arg2"));
					break;
				case "move":
					OnNodeMoved(new TreeNodeMovedEventArgs(
						el.GetAttribute("arg2"),
						el.GetAttribute("arg3"),
						el.GetAttribute("arg4").Equals("1")
						));
					break;
			}
		}

		void RefreshNodeText(string nodeKey)
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			HtmlTextWriter hw = new HtmlTextWriter(w);
			
			Page.JS.Write("document.all('{0}').innerHTML={1};",ClientID,Page.AddJSArg(w.ToString()));
			foreach(string selectedNodeKey in selected)
				Page.JS.Write("document.all('{0}$N{1}$content').scrollIntoView(false);",ClientID,selectedNodeKey);
		}

		void RefreshNode(string nodeKey, string shift)
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			HtmlTextWriter hw = new HtmlTextWriter(w);
			
			RenderNodeContent(hw, nodesFactory.Create(nodeKey), int.Parse(shift));
			
		
			Page.JS.Write("document.all('{0}$N{1}').innerHTML={2};", ClientID, nodeKey, Page.AddJSArg(w.ToString()));
		}

		public void Refresh()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			HtmlTextWriter hw = new HtmlTextWriter(w);
			
			RenderChildren(hw);
			Page.JS.Write("document.all('{0}').innerHTML={1};", ClientID, Page.AddJSArg(w.ToString()));
		}
	
		public void RefreshNodes()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			HtmlTextWriter hw = new HtmlTextWriter(w);
			
			RenderNodes(hw);
			Page.JS.Write("document.all('{0}$nodes').innerHTML={1};", ClientID, Page.AddJSArg(w.ToString()));
		}


		public void SelectNode(string key)
		{
			while(selected.Count>0)
				UnselectNode(selected[0]);
			
			if(key == null || key.Length == 0) 
				return;
			ITreeNode node = nodesFactory.Create(key);
			node.PopulateParents(expanded);
			selected.Add(key);
			Page.JS.Write("document.all('{0}$N{1}').className='node selected';", ClientID, key);
		}
		public void UnselectNode(string key)
		{
			if(selected.Contains(key))
			{
				selected.Remove(key);
				Page.JS.Write("document.all('{0}$I{1}').className='node';",ClientID,key);
			}
		}
		
		public void CollapseNode(string key)
		{
			if(key == null || key.Length == 0 || !expanded.Contains(key))
				return;
			
			ITreeNode selectedNode = nodesFactory.Create(key);
			StringCollection parents = new StringCollection();
		
			for(int i = selected.Count - 1; i >= 0; i--)
			{
				parents.Clear();
				selectedNode = nodesFactory.Create(selected[i]);
				selectedNode.PopulateParents(parents);
				if(parents.Contains(key))
					selected.RemoveAt(i);
			}
			
			for(int i = expanded.Count - 1; i >= 0; i--)
			{
				parents.Clear();
				selectedNode = nodesFactory.Create(expanded[i]);
				selectedNode.PopulateParents(parents);
				if(parents.Contains(key))
					expanded.RemoveAt(i);
			}

			expanded.Remove(key);
		}

		protected virtual void OnNodeMoved(TreeNodeMovedEventArgs e)
		{
			if(NodeMoved != null)
				NodeMoved(this, e);

			//надо обновить обоих родителей или все дерево
			currentNodeID = ClientID + "$N" + e.WhatNodeKey;
		}
		
		protected virtual void OnNodeSelected(TreeNodeEventArgs e)
		{
			if(NodeSelected != null) 
				NodeSelected(this,e);
			
			currentNodeID = ClientID + "$N" + e.NodeKey;
		}

		public Tree()
		{
		}
	}

	public abstract class TreeNodesFactory
	{
		public abstract ITreeNode Create(string nodeKey);
	}

	public interface ITreeNode:IEnumerable
	{
		bool HasChildren();
		
		string GetID();
		bool IsPersonHaveAccess(string persons, bool isCriteriaAnd);
		void RenderText(HtmlTextWriter w);
		void PopulateParents(StringCollection col);
	}
}
