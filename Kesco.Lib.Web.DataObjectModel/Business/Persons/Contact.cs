using System;
using System.Data;
using System.Data.SqlClient;


namespace Kesco.Lib.Web.DataObjectModel.Business.Persons
{
	public class Contact : BaseEE
	{
		private string name;
		private ContactType type;

		#region Accessors

		public string Name
		{
			get
			{
				LoadIfDelayed();
				return name;
			}
		}

		public ContactType Type
		{
			get
			{
				LoadIfDelayed();
				return type;
			}
		}

		#endregion

		#region Fields

		protected override string FillFrom_Table
		{
			get { return "Справочники.dbo.vwКонтакты"; }
		}

		protected override string ID_Field
		{
			get { return "КодКонтакта"; }
		}

		#endregion

		#region Constructors

		public Contact() : base()
		{
		}


		public Contact( int id ) : base( id )
		{
		}

		#endregion

		public static ContactCollection GetContacts( Person person )
		{
			ContactCollection contacts = new ContactCollection();
			Contact contact;
			if( person != null )
			{
				DataTable dt = new DataTable();
				string query = string.Format( "SELECT * FROM {0} WHERE {1}={2}", "Справочники.dbo.vwКонтакты", "КодЛица", person.ID );
				SqlDataAdapter da = new SqlDataAdapter( query, Kesco.Lib.Web.Config.Settings.DS_person );
				try
				{
					da.Fill( dt );
				}
				catch( Exception ex )
				{
					throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, da.SelectCommand );
				}

				for( int i = 0; i < dt.Rows.Count; i++ )
				{
					contact = new Contact();
					contact.Fill( dt.Rows[ i ] );
					contacts.Add( contact );
				}
			}
			return contacts;
		}


		protected override void Fill( DataRow row )
		{
			base.Fill( row );

			this.name = row.IsNull( "Контакт" ) ? "" : (string) row[ "Контакт" ];
			this.type = row.IsNull( "КодТипаКонтакта" ) ? null : new ContactType( (int) row[ "КодТипаКонтакта" ] );
		}

	}
}