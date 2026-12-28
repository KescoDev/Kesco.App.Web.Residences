using System;
using System.Collections.Specialized;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace Kesco.Lib.Web.DataObjectModel.Web.V4
{
	/// <summary>
	/// Summary description for TableColumn.
	/// </summary>
	public class TableColumn
	{
		System.Web.UI.Control headerContent;
		System.Web.UI.Control itemContent;
		

		HorizontalAlign align=HorizontalAlign.NotSet;

		StringDictionary styles = new StringDictionary();		
		StringDictionary headerStyles = new StringDictionary();		
		StringDictionary itemStyles = new StringDictionary();		

		System.Web.UI.WebControls.Unit width = System.Web.UI.WebControls.Unit.Empty;
			
		public System.Web.UI.Control HeaderContent	{get{return headerContent;}set{headerContent = value;}}
		public System.Web.UI.Control ItemContent	{get{return itemContent;}set{itemContent = value;}}

		public StringDictionary	Styles	{get{return styles;}}
		public StringDictionary	ItemStyles	{get{return itemStyles;}}
		public StringDictionary	HeaderStyles	{get{return headerStyles;}}
		public System.Web.UI.WebControls.HorizontalAlign HorizontalAlign{get{return align;}set{align=value;}}
		
		public System.Web.UI.WebControls.Unit Width {get{return width;} set{width=value;}}
		
		public TableColumn(System.Web.UI.Control headerContent, System.Web.UI.Control itemContent)
		{
			this.headerContent = headerContent;
			this.itemContent = itemContent;
		}
	}
}
