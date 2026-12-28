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


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Renderers.DocForm
{
	/// <summary>
	/// Summary description for DocFieldPersonRenderer.
	/// </summary>
	public class Valuta:_Field
	{
		Resource resourceControl;
		public Resource Control {get{return resourceControl;}}
		
		
		public Valuta(Kesco.Lib.Web.DocTypes.Field fld):base(fld, new Resource())
		{
			resourceControl=(Resource)control;
			resourceControl.ID="ctrl"+fld._ID;
			resourceControl.Page=Page;
			resourceControl.Binder = new Binder(DocPage2.Doc,fld);
			if(fld.IsRequired) resourceControl.Validator = new RequiredValidator();
			resourceControl.DataSource.Currency.Fixed=resourceControl.DataSource.Currency.Enabled=true;
			resourceControl.ReadOnly=!DocPage2.DocEditable;
			Page.v3Controls.Add(resourceControl.ID,resourceControl);
			
			resourceControl.Width= new System.Web.UI.WebControls.Unit("100%");
		}
	}
}