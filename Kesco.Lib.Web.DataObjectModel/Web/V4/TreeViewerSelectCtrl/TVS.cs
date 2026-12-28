using System;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;

namespace Kesco.Lib.Web.DataObjectModel.Web.V4
{
	/// <summary>
	/// Summary description for TVS.
	/// </summary>
	public class TVS: Control, ICliendCommandProcessor
	{

		private const string listenerTag = "[LISTENER]";
		private const string idTag = "[CID]";
		private const string ctrlTVSIdTag = "[C_TVS_ID]";
		private const string ctrlTVSTextTag = "[C_TVS_TEXT]";
		private const string ctrlTVSBtnTag = "[C_TVS_BTN]";
		private const string ctrlTVSBtnDelTag = "[C_TVS_DEL_BTN]";
		
		#region Private Members

		protected int listenerPos;
		protected V3.Page page = null;

		private string _uri = "";
		private string _titleTreeButton = "";
		private string _titleDeleteButton = "";

		private bool editable = true;

		private V3.String ctrlID;
		private V3.String ctrlText;

        private ResourceManager resx = new ResourceManager("Kesco.Lib.Web.DataObjectModel.Web.V4.BazisCtrl.Resources.ResContainer", Assembly.GetExecutingAssembly());
	
		#endregion

		#region Control accessors

		public V3.String CtrlID{get { return ctrlID; }}
		public V3.String CtrlText{get { return ctrlText; }}
		
		#endregion

		public string TitleTreeButton
		{
			get
			{
				return _titleTreeButton;
			}
			set
			{
				_titleTreeButton=value;
			}
		}

		public string TitleDeleteButton
		{
			get
			{
				return _titleDeleteButton;
			}
			set
			{
				_titleDeleteButton=value;
			}
		}

		public string URI_Tree
		{
			get
			{
				return _uri;
			}
			set
			{
				_uri=value;
			}
		}

		public bool Editable
		{
			get
			{
				return editable;
			}
			set
			{
				editable=value;
			}
		}

		new public V3.Page Page
		{
			get
			{
				if( page == null ) page = (V3.Page) HttpContext.Current.Handler;
				return page;
			}
		}



		protected override void OnInit( EventArgs e )
		{
			if( !Page.listeners.Contains( this ) ) Page.listeners.Add( this );
			listenerPos = Page.listeners.IndexOf( this );

			base.OnInit( e );

			ctrlID = new V3.String();
			ctrlID.Page = page;
			ctrlID.Width = new Unit( "100%" );
			ctrlID.ID = "tvsId" + ID;
			ctrlID.ReadOnly=true;
			Page.v3Controls.Add( ctrlID.ID, ctrlID );


			ctrlText = new V3.String();
			ctrlText.Page = page;
			ctrlText.Width = new Unit( "100%" );
			ctrlText.ID = "tvsTextId" + ID;
			ctrlText.ReadOnly=true;
			Page.v3Controls.Add( ctrlText.ID, ctrlText );


		}
		protected override void Render( HtmlTextWriter output )
		{
			Assembly currentAsm = Assembly.GetExecutingAssembly();
            StreamReader reader = new StreamReader(currentAsm.GetManifestResourceStream("Kesco.Lib.Web.DataObjectModel.Web.V4.TreeViewerSelectCtrl.Resources.TVSContent.htm"));
			System.String sourceContent = reader.ReadToEnd();

			sourceContent = sourceContent.Replace( idTag, ID );
			sourceContent = sourceContent.Replace(listenerTag, listenerPos.ToString());

			TextWriter tvsIdTextWriter = new StringWriter();
			ctrlID.Render( tvsIdTextWriter );
			sourceContent = sourceContent.Replace( ctrlTVSIdTag, tvsIdTextWriter.ToString() );

			TextWriter tvsTextTextWriter = new StringWriter();
			ctrlText.Render( tvsTextTextWriter );
			sourceContent = sourceContent.Replace( ctrlTVSTextTag, tvsTextTextWriter.ToString() );

			TextWriter tvsBtnTextWriter = new StringWriter();
			tvsBtnTextWriter.Write(@"<input title='"  + TitleTreeButton + @"' type=""button"" " + ((Editable)?"":"disabled") + @" style=""WIDTH: 20px; height:20px; BACKGROUND: url(?_rc=icon&src=tree" + ((Editable)?"":"_gray") + @".gif) no-repeat left center;"" onclick=""" + 
				string.Format(@"
var result=Kesco.windowShowModalDialog('{0}',null,'resizable:yes;dialogHeight:600px;dialogWidth:800px;');",URI_Tree) + 
				@"
_dlgRez=Kesco_GetCookie('DlgRez'); _retVal=Kesco_GetCookie('RetVal');
if (_dlgRez!=0)
{
	arr = _retVal.split(String.fromCharCode(31));
	doSrvCmd('Listener', '" + listenerPos + @"', 'SetTVSValue', arr[0], arr[1]);	
}" + 
				string.Format(@"
Kesco_ClearCookie('{0}');
",Kesco.Lib.Web.Config.Settings.domain) + @""">") ;

			sourceContent = sourceContent.Replace( ctrlTVSBtnTag, tvsBtnTextWriter.ToString() ); 
			

			TextWriter tvsBtnDelTextWriter = new StringWriter();
			tvsBtnDelTextWriter.Write(@"
<input title='"  + TitleDeleteButton + @"' type=""button"" " + ((Editable)?"":"disabled") + @" style=""WIDTH: 20px; height:20px; BACKGROUND: url(?_rc=icon&src=delete" + ((Editable)?"":"_gray") + @".gif) no-repeat left center;"" onclick=""" + 
				string.Format(@"
doSrvCmd('Listener', '{0}', 'ClearTVSValue');", listenerPos) + @""">");
			
			sourceContent = sourceContent.Replace( ctrlTVSBtnDelTag, tvsBtnDelTextWriter.ToString() );
			
			

			output.Write( sourceContent );


		}
		public void ProcessClientCommand( string name )
		{
			switch(name)
			{
				case "SetTVSValue": 
					ctrlID.Value = Page.ElCmd.GetAttribute("arg2");
					ctrlText.Value = Page.ElCmd.GetAttribute("arg3");
					break;
				case "ClearTVSValue":
					ctrlID.Value = "";
					ctrlText.Value="";						
						break;
				default: break;
			}
			ctrlID.RefreshRequired=ctrlText.RefreshRequired=true;
			 
		}

	}
}
