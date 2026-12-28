using System;
using System.IO;
using System.Web.UI;

namespace Kesco.Lib.Web.DataObjectModel.Web.V4.GridPosition
{
	public delegate void SaveDelegate(object sender,EventArgs args);
	public delegate void ChangeDelegate(object sender,EventArgs args);
	public delegate void DeleteDelegate(object sender,EventArgs args);

	/// <summary>
	/// Базовый класс для рендеринга таблицы позиций документа
	/// </summary>	
	public class GridPositionBase
	{
		#region Fields
		System.Web.UI.WebControls.Table _tblPos;
		#endregion 

		#region Delegates
		public SaveDelegate SaveHandler;
		public ChangeDelegate ChangeHandler;
		public DeleteDelegate DeleteHandler;
		#endregion

		#region Properties
		public System.Web.UI.WebControls.Table Table
		{
			get
			{
				if(_tblPos == null)
					_tblPos = new System.Web.UI.WebControls.Table();
				
				return _tblPos;
			}
		}
		#endregion

		#region Constructor
		public GridPositionBase()
		{
		}
		#endregion

		#region Event Save Change Delete
		protected virtual void OnSave()
		{
			if(SaveHandler!=null)
				SaveHandler(this,new EventArgs());
		}
		protected virtual void OnChange()
		{	
			if(ChangeHandler!=null)
				ChangeHandler(this,new EventArgs());
		}
		protected virtual void OnDelete()
		{
			if(DeleteHandler!=null)
				DeleteHandler(this,new EventArgs());
		}
		#endregion

		#region Render table
		public string GetRenderContent()
		{
			StringWriter sw = new StringWriter();
			
			//RenderTable(sw);
			
			return sw.ToString();
		}
		protected void RenderContent(TextWriter w)
		{
			HtmlTextWriter wr = new HtmlTextWriter(w);
			Table tbl = GetTable(0,10);
			
			tbl.RenderControl(wr);			
		}
		protected Table GetTable(int startRow,int countRow)
		{
			System.Web.UI.WebControls.Table tbl = new System.Web.UI.WebControls.Table();
			
			return null;
		}
		#endregion
	}
}
