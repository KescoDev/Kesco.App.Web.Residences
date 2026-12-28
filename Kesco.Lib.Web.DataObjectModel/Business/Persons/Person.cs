using System;
using System.Data;
using System.Data.SqlClient;


namespace Kesco.Lib.Web.DataObjectModel.Business.Persons
{
	public enum PersonTypes :byte
	{
		Juridical = 1,
		Natural = 2
	}


	public class Person : BaseEE
	{
		/// <summary>
		/// '(непроверенно)'
		/// </summary>
		public const string uncheckedText = "(непроверенно)";


		private BProject project;
		private string shortName;
		private string inn;
		private string bik;
		private string okpo;
		private string kc;
		private string swift;
		private PersonTypes type;
		private bool proverenoBuhgalteriei;
		private Area stranaRegistratsii;

		private PersonCardCollection cards;
		private ContactCollection contacts;

		#region ACCESSORS

		/// <summary>
		/// Карточки организации или частного лица, в зависимости от типа объекта
		/// </summary>
		public PersonCardCollection Cards
		{
			get
			{
				if( cards == null ) cards = new PersonCardCollection( this );
				return cards;
			}
		}


		/// <summary>
		/// Контакты лица
		/// </summary>
		public ContactCollection Contacts
		{
			get
			{
				if( contacts == null ) contacts = Contact.GetContacts( this );
				return contacts;
			}
		}

		/// <summary>
		/// Тип лица
		/// </summary>
		public PersonTypes Type
		{
			get
			{
				LoadIfDelayed();
				return type;
			}
			set { type = value; }
		}


		/// <summary>
		/// Бизнес-проект
		/// </summary>
		public BProject Project
		{
			get
			{
				LoadIfDelayed();
				return project;
			}
		}

		/// <summary>
		/// кличка
		/// </summary>
		public string ShortName
		{
			get
			{
				LoadIfDelayed();
				return shortName;
			}
		}


		/// <summary>
		/// ИНН
		/// </summary>
		public string INN
		{
			get
			{
				LoadIfDelayed();
				return inn;
			}
		}


		/// <summary>
		/// ИНН
		/// </summary>
		public string OKPO
		{
			get
			{
				LoadIfDelayed();
				return okpo;
			}
		}


		/// <summary>
		/// Проверено бухгалтерией
		/// </summary>
		public bool ProverenoBuhgalteriei
		{
			get
			{
				LoadIfDelayed();
				return proverenoBuhgalteriei;
			}
		}


		/// <summary>
		/// Бик
		/// </summary>
		public string BIK
		{
			get
			{
				LoadIfDelayed();
				return bik;
			}
		}

		/// <summary>
		/// Swift
		/// </summary>
		public string Swift
		{
			get
			{
				LoadIfDelayed();
				return swift;
			}
		}

		/// <summary>
		/// Кор. счет
		/// </summary>
		public string KC
		{
			get
			{
				LoadIfDelayed();
				return kc;
			}
		}

		/// <summary>
		/// кличка
		/// </summary>
		public Area StranaRegistratsii
		{
			get
			{
				LoadIfDelayed();
				return stranaRegistratsii;
			}
		}

		#endregion

		#region Fields

		protected override string FillFrom_Table
		{
			get { return "Справочники.dbo.vwЛица"; }
		}

		protected override string ID_Field
		{
			get { return "КодЛица"; }
		}

		private const string proverenoBuhgalteriei_field = "Проверено";
		private const string shortName_field = "Кличка";
		private const string inn_field = "ИНН";
		private const string okpo_field = "ОКПО";
		private const string bik_field = "БИК";
		private const string swift_field = "SWIFT";
		private const string kc_field = "КорСчет";
		private const string project_field = "КодБизнесПроекта";
		private const string type_field = "ТипЛица";
		private const string stranaRegistratsii_field = "КодТерритории";

		#endregion

		#region Constructors

		public Person( int id ) : base( id ) //existing
		{
			connectionString = Kesco.Lib.Web.Config.Settings.DS_person;
		}

		#endregion

