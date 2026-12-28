using System;
using System.IO;
using System.Web.UI.WebControls;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Deliveries
{
	/// <summary>
	/// Summary description for CellContainer.
	/// </summary>
	public class CellContainer
	{
		#region Fields
		Panel _panelRoot;
		bool  _isWrapPanel = false;
		#endregion

		#region Properties
		public Panel RootPanel
		{
			get
			{
				return _panelRoot;
			}
		}
		public bool IsWrapPanel
		{
			get{return _isWrapPanel;}
			set{_isWrapPanel = true;}
		}
		#endregion

		#region Contructors
		public CellContainer()
		{
			_panelRoot = new Panel();
			_panelRoot.Style.Add("float","none");
		}
		public CellContainer(string header) : this()
		{			
			Label lbl = new Label();
			lbl.Text = header;
			
			AddCell(lbl);
		}
		#endregion

		#region Public methods
		public Panel AddCell(params WebControl[] controls)
		{	
			Panel p = null;

			foreach(WebControl ctrl in controls)
			{
				if(IsWrapPanel)
				{
					p = NewPanel(ctrl);
					RootPanel.Controls.Add(p);
				}
				else
				{
					RootPanel.Controls.Add(ctrl);
				}
			}
			return p==null ? RootPanel : p;
		}
		public void RenderOutput(TextWriter w)
		{
			System.Web.UI.HtmlTextWriter wh = new System.Web.UI.HtmlTextWriter(w);
			RootPanel.RenderControl(wh);
		}
		#endregion

		#region Private methods
		private Panel NewPanel(System.Web.UI.WebControls.WebControl control)
		{
			Panel p = new Panel();
			p.Controls.Add(control);
			
			return p;
		}
		#endregion
	}
}
