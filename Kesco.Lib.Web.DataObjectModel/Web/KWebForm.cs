using System.Configuration;
using System.Xml;
using Kesco.Lib.Web.DataObjectModel.Types;
using System.Data;


namespace Kesco.Lib.Web.DataObjectModel.Web
{
	/// <summary>
	/// Базовый класс для всяких там web-form типа списков
	/// </summary>
	public class KWebForm
	{
		private XmlDocument state;

		/// <summary>
		/// xml элемент из которого был загружен данный объект
		/// </summary>
		private XmlElement elCache;

		private int windowLeft;
		private int windowTop;
		private int windowWidth;
		private int windowHeight;
		private string windowCaption;
		private int clientID;

		#region ACCESSORS

		public int WindowLeft
		{
			get { return windowLeft; }
		}

		public int WindowTop
		{
			get { return windowTop; }
		}

		public int WindowWidth
		{
			get { return windowWidth; }
		}

		public int WindowHeight
		{
			get { return windowHeight; }
		}

		public string WindowCaption
		{
			get { return windowCaption; }
			set { windowCaption = value; }
		}

		public int ClientID
		{
			get { return clientID; }
			set { clientID = value; }
		}

		#endregion

		#region XML

		public virtual string RootElementName
		{
			get { return this.GetType().ToString(); }
		}


		public bool SetAttribute( XmlElement el, string name, string value )
		{
			el.SetAttribute( name, value );
			return elCache == null || !value.Equals( elCache.GetAttribute( name ) );
		}


		public void SetAttributeFromCache( XmlElement el, string name )
		{
			el.SetAttribute( name, elCache.GetAttribute( name ) );
		}


		public void ClearCache()
		{
			elCache = null;
		}


		public virtual void SaveToXmlElement( XmlElement el )
		{
			el.SetAttribute( "WindowLeft", KInt.ToXmlString( WindowLeft ) );
			el.SetAttribute( "WindowTop", KInt.ToXmlString( WindowTop ) );
			el.SetAttribute( "WindowWidth", KInt.ToXmlString( WindowWidth ) );
			el.SetAttribute( "WindowHeight", KInt.ToXmlString( WindowHeight ) );
			el.SetAttribute( "WindowCaption", KString.ToXmlString( WindowCaption ) );
			el.SetAttribute( "ClientID", KInt.ToXmlString( ClientID ) );
		}


		public virtual void LoadFromXmlElement( XmlElement el )
		{
			windowLeft = KInt.FromXmlString( el.GetAttribute( "WindowLeft" ) );
			windowTop = KInt.FromXmlString( el.GetAttribute( "WindowTop" ) );
			windowWidth = KInt.FromXmlString( el.GetAttribute( "WindowWidth" ) );
			windowHeight = KInt.FromXmlString( el.GetAttribute( "WindowHeight" ) );
			windowCaption = KString.FromXmlString( el.GetAttribute( "WindowCaption" ) );
			ClientID = KInt.FromXmlString( el.GetAttribute( "ClientID" ), 0 );
		}


		public void LoadFromXml( string xml )
		{
			XmlDocument xmlDoc = new XmlDocument();
			xmlDoc.LoadXml( xml );
			LoadFromXmlElement( xmlDoc.DocumentElement );
		}


		public XmlDocument GetXml()
		{
			XmlDocument doc = new XmlDocument();
			doc.AppendChild( doc.CreateElement( "Filter" ) );
			SaveToXmlElement( doc.DocumentElement );
			return doc;
		}

		#endregion

		#region CONSTRUCTORS

		public KWebForm()
		{
			Init();
		}


		protected virtual void Init()
		{
			clientID = 0;

            windowLeft = KInt.FromXmlString(ConfigurationManager.AppSettings["WindowLeft"], 100);
            windowTop = KInt.FromXmlString(ConfigurationManager.AppSettings["WindowTop"], 100);
            windowWidth = KInt.FromXmlString(ConfigurationManager.AppSettings["WindowWidth"], 400);
            windowHeight = KInt.FromXmlString(ConfigurationManager.AppSettings["WindowHeight"], 400);
		}

		#endregion

		#region DB

		public string StateXML
		{
			get { return state != null ? state.OuterXml : ""; }
		}


		private XmlElement GetContainerElement( int clientID, bool create )
		{
			string path = string.Format( "State" + ( clientID != 0 ? "/ClientSpecific[@clientID={0}]" : "" ), clientID );
			XmlElement el = (XmlElement) state.SelectSingleNode( path );
			if( el == null && create )
			{
				if( state.DocumentElement == null || !state.DocumentElement.Name.Equals( "State" ) )
				{
					state.RemoveAll();
					state.AppendChild( el = state.CreateElement( "State" ) );
				}
				if( clientID > 0 )
				{
					state.DocumentElement.AppendChild( el = state.CreateElement( "ClientSpecific" ) );
					el.SetAttribute( "clientID", clientID.ToString() );
				}
			}
			return el;
		}


		private void LoadStateFromDataBase()
		{
			DataTable dt = new DataTable();
			Env.Corporate.Find( "SELECT КодНастройкиКлиента [ClientID], Параметр [Name], Значение [Value] FROM Инвентаризация.dbo.vwНастройки", dt );

			XmlElement item;
			XmlElement container;
			state = new XmlDocument();

			foreach( DataRow row in dt.Rows )
			{
				item = state.CreateElement( "Item" );
				item.SetAttribute( "name", (string) row[ "Name" ] );
				item.SetAttribute( "value", (string) row[ "Value" ] );
				container = GetContainerElement( (int) row[ "ClientID" ], true );
				container.AppendChild( item );
			}
		}


		/// <summary>
		/// загружаем настройки
		/// </summary>
		public void LoadState()
		{
			LoadStateFromDataBase();
			LoadStateItems();
		}


		protected virtual void LoadStateItems()
		{
			KInt.FromXmlString( GetStateItem( "BankHowSearch", false ) );
		}


		protected string GetStateItem( string name, bool isClientSpecific )
		{
			XmlElement el = null;
			if( isClientSpecific ) el = (XmlElement) state.SelectSingleNode( string.Format( "State/ClientSpecific[@clientID={0}]/Item[@name='{1}']", ClientID, name ) );
			if( el == null ) el = (XmlElement) state.SelectSingleNode( string.Format( "State/Item[@name='{1}']", ClientID, name ) );
			return el == null ? null : el.GetAttribute( "value" );
		}


		/// <summary>
		/// сохраняем настройки
		/// </summary>
		public void SaveState()
		{
			state = new XmlDocument();

			//state.LoadXml();

			//doc.AppendChild(doc.CreateElement("State"));
		}


		protected virtual void SaveStateItems()
		{
			SetStateItem( "WindowLeft", KInt.ToXmlString( WindowLeft ), true );
			SetStateItem( "WindowTop", KInt.ToXmlString( WindowTop ), true );
			SetStateItem( "WindowWidth", KInt.ToXmlString( WindowWidth ), true );
			SetStateItem( "WindowHeight", KInt.ToXmlString( WindowHeight ), true );
		}


		protected void SetStateItem( string name, string value, bool isClientSpecific )
		{
			/*XmlElement el = (XmlElement)state.SelectSingleNode("State/Item[name='"+name+"'AND ClientID==null]");
			if (el==null) state.DocumentElement.AppendChild(el=state.CreateElement("Item"));
			
			el.SetAttribute("name",name);
			el.SetAttribute("value",value);
			if (useClientID&&ClientID>0) el.SetAttribute("clid","0");
			*/
		}

		#endregion
	}
}