using System.Data;


namespace Kesco.Lib.Web.DataObjectModel.Business.Persons
{
	public class PersonCardJuridical : PersonCard
	{
		#region Fields

		private string fullName;
		private string shortNameLat;

		protected override string FillFrom_Table
		{
			get { return "vw арточкиёрЋиц"; }
		}

		protected override string ID_Field
		{
			get { return " од арточкиёрЋица"; }
		}

		private const string fullName_field = "ѕолноеЌазвание";
		private const string shortNameRus_field = " раткоеЌазвание–ус";
		private const string shortNameLat_field = " раткоеЌазваниеЋат";
		private const string kpp_field = " ѕѕ";

		#endregion

		#region ACCESSORS

		/// <summary>
		/// полное название
		/// </summary>
		public string FullName
		{
			get
			{
				LoadIfDelayed();
				return fullName;
			}
		}


		/// <summary>
		/// краткое название на латинском €зыке
		/// </summary>
		public string ShortNameLat
		{
			get
			{
				LoadIfDelayed();
				return shortNameLat;
			}
		}

		#endregion

		protected override void Fill( DataRow row )
		{
			base.Fill( row );
			fullName = row.IsNull( fullName_field ) ? "" : (string) row[ fullName_field ];
			shortNameRus = row.IsNull( shortNameRus_field ) ? "" : (string) row[ shortNameRus_field ];
			shortNameLat = row.IsNull( shortNameLat_field ) ? "" : (string) row[ shortNameLat_field ];
			kpp = row.IsNull( kpp_field ) ? "" : (string) row[ kpp_field ];
		}


		public PersonCardJuridical( Person person ) : base( person )
		{
		}
	}
}