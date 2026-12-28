using System;
using System.Web.UI;
using System.Text;
using Control = Kesco.Lib.Web.DataObjectModel.Web.Controls.Control;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class CheckBox : Control, V4.ICliendCommandProcessor
	{

		public new V3.Page Page
		{
			get
			{
				if( page == null ) page = (V3.Page) System.Web.HttpContext.Current.Handler;
				return page;
			}
		}


		private bool @checked = false;
		private string key = "";

		public bool Checked
		{
			get { return @checked; }
			set { @checked = value; }
		}

		public string Key
		{
			get { return key; }
			set { key = value; }
		}


		private bool newCheked = false;

		public bool NewChecked
		{
			get { return newCheked; }
		}


		public void ProcessClientCommand( string name )
		{
			switch( name )
			{
				case "onchanged":
					OnChanged( EventArgs.Empty );
					break;
					//default: base.ProcessClientCommand (name); break;
			}
		}


		public void OnChanged( System.EventArgs e )
		{
			newCheked = Page.ElCmd.GetAttribute( "arg4" ).Equals( "1" );
			if( changed != null ) changed( this, e );
		}


		private EventHandler changed;

		public event EventHandler Changed
		{
			add
			{
				if( !Page.listeners.Contains( this ) ) Page.listeners.Add( this );
				changed += value;
			}
			remove { changed -= value; }
		}


		public string ImgSrc
		{
			get
			{
				if( @checked ) return "?_rc=icon&src=CheckBoxEnabledChecked.gif";
				else return "?_rc=icon&src=CheckBoxEnabledUnchecked.gif";
			}
		}


		public override void RefreshContent()
		{
			page.JS.Write( "$('{0}').src='{1}';", ClientID, ImgSrc );
		}


		protected override void Render( HtmlTextWriter w )
		{
			w.AddAttribute( "tabindex", "0" );
			w.AddAttribute( "id", ClientID );
			w.AddAttribute( "src", ImgSrc );
			RenderInputHandlers( w );
			w.RenderBeginTag( "img" );
			w.RenderEndTag();
		}


		protected void RenderInputHandlers( HtmlTextWriter w )
		{
			int listenerIndex = Page.listeners.IndexOf( this );

			StringBuilder b = new StringBuilder( 1000 );

			b.AppendFormat( "if(document.activeElement==this)checkbox_onclick('{0}','{1}',this,'{2}','{3}');", ID, Key, listenerIndex, changed != null ? "1" : "0" );
			w.AddAttribute( "onclick", b.ToString() );
			b.Length = 0;

			b.AppendFormat( "if(document.activeElement==this&&event.keyCode==32)checkbox_onclick('{0}','{1}',this,'{2}','{3}');", ID, Key, listenerIndex, changed != null ? "1" : "0" );
			w.AddAttribute( "onkeydown", b.ToString() );
			b.Length = 0;
		}
	}
}