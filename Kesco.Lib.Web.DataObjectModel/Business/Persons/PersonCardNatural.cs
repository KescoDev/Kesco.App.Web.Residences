using System.Data;


namespace Kesco.Lib.Web.DataObjectModel.Business.Persons
{
	/// <summary>
	/// 
	/// </summary>
	public class PersonCardNatural : PersonCard
	{
		#region Fields

		/// <summary>
		/// фамилия
		/// </summary>
		private string name1Rus;
		/// <summary>
		/// имя
		/// </summary>
		private string name2Rus;
		/// <summary>
		/// отчество
		/// </summary>
		private string name3Rus;
		/// <summary>
		/// фамилия
		/// </summary>
		private string name1Lat;
		/// <summary>
		/// имя
		/// </summary>
		private string name2Lat;
		/// <summary>
		/// отчество
		/// </summary>
		private string name3Lat;
		private string fioRus;
		private string iofRus;

		protected override string FillFrom_Table
		{
			get { return "vwКарточкиФизЛиц"; }
		}

		protected override string ID_Field
		{
			get { return "КодКарточкиФизЛица"; }
		}


		private const string name1Rus_field = "ФамилияРус";
		private const string name2Rus_field = "ИмяРус";
		private const string name3Rus_field = "ОтчествоРус";
		private const string name1Lat_field = "ФамилияЛат";
		private const string name2Lat_field = "ИмяЛат";
		private const string name3Lat_field = "ОтчествоЛат";
		private const string fioRus_field = "ФИОРус";
		private const string iofRus_field = "ИОФРус";
		private const string kpp_field = "КПП";

		#endregion

		#region ACCESSORS

		/// <summary>
		/// Фамилия (рус)
		/// </summary>
		public string Name1Rus
		{
			get
			{
				LoadIfDelayed();
				return name1Rus;
			}
		}

		/// <summary>
		/// Имя (рус)
		/// </summary>
		public string Name2Rus
		{
			get
			{
				LoadIfDelayed();
				return name2Rus;
			}
		}

		/// <summary>
		/// Отчество (рус)
		/// </summary>
		public string Name3Rus
		{
			get
			{
				LoadIfDelayed();
				return name3Rus;
			}
		}

		/// <summary>
		/// Фамилия (лат)
		/// </summary>
		public string Name1Lat
		{
			get
			{
				LoadIfDelayed();
				return name1Lat;
			}
		}

		/// <summary>
		/// Имя (лат)
		/// </summary>
		public string Name2Lat
		{
			get
			{
				LoadIfDelayed();
				return name2Lat;
			}
		}

		/// <summary>
		/// Отчество (лат)
		/// </summary>
		public string Name3Lat
		{
			get
			{
				LoadIfDelayed();
				return name3Lat;
			}
		}

		/// <summary>
		/// Фамилия Имя Отчество (рус)
		/// </summary>
		public string FIORus
		{
			get
			{
				LoadIfDelayed();
				return fioRus;
			}
		}

		/// <summary>
		/// Имя Отчество Фамилия (рус)
		/// </summary>
		public string IOFRus
		{
			get
			{
				LoadIfDelayed();
				return iofRus;
			}
		}


		public string FIOLat
		{
			get { return GetFamiliyaImyaOchestvo( Name1Lat, Name2Lat, Name3Lat ); }
		}

		#endregion


		protected override void Fill( DataRow row )
		{
			base.Fill( row );
			name1Rus = row.IsNull( name1Rus_field ) ? "" : (string) row[ name1Rus_field ];
			name2Rus = row.IsNull( name2Rus_field ) ? "" : (string) row[ name2Rus_field ];
			name3Rus = row.IsNull( name3Rus_field ) ? "" : (string) row[ name3Rus_field ];
			name1Lat = row.IsNull( name1Lat_field ) ? "" : (string) row[ name1Lat_field ];
			name2Lat = row.IsNull( name2Lat_field ) ? "" : (string) row[ name2Lat_field ];
			name3Lat = row.IsNull( name3Lat_field ) ? "" : (string) row[ name3Lat_field ];
			fioRus = row.IsNull( fioRus_field ) ? "" : (string) row[ fioRus_field ];
			iofRus = row.IsNull( iofRus_field ) ? "" : (string) row[ iofRus_field ];
			kpp = row.IsNull( kpp_field ) ? "" : (string) row[ kpp_field ];
		}


		private string GetFamiliyaImyaOchestvo( string name1, string name2, string name3 )
		{
			string s = name1 + " " + name2 + " " + name3;
			return s.Trim();
		}


		/*string GetFamiliyaIO(string name1, string name2, string name3)
		{
			
			if (name2.Length>0) 
				s+=name2.Substring(0,1).ToUpper()+".";
			string s=name1+" "+name2+" "+name3;
			return s.Trim();
		}*/


		public PersonCardNatural( Person person ) : base( person )
		{
		}
	}
}