		protected override void Fill( DataRow row )
		{
			base.Fill( row );
			shortName = (string) row[ shortName_field ];
			inn = row.IsNull( inn_field ) ? "" : (string) row[ inn_field ];
			bik = row.IsNull( bik_field ) ? "" : (string) row[ bik_field ];
			okpo = row.IsNull( okpo_field ) ? "" : (string) row[ okpo_field ];

			swift = row.IsNull( swift_field ) ? "" : (string) row[ swift_field ];
			kc = row.IsNull( kc_field ) ? "" : (string) row[ kc_field ];
			project = row.IsNull( project_field ) ? null : new BProject( (int) row[ project_field ] );
			proverenoBuhgalteriei = row.IsNull( proverenoBuhgalteriei_field ) ? false : (byte) row[ proverenoBuhgalteriei_field ] == 1;
			type = row.IsNull( type_field ) ? PersonTypes.Juridical : (PersonTypes) row[ type_field ];
			stranaRegistratsii = row.IsNull( stranaRegistratsii_field ) ? null : new Area( (int) row[ stranaRegistratsii_field ] );
		}


		public static Person Find( string bik )
		{
			return Find( bik, null );
		}


		public static Person Find( string bik, string inn )
		{
			string query = "";

			if( inn == null )
				query = string.Format( "SELECT {0} From {1} (nolock) WHERE БИК=N'{2}'", "КодЛица", "Справочники.dbo.vwЛица", bik );
			else if( bik == null )
				query = string.Format( "SELECT {0} From {1} (nolock) WHERE ИНН=N'{2}'", "КодЛица", "Справочники.dbo.vwЛица", inn );
			else
				return null;
			SqlDataAdapter da = null;
			DataTable dt = new DataTable();

			try
			{
				da = new SqlDataAdapter( query, Kesco.Lib.Web.Config.Settings.DS_person );
				da.Fill( dt );

				if( dt.Rows.Count != 1 ) return null;

				return new Person( (int) dt.Rows[ 0 ][ 0 ] );
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, da.SelectCommand );
			}
		}


		public string GetAddress( DateTime d )
		{
			if( d == DateTime.MinValue ) d = DateTime.Now;

			if( this.IsUnavailable )
			{
				FldNtf.Add( "лицо недоступно" );
				return "";
			}

			PersonCard card = this.Cards[ d ];
			if( card == null || card.IsUnavailable )
			{
				FldNtf.Add( "отсутствуют данные по лицу на " + d.ToString( "dd.MM.yy" ) );
				return "";
			}

			if( this.StranaRegistratsii == null || this.StranaRegistratsii.ID == Area.RussiaID )
			{
				if( !card.AddressRus.Trim().Equals( "" ) ) return card.AddressRus;
				FldNtf.Add( "не указан юр.адрес(рус.)" );
				if( !card.AddressLat.Trim().Equals( "" ) ) return card.AddressLat;
				FldNtf.Add( "не указан юр.адрес(лат.)" );
				return "";
			}
			else
			{
				if( !card.AddressLat.Trim().Equals( "" ) ) return card.AddressLat;
				FldNtf.Add( "не указан юр.адрес(лат.)" );
				if( !card.AddressRus.Trim().Equals( "" ) ) return card.AddressRus;
				FldNtf.Add( "не указан юр.адрес(рус.)" );
				return "";
			}
		}


		public string GetName( DateTime d )
		{
			if( d == DateTime.MinValue ) d = DateTime.Now;

			if( this.IsUnavailable )
			{
				FldNtf.Add( "лицо недоступно" );
				return "#" + this.ID;
			}

			if( !this.ProverenoBuhgalteriei )
			{
				FldNtf.Add( "не проверено" );
			}

			PersonCard card = this.Cards[ d ];
			if( card == null || card.IsUnavailable )
			{
				FldNtf.Add( "отсутствуют данные по лицу на " + d.ToString( "dd.MM.yy" ) );
				return this.ShortName;
			}

			if( card is PersonCardJuridical )
			{
				PersonCardJuridical cj = (PersonCardJuridical) card;

				if( this.StranaRegistratsii == null || this.StranaRegistratsii.ID == Area.RussiaID )
				{
					if( !cj.ShortNameRus.Trim().Equals( "" ) ) return cj.ShortNameRus;
					FldNtf.Add( "не указано краткое название(рус.)" );
					if( !cj.ShortNameLat.Trim().Equals( "" ) ) return cj.ShortNameLat;
					FldNtf.Add( "не указано краткое название(лат.)" );
					return this.ShortName;
				}
				else
				{
					if( !cj.ShortNameLat.Trim().Equals( "" ) ) return cj.ShortNameLat;
					FldNtf.Add( "не указано краткое название(лат.)" );
					if( !cj.ShortNameRus.Trim().Equals( "" ) ) return cj.ShortNameRus;
					FldNtf.Add( "не указано краткое название(рус.)" );
					return this.ShortName;
				}
			}
			if( card is PersonCardNatural )
			{
				PersonCardNatural cn = (PersonCardNatural) card;
				if( this.StranaRegistratsii == null || this.StranaRegistratsii.ID == Area.RussiaID )
				{
					if( !cn.FIORus.Trim().Equals( "" ) ) return cn.FIORus;
					FldNtf.Add( "не указано ФИО(рус.)" );
					if( !cn.FIOLat.Trim().Equals( "" ) ) return cn.FIOLat;
					FldNtf.Add( "не указано ФИО(лат.)" );
					return this.ShortName;
				}
				else
				{
					if( !cn.FIOLat.Trim().Equals( "" ) ) return cn.FIOLat;
					FldNtf.Add( "не указано ФИО(лат.)" );
					if( !cn.FIORus.Trim().Equals( "" ) ) return cn.FIORus;
					FldNtf.Add( "не указано ФИО(рус.)" );
					return this.ShortName;
				}

			}

			throw new Exception( "У лица " + this.ID + " есть карточка.\nНо это не PersonCardJuridical и не PersonCardNatural" );
		}


