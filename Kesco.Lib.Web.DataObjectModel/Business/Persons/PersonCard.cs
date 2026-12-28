using System;
using System.Data;
using System.Data.SqlClient;


namespace Kesco.Lib.Web.DataObjectModel.Business.Persons
{
	/// <summary>
	///  арточка лица - базовый класс дл€ физ. и юр. лиц
	/// </summary>
	public abstract class PersonCard : BaseEE
	{
		/// <summary>
		/// лицо
		/// </summary>
		private Person person;
		/// <summary>
		/// от
		/// </summary>
		private DateTime periodBegin;
		/// <summary>
		/// до
		/// </summary>
		private DateTime periodEnd;
		/// <summary>
		/// юридический адрес
		/// </summary>
		private string addressRus;
		/// <summary>
		/// юридический адрес на английском €зыке
		/// </summary>
		private string addressLat;
		protected string kpp;
		protected string shortNameRus;

		#region ACCESSORS

		/// <summary>
		/// краткое название на русском €зыке
		/// </summary>
		public string ShortNameRus
		{
			get
			{
				LoadIfDelayed();
				return shortNameRus;
			}
		}


		/// <summary>
		///  ѕѕ
		/// </summary>
		public string KPP
		{
			get
			{
				LoadIfDelayed();
				return kpp;
			}
		}

		public DateTime PeriodBegin
		{
			get
			{
				LoadIfDelayed();
				return periodBegin;
			}
			set
			{
				// difficult logic goes here
			}
		}

		public DateTime PeriodEnd
		{
			get
			{
				LoadIfDelayed();
				return PeriodEnd;
			}
			set
			{
				// difficult logic goes here
			}
		}


		/// <summary>
		/// юридический адрес
		/// </summary>
		public string AddressRus
		{
			get
			{
				LoadIfDelayed();
				return addressRus;
			}
		}

		/// <summary>
		/// юридический адрес на английском €зыке
		/// </summary>
		public string AddressLat
		{
			get
			{
				LoadIfDelayed();
				return addressLat;
			}
		}

		#endregion

		#region Fields

		private const string person_field = " одЋица";
		private const string periodBegin_field = "ќт";
		private const string periodEnd_field = "ƒо";
		private const string addressRus_field = "јдресёридический";
		private const string addressLat_field = "јдресёридическийЋат";
		private const string kpp_field = "кпп";
		//const string shortNameRus_field = " раткоеЌазвание–ус";

		#endregion

		#region Constructors

		public PersonCard( int id ) : base( id )
		{
		} //existing
		public PersonCard( Person preson ) : base() //new
		{
			this.person = preson;
		}

		#endregion

		#region DB

		protected override void Fill( DataRow row )
		{
			base.Fill( row );

			person = row.IsNull( person_field ) ? null : new Person( (int) row[ person_field ] );
			periodBegin = row.IsNull( periodBegin_field ) ? DateTime.MinValue : (DateTime) row[ periodBegin_field ];
			periodEnd = row.IsNull( periodEnd_field ) ? DateTime.MaxValue : (DateTime) row[ periodEnd_field ];

			addressRus = row.IsNull( addressRus_field ) ? "" : (string) row[ addressRus_field ];
			addressLat = row.IsNull( addressLat_field ) ? "" : (string) row[ addressLat_field ];
			kpp = row.IsNull( kpp_field ) ? "" : (string) row[ kpp_field ];

			shortNameRus = person.ShortName;
		}

		#endregion

		public void FillCollection( PersonCardCollection collection )
		{
			if( person == null || person.ID == 0 ) return;

			PersonCard card;
			string query = string.Format( "SELECT * FROM {0} WHERE {1}={2} ORDER BY {3}",
										  new object[] {FillFrom_Table, person_field, person.ID, periodBegin_field} );

			DataTable dt = new DataTable();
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
				card = (PersonCard) Activator.CreateInstance( this.GetType(), new object[] {this.person} );
				card.Fill( dt.Rows[ i ] );
				card.person = this.person;
				collection.Add( card );
			}
		}


		public bool IsValid( DateTime date )
		{
			return ( periodBegin <= date && date <= periodEnd );
		}

	}
}