using System.Collections.Specialized;
using System.Data;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{
	/// <summary>
	/// Объект - тип склада
	/// </summary>
	public class SkladType: Kesco.Lib.Web.Entities.Entity
	{
		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping
		{
			get{ return defaultMapping; }
		}

		/// <summary>
		/// Виртуальный
		/// </summary>
		public const string _Virt = "-1";

		/// <summary>
		/// Виртуальный "Товары в пути"
		/// </summary>
		public const string _VirtTransfer = "-2";

		/// <summary>
		/// Расчетный счёт (руб.)
		/// </summary>
		public const string _RS = "1";
		/// <summary>
		/// Валютный счёт (в России неиспользуется)
		/// </summary>
		public const string _VS = "2";
		/// <summary>
		/// Валютный транзитный счёт
		/// </summary>
		public const string _VSTranzit = "3";
		/// <summary>
		/// Валютный текушщий счёт
		/// </summary>
		public const string _VSTekusch = "4";
		/// <summary>
		/// Счёт в банке-корреспонденте
		/// </summary>
		public const string _CS = "5";
		/// <summary>
		/// Спец. карточный счёт
		/// </summary>
		public const string _SpecialCS = "6";

		/// <summary>
		/// Депозит счёт
		/// </summary>
		public const string _DepozitCS = "7";

		/// <summary>
		/// Касса
		/// </summary>
		public const string _CashDesk = "11";
		/// <summary>
		/// Лицевой счёт
		/// </summary>
		public const string _PersonalAccount = "12";
		/// <summary>
		/// Склад продуктов
		/// </summary>
		public const string _Sklad = "21";
		/// <summary>
		/// Склад сырья и полуфабрикатов
		/// ( продукт отдан на сторону переработчику )
		/// </summary>
		public const string _SkladMaterials = "22";
		/// <summary>
		/// Склад готовой продукции
		/// ( произведённый продукт )
		/// </summary>
		public const string _SkladProduced = "23";


		public string _Name			{ get{ return GetProp( "name" ); } }
		public string _Resource		{ get{ return GetProp( "resource" ); } }
		public string _Description	{ get{ return GetProp( "description" ); } }

		public override bool New	{ get{ return false; } }
		public string Name			{ get{ return _Name; } }


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( "SELECT * FROM ТипыСкладов WHERE КодТипаСклада=" + _ID, dt );
			if( dt.Rows.Count == 1 )
				Populate( dt.Rows[ 0 ], defaultMapping );
			else
				props[ "unavailable" ] = "1";
		}


		static SkladType()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( "КодТипаСклада", "id" );
			defaultMapping.Add( "ТипСклада", "name" );
			defaultMapping.Add( "Псевдоним", "alias" );
			defaultMapping.Add( "КорневойРесурс", "resource" );
			defaultMapping.Add( "Примечание", "description" );
		}


		public SkladType( string id ) : base( id, "SklType", Kesco.Lib.Web.DataObjectModel.Env.Persons )
		{
			ContextLiver = true;
		}
	}
}
