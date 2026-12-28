using System;
using System.Collections;
using W=System.Web.UI;

namespace Kesco.Lib.Web.DataObjectModel.Web.Controls
{
	/// <summary>
	/// Summary description for List.
	/// </summary>
	public class List:Control
	{
		
		IEnumerable dataSource;
		public IEnumerable DataSource
		{
			get{return dataSource;}
			set{dataSource=value;}
		}

		protected virtual void Tune(W.HtmlTextWriter w, GridRenderStage stage)
		{
			//Tune(w,stage,this);
		}
		protected override void RenderChildren(W.HtmlTextWriter w)
		{
			int i=0;

			foreach(object di in dataSource)
			{
				if(i%2==0)	Tune(w,GridRenderStage.Item);
				else Tune(w,GridRenderStage.AlternateItem);
				RednerItem(w,di,i);
				i++;
			}
		}
		protected virtual void RednerItem(W.HtmlTextWriter w, object item, int index)
		{
			OnItemPreRender(new ItemPreRenderEventArgs(item,index));
			base.RenderChildren(w);
		}

		
		public event ItemPreRenderEventHandler ItemPreRender;

		public void OnItemPreRender(ItemPreRenderEventArgs e)
		{
			if(ItemPreRender!=null) ItemPreRender(this,e);
		}

		public List()
		{
			TagName="div";
		}
	}
}
