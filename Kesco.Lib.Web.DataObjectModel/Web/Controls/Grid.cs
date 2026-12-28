using System;
using System.Web.UI;
using System.Collections;

namespace Kesco.Lib.Web.DataObjectModel.Web.Controls
{
	/// <summary>
	/// Summary description for Grid.
	/// </summary>
	public enum GridRenderStage
	{
		Grid,
		Header,
		HeaderCell,
		Item,
		ItemCell,
		AlternateItem,
		AlternateItemCell,
		Footer,
		Cell
	}
	/// <summary>
	/// Summary description for Grid.
	/// </summary>
	
	public class ItemPreRenderEventArgs:EventArgs
	{
		int index;
		object item;
		public int Index{get{return index;}}
		public object Item{get{return item;}}
		public ItemPreRenderEventArgs(object item, int index)
		{
			this.item=item;
			this.index=index;
		}
	}
	public delegate void ItemPreRenderEventHandler(object sender, ItemPreRenderEventArgs e);

	public class Grid:Control
	{
		ArrayList columns = new ArrayList();
		GridRenderStage renderStage;
		IEnumerable dataSource;
	//	object dataItem;
		RenderMethod tuneMethod;

		
		public IEnumerable DataSource
		{
			get{return dataSource;}
			set{dataSource=value;}
		}
	/*	public object DataItem
		{
			get{return dataItem;}
		}*/
		public ArrayList Columns
		{
			get{return columns;}
		}
		
		
		public GridRenderStage RenderStage
		{
			get{return renderStage;}
		}

		public void SetTuneMethod(RenderMethod tuneMethod)
		{
			this.tuneMethod=tuneMethod;
		}

		protected void Tune(HtmlTextWriter w, GridRenderStage stage)
		{
			Tune(w,stage,this);
		}
		protected void Tune(HtmlTextWriter w, GridRenderStage stage, System.Web.UI.Control control)
		{
			renderStage=stage;
			if(tuneMethod!=null) tuneMethod(w,control);
		}
		protected override void RenderChildren(HtmlTextWriter w)
		{
			

			Tune(w,GridRenderStage.Grid);
			w.RenderBeginTag("table");

			
			Tune(w,GridRenderStage.Header);
			w.RenderBeginTag("tr");
			foreach(GridColumn col in columns)
			{
				Tune(w,GridRenderStage.HeaderCell);
				w.RenderBeginTag("td");
				
				if(col.HeaderCell!=null) col.HeaderCell.RenderControl(w);
				else	w.Write(col.Caption);
				w.RenderEndTag();
			}
			w.RenderEndTag();




			int i=0;
			foreach(object di in dataSource)
			{
				
				if(i%2==0)	Tune(w,GridRenderStage.Item);
				else Tune(w,GridRenderStage.AlternateItem);
				OnItemPreRender(new ItemPreRenderEventArgs(di,i));


				w.RenderBeginTag("tr");
				
				foreach(GridColumn col in columns)
				{
					col.Cell.DataBind();
					
					if(i%2==0)	Tune(w,GridRenderStage.ItemCell,col.Cell);
					else Tune(w,GridRenderStage.AlternateItemCell,col.Cell);
					w.RenderBeginTag("td");
					col.Cell.RenderControl(w);
					w.RenderEndTag();
				}


				w.RenderEndTag();
				i++;
			}



			w.RenderEndTag();
		}

		
		public event ItemPreRenderEventHandler ItemPreRender;

		public void OnItemPreRender(ItemPreRenderEventArgs e)
		{
			if(ItemPreRender!=null) ItemPreRender(this,e);
		}
		

		
		public Grid()
		{
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
