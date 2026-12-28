using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using V3=Kesco.Lib.Web.DataObjectModel.Web.V3;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
using System.IO;
using System.Xml;
using System.Text.RegularExpressions;
using Controls1=Kesco.Lib.Web.DataObjectModel.Web.V3;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Renderers.DocForm
{
	/// <summary>
	/// Summary description for DocFieldPersonRenderer.
	/// </summary>
	public class Date:_Field
	{
		V3.Date dateControl;
		public V3.Date Control {get{return dateControl;}}
		
		
		public Date(Kesco.Lib.Web.DocTypes.Field fld):base(fld, new V3.Date())
		{
			dateControl=(V3.Date)control;
			dateControl.ID="ctrl"+fld._ID;
			dateControl.Width= new System.Web.UI.WebControls.Unit("100%");
			dateControl.Binder = new Binder(DocPage2.Doc,fld);
			if(fld.IsRequired) dateControl.Validator = new RequiredValidator();
			dateControl.ReadOnly=!DocPage2.DocEditable;
		
			dateControl.Page=Page;
			Page.v3Controls.Add(dateControl.ID,dateControl);
		}
	}
}