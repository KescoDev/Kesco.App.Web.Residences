using System;
using System.IO;
using System.Web;
using System.Web.UI;

namespace Kesco.Lib.Web.DataObjectModel.Web.V4
{
	public class PagingBar : Control, ICliendCommandProcessor
	{
		#region Constants

		private const string listenerTag = "[LISTENER]";
		private const string lCurrentPageTag = "[L_CURRENT_PAGE]";
		private const string lTotalRows = "[L_TOTAL]";
		private const string lRowsPerPage = "[L_ROWS_PER_PAGE]";
		private const string lFirstPage = "[L_FIRST_PAGE]";
		private const string lPrevPage = "[L_PREV_PAGE]";
		private const string lNextPage = "[L_NEXT_PAGE]";
		private const string lLastPage = "[L_LAST_PAGE]";

		private const string idTag = "[CID]";
		private const string ctrlCurNumbTag = "[C_CURRENT_NUMB]";
		private const string ctrlRowPerPageTag = "[C_ROWS_PER_PAGE_NUMB]";

		#endregion

		#region Private Members

		protected int listenerPos;
		protected V3.Page page = null;

		private V3.Number currentPageCtrl;
		private V3.Number rowsPerPageCtrl;
		private V3.Number maxPages;
		private bool ctrlDisabled = false;

        private System.Resources.ResourceManager resx = new System.Resources.ResourceManager("Kesco.Lib.Web.DataObjectModel.Web.V4.PagingBarCtrl.Resources.ResContainer", System.Reflection.Assembly.GetExecutingAssembly());

		#endregion

		#region Private Methods

		private void SetButtonsDisabledState()
		{
			bool isFirst = (CurrentPageNumber == 1) || ctrlDisabled;
			bool isLast = (CurrentPageNumber == MaxPageNumber) || ctrlDisabled;

			Page.JS.Write(String.Format("document.all('{0}_btnFirst').disabled = {1}; document.all('{0}_btnFirst').className={2};", 
				ID, isFirst.ToString().ToLower(), isFirst ? "'DisabledButton'" : "'NormalButtonStyle'"));

			Page.JS.Write(String.Format("document.all('{0}_btnPrev').disabled = {1}; document.all('{0}_btnPrev').className={2};", 
				ID, isFirst.ToString().ToLower(), isFirst ? "'DisabledButton'" : "'NormalButtonStyle'"));

			Page.JS.Write(String.Format("document.all('{0}_btnLast').disabled = {1}; document.all('{0}_btnLast').className={2};", 
				ID, isLast.ToString().ToLower(),  isLast ? "'DisabledButton'" : "'NormalButtonStyle'"));

			Page.JS.Write(String.Format("document.all('{0}_btnNext').disabled = {1}; document.all('{0}_btnNext').className={2};", 
				ID, isLast.ToString().ToLower(),  isLast ? "'DisabledButton'" : "'NormalButtonStyle'"));

			Page.JS.Write(String.Format("document.all('{0}_btnFirst').src = '{1}';", ID, isFirst ? "/STYLES/PageFirst.gif" : "/STYLES/PageFirstActive.gif"));
			Page.JS.Write(String.Format("document.all('{0}_btnPrev').src = '{1}';", ID, isFirst ? "/STYLES/PagePrev.gif" : "/STYLES/PagePrevActive.gif"));
			Page.JS.Write(String.Format("document.all('{0}_btnNext').src = '{1}';", ID, isLast ? "/STYLES/PageNext.gif" : "/STYLES/PageNextActive.gif"));
			Page.JS.Write(String.Format("document.all('{0}_btnLast').src = '{1}';", ID, isLast ? "/STYLES/PageLast.gif" : "/STYLES/PageLastActive.gif"));
		}

		private void UpdateTotalPagesLabel()
		{			
			Page.JS.Write(String.Format("document.all('{0}_TotalPages').innerHTML = '{1}';", ID, MaxPageNumber));
		}

		private void GoPrevPage()
		{
			CurrentPageNumber--;			
            OnCurrentPageTextChanged(currentPageCtrl, null);
		}

		private void GoNextPage()
		{
			CurrentPageNumber++;
			OnCurrentPageTextChanged(currentPageCtrl, null);
		}

		private void GoFirstPage()
		{			
			CurrentPageNumber = 1;
			OnCurrentPageTextChanged(currentPageCtrl, null);
		}

		private void GoLastPage()
		{
			CurrentPageNumber = MaxPageNumber;
			OnCurrentPageTextChanged(currentPageCtrl, null);
		}

		#endregion

		#region Public

		public new V3.Page Page
		{
			get
			{
				if(page==null) page = (V3.Page)System.Web.HttpContext.Current.Handler;
				return page;
			}
		}

		public int MaxPageNumber
		{
			get
			{
				if (maxPages.ValueInt == 0)
				{
					MaxPageNumber = 1;
				}

				return  maxPages.ValueInt;
			}
			set 
			{ 
				maxPages.ValueInt = value; 
				UpdateTotalPagesLabel();
			}
		}

		public int CurrentPageNumber
		{
			get 
			{ 
				if (currentPageCtrl.ValueInt == 0)
				{
					CurrentPageNumber = 1;
				}

				return  currentPageCtrl.ValueInt; 
			}
			set
			{
				if (value < MaxPageNumber)
				{
					currentPageCtrl.ValueInt = value;
				}
				else
				{					
					currentPageCtrl.ValueInt = MaxPageNumber;
				}
			}
		}

		public int RowsPerPage
		{
			get 
			{ 
				if (rowsPerPageCtrl.ValueInt == 0)
				{
					RowsPerPage = 35;
				}

				return  rowsPerPageCtrl.ValueInt; 
			}
			set
			{
				rowsPerPageCtrl.ValueInt = value;
			}			
		}