		public string GetNameLat( DateTime d )
		{
			if( d == DateTime.MinValue ) d = DateTime.Now;

			if( this.IsUnavailable )
			{
				FldNtf.Add( "лицо недоступно" );
				return "#" + this.ID;
			}

			if( !this.ProverenoBuhgalteriei )
			{
				FldNtf.Add( "не проверено" );
			}

			PersonCard card = this.Cards[ d ];
			if( card == null || card.IsUnavailable )
			{
				FldNtf.Add( "отсутствуют данные по лицу на " + d.ToString( "dd.MM.yy" ) );
				return this.ShortName;
			}

			if( card is PersonCardJuridical )
			{
				PersonCardJuridical cj = (PersonCardJuridical) card;

				if( !cj.ShortNameLat.Trim().Equals( "" ) ) return cj.ShortNameLat;
				FldNtf.Add( "не указано краткое название(лат.)" );
				if( !cj.ShortNameRus.Trim().Equals( "" ) ) return cj.ShortNameRus;
				FldNtf.Add( "не указано краткое название(рус.)" );
			}
			if( card is PersonCardNatural )
			{
				PersonCardNatural cn = (PersonCardNatural) card;
				if( !cn.FIOLat.Trim().Equals( "" ) ) return cn.FIOLat;
				FldNtf.Add( "не указано ФИО(лат.)" );
				if( !cn.FIORus.Trim().Equals( "" ) ) return cn.FIORus;
				FldNtf.Add( "не указано ФИО(рус.)" );
				return this.ShortName;
			}

			throw new Exception( "У лица " + this.ID + " есть карточка.\nНо это не PersonCardJuridical и не PersonCardNatural" );
		}


		public string GetAddressLat( DateTime d )
		{
			if( d == DateTime.MinValue ) d = DateTime.Now;

			if( this.IsUnavailable )
			{
				FldNtf.Add( "лицо недоступно" );
				return "";
			}

			PersonCard card = this.Cards[ d ];
			if( card == null || card.IsUnavailable )
			{
				FldNtf.Add( "отсутствуют данные по лицу на " + d.ToString( "dd.MM.yy" ) );
				return "";
			}

			if( !card.AddressLat.Trim().Equals( "" ) ) return card.AddressLat;
			FldNtf.Add( "не указан юр.адрес(лат.)" );
			if( !card.AddressRus.Trim().Equals( "" ) ) return card.AddressRus;
			FldNtf.Add( "не указан юр.адрес(рус.)" );
			return "";
		}


		public string GetNameRus( DateTime d )
		{
			return GetNameRus( d, FldNtf );
		}


