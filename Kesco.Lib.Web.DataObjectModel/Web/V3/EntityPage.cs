using System.Collections;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	/// request processing log
	/// </summary>
	public class OnCheckNotification
	{
		private bool critical;
		/// <summary>
		/// ошибка системная - алерт пользователю не выводится
		/// </summary>
		private bool system = false;
		private string message;

		public bool Critical
		{
			get { return critical; }
		}

		/// <summary>
		/// Признак системной ошибки
		/// </summary>
		public bool System
		{
			get { return system; }
		}

		public string Message
		{
			get { return message; }
		}


		public OnCheckNotification( string message, bool critical )
		{
			this.message = message;
			this.critical = critical;
		}

		public OnCheckNotification( string message, bool critical, bool system )
		{
			this.message = message;
			this.critical = critical;
			this.system = system;
		}
	}


	public class EntityPage : Page
	{
		protected int entityID = 0;

		public int EntityID
		{
			get { return entityID; }
		}
		public string GetAddImage(string id,string cmdCallback,bool enabled)
		{
			ImageButton btnImage = new ImageButton();
			btnImage.ID = id;
			btnImage.Attributes["onclick"] = string.Format("doSrvCmd('{0}','');",cmdCallback);
			btnImage.Attributes["onkeydown"] = string.Format("if(window.event.keyCode==13) doSrvCmd('{0}','');",cmdCallback);
			btnImage.ImageUrl = "/styles/new.gif";
			btnImage.ToolTip = "Добавить услугу";
			btnImage.Style.Add("cursor","hand");	
			btnImage.Enabled = enabled;
			btnImage.Visible = enabled;

			StringWriter s = new StringWriter();
			HtmlTextWriter w = new HtmlTextWriter(s);
			btnImage.RenderControl(w);

			return s.ToString();
		}

		protected override void V3_Init()
		{
			base.V3_Init();
			if( !postRequest )
			{
				GetQueryStringParameter( "id", ref entityID );
			}
			else
			{
				entityID = int.Parse( El.GetAttribute( "entityID" ) );
			}
		}


		protected void SaveDataSet( string key, DataSet ds )
		{
			XmlElement el = (XmlElement) El.SelectSingleNode( key );
			if( el == null ) El.AppendChild( el = El.OwnerDocument.CreateElement( key ) );
			StringWriter w = new StringWriter();
			ds.WriteXml( w, XmlWriteMode.DiffGram );
			el.InnerXml = w.ToString();
			w.Close();
		}


		protected void LoadDataSet( string key, DataSet ds )
		{
			XmlElement el = (XmlElement) El.SelectSingleNode( key );

			StringReader r = new StringReader( el.InnerXml );
			ds.ReadXml( r, XmlReadMode.DiffGram );
			r.Close();
		}


		protected override void V3_SaveState()
		{
			El.SetAttribute( "entityID", entityID.ToString() );
			base.V3_SaveState();
		}


		protected override void V3_LoadState()
		{
			base.V3_LoadState();
		}


		protected void RenderOnCheckNotifications( TextWriter w, Hashtable ht, ref bool critical )
		{
			bool system = false;
			RenderOnCheckNotifications( w, ht, ref critical, ref system );
		}


		protected void RenderOnCheckNotifications( TextWriter w, Hashtable ht, ref bool critical, ref bool system )
		{
			OnCheckNotification ntf;

			ArrayList keys = new ArrayList( ht.Count );
			foreach( string key in ht.Keys ) keys.Add( key );
			keys.Sort();

			foreach( string key in ht.Keys )
			{
				ntf = (OnCheckNotification) ht[ key ];
				critical |= ntf.Critical;
				system |= ntf.System;
				w.Write( ntf.Message + "\n" );
				
			}
		}
	}

}