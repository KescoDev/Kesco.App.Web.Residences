/*
 * Контрол предоставляет интерфейс управления переходами по страницам
 * 
 */


using System;
using System.Web.UI;
using Kesco.Lib.Web.DataObjectModel.Web.V3;

namespace Kesco.Lib.Web.DataObjectModel.Web.Controls
{
	
	public class Pager:Control,INamingContainer
	{
		
		int pageIndex;
		int pageSize;
		int pagesCount;

		

		V3.Number nPageIndex;
		V3.Number nPageSize;
		ImgButton first;
		ImgButton prev;
		ImgButton next;
		ImgButton last;
		
		static string[] litPages = new string[]{"страницы","страниц","страниц"};
		static string GetLit(string[] arr, int n)
		{
			if(n<5||n>20)
			{
				int r = n % 10;
				if(r==1) return arr[0];
				else if (r<5&&r!=0) return arr[1];
			}
			return arr[2];
		}

		
		
		public event EventHandler PageIndexChanged;
		public event EventHandler PageSizeChanged;

		public int PageIndex{get{return pageIndex;}set{pageIndex=value;}}
		public int PageSize{get{return pageSize;}set{pageSize=value;}}
		public int PagesCount{get{return pagesCount;}set{pagesCount=value;}}


		public void OnPageIndexChanged(EventArgs e)
		{
			if(PageIndexChanged!=null) PageIndexChanged(this,e);
		}
		public void OnPageSizeChanged(EventArgs e)
		{
			if(PageSizeChanged!=null) PageSizeChanged(this,e);
		}
		
		
		protected override void OnInit(EventArgs e)
		{
			base.OnInit (e);

			TagName="div";

			nPageIndex = new V3.Number();
			nPageIndex.ID = ClientID + "_pi";
			Controls.Add(nPageIndex);
			nPageIndex.Width=new System.Web.UI.WebControls.Unit("100%");
			nPageIndex.MinValue="1";
			nPageIndex.V3EV_Changed+=new ChangedEventHandler(nPageIndex_V3EV_Changed);
			page.v3Controls.Add(nPageIndex.ID,nPageIndex);
			

			nPageSize = new V3.Number();
			nPageSize.ID = ClientID + "_ps";
			Controls.Add(nPageSize);
			nPageSize.MinValue="10";
			nPageSize.MaxValue="999";
			nPageSize.Width=new System.Web.UI.WebControls.Unit("100%");
			nPageSize.V3EV_Changed+=new ChangedEventHandler(nPageSize_V3EV_Changed);
			page.v3Controls.Add(nPageSize.ID,nPageSize);
			
			

			first = new ImgButton();
			first.ID="first";
			first.Src="First.gif";
			first.Title="первая страница";
			first.Click+=new EventHandler(button_Click);
			Controls.Add(first);

			prev = new ImgButton();
			prev.ID="prev";
			prev.Src="Prev.gif";
			prev.Title="предыдущая страница";
			prev.Click+=new EventHandler(button_Click);
			Controls.Add(prev);

			next = new ImgButton();
			next.ID="next";
			next.Src="Next.gif";
			next.Title="следующая страница";
			next.Click+=new EventHandler(button_Click);
			Controls.Add(next);
			

			last= new ImgButton();
			last.ID="last";
			last.Src="Last.gif";
			last.Title="последняя страница";
			last.Click+=new EventHandler(button_Click);
			Controls.Add(last);
		}


		public override void DataBind()
		{
			base.DataBind();	//events done, data ready

			first.Disabled=pageIndex==0;
			first.Args[1]="0";
			
			prev.Disabled=pageIndex==0;
			prev.Args[1]=(pageIndex-1).ToString();

			next.Disabled=pageIndex+1>=pagesCount;
			next.Args[1]=(pageIndex+1).ToString();

			last.Disabled=pageIndex+1>=pagesCount;
			last.Args[1]=(pagesCount-1).ToString();
			
			nPageIndex.Value=(pageIndex+1).ToString();
			nPageIndex.ReadOnly=pagesCount<2;
			nPageIndex.MaxValue=pagesCount.ToString();
			nPageSize.Value=pageSize.ToString();
		}

		
		protected override void RenderChildren(HtmlTextWriter w)
		{
			w.Write("<table cellspacing=\"0\" cellpadding=\"0\">");
			w.Write("<tr>");
			w.Write("<td>");
			first.RenderControl(w);
			w.Write("</td>");
			w.Write("<td>");
			prev.RenderControl(w);
			w.Write("</td>");
			w.Write("<td width=\"40px\" align=\"right\">");
			nPageIndex.RenderControl(w);
			w.Write("</td>");
			w.Write("<td>из {0} {1}</td>",pagesCount,GetLit(litPages,pagesCount));
			w.Write("<td>");
			next.RenderControl(w);
			w.Write("</td>");
			w.Write("<td>");
			last.RenderControl(w);
			w.Write("</td>");
			w.Write("<td>записей на странице:</td>");
			w.Write("<td width=\"40px\">");
			nPageSize.RenderControl(w);
			w.Write("</td>");
			w.Write("</tr>");
			w.Write("</table>");
		}

		
		
		
		private void button_Click(object sender, EventArgs e)
		{
			ImgButton b = sender as ImgButton;
			if(b==null) return;
			pageIndex=int.Parse(b.Args[1]);
			OnPageIndexChanged(EventArgs.Empty);
		}

		private void nPageIndex_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			pageIndex=int.Parse(e.NewValue)-1;
			OnPageIndexChanged(EventArgs.Empty);
		}

		private void nPageSize_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			pageSize=int.Parse(e.NewValue);
			OnPageSizeChanged(EventArgs.Empty);
		}

	}
}