		public string GetNameRus( DateTime d, FieldNotifications ntf )
		{
			if( d == DateTime.MinValue ) d = DateTime.Now;

			if( this.IsUnavailable )
			{
				if( ntf != null ) ntf.Add( "лицо недоступно" );
				return "#" + this.ID;
			}

			if( !this.ProverenoBuhgalteriei )
			{
				if( ntf != null ) ntf.Add( "не проверено" );
			}

			PersonCard card = this.Cards[ d ];
			if( card == null || card.IsUnavailable )
			{
				if( ntf != null ) ntf.Add( "отсутствуют данные по лицу на " + d.ToString( "dd.MM.yy" ) );
				return this.ShortName;
			}

			if( card is PersonCardJuridical )
			{
				PersonCardJuridical cj = (PersonCardJuridical) card;

				if( !cj.ShortNameRus.Trim().Equals( "" ) ) return cj.ShortNameRus;
				if( ntf != null ) ntf.Add( "не указано краткое название(рус.)" );
				if( !cj.ShortNameLat.Trim().Equals( "" ) ) return cj.ShortNameLat;
				if( ntf != null ) ntf.Add( "не указано краткое название(лат.)" );

			}
			if( card is PersonCardNatural )
			{
				PersonCardNatural cn = (PersonCardNatural) card;
				if( !cn.FIORus.Trim().Equals( "" ) ) return cn.FIORus;
				if( ntf != null ) ntf.Add( "не указано ФИО(рус.)" );
				if( !cn.FIOLat.Trim().Equals( "" ) ) return cn.FIOLat;
				if( ntf != null ) ntf.Add( "не указано ФИО(лат.)" );
				return this.ShortName;
			}

			throw new Exception( "У лица " + this.ID + " есть карточка.\nНо это не PersonCardJuridical и не PersonCardNatural" );
		}


		public string GetAddressRus( DateTime d )
		{
			if( d == DateTime.MinValue ) d = DateTime.Now;

			if( this.IsUnavailable )
			{
				FldNtf.Add( "лицо недоступно" );
				return "";
			}

			PersonCard card = this.Cards[ d ];
			if( card == null || card.IsUnavailable )
			{
				FldNtf.Add( "отсутствуют данные по лицу на " + d.ToString( "dd.MM.yy" ) );
				return "";
			}

			if( !card.AddressRus.Trim().Equals( "" ) ) return card.AddressRus;
			FldNtf.Add( "не указан юр.адрес(рус.)" );
			if( !card.AddressLat.Trim().Equals( "" ) ) return card.AddressLat;
			FldNtf.Add( "не указан юр.адрес(лат.)" );
			return "";
		}


		public string GetBIK()
		{
			return GetBIK( null );
		}


		public string GetBIK( FieldNotifications ntf )
		{
			if( this.IsUnavailable )
			{
				if( ntf != null ) ntf.Add( "лицо недоступно" );
				return "";
			}
			if( BIK.Length == 0 )
			{
				if( ntf != null ) ntf.Add( "не указан БИК" );
				return "";
			}
			return BIK;
		}


		public string GetKC()
		{
			return GetKC( null );
		}


		public string GetKC( FieldNotifications ntf )
		{
			if( this.IsUnavailable )
			{
				if( ntf != null ) ntf.Add( "лицо недоступно" );
				return "";
			}
			if( KC.Length == 0 )
			{
				if( ntf != null ) ntf.Add( "не указан Кор. счет" );
				return "";
			}
			return KC;
		}


		public string GetINN()
		{
			return GetINN( null );
		}


		public string GetINN( FieldNotifications ntf )
		{
			if( this.IsUnavailable )
			{
				if( ntf != null ) ntf.Add( "лицо недоступно" );
				return "";
			}
			if( INN.Length == 0 )
			{
				if( ntf != null ) ntf.Add( "не указан ИНН" );
				return "";
			}
			return INN;
		}


		public string GetLink( string text )
		{
			if( ID == 0 ) return text;
			return "<A href=\"" + Kesco.Lib.Web.Config.Settings.person_form + "?id=" + ID + "\" target=_blank>" + text + "</A>";
		}


#if ! CLEAR
		public static void CheckAccess( int id, int buhId )
		{
			SqlCommand cm = new SqlCommand( "sp_ПроверкаВозможностиЭкспортаЛицаВ1S" );
			cm.CommandType = CommandType.StoredProcedure;
			try
			{
				cm.Parameters.Add( "@КодЛица", id );
				cm.Parameters.Add( "@КодБухгалтерии", buhId );
				cm.Connection = new SqlConnection( Kesco.Lib.Web.Config.Settings.DS_person );
				cm.Connection.Open();
				cm.ExecuteNonQuery();

			}
			catch( Exception ex )
			{
				throw ex;
			}
			finally
			{
				if( cm.Connection.State == ConnectionState.Open ) cm.Connection.Close();
			}
		}
#endif
	}
}