		public bool Disabled
		{
			get { return ctrlDisabled; }
		}

		public event EventHandler CurrentPageChanged;
		public event EventHandler RowsPerPageChanged;

		public void SetDisabled(bool disabled)
		{
			ctrlDisabled = disabled;
			SetButtonsDisabledState();

			//currentPageCtrl.Disabled = disabled;
			//rowsPerPageCtrl.Disabled = disabled;
			if (disabled)
			{
				currentPageCtrl.Value = String.Empty;
				rowsPerPageCtrl.Value = String.Empty;
				Page.JS.Write(String.Format("document.all('{0}_TotalPages').innerHTML = '';", ID));
			}
		}

		#endregion

		#region Overrided Methods

		protected override void Render(HtmlTextWriter output)
		{
			System.Reflection.Assembly currentAsm = System.Reflection.Assembly.GetExecutingAssembly();
            StreamReader reader = new StreamReader(currentAsm.GetManifestResourceStream("Kesco.Lib.Web.DataObjectModel.Web.V4.PagingBarCtrl.Resources.PagingBarContent.htm"));
			String sourceContent = reader.ReadToEnd();

			sourceContent = sourceContent.Replace(idTag, ID);
			sourceContent = sourceContent.Replace(lCurrentPageTag, resx.GetString("lCurrentPage"));
			sourceContent = sourceContent.Replace(listenerTag, listenerPos.ToString());
			sourceContent = sourceContent.Replace(lTotalRows, resx.GetString("lOf"));
			sourceContent = sourceContent.Replace(lRowsPerPage, resx.GetString("lRowsPerPage"));

			sourceContent = sourceContent.Replace(lFirstPage, resx.GetString("lFirstPage"));
			sourceContent = sourceContent.Replace(lPrevPage, resx.GetString("lPrevPage"));
			sourceContent = sourceContent.Replace(lNextPage, resx.GetString("lNextPage"));
			sourceContent = sourceContent.Replace(lLastPage, resx.GetString("lLastPage"));

			TextWriter currentPageTextWriter = new StringWriter();
			HtmlTextWriter currentPageWriter = new HtmlTextWriter(currentPageTextWriter);
			currentPageCtrl.Render(currentPageWriter);
			sourceContent = sourceContent.Replace(ctrlCurNumbTag, currentPageTextWriter.ToString());

			TextWriter rowsCountTextWriter = new StringWriter();
			HtmlTextWriter rowsCountWriter = new HtmlTextWriter(rowsCountTextWriter);
			rowsPerPageCtrl.Render(rowsCountWriter);
			sourceContent = sourceContent.Replace(ctrlRowPerPageTag, rowsCountTextWriter.ToString());

			sourceContent = sourceContent.Replace("\n", "").Replace("\r", "").Replace("\t", "");

			output.Write(sourceContent);
		}

		protected override void OnInit(EventArgs e)
		{
			if(!Page.listeners.Contains(this)) Page.listeners.Add(this);
			listenerPos = Page.listeners.IndexOf(this);

			base.OnInit(e);			

			currentPageCtrl = new V3.Number();
			currentPageCtrl.Page = page;
			currentPageCtrl.Width = new System.Web.UI.WebControls.Unit("30");
			currentPageCtrl.ID = "currentPage"+ID;
			Page.v3Controls.Add(currentPageCtrl.ID, currentPageCtrl);

			rowsPerPageCtrl = new V3.Number();
			rowsPerPageCtrl.Page = page;
			rowsPerPageCtrl.Width = new System.Web.UI.WebControls.Unit("30");
			rowsPerPageCtrl.ID = "rowsPerPage"+ID;
			Page.v3Controls.Add(rowsPerPageCtrl.ID, rowsPerPageCtrl);

			maxPages = new V3.Number();
			maxPages.Page = page;
			maxPages.ID = "maxPages"+ID;
			Page.v3Controls.Add(maxPages.ID, maxPages);

			currentPageCtrl.V3EV_Changed += new V3.ChangedEventHandler(OnCurrentPageTextChanged);
			rowsPerPageCtrl.V3EV_Changed += new V3.ChangedEventHandler(OnRowsPerPageTextChanged);
		}

		public void ProcessClientCommand(string name)
		{
			string nextCommand  = ID+"_goNext";
			string prevCommand  = ID+"_goPrev";
			string firstCommand = ID+"_goFirst";
			string lastCommand  = ID+"_goLast";

			if (name.Equals(nextCommand))
			{
				GoNextPage();
			} 
			else if (name.Equals(prevCommand))
			{
				GoPrevPage();
			}
			else if (name.Equals(firstCommand))
			{
				GoFirstPage();
			}
			else if (name.Equals(lastCommand))
			{
				GoLastPage();
			}
		}

		#endregion

		#region Event Handlers

		private void OnCurrentPageTextChanged(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (CurrentPageNumber > MaxPageNumber)
			{
				CurrentPageNumber = MaxPageNumber;
			}

			if (CurrentPageNumber < 1)
			{
				CurrentPageNumber = 1;
			}

			if (CurrentPageChanged != null)
			{
				CurrentPageChanged(sender, e);
			}
			SetButtonsDisabledState();
		}

		private void OnRowsPerPageTextChanged(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (RowsPerPage < 1)
			{
				RowsPerPage = 1;
			}

			if (RowsPerPage > 400)
			{
				RowsPerPage = 400;
			}

			CurrentPageNumber = 1;
			SetButtonsDisabledState();

			if (RowsPerPageChanged != null)
			{
				RowsPerPageChanged(sender, e);
			}
		}

		#endregion
	}
}