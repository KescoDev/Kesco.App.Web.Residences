using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Filter;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Persons;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Resources;
using Kesco.Lib.Log;
using Kesco.Lib.Web.Entities;
using DF=Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Filter;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Deliveries
{
	public class Filter : ConfigBasedEntity
	{
		private static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}


		protected override StringDictionary GetDefaultMapping()
		{
			return defaultMapping;
		}


		public override void Save()
		{
			NameValueCollection settings = new NameValueCollection();
			StringDictionary mapping = GetDefaultMapping();

			bool fl = false;

			foreach( DictionaryEntry de in mapping )
			{
				fl = de.Key.ToString().IndexOf( "flag" ) > 0;
				//|| de.Key.ToString().IndexOf("ddf")>0
				//|| de.Key.ToString().IndexOf("vagnum")>0;
				if( fl ) continue;
				settings.Add( (string) de.Key, GetProp( (string) de.Value ) );
			}

			Kesco.Lib.Web.Config.Env.DBM_Config.SaveParameters( clid, settings );
		}

		#region Const filter

		#region Дата отправления

		public string _DateOtpravPT
		{
			get { return GetProp( "f1_1" ); }
			set { SetProp( "f1_1", value ); }
		}

		public string _DateOtpravFrom
		{
			get { return GetProp( "f1_2" ); }
			set { SetProp( "f1_2", value ); }
		}

		public string _DateOtpravTo
		{
			get { return GetProp( "f1_3" ); }
			set { SetProp( "f1_3", value ); }
		}

		public DateTime DateOtpravFrom
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _DateOtpravFrom ); }
		}

		public DateTime DateOtpravTo
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _DateOtpravTo ); }
		}

		#endregion

		public string _VagonNum
		{
			get { return GetProp( "f2" ); }
			set { SetProp( "f2", value ); }
		}

		#endregion

		#region Vkl1

		#region ЖД реестр

		public string _RWReestrFlag
		{
			get { return GetProp( "f3f" ); }
			set { SetProp( "f3f", value ); }
		}

		public string _RWReestrIn
		{
			get { return GetProp( "f3in" ); }
			set { SetProp( "f3in", value ); }
		}

		public string _RWReestr
		{
			get { return GetProp( "f3" ); }
			set { SetProp( "f3", value ); }
		}

		public Doc[] RWReestr
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _RWReestr );
				Doc[] arr = new Doc[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Doc( col[ i ] );
				return arr;
			}
		}

		#endregion

		#region Контракт

		public string _KontractFlag
		{
			get { return GetProp( "f33f" ); }
			set { SetProp( "f33f", value ); }
		}

		public string _KontractIn
		{
			get { return GetProp( "f33in" ); }
			set { SetProp( "f33in", value ); }
		}

		public string _Kontract
		{
			get { return GetProp( "f33" ); }
			set { SetProp( "f33", value ); }
		}

		public Doc[] Kontract
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Kontract );
				Doc[] arr = new Doc[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Doc( col[ i ] );
				return arr;
			}
		}

		#endregion

		#region ЖД накладные

		public string _RWNklFlag
		{
			get { return GetProp( "f4f" ); }
			set { SetProp( "f4f", value ); }
		}

		public string _RWNklIn
		{
			get { return GetProp( "f4in" ); }
			set { SetProp( "f4in", value ); }
		}

		public string _RWNkl
		{
			get { return GetProp( "f4" ); }
			set { SetProp( "f4", value ); }
		}

		public Doc[] RWNkl
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _RWNkl );
				Doc[] arr = new Doc[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Doc( col[ i ] );
				return arr;
			}
		}

		#endregion

		#region Заявки

		public string _ZVKFlag
		{
			get { return GetProp( "f44f" ); }
			set { SetProp( "f44f", value ); }
		}

		public string _ZVKIn
		{
			get { return GetProp( "f44in" ); }
			set { SetProp( "f44in", value ); }
		}

		public string _ZVK
		{
			get { return GetProp( "f44" ); }
			set { SetProp( "f44", value ); }
		}

		public Doc[] ZVK
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _ZVK );
				Doc[] arr = new Doc[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Doc( col[ i ] );
				return arr;
			}
		}

		#endregion

		#region Продавец

		public string _RWProdFlag
		{
			get { return GetProp( "f42f" ); }
			set { SetProp( "f42f", value ); }
		}

		public string _RWProdIn
		{
			get { return GetProp( "f42in" ); }
			set { SetProp( "f42in", value ); }
		}

		public string _RWProd
		{
			get { return GetProp( "f42" ); }
			set { SetProp( "f42", value ); }
		}

		public Person[] RWProd
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _RWProd );
				Person[] arr = new Person[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Person( col[ i ] );
				return arr;
			}
		}

		#endregion

		#region Покупатель

		public string _RWPokFlag
		{
			get { return GetProp( "f43f" ); }
			set { SetProp( "f43f", value ); }
		}

		public string _RWPokIn
		{
			get { return GetProp( "f43in" ); }
			set { SetProp( "f43in", value ); }
		}

		public string _RWPok
		{
			get { return GetProp( "f43" ); }
			set { SetProp( "f43", value ); }
		}

		public Person[] RWPok
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _RWPok );
				Person[] arr = new Person[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Person( col[ i ] );
				return arr;
			}
		}

		#endregion

		#region Грузоотправитель

		public string _GOFlag
		{
			get { return GetProp( "f5f" ); }
			set { SetProp( "f5f", value ); }
		}

		public string _GOIn
		{
			get { return GetProp( "f5in" ); }
			set { SetProp( "f5in", value ); }
		}

		public string _GO
		{
			get { return GetProp( "f5" ); }
			set { SetProp( "f5", value ); }
		}

		public Person[] GO
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _GO );
				Person[] arr = new Person[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Person( col[ i ] );
				return arr;
			}
		}

		#endregion

		#region Грузополучатель

		public string _GPFlag
		{
			get { return GetProp( "f6f" ); }
			set { SetProp( "f6f", value ); }
		}

		public string _GPIn
		{
			get { return GetProp( "f6in" ); }
			set { SetProp( "f6in", value ); }
		}

		public string _GP
		{
			get { return GetProp( "f6" ); }
			set { SetProp( "f6", value ); }
		}

		public Person[] GP
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _GP );
				Person[] arr = new Person[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Person( col[ i ] );
				return arr;
			}
		}

		#endregion

		#region Дата перехода границы

		public string _DateBorderFlag
		{
			get { return GetProp( "f7f" ); }
			set { SetProp( "f7f", value ); }
		}

		public string _DateBorderPT
		{
			get { return GetProp( "f7_1" ); }
			set { SetProp( "f7_1", value ); }
		}

		public string _DateBorderFrom
		{
			get { return GetProp( "f7_2" ); }
			set { SetProp( "f7_2", value ); }
		}

		public string _DateBorderTo
		{
			get { return GetProp( "f7_3" ); }
			set { SetProp( "f7_3", value ); }
		}

		public DateTime DateBorderFrom
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _DateBorderFrom ); }
		}

		public DateTime DateBorderTo
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _DateBorderTo ); }
		}

		#endregion

		#region Пункт отпавления

		public string _GOWeselFlag
		{
			get { return GetProp( "f8f" ); }
			set { SetProp( "f8f", value ); }
		}

		public string _GOWeselIn
		{
			get { return GetProp( "f8in" ); }
			set { SetProp( "f8in", value ); }
		}

		public string _GOWesel
		{
			get { return GetProp( "f8" ); }
			set { SetProp( "f8", value ); }
		}

		public TRWesel[] GOWesel
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _GOWesel );
				TRWesel[] arr = new TRWesel[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new TRWesel( col[ i ] );
				return arr;
			}
		}

		#endregion

		#region Пункт назначения

		public string _GPWeselFlag
		{
			get { return GetProp( "f9f" ); }
			set { SetProp( "f9f", value ); }
		}

		public string _GPWeselIn
		{
			get { return GetProp( "f9in" ); }
			set { SetProp( "f9in", value ); }
		}

		public string _GPWesel
		{
			get { return GetProp( "f9" ); }
			set { SetProp( "f9", value ); }
		}

		public TRWesel[] GPWesel
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _GPWesel );
				TRWesel[] arr = new TRWesel[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new TRWesel( col[ i ] );
				return arr;
			}
		}

		#endregion

		#region Продукты

		public string _MrisSaleFlag
		{
			get { return GetProp( "f10f" ); }
			set { SetProp( "f10f", value ); }
		}

		public string _MrisSaleIn
		{
			get { return GetProp( "f10in" ); }
			set { SetProp( "f10in", value ); }
		}

		public string _MrisSale
		{
			get { return GetProp( "f10" ); }
			set { SetProp( "f10", value ); }
		}

		public Resource[] MrisSale
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _MrisSale );
				Resource[] arr = new Resource[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Resource( col[ i ] );
				return arr;
			}
		}

		#endregion

		#region Вес груза

		public string _KolFlag
		{
			get { return GetProp( "f11f" ); }
			set { SetProp( "f11f", value ); }
		}

		public string _KolFrom
		{
			get { return GetProp( "f11_1" ); }
			set { SetProp( "f11_1", value ); }
		}

		public string _KolTo
		{
			get { return GetProp( "f11_2" ); }
			set { SetProp( "f11_2", value ); }
		}

		public double KolFrom
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( _KolFrom, 0d ); }
		}

		public double KolTo
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( _KolTo, 0d ); }
		}

		#endregion

		#region Изменил

		public string _EmplChangeFlag
		{
			get { return GetProp( "f12f" ); }
			set { SetProp( "f12f", value ); }
		}

		public string _EmplChangeIn
		{
			get { return GetProp( "f12in" ); }
			set { SetProp( "f12in", value ); }
		}

		public string _EmplChange
		{
			get { return GetProp( "f12" ); }
			set { SetProp( "f12", value ); }
		}

		public Kesco.Lib.Web.Corporate.Employee[] EmplChange
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _EmplChange );
				Kesco.Lib.Web.Corporate.Employee[] arr = new Kesco.Lib.Web.Corporate.Employee[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Kesco.Lib.Web.Corporate.Employee( col[ i ] );
				return arr;
			}
		}

		#endregion

		#region Изменено

		public string _DateChangeFlag
		{
			get { return GetProp( "f13f" ); }
			set { SetProp( "f13f", value ); }
		}

		public string _DateChangePT
		{
			get { return GetProp( "f13_1" ); }
			set { SetProp( "f13_1", value ); }
		}

		public string _DateChangeFrom
		{
			get { return GetProp( "f13_2" ); }
			set { SetProp( "f13_2", value ); }
		}

		public string _DateChangeTo
		{
			get { return GetProp( "f13_3" ); }
			set { SetProp( "f13_3", value ); }
		}

		public DateTime DateChangeFrom
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _DateChangeFrom ); }
		}

		public DateTime DateChangeTo
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _DateChangeTo ); }
		}

		#endregion

		#endregion

		#region Vkl2

		#region Акты перемещения

		public string _AktMoveFlag
		{
			get { return GetProp( "f38f" ); }
			set { SetProp( "f38f", value ); }
		}

		public string _AktMoveIn
		{
			get { return GetProp( "f38in" ); }
			set { SetProp( "f38in", value ); }
		}

		public string _AktMove
		{
			get { return GetProp( "f38" ); }
			set { SetProp( "f38", value ); }
		}

		public Doc[] AktMove
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _AktMove );
				Doc[] arr = new Doc[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Doc( col[ i ] );
				return arr;
			}
		}

		#endregion

		#region Дата перемещения

		public string _DateMoveFlag
		{
			get { return GetProp( "f34f" ); }
			set { SetProp( "f34f", value ); }
		}

		public string _DateMovePT
		{
			get { return GetProp( "f34_1" ); }
			set { SetProp( "f34_1", value ); }
		}

		public string _DateMoveFrom
		{
			get { return GetProp( "f34_2" ); }
			set { SetProp( "f34_2", value ); }
		}

		public string _DateMoveTo
		{
			get { return GetProp( "f34_3" ); }
			set { SetProp( "f34_3", value ); }
		}


		public DateTime DateMoveFrom
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _DateMoveFrom ); }
		}

		public DateTime DateMoveTo
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _DateMoveTo ); }
		}

		#endregion

		#region Все груза при перемещении

		public string _KolMoveFlag
		{
			get { return GetProp( "f35f" ); }
			set { SetProp( "f35f", value ); }
		}

		public string _KolMoveFrom
		{
			get { return GetProp( "f35_1" ); }
			set { SetProp( "f35_1", value ); }
		}

		public string _KolMoveTo
		{
			get { return GetProp( "f35_2" ); }
			set { SetProp( "f35_2", value ); }
		}


		public double KolMoveFrom
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( _KolMoveFrom, 0d ); }
		}

		public double KolMoveTo
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( _KolMoveTo, 0d ); }
		}

		#endregion

		#region Склад до перемещения

		public string _SkladMoveFromFlag
		{
			get { return GetProp( "f36f" ); }
			set { SetProp( "f36f", value ); }
		}

		public string _SkladMoveFromIn
		{
			get { return GetProp( "f36in" ); }
			set { SetProp( "f36in", value ); }
		}

		public string _SkladMoveFrom
		{
			get { return GetProp( "f36" ); }
			set { SetProp( "f36", value ); }
		}

		public Sklad2[] SkladMoveFrom
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _SkladMoveFrom );
				Sklad2[] arr = new Sklad2[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Sklad2( col[ i ] );
				return arr;
			}
		}

		#endregion

		#region Склад после перемещения

		public string _SkladMoveToFlag
		{
			get { return GetProp( "f37f" ); }
			set { SetProp( "f37f", value ); }
		}

		public string _SkladMoveToIn
		{
			get { return GetProp( "f37in" ); }
			set { SetProp( "f37in", value ); }
		}

		public string _SkladMoveTo
		{
			get { return GetProp( "f37" ); }
			set { SetProp( "f37", value ); }
		}

		public Sklad2[] SkladMoveTo
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _SkladMoveTo );
				Sklad2[] arr = new Sklad2[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Sklad2( col[ i ] );
				return arr;
			}
		}

		#endregion

		#endregion

		#region Vkl3

		#region Акты слива

		public string _AktSlivFlag
		{
			get { return GetProp( "f14f" ); }
			set { SetProp( "f14f", value ); }
		}

		public string _AktSlivIn
		{
			get { return GetProp( "f14in" ); }
			set { SetProp( "f14in", value ); }
		}

		public string _AktSliv
		{
			get { return GetProp( "f14" ); }
			set { SetProp( "f14", value ); }
		}

		public Doc[] AktSliv
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _AktSliv );
				Doc[] arr = new Doc[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Doc( col[ i ] );
				return arr;
			}
		}

		#endregion

		#region Дата слива

		public string _DateSlivFlag
		{
			get { return GetProp( "f15f" ); }
			set { SetProp( "f15f", value ); }
		}

		public string _DateSlivPT
		{
			get { return GetProp( "f15_1" ); }
			set { SetProp( "f15_1", value ); }
		}

		public string _DateSlivFrom
		{
			get { return GetProp( "f15_2" ); }
			set { SetProp( "f15_2", value ); }
		}

		public string _DateSlivTo
		{
			get { return GetProp( "f15_3" ); }
			set { SetProp( "f15_3", value ); }
		}


		public DateTime DateSlivFrom
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _DateSlivFrom ); }
		}

		public DateTime DateSlivTo
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _DateSlivTo ); }
		}

		#endregion

		#region Все груза при сливе

		public string _KolSlivFlag
		{
			get { return GetProp( "f16f" ); }
			set { SetProp( "f16f", value ); }
		}

		public string _KolSlivFrom
		{
			get { return GetProp( "f16_1" ); }
			set { SetProp( "f16_1", value ); }
		}

		public string _KolSlivTo
		{
			get { return GetProp( "f16_2" ); }
			set { SetProp( "f16_2", value ); }
		}


		public double KolSlivFrom
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( _KolSlivFrom, 0d ); }
		}

		public double KolSlivTo
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( _KolSlivTo, 0d ); }
		}

		#endregion

		#region Склад до слива

		public string _SkladSlivFromFlag
		{
			get { return GetProp( "f17f" ); }
			set { SetProp( "f17f", value ); }
		}

		public string _SkladSlivFromIn
		{
			get { return GetProp( "f17in" ); }
			set { SetProp( "f17in", value ); }
		}

		public string _SkladSlivFrom
		{
			get { return GetProp( "f17" ); }
			set { SetProp( "f17", value ); }
		}

		public Sklad2[] SkladSlivFrom
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _SkladSlivFrom );
				Sklad2[] arr = new Sklad2[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Sklad2( col[ i ] );
				return arr;
			}
		}

		#endregion

		#region Склад после слива

		public string _SkladSlivToFlag
		{
			get { return GetProp( "f18f" ); }
			set { SetProp( "f18f", value ); }
		}

		public string _SkladSlivToIn
		{
			get { return GetProp( "f18in" ); }
			set { SetProp( "f18in", value ); }
		}

		public string _SkladSlivTo
		{
			get { return GetProp( "f18" ); }
			set { SetProp( "f18", value ); }
		}

		public Sklad2[] SkladSlivTo
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _SkladSlivTo );
				Sklad2[] arr = new Sklad2[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Sklad2( col[ i ] );
				return arr;
			}
		}

		#endregion

		#endregion

		#region Vkl4

		#region Акты выполненных работ

		public string _AktUslFlag
		{
			get { return GetProp( "f22f" ); }
			set { SetProp( "f22f", value ); }
		}

		public string _AktUslIn
		{
			get { return GetProp( "f22in" ); }
			set { SetProp( "f22in", value ); }
		}

		public string _AktUsl
		{
			get { return GetProp( "f22" ); }
			set { SetProp( "f22", value ); }
		}

		public Doc[] AktUsl
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _AktUsl );
				Doc[] arr = new Doc[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Doc( col[ i ] );
				return arr;
			}
		}

		#endregion

		#region Дата акта

		public string _AktUslDateFlag
		{
			get { return GetProp( "f23f" ); }
			set { SetProp( "f23f", value ); }
		}

		public string _AktUslDatePT
		{
			get { return GetProp( "f23_1" ); }
			set { SetProp( "f23_1", value ); }
		}

		public string _AktUslDateFrom
		{
			get { return GetProp( "f23_2" ); }
			set { SetProp( "f23_2", value ); }
		}

		public string _AktUslDateTo
		{
			get { return GetProp( "f23_3" ); }
			set { SetProp( "f23_3", value ); }
		}

		public DateTime AktUslDateFrom
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _AktUslDateFrom ); }
		}

		public DateTime AktUslDateTo
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _AktUslDateTo ); }
		}

		#endregion

		#region Исполнитель

		public string _AktIspUslFlag
		{
			get { return GetProp( "f24f" ); }
			set { SetProp( "f24f", value ); }
		}

		public string _AktIspUslIn
		{
			get { return GetProp( "f24in" ); }
			set { SetProp( "f24in", value ); }
		}

		public string _AktIspUsl
		{
			get { return GetProp( "f24" ); }
			set { SetProp( "f24", value ); }
		}

		public Person[] AktIspUsl
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _AktIspUsl );
				Person[] arr = new Person[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Person( col[ i ] );
				return arr;
			}
		}

		#endregion

		#region Заказчик

		public string _AktZakUslFlag
		{
			get { return GetProp( "f25f" ); }
			set { SetProp( "f25f", value ); }
		}

		public string _AktZakUslIn
		{
			get { return GetProp( "f25in" ); }
			set { SetProp( "f25in", value ); }
		}

		public string _AktZakUsl
		{
			get { return GetProp( "f25" ); }
			set { SetProp( "f25", value ); }
		}

		public Person[] AktZakUsl
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _AktZakUsl );
				Person[] arr = new Person[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Person( col[ i ] );
				return arr;
			}
		}

		#endregion

		#region Оказанные услуги

		public string _FactUslFlag
		{
			get { return GetProp( "f26f" ); }
			set { SetProp( "f26f", value ); }
		}

		public string _FactUslIn
		{
			get { return GetProp( "f26in" ); }
			set { SetProp( "f26in", value ); }
		}

		public string _FactUsl
		{
			get { return GetProp( "f26" ); }
			set { SetProp( "f26", value ); }
		}

		public Resource[] FactUsl
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _FactUsl );
				Resource[] arr = new Resource[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Resource( col[ i ] );
				return arr;
			}
		}

		#endregion

		#endregion

		#region Vkl5

		#region ТТН

		public string _TTNFlag
		{
			get { return GetProp( "f19f" ); }
			set { SetProp( "f19f", value ); }
		}

		public string _TTNIn
		{
			get { return GetProp( "f19in" ); }
			set { SetProp( "f19in", value ); }
		}

		public string _TTN
		{
			get { return GetProp( "f19" ); }
			set { SetProp( "f19", value ); }
		}

		public Doc[] TTN
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _TTN );
				Doc[] arr = new Doc[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Doc( col[ i ] );
				return arr;
			}
		}

		#endregion

		#region Дата ттн

		public string _DateTTNFlag
		{
			get { return GetProp( "f20f" ); }
			set { SetProp( "f20f", value ); }
		}

		public string _DateTTNPT
		{
			get { return GetProp( "f20_1" ); }
			set { SetProp( "f20_1", value ); }
		}

		public string _DateTTNFrom
		{
			get { return GetProp( "f20_2" ); }
			set { SetProp( "f20_2", value ); }
		}

		public string _DateTTNTo
		{
			get { return GetProp( "f20_3" ); }
			set { SetProp( "f20_3", value ); }
		}

		public DateTime DateTTNFrom
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _DateTTNFrom ); }
		}

		public DateTime DateTTNTo
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _DateTTNTo ); }
		}

		#endregion

		#region Поставщик

		public string _TTNPostFlag
		{
			get { return GetProp( "f39f" ); }
			set { SetProp( "f39f", value ); }
		}

		public string _TTNPostIn
		{
			get { return GetProp( "f39in" ); }
			set { SetProp( "f39in", value ); }
		}

		public string _TTNPost
		{
			get { return GetProp( "f39" ); }
			set { SetProp( "f39", value ); }
		}

		public Person[] TTNPost
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _TTNPost );
				Person[] arr = new Person[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Person( col[ i ] );
				return arr;
			}
		}

		#endregion

		#region Плательщик

		public string _TTNPlatFlag
		{
			get { return GetProp( "f40f" ); }
			set { SetProp( "f40f", value ); }
		}

		public string _TTNPlatIn
		{
			get { return GetProp( "f40in" ); }
			set { SetProp( "f40in", value ); }
		}

		public string _TTNPlat
		{
			get { return GetProp( "f40" ); }
			set { SetProp( "f40", value ); }
		}

		public Person[] TTNPlat
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _TTNPlat );
				Person[] arr = new Person[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Person( col[ i ] );
				return arr;
			}
		}

		#endregion

		#region Реализованные ресурсы

		public string _SaleResFlag
		{
			get { return GetProp( "f41f" ); }
			set { SetProp( "f41f", value ); }
		}

		public string _SaleResIn
		{
			get { return GetProp( "f41in" ); }
			set { SetProp( "f41in", value ); }
		}

		public string _SaleRes
		{
			get { return GetProp( "f41" ); }
			set { SetProp( "f41", value ); }
		}

		public Resource[] SaleRes
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _SaleRes );
				Resource[] arr = new Resource[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Resource( col[ i ] );
				return arr;
			}
		}

		#endregion


		#region Вес груза в ттн

		public string _KolTTNFlag
		{
			get { return GetProp( "f21f" ); }
			set { SetProp( "f21f", value ); }
		}

		public string _KolTTNFrom
		{
			get { return GetProp( "f21_1" ); }
			set { SetProp( "f21_1", value ); }
		}

		public string _KolTTNTo
		{
			get { return GetProp( "f21_2" ); }
			set { SetProp( "f21_2", value ); }
		}

		public double KolTTNFrom
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( _KolTTNFrom, 0d ); }
		}

		public double KolTTNTo
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( _KolTTNTo, 0d ); }
		}

		#endregion

		#endregion

		#region Manage data

		public string _RowsPerPage
		{
			get { return GetProp( "f27" ); }
			set { SetProp( "f27", value ); }
		}

		public string _IdDDF
		{
			get { return GetProp( "f28f" ); }
			set { SetProp( "f28f", value ); }
		}

		public string _CheckShipColFlag
		{
			get { return GetProp( "f29f" ); }
			set { SetProp( "f29f", value ); }
		}

		public string _ColVisible
		{
			get { return GetProp( "f30" ); }
			set { SetProp( "f30", value ); }
		}

		public string _ColOrder
		{
			get { return GetProp( "f31" ); }
			set { SetProp( "f31", value ); }
		}

		public string _ColSort
		{
			get { return GetProp( "f32" ); }
			set { SetProp( "f32", value ); }
		}

		public Column[] ColVisible
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _ColVisible );
				if( col.Count == 0 ) col = DefaultColumns;
				Column[] arr = new Column[col.Count];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = GetColumn( col[ i ] );
				return arr;
			}
		}

		public StringCollection DefaultColumns
		{
			get
			{
				StringCollection col = new StringCollection();
				Column[] arr = columns;
				for( int i = 0; i < arr.Length; i++ )
					if( arr[ i ].visible )
						col.Add( arr[ i ].key );

				_ColVisible = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
				return col;
			}

		}

		public Column[] ColOrder
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _ColOrder );
				if( col.Count == 0 )
				{
					return columns;
				}
				Column[] arr = new Column[columns.Length];

				for( int i = 0; i < col.Count; i++ )
					arr[ i ] = GetColumn( col[ i ] );

				for( int j = col.Count; j < arr.Length; j++ )
				{
					for( int k = 0; k < columns.Length; k++ )
						if( !IsInArray( arr, columns[ k ].key ) )
						{
							arr[ j ] = GetColumn( columns[ k ].key );
							break;
						}
				}
				return arr;
			}
		}


		public bool IsInArray( Column[] arr, string key )
		{
			for( int i = 0; i < arr.Length; i++ )
				if( arr[ i ] != null && arr[ i ].key.Equals( key ) ) return true;
			return false;
		}

		#endregion

		#region RENDER

		public void RefreshDocDetails( Lib.Web.DataObjectModel.Web.V3.Page page, string _id )
		{
			StringWriter w = new StringWriter();
			RenderDocDetails( page, w, _id );
			page.JS.Write( "document.all('divDoc" + _id + "').innerHTML={0};", page.AddJSArg( w.ToString() ) );
		}


		private void RenderDocDetails( Lib.Web.DataObjectModel.Web.V3.Page page, TextWriter w, string _id )
		{
			Delivery sh = new Delivery( _id );
			if( sh.Unavailable )
			{
				w.Write( "<br><img src='/styles/Warning.gif' border=0/> Отправка вагонов не доступна!" );
				return;
			}

			w.Write( "<table class='grid8' width='100%' height='100%' cellpadding=0 cellspacing=0>" );
			w.Write( "<tr style='height=5px' class='gridHeader'>" );
			w.Write( "<td align='left' width='100%'>" );

			page.RenderLinkDelivery( w, sh._ID );
			w.Write( "<img src='/styles/edit.gif' border=0>" );
			page.RenderLinkEnd( w );
			w.Write( sh._Delivery );
			w.Write( "</td>" );
			w.Write( "<td>" );
			w.Write( "<img src='/styles/cancel.gif' onclick=\"CloseDetails({0},'Doc');\" border=0>", _id );
			w.Write( "</td>" );
			w.Write( "</tr>" );
			w.Write( "<tr>" );
			w.Write( "<td colspan=2 valign='top'>" );
			sh.RenderLinkedDocs( page, w );
			w.Write( "</td>" );
			w.Write( "</tr>" );
			w.Write( "</table>" );
		}


		public void RenderFilterDetails( TextWriter w )
		{
			RenderFilterDetails( w, true );
		}


		public void RenderFilterDetails( TextWriter w, bool close )
		{
			CellContainerDeliveries c = new CellContainerDeliveries( "Header", "groupHeader" );
			bool group = false;

			c.AddHeader( "Для данной выборки установлен фильтр по следующим параметрам:", close ? "/styles/cancel.gif" : null );

			#region Постоянная фильтрация

			if( _VagonNum.Length > 0 ){c.AddGroup( "Номер вагона: ", "начинается или равен " + _VagonNum );group = true;}
			if( _DateOtpravFrom.Length > 0 || _DateOtpravTo.Length > 0 ) {c.AddFilterDetailsDateInterval( "Дата отправления", _DateOtpravFrom.Length > 0 ? DateOtpravFrom : DateTime.MinValue, _DateOtpravTo.Length > 0 ? DateOtpravTo : DateTime.MinValue, _DateOtpravPT ); group = true; }

			if( group ) c.AddSeparator(); group = false;

			#endregion

			#region Отправка

			if (UseParam( _RWReestrFlag )) {  c.AddFilterDetailsDocs( "ЖД Реестр ", _RWReestr.Length > 0 ? _RWReestr : null, _RWReestrIn ); group = true;}
			if (UseParam( _ZVKFlag )) { c.AddFilterDetailsDocs( "Заявки", _ZVK.Length > 0 ? _ZVK : null, _ZVKIn ); group = true;}

			if (UseParam( _RWNklFlag )) { c.AddFilterDetailsDocs( "ЖД накладные", _RWNkl.Length > 0 ? _RWNkl : null, _RWNklIn ); group = true;}
			if (UseParam( _DateBorderFlag )) { c.AddFilterDetailsDateInterval( "Дата перехода границы", _DateBorderFrom.Length > 0 ? DateBorderFrom : DateTime.MinValue, _DateBorderTo.Length > 0 ? DateBorderTo : DateTime.MinValue, _DateBorderPT ); group = true;}
			if (UseParam( _KontractFlag )) { c.AddFilterDetailsDocs( "Договора в ЖД накладных", _Kontract.Length > 0 ? _Kontract : null, _KontractIn ); group = true;}
			if (UseParam( _RWProdFlag)) { c.AddFilterDetailsPerson( "Продавцы в ЖД накладных", _RWProd.Length > 0 ? _RWProd : null, _RWProdIn ); group = true;}
			if (UseParam( _RWPokFlag)) { c.AddFilterDetailsPerson( "Покупатели в ЖД накладных", _RWPok.Length > 0 ? _RWPok : null, _RWPokIn ); group = true;}
			if (UseParam( _GOFlag )) { c.AddFilterDetailsPerson( "Грузоотпровитель", _GO.Length > 0 ? _GO : null, _GOIn ); group = true;}
			if (UseParam( _GPFlag )) { c.AddFilterDetailsPerson( "Грузополучатель", _GP.Length > 0 ? _GP : null, _GPIn ); group = true; }

			if (UseParam( _GOWeselFlag )) { c.AddFilterDetailsWesel( "Пункт отправления", _GOWesel.Length > 0 ? _GOWesel : null, _GOWeselIn ); group = true;}
			if (UseParam( _GPWeselFlag )) { c.AddFilterDetailsWesel( "Пункт назначения", _GPWesel.Length > 0 ? _GPWesel : null, _GPWeselIn ); group = true;}

			if (UseParam( _MrisSaleFlag )) { c.AddFilterDetailsResource( "Продукты в отправке", _MrisSale.Length > 0 ? _MrisSale : null, _MrisSaleIn ); group = true;}
			if (UseParam( _KolFlag )) { c.AddFilterDetailsAmount( "Вес груза в вагоне", _KolFrom, _KolTo ); group = true;}

			if (UseParam( _EmplChangeFlag )) { c.AddFilterDetailsEmployee( _EmplChange.Length > 0 ? _EmplChange : null, _EmplChangeIn ); group = true;}
			if (UseParam( _DateChangeFlag )) { c.AddFilterDetailsDateInterval( "Изменено", _DateChangeFrom.Length > 0 ? DateChangeFrom : DateTime.MinValue, _DateChangeTo.Length > 0 ? DateChangeTo : DateTime.MinValue, _DateChangePT ); group = true;}

			if( group ) c.AddSeparator(); group = false;

			#endregion

			#region Перемещение
			if (UseParam( _AktMoveFlag )) { c.AddFilterDetailsDocs( "Акты пермещения", _AktMove.Length > 0 ? _AktMove : null, _AktMoveIn ); group = true;}
			if (UseParam( _DateMoveFlag )) { c.AddFilterDetailsDateInterval( "Дата перемещения", _DateMoveFrom.Length > 0 ? DateMoveFrom : DateTime.MinValue, _DateMoveTo.Length > 0 ? DateMoveTo : DateTime.MinValue, _DateMovePT ); group = true;}
			if (UseParam( _KolMoveFlag )) { c.AddFilterDetailsAmount( "Вес груза при перемещении", _KolMoveFrom, _KolMoveTo ); group = true;}
			if (UseParam( _SkladMoveFromFlag )) { c.AddFilterDetailsSklad( "Склад до перемещения", _SkladMoveFrom.Length > 0 ? _SkladMoveFrom : null, _SkladMoveFromIn ); group = true;}
			if (UseParam( _SkladMoveToFlag )) { c.AddFilterDetailsSklad( "Склад после перемещения", _SkladMoveTo.Length > 0 ? _SkladMoveTo : null, _SkladMoveToIn ); group = true;}

			if( group ) c.AddSeparator(); group = false;

			#endregion

			#region Слив
			if (UseParam( _AktSlivFlag )) { c.AddFilterDetailsDocs( "Акты слива", _AktSliv.Length > 0 ? _AktSliv : null, _AktSlivIn ); group = true;}
			if (UseParam( _DateSlivFlag )) { c.AddFilterDetailsDateInterval( "Дата слива", _DateSlivFrom.Length > 0 ? DateSlivFrom : DateTime.MinValue, _DateSlivTo.Length > 0 ? DateSlivTo : DateTime.MinValue, _DateSlivPT ); group = true;}
			if (UseParam( _KolSlivFlag )) { c.AddFilterDetailsAmount( "Вес груза при сливе", _KolSlivFrom, _KolSlivTo ); group = true;}
			if (UseParam( _SkladSlivFromFlag )) { c.AddFilterDetailsSklad( "Склад до слива", _SkladSlivFrom.Length > 0 ? _SkladSlivFrom : null, _SkladSlivFromIn ); group = true;}
			if (UseParam( _SkladSlivToFlag )) { c.AddFilterDetailsSklad( "Склад после слива", _SkladSlivTo.Length > 0 ? _SkladSlivTo : null, _SkladSlivToIn ); group = true;}

			if( group ) c.AddSeparator(); group = false;

			#endregion

			#region Услуги

			if (UseParam( _AktUslFlag )) { c.AddFilterDetailsDocs( "Акты выполненных работ", _AktUsl.Length > 0 ? _AktUsl : null, _AktUslIn ); group = true;}
			if (UseParam( _AktUslDateFlag )) { c.AddFilterDetailsDateInterval( "Дата акта",  _AktUslDateFrom.Length>0 ? AktUslDateFrom : DateTime.MinValue, _AktUslDateTo.Length>0 ? AktUslDateTo : DateTime.MinValue, _AktUslDatePT ); group = true;}
			if (UseParam( _AktIspUslFlag )) { c.AddFilterDetailsPerson( "Исполнитель", _AktIspUsl.Length > 0 ? _AktIspUsl : null, _AktIspUslIn ); group = true;}
			if (UseParam( _AktZakUslFlag )) { c.AddFilterDetailsPerson( "Заказчик", _AktZakUsl.Length > 0 ? _AktZakUsl : null, _AktZakUslIn ); group = true;}
			if (UseParam( _FactUslFlag )) { c.AddFilterDetailsResource( "Услуги", _FactUsl.Length > 0 ? _FactUsl : null, _FactUslIn ); group = true;}

			if( group ) c.AddSeparator(); group = false;

			#endregion

			#region Реализация

			if(UseParam( _TTNFlag )) c.AddFilterDetailsDocs( "ТТН", _TTN.Length > 0 ? _TTN : null, _TTNIn );
			if(UseParam( _DateTTNFlag )) c.AddFilterDetailsDateInterval( "Дата ТТН", _DateTTNFrom.Length>0 ? DateTTNFrom : DateTime.MinValue,  _DateTTNTo.Length>0 ? DateTTNTo : DateTime.MinValue, _DateTTNPT );
			if(UseParam( _TTNPostFlag )) c.AddFilterDetailsPerson( "Поставщик ТТН", _TTNPost.Length > 0 ? _TTNPost : null, _TTNPostIn );
			if(UseParam( _TTNPlatFlag )) c.AddFilterDetailsPerson( "Плательщик ТТН", _TTNPlat.Length > 0 ? _TTNPlat : null, _TTNPlatIn );
			if(UseParam( _SaleResFlag )) c.AddFilterDetailsResource( "Продукты в ТТН", _SaleRes.Length > 0 ? _SaleRes : null, _SaleResIn );
			if(UseParam( _KolTTNFlag )) c.AddFilterDetailsAmount( "Вес груза в ТТН", _KolTTNFrom, _KolTTNTo );

			#endregion


			c.RenderOutput( w );
		}

		#endregion

		#region Search

		public void Search( Lib.Web.DataObjectModel.Web.V3.Page page, TextWriter w, ref string _pageNum, ref string _itemsPerPage, ref string _pageCount, out string _sRes, string showSql)
		{
			if( _pageNum.Length == 0 ) _pageNum = "1";
			if( _itemsPerPage.Length == 0 ) _itemsPerPage = "2";
			_sRes = "0";

			int pageNum = int.Parse( _pageNum );
			int itemsPerPage = int.Parse( _itemsPerPage );
			string _whereSQL = WhereClauseAdd();
			string _options =" OPTION (MAXDOP 1)";
			string sqlClause=string.Format( FQuery.MainQuery, (_whereSQL.Length>0?" AND ":"") + _whereSQL);

			if (showSql.Equals("1"))
			{
				page.JS.Write(@"document.all('divSql').style.display=""block"";");
				page.JS.Write(@"document.all('divSql').innerText=""{0}"";",sqlClause.Replace((char)13,'\\')) ;
			}
			else
			{
				page.JS.Write(@"document.all('divSql').style.display=""none"";");
				page.JS.Write(@"document.all('divSql').innerText="""";") ;
			}

			StringBuilder sql = new StringBuilder();
			SqlConnection cn = new SqlConnection( Kesco.Lib.Web.Config.Settings.DS_document );

			sql.Append(sqlClause);
			OrderByClauseAdd( sql );

			sql.Append(_options);

			SqlCommand cm = new SqlCommand( sql.ToString(), cn );
			cm.CommandTimeout = 600;
			SqlDataReader r = null;

			if( _whereSQL.Length > 0 && _IdDDF.Equals( "0" ) )
				w.Write( @"<table><tr><td ><font color=red><<Установлен фильтр>></font></td><td><IMG src=""/styles/Detail.gif"" style=""cursor:hand;"" alt=""показать установки фильтра"" onclick=""ShowFilterInfo(1)"" align=absMiddle>" + "&nbsp;&nbsp|&nbsp;&nbsp<A onclick=\"SetDefaultStyle(1,'vkl1',0);\" href=\"#\" ><IMG src=\"/styles/delete.gif\" border=0 align=absMiddle>Очистить фильтр</A></td></tr>" );

			int index = ( pageNum - 1 ) * itemsPerPage;

			int i = 0;
			int n = 0;
			double kolAll=0;
			try
			{
				cn.Open();
				r = cm.ExecuteReader();

				w.Write( @"<table id=""tblSearchRes"" class='grid8' onclick=""ShowTab(0);"">" );

				bool fl = true;
				while( r.Read() )
				{
					if( i >= index && n < itemsPerPage )
					{
						if( fl )
						{
							Search_AddHeaderTR(w);
							fl = false;
						}
						Search_AddDataTR( page, w, r );
						n++;
					}
					kolAll += System.Convert.ToDouble(r.GetValue(r.GetOrdinal("Количество")));
					i++;
				}

				if( i > 0 && columns.Length>0 )
				{
					w.Write("<tr>");
						w.Write("<td colspan={0} align='right' noWrap>", ColVisible.Length+2) ;
								w.Write("<b>Итого по отправленным вагонам:&nbsp;");
									Lib.Web.DataObjectModel.Web.V3.Page.RenderNumber(w,  Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(kolAll, 3), 3);
								w.Write("</b>");
						w.Write("</td>");
					w.Write("</tr>");
				}
				w.Write( "</table>" );

				if( i == 0 )
				{
					w.Write( "<br><br>" );
					w.Write( "<table width='100%'>" );
						w.Write( "<tr>" );
							w.Write( "<td align='right' width='30%'>" );
								w.Write( "<img src='/styles/Warning.gif'>" );
							w.Write( "</td>" );
							w.Write( "<td align='left'>" );
								w.Write( "Отсутствуют данные, удовлетворяющие условиям фильтрации!" );
							w.Write( "</td>" );
						w.Write( "</tr>" );
					w.Write( "</table>" );
				}

				_pageCount = ( (int) Math.Ceiling( (double) i / (double) itemsPerPage ) ).ToString();
				_pageNum = ( pageNum == 0 ) ? "1" : pageNum.ToString();
				_itemsPerPage = itemsPerPage.ToString();
				_sRes = i.ToString();
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				if( r != null ) r.Close();
				cn.Close();
			}
		}


		private void Search_AddHeaderTR(TextWriter w)
		{
			w.Write( @"<tr id=""trSearchHeader"" class='gridHeader'>" );
			w.Write( "<td><input type='checkbox' id='chkAll' name='dlchk' onclick=\"CheckAll(this.checked?1:0);\" title=\"пометить все записи на текущей странице\"></td>" );
			w.Write( "<td></td>" );
			for( int i = 0; i < ColOrder.Length; i++ )
				if( IsInArray( columns, ColOrder[ i ].key ) && IsInArray( ColVisible, ColOrder[ i ].key ) ) ColOrder[ i ].RenderDataCaption( w );
			w.Write( "</tr>" );
		}


		private void Search_AddDataTR( Lib.Web.DataObjectModel.Web.V3.Page page, TextWriter w, SqlDataReader r )
		{
			w.Write( "<tr>" );
			w.Write( "<td align='center'>" );
			w.Write( "<input type='checkbox' id='{0}' name='dlchk' {1} onclick=\"doSrvCmd('CheckDoc',{0},this.checked);\">",
				r[ "КодОтправкиВагона" ].ToString(), ( GetCheckDelivery( r[ "КодОтправкиВагона" ].ToString() ) ? "checked" : "" ) );
			w.Write( "</td>" );
			w.Write( "<td align='center'>" );
			w.Write( "<a href='#' onclick=\"ShowDocDetails({0});\" title='показать детализацию по документам'><img src='/styles/detail.gif'></a>",
				r[ "КодОтправкиВагона" ].ToString() );
			w.Write( "<div id='divDoc{0}' onmousedown='Move(this);' style='DISPLAY: none; WIDTH: 400px; POSITION: absolute; HEIGHT: 75px; BACKGROUND-COLOR: white'></div>", r[ "КодОтправкиВагона" ].ToString() );
			w.Write( "</td>" );
			for( int i = 0; i < ColOrder.Length; i++ )
				if( IsInArray( columns, ColOrder[ i ].key ) && IsInArray( ColVisible, ColOrder[ i ].key ) )
					ColOrder[ i ].RenderData( page, w, r );
			w.Write( "</tr>" );
		}


		private bool GetCheckDelivery( string _id )
		{
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _CheckShipColFlag );

			bool ret = false;

			if( col.Count > 0 ) ret = col.Contains( _id );

			return ret;
		}


		private void OrderByClauseAdd( StringBuilder sql )
		{
			if( _ColSort.Length == 0 ) sql.Append( " ORDER BY ДатаОтправления DESC " );
			else sql.AppendFormat( " ORDER BY {0}", _ColSort );
		}


		private bool UseParam( string param )
		{
			return param.Length > 0 && !param.Equals( "0" );
		}


		private string WhereClauseAdd()
		{
			return WhereClauseAdd( true );
		}


		private string WhereClauseAdd( bool fl )
		{
			_IdDDF = "0";
			StringBuilder sql = new StringBuilder();
			StringBuilder sqlSub =null;
			string q="";

			#region MainFilter

			// номер вагона
			if( _VagonNum.Length > 0 )
			{
				sql.AppendFormat( "{1} (DF.НомерВагона LIKE '{0}%')", _VagonNum, (sql.Length>0?" AND ":"") );
				_IdDDF = "1";
			}
			// дата отправления
			if( _DateOtpravFrom.Length > 0 || _DateOtpravTo.Length > 0 )
			{
				if( _DateOtpravFrom.Length > 0 && _DateOtpravTo.Length > 0 )
					sql.AppendFormat( "{2} (DF.ДатаОтправления BETWEEN '{0}' AND '{1}')", _DateOtpravFrom, _DateOtpravTo, (sql.Length>0?" AND ":"") );
				else if( _DateOtpravFrom.Length > 0 && _DateOtpravTo.Length == 0 )
					sql.AppendFormat( "{1} (DF.ДатаОтправления >= '{0}')", _DateOtpravFrom, (sql.Length>0?" AND ":""));
				else if( _DateOtpravFrom.Length == 0 && _DateOtpravTo.Length > 0 )
					sql.AppendFormat( "{1} (DF.ДатаОтправления <= '{0}')", _DateOtpravTo, (sql.Length>0?" AND ":""));

				_IdDDF = "1";
			}
			#endregion

			#region Vkl1 отправка

			if( UseParam( _RWReestrFlag ))
			{
				if( _RWReestr.Length > 0 )
					sql.AppendFormat( @"{2} EXISTS(SELECT * FROM vwСвязиДокументов СД (nolock) --с указанными жд реестрами
																INNER JOIN vwДокументы Д (nolock) ON СД.КодДокументаОснования=Д.КодДокумента
											WHERE КодПоляДокумента=886 AND Д.НомерДокумента=DF.НомерДокумента
												AND КодДокументаВытекающего {0} IN ({1}))", ( _RWReestrIn.Equals( "2" ) ? "NOT" : "" ), _RWReestr, ( sql.Length > 0 ) ? " AND " : " " );
				else
					sql.AppendFormat( @"{1} {0} EXISTS(SELECT * FROM vwСвязиДокументов СД (nolock) --накладные без жд реестров
																		INNER JOIN vwДокументы Д (nolock) ON СД.КодДокументаОснования=Д.КодДокумента
														WHERE КодПоляДокумента=886 AND Д.НомерДокумента=DF.НомерДокумента)",
						( _RWReestrIn.Equals( "2" ) ? "" : "NOT" ), ( sql.Length > 0 ) ? " AND " : " " );

				_IdDDF = "0";

			}
			if(UseParam( _ZVKFlag ))
			{
				if (_ZVK.Length > 0)
					sql.AppendFormat( @"{2} EXISTS(SELECT 1 FROM vwСвязиДокументов СД (nolock)	
																	INNER JOIN vwДокументы Д (nolock) ON СД.КодДокументаОснования=Д.КодДокумента		
													WHERE КодПоляДокумента = 886 AND Д.НомерДокумента=DF.НомерДокумента
															AND EXISTS ( SELECT 1 FROM vwСвязиДокументов СЗВК (nolock)
																						INNER JOIN vwДокументы ДЗВК (nolock) ON СЗВК.КодДокументаОснования=ДЗВК.КодДокумента AND СЗВК.КодДокументаВытекающего=СД.КодДокументаВытекающего
																		WHERE КодТипаДокумента IN (	SELECT Child.КодТипаДокумента FROM ТипыДокументов Parent
																										INNER JOIN ТипыДокументов Child ON Parent.L<=Child.L AND Parent.R >=Child.R
																									WHERE Parent.КодТипаДокумента = {3} )
																				AND СЗВК.КодДокументаОснования {0} IN ({1}) ))",
						( _ZVKIn.Equals( "2" ) ? "NOT" : "" ), _ZVK, ( sql.Length > 0 ? " AND " : " "), Kesco.Lib.Web.DocTypes.DocType._ZVK );
				else
					sql.AppendFormat( @"{0} EXISTS(SELECT 1 FROM vwСвязиДокументов СД (nolock)	
																	INNER JOIN vwДокументы Д (nolock) ON СД.КодДокументаОснования=Д.КодДокумента		
													WHERE КодПоляДокумента = 886 AND Д.НомерДокумента=DF.НомерДокумента
															AND {1} EXISTS ( SELECT 1 FROM vwСвязиДокументов СЗВК (nolock)
																						INNER JOIN vwДокументы ДЗВК (nolock) ON СЗВК.КодДокументаОснования=ДЗВК.КодДокумента AND СЗВК.КодДокументаВытекающего=СД.КодДокументаВытекающего
																		WHERE КодТипаДокумента IN (	SELECT Child.КодТипаДокумента FROM ТипыДокументов Parent
																										INNER JOIN ТипыДокументов Child ON Parent.L<=Child.L AND Parent.R >=Child.R
																									WHERE Parent.КодТипаДокумента = {2} )))",
						( sql.Length > 0 ? " AND " : " "), ( _ZVKIn.Equals( "2" ) ? "" : "NOT" ), Kesco.Lib.Web.DocTypes.DocType._ZVK );


				_IdDDF = "0";
			}

			#region Реквизиты жд накладной

			//ЖД накладные
			if (UseParam(_RWNklFlag))
			{
				if (_RWNkl.Length>0)
					sql.AppendFormat("{2} DF.НомерДокумента {0} IN (SELECT НомерДокумента FROM vwДокументы (nolock) WHERE КодДокумента IN ({1}))",(_RWNklIn.Equals("2")?"NOT":""),_RWNkl,(sql.Length>0)?" AND ":" ");
				else
					sql.AppendFormat("{1} NULLIF(DF.НомерДокумента,'') IS {0} NULL",(_RWNklIn.Equals("2")?"NOT":""),(sql.Length>0)?" AND ":" ");
				_IdDDF="0";
			}


			if (UseParam(_KontractFlag)||UseParam(_RWProdFlag)||UseParam(_RWPokFlag)||UseParam(_GOFlag)||UseParam(_GPFlag)||UseParam(_DateBorderFlag))
			{
				sqlSub=new StringBuilder();
				string _dtDoc = _DateOtpravFrom;

				if (_dtDoc.Length == 0) _dtDoc =  Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Today.AddMonths(-3));

				q="";


				//ограничиваем список накладных или уставновленной датой начала периода фильтрации отправок или,
				//если эта дата не установлена от текущей даты отнимаем 6 месяцев

				sqlSub=sqlSub.Remove(0,sqlSub.Length);
				sqlSub.AppendFormat(" AND (DD.ДатаДокумента >= '{0}')", _dtDoc);
				q+=sqlSub.ToString();

				if (UseParam(_RWProdFlag))
				{
					sqlSub=sqlSub.Remove(0,sqlSub.Length);
					if (_RWProd.Length>0)
						sqlSub.AppendFormat(@" AND (DD.КодЛица1 {1} IN ({0}))", _RWProd, _RWProdIn.Equals("2")?"NOT":"");
					else
						sqlSub.AppendFormat(" AND (DD.КодЛица1 IS {0} NULL)",_RWProdIn.Equals("2")?"":"NOT");

					q+=sqlSub.ToString();
				}

				if (UseParam(_RWPokFlag))
				{
					sqlSub=sqlSub.Remove(0,sqlSub.Length);

					if (_RWPok.Length>0)
						sqlSub.AppendFormat(@" AND (DD.КодЛица2 {1} IN ({0}))", _RWPok, _RWPokIn.Equals("2")?"NOT":"");
					else
						sqlSub.AppendFormat(" AND (DD.КодЛица2 IS {0} NULL)",_RWPokIn.Equals("2")?"":"NOT");

					q+=sqlSub.ToString();
				}

				if (UseParam(_GOFlag))
				{
					sqlSub=sqlSub.Remove(0,sqlSub.Length);
					if (_GO.Length>0)
						sqlSub.AppendFormat(@" AND (DD.КодЛица3 {1} IN ({0}))", _GO, _GOIn.Equals("2")?"NOT":"");
					else
						sqlSub.AppendFormat(" AND (DD.КодЛица3 IS {0} NULL)" ,_GOIn.Equals("2")?"":"NOT");

					q+=sqlSub.ToString();
				}

				if (UseParam(_GPFlag))
				{	sqlSub=sqlSub.Remove(0,sqlSub.Length);
					if (_GP.Length>0)
						sqlSub.AppendFormat(@" AND (DD.КодЛица4 {1} IN ({0}))", _GP, _GPIn.Equals("2")?"NOT":"");
					else
						sqlSub.AppendFormat(" AND (DD.КодЛица4 IS {0} NULL)",_GPIn.Equals("2")?"":"NOT");

					q+=sqlSub.ToString();
				}

				if (UseParam(_DateBorderFlag))
				{
					sqlSub=sqlSub.Remove(0,sqlSub.Length);

					if (_DateBorderFrom.Length>0&&_DateBorderTo.Length>0)
						sqlSub.AppendFormat(" AND (DD.Дата2 BETWEEN '{0}' AND '{1}')",_DateBorderFrom, _DateBorderTo);
					else if (_DateBorderFrom.Length>0 && _DateBorderTo.Length==0)
						sqlSub.AppendFormat(" AND (DD.Дата2 >= '{0}')",_DateBorderFrom);
					else if (_DateBorderFrom.Length==0 && _DateBorderTo.Length>0)
						sqlSub.AppendFormat(" AND (DD.Дата2 <= '{0}')",_DateBorderTo);
					else
						sqlSub.AppendFormat(" AND (DD.Дата2 IS NULL)");

					q+=sqlSub.ToString();
				}

				if (UseParam(_KontractFlag))
				{
					sqlSub=sqlSub.Remove(0,sqlSub.Length);
					if (_Kontract.Length>0)
						sqlSub.AppendFormat(@" AND EXISTS(SELECT * FROM vwСвязиДокументов СД (nolock)
															WHERE СД.КодПоляДокумента=916 AND СД.КодДокументаВытекающего=DD._КодДокумента
																AND КодДокументаОснования {1} IN ({0}))",_Kontract, _KontractIn.Equals("2")?"NOT":"");
					else
						sqlSub.AppendFormat(@" AND {0} EXISTS(SELECT * FROM vwСвязиДокументов СД (nolock)
																WHERE СД.КодПоляДокумента=916 AND СД.КодДокументаВытекающего=DD._КодДокумента)", _KontractIn.Equals("2")?"NOT":"");


					q+=sqlSub.ToString();
				}

				sql.AppendFormat((sql.Length>0?" AND ":"") + FQuery.ДокументыДанные_Exists, "DD.КодТипаДокумента="+Kesco.Lib.Web.DocTypes.DocType._RWNakladnaya + " AND DD.НомерДокумента=DF.НомерДокумента" + q);
				_IdDDF="0";
			}

			#endregion

			#region Транспортные узлы

			//пункт отправления
			if (_GOWeselFlag.Length>0&&!_GOWeselFlag.Equals("0"))
			{
				if (_GOWesel.Length>0)
					sql.AppendFormat("{2} (DF.КодТУзлаОтправления {0} IN ({1}))",(_GOWeselIn.Equals("2")?"NOT":""),_GOWesel,(sql.Length>0?" AND ":""));
				else
					sql.AppendFormat("{1} (DF.КодТУзлаОтправления IS {0} NULL)",(_GOWeselIn.Equals("2")?"NOT":""),(sql.Length>0?" AND ":""));
				_IdDDF="0";
			}

			//пункт назначения
			if (_GPWeselFlag.Length>0&&!_GPWeselFlag.Equals("0"))
			{
				if (_GPWesel.Length>0)
					sql.AppendFormat("{2} (DF.КодТУзлаНазначения {0} IN ({1}))",(_GPWeselIn.Equals("2")?"NOT":""),_GPWesel,(sql.Length>0?" AND ":""));
				else
					sql.AppendFormat("{1} (DF.КодТУзлаНазначения IS {0} NULL)",(_GPWeselIn.Equals("2")?"NOT":""),(sql.Length>0?" AND ":""));
				_IdDDF="0";
			}

			#endregion

			#region Продукты

			//продукт
			if (_MrisSaleFlag.Length>0&&!_MrisSaleFlag.Equals("0"))
			{
				if (_MrisSale.Length>0)
					sql.AppendFormat("{2} (DF.КодРесурса {0} IN({1}))",(_MrisSaleIn.Equals("2")?"NOT":""),_MrisSale,(sql.Length>0?" AND ":""));
				else
					sql.AppendFormat("{1} (DF.КодРесурса IS {0} NULL)",(_MrisSaleIn.Equals("2")?"NOT":""),(sql.Length>0?" AND ":""));
				_IdDDF="0";
			}

			//Количество
			if (_KolFlag.Length>0&&!_KolFlag.Equals("0"))
			{
				if (_KolFrom.Length>0&&_KolTo.Length>0)
					sql.AppendFormat("{2} (DF.Количество BETWEEN {0} AND {1})", KolFrom.ToString().Replace(',','.'), KolTo.ToString().Replace(',','.'),(sql.Length>0?" AND ":""));
				else if (_KolFrom.Length>0 && _KolTo.Length==0)
					sql.AppendFormat("{1} (DF.Количество >= {0})",KolFrom.ToString().Replace(',','.'),(sql.Length>0?" AND ":""));
				else if (_KolFrom.Length==0 && _KolTo.Length>0)
					sql.AppendFormat("{1} (DF.Количество <= {0})",KolTo.ToString().Replace(',','.'),(sql.Length>0?" AND ":""));
				else
					sql.AppendFormat("{0} (DF.Количество IS NULL)",(sql.Length>0?" AND ":""));

				_IdDDF="0";
			}

			#endregion

			#region Изменил/Изменено

			//изменил
			if (_EmplChangeFlag.Length>0&&!_EmplChangeFlag.Equals("0"))
			{
				if (_EmplChange.Length>0)
					sql.AppendFormat("{2}(DF.Изменил {0} IN({1}) )",(_EmplChangeIn.Equals("2")?"NOT":""),_EmplChange,(sql.Length>0?" AND ":""));
				else
					sql.AppendFormat("{1}(DF.Изменил IS {0} NULL)",(_EmplChangeIn.Equals("2")?"NOT":""),(sql.Length>0?" AND ":""));
				_IdDDF="0";
			}

			//изменено
			if (_DateChangeFlag.Length>0&&!_DateChangeFlag.Equals("0"))
			{
				if (_DateChangeFrom.Length>0&&_DateChangeTo.Length>0)
					sql.AppendFormat("{2}('{0}' <= DF.Изменено AND DF.Изменено < '{1}')",
						_DateChangeFrom, 
						Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateChangeTo).AddDays(1)) ,(sql.Length>0?" AND ":""));
				else if (_DateChangeFrom.Length>0 && _DateChangeTo.Length==0)
					sql.AppendFormat("{1}(DF.Изменено >= '{0}')",_DateChangeFrom,(sql.Length>0?" AND ":""));
				else if (_DateChangeFrom.Length==0 && _DateChangeTo.Length>0)
					sql.AppendFormat("{1}(DF.Изменено < '{0}')",Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_DateChangeTo).AddDays(1)),(sql.Length>0?" AND ":""));
				else
					sql.AppendFormat("{0}(DF.Изменено IS NULL)",(sql.Length>0?" AND ":""));

				_IdDDF="0";
			}

			#endregion

			#endregion

			#region Vkl2 перемещение

			if (UseParam(_AktMoveFlag)|| UseParam(_DateMoveFlag) || UseParam(_KolMoveFlag) || UseParam(_SkladMoveFromFlag) || UseParam(_SkladMoveToFlag))
			{
				sqlSub=new StringBuilder();

				sqlSub.AppendFormat(FQuery.ДвиженияНаСкладах_Exists, FQuery.Документы_Join, " AND D.КодТипаДокумента="+Kesco.Lib.Web.DocTypes.DocType._ActPPT);
				q=sqlSub.ToString();

				#region Акты перемещения
				if (UseParam(_AktMoveFlag))
				{
					if (_AktMove.Length>0)
						sqlSub.AppendFormat(@" AND (DS.КодДокумента {1} IN ({0}))", _AktMove, _AktMoveIn.Equals("2")?"NOT":"");
					else
					{
						sqlSub=sqlSub.Remove(0,sqlSub.Length);
						sqlSub.AppendFormat(" {0} " + q,_AktMoveIn.Equals("2")?"":"NOT");
					}
					q=sqlSub.ToString();
				}
				#endregion

				#region Период перемещения
				if (UseParam(_DateMoveFlag))
				{
					sqlSub=sqlSub.Remove(0,sqlSub.Length);

					if (_DateMoveFrom.Length>0&&_DateMoveTo.Length>0)
						sqlSub.AppendFormat(q + " AND (D.ДатаДокумента BETWEEN '{0}' AND '{1}')",_DateMoveFrom, _DateMoveTo);
					else if (_DateMoveFrom.Length>0 && _DateMoveTo.Length==0)
						sqlSub.AppendFormat(q + " AND (D.ДатаДокумента >= '{0}')",_DateMoveFrom);
					else if (_DateMoveFrom.Length==0 && _DateMoveTo.Length>0)
						sqlSub.AppendFormat(q + " AND (D.ДатаДокумента <= '{0}')",_DateMoveTo);
					else
						sqlSub.AppendFormat(q + " AND (D.ДатаДокумента IS NULL)");

					q=sqlSub.ToString();
				}
				#endregion

				#region Количество перемещения
				if (UseParam(_KolMoveFlag))
				{
					sqlSub=sqlSub.Remove(0,sqlSub.Length);

					if (_KolMoveFrom.Length>0&&_KolMoveTo.Length>0)
						sqlSub.AppendFormat(q + " AND (DS.Количество BETWEEN {0} AND {1})", KolMoveFrom.ToString().Replace(',','.'), KolMoveTo.ToString().Replace(',','.'));
					else if (_KolMoveFrom.Length>0 && _KolMoveTo.Length==0)
						sqlSub.AppendFormat(q + " AND (DS.Количество >= {0})",KolMoveFrom.ToString().Replace(',','.'));
					else if (_KolMoveFrom.Length==0 && _KolMoveTo.Length>0)
						sqlSub.AppendFormat(q + " AND (DS.Количество <= {0})",KolMoveTo.ToString().Replace(',','.'));
					else
						sqlSub.AppendFormat(q + " AND (DS.Количество IS NULL)");

					q=sqlSub.ToString();
				}
				#endregion

				#region Склад до перемещения
				if (UseParam(_SkladMoveFromFlag))
				{
					sqlSub=sqlSub.Remove(0,sqlSub.Length);
					if (_SkladMoveFrom.Length>0)
						sqlSub.AppendFormat(q + " AND (DS.КодСкладаОтправителя {0} IN ({1}))",(_SkladMoveFromIn.Equals("2")?"NOT":""),_SkladMoveFrom);
					else
						sqlSub.AppendFormat(q + " AND (DS.КодСкладаОтправителя IS {0} NULL)",_SkladMoveFromIn.Equals("2")?"NOT":"");

					q=sqlSub.ToString();
				}
				#endregion

				#region Склад после перемещения
				if (UseParam(_SkladMoveToFlag))
				{
					sqlSub=sqlSub.Remove(0,sqlSub.Length);
					if (_SkladMoveTo.Length>0)
						sqlSub.AppendFormat(q + " AND (DS.КодСкладаПолучателя {0} IN ({1}))",(_SkladMoveToIn.Equals("2")?"NOT":""),_SkladMoveTo);
					else
						sqlSub.AppendFormat(q + " AND (DS.КодСкладаПолучателя IS {0} NULL)",_SkladMoveToIn.Equals("2")?"NOT":"");

					q=sqlSub.ToString();
				}
				#endregion

				sql.AppendFormat("{0}" + q +")", (sql.Length>0?" AND ":""));
				_IdDDF="0";
			}
			#endregion

			#region Vkl3 слив

			if (UseParam(_AktSlivFlag)|| UseParam(_DateSlivFlag) || UseParam(_KolSlivFlag) || UseParam(_SkladSlivFromFlag) || UseParam(_SkladSlivToFlag))
			{
				sqlSub=new StringBuilder();

				sqlSub.AppendFormat(FQuery.ДвиженияНаСкладах_Exists, FQuery.Документы_Join, " AND D.КодТипаДокумента="+Kesco.Lib.Web.DocTypes.DocType._AktSliva);
				q=sqlSub.ToString();

				#region Акты слива
				if (UseParam(_AktSlivFlag))
				{
					if (_AktSliv.Length>0)
						sqlSub.AppendFormat(@" AND (DS.КодДокумента {1} IN ({0}))", _AktSliv, _AktSlivIn.Equals("2")?"NOT":"");
					else
					{
						sqlSub=sqlSub.Remove(0,sqlSub.Length);
						sqlSub.AppendFormat(" {0} " + q,_AktSlivIn.Equals("2")?"":"NOT");
					}
					q=sqlSub.ToString();
				}
				#endregion

				#region Период слива
				if (UseParam(_DateSlivFlag))
				{
					sqlSub=sqlSub.Remove(0,sqlSub.Length);

					if (_DateSlivFrom.Length>0&&_DateSlivTo.Length>0)
						sqlSub.AppendFormat(q + " AND (D.ДатаДокумента BETWEEN '{0}' AND '{1}')",_DateSlivFrom, _DateSlivTo);
					else if (_DateSlivFrom.Length>0 && _DateSlivTo.Length==0)
						sqlSub.AppendFormat(q + " AND (D.ДатаДокумента >= '{0}')",_DateSlivFrom);
					else if (_DateSlivFrom.Length==0 && _DateSlivTo.Length>0)
						sqlSub.AppendFormat(q + " AND (D.ДатаДокумента <= '{0}')",_DateSlivTo);
					else
						sqlSub.AppendFormat(q + " AND (D.ДатаДокумента IS NULL)");

					q=sqlSub.ToString();
				}
				#endregion

				#region Количество слива
				if (UseParam(_KolSlivFlag))
				{
					sqlSub=sqlSub.Remove(0,sqlSub.Length);

					if (_KolSlivFrom.Length>0&&_KolSlivTo.Length>0)
						sqlSub.AppendFormat(q + " AND (DS.Количество BETWEEN {0} AND {1})", KolSlivFrom.ToString().Replace(',','.'), KolSlivTo.ToString().Replace(',','.'));
					else if (_KolSlivFrom.Length>0 && _KolSlivTo.Length==0)
						sqlSub.AppendFormat(q + " AND (DS.Количество >= {0})",KolSlivFrom.ToString().Replace(',','.'));
					else if (_KolSlivFrom.Length==0 && _KolSlivTo.Length>0)
						sqlSub.AppendFormat(q + " AND (DS.Количество <= {0})",KolSlivTo.ToString().Replace(',','.'));
					else
						sqlSub.AppendFormat(q + " AND (DS.Количество IS NULL)");

					q=sqlSub.ToString();
				}
				#endregion

				#region Склад до слива
				if (UseParam(_SkladSlivFromFlag))
				{
					sqlSub=sqlSub.Remove(0,sqlSub.Length);
					if (_SkladSlivFrom.Length>0)
						sqlSub.AppendFormat(q + " AND (DS.КодСкладаОтправителя {0} IN ({1}))",(_SkladSlivFromIn.Equals("2")?"NOT":""),_SkladSlivFrom);
					else
						sqlSub.AppendFormat(q + " AND (DS.КодСкладаОтправителя IS {0} NULL)",_SkladSlivFromIn.Equals("2")?"NOT":"");

					q=sqlSub.ToString();
				}
				#endregion

				#region Склад после слива
				if (UseParam(_SkladSlivToFlag))
				{
					sqlSub=sqlSub.Remove(0,sqlSub.Length);
					if (_SkladSlivTo.Length>0)
						sqlSub.AppendFormat(q + " AND (DS.КодСкладаПолучателя {0} IN ({1}))",(_SkladSlivToIn.Equals("2")?"NOT":""),_SkladSlivTo);
					else
						sqlSub.AppendFormat(q + " AND (DS.КодСкладаПолучателя IS {0} NULL)",_SkladSlivToIn.Equals("2")?"NOT":"");

					q=sqlSub.ToString();
				}
				#endregion

				sql.AppendFormat("{0}" + q +")", (sql.Length>0?" AND ":""));
				_IdDDF="0";
			}
			#endregion

			#region Vkl4 оказанные услуги
			if (UseParam(_AktUslFlag)|| UseParam(_AktUslDateFlag) || UseParam(_AktIspUslFlag) || UseParam(_AktZakUslFlag)|| UseParam(_FactUslFlag))
			{
				sqlSub=new StringBuilder();

				sqlSub.AppendFormat(FQuery.ОказанныеУслуги_Exists, FQuery.ДокументыДанные_Услуги_Join," AND DD.КодТипаДокумента="+Kesco.Lib.Web.DocTypes.DocType._ActUSL);
				q=sqlSub.ToString();

				#region Акт услуг
				if (UseParam(_AktUslFlag))
				{
					if (_AktUsl.Length>0)
						sqlSub.AppendFormat(@" AND (DU.КодДокумента {1} IN ({0}))", _AktUsl, _AktSlivIn.Equals("2")?"NOT":"");
					else
					{
						sqlSub=sqlSub.Remove(0,sqlSub.Length);
						sqlSub.AppendFormat(" {0} " + q,_AktUslIn.Equals("2")?"":"NOT");
					}
					q=sqlSub.ToString();
				}
				#endregion

				#region Дата оказания услуг
				if (UseParam(_AktUslDateFlag))
				{
					sqlSub=sqlSub.Remove(0,sqlSub.Length);

					if (_AktUslDateFrom.Length>0&&_AktUslDateTo.Length>0)
						sqlSub.AppendFormat(q + " AND (DD.ДатаДокумента BETWEEN '{0}' AND '{1}')",_AktUslDateFrom, _AktUslDateTo);
					else if (_AktUslDateFrom.Length>0 && _AktUslDateTo.Length==0)
						sqlSub.AppendFormat(q + " AND (DD.ДатаДокумента >= '{0}')",_AktUslDateFrom);
					else if (_AktUslDateFrom.Length==0 && _AktUslDateTo.Length>0)
						sqlSub.AppendFormat(q + " AND (DD.ДатаДокумента <= '{0}')",_AktUslDateTo);
					else
						sqlSub.AppendFormat(q + " AND (DD.ДатаДокумента IS NULL)");

					q=sqlSub.ToString();
				}
				#endregion

				#region Исполнитель
				if (UseParam(_AktIspUslFlag))
				{
					sqlSub=sqlSub.Remove(0,sqlSub.Length);

					if (_AktIspUsl.Length>0)
						sqlSub.AppendFormat(q + " AND (DD.КодЛица1 {0} IN ({1}))",(_AktIspUslIn.Equals("2")?"NOT":""),_AktIspUsl);
					else
						sqlSub.AppendFormat(q + " AND (DD.КодЛица1 IS {0} NULL)",(_AktIspUslIn.Equals("2")?"NOT":""));

					q=sqlSub.ToString();
				}
				#endregion

				#region Заказчик
				if (UseParam(_AktZakUslFlag))
				{
					sqlSub=sqlSub.Remove(0,sqlSub.Length);

					if (_AktZakUsl.Length>0)
						sqlSub.AppendFormat(q + " AND (DD.КодЛица2 {0} IN ({1}))",(_AktZakUslIn.Equals("2")?"NOT":""),_AktZakUsl);
					else
						sqlSub.AppendFormat(q + " AND (DD.КодЛица2 IS {0} NULL)",(_AktZakUslIn.Equals("2")?"NOT":""));

					q=sqlSub.ToString();
				}
				#endregion

				#region Услуги
				if (UseParam(_FactUslFlag))
				{
					sqlSub=sqlSub.Remove(0,sqlSub.Length);

					if (_FactUsl.Length>0)
						sqlSub.AppendFormat(q + " AND (DU.КодРесурса {0} IN ({1}))",(_FactUslIn.Equals("2")?"NOT":""),_FactUsl);
					else
						sqlSub.AppendFormat(q + " AND (DU.КодРесурса IS {0} NULL)",(_FactUslIn.Equals("2")?"NOT":""));

					q=sqlSub.ToString();
				}
				#endregion

				sql.AppendFormat("{0}" + q +")", (sql.Length>0?" AND ":""));
				_IdDDF="0";
			}

			#endregion

			#region Vkl5 реализация продуктов
			if (UseParam(_TTNFlag)|| UseParam(_DateTTNFlag) || UseParam(_TTNPostFlag) || UseParam(_TTNPlatFlag) || UseParam(_SaleResFlag) || UseParam(_KolTTNFlag))
			{
				sqlSub=new StringBuilder();

				sqlSub.AppendFormat(FQuery.ДвиженияНаСкладах_Exists,FQuery.ДокументыДанные_Реализация_Join ," AND DD.КодТипаДокумента="+Kesco.Lib.Web.DocTypes.DocType._TTN);
				q=sqlSub.ToString();

				#region ТТН
				if (UseParam(_TTNFlag))
				{
					if (_TTN.Length>0)
						sqlSub.AppendFormat(@" AND (DS.КодДокумента {1} IN ({0}))", _TTN, _TTNIn.Equals("2")?"NOT":"");
					else
					{
						sqlSub=sqlSub.Remove(0,sqlSub.Length);
						sqlSub.AppendFormat(" {0} " + q,_TTNIn.Equals("2")?"":"NOT");
					}
					q=sqlSub.ToString();
				}
				#endregion

				#region Дата ттн
				if (UseParam(_DateTTNFlag))
				{
					sqlSub=sqlSub.Remove(0,sqlSub.Length);

					if (_DateTTNFrom.Length>0&&_DateTTNTo.Length>0)
						sqlSub.AppendFormat(q + " AND (DD.ДатаДокумента BETWEEN '{0}' AND '{1}')",_DateTTNFrom, _DateTTNTo);
					else if (_DateTTNFrom.Length>0 && _DateTTNTo.Length==0)
						sqlSub.AppendFormat(q + " AND (DD.ДатаДокумента >= '{0}')",_DateTTNFrom);
					else if (_DateTTNFrom.Length==0 && _DateTTNTo.Length>0)
						sqlSub.AppendFormat(q + " AND (DD.ДатаДокумента <= '{0}')",_DateTTNTo);
					else
						sqlSub.AppendFormat(q + " AND (DD.ДатаДокумента IS NULL)");

					q=sqlSub.ToString();
				}
				#endregion


				#region Поставщик
				if (UseParam(_TTNPostFlag))
				{
					sqlSub=sqlSub.Remove(0,sqlSub.Length);

					if (_TTNPost.Length>0)
						sqlSub.AppendFormat(q + " AND (DD.КодЛица1 {0} IN ({1}))",(_TTNPostIn.Equals("2")?"NOT":""),_TTNPost);
					else
						sqlSub.AppendFormat(q + " AND (DD.КодЛица1 IS {0} NULL)",(_TTNPostIn.Equals("2")?"NOT":""));

					q=sqlSub.ToString();
				}
				#endregion

				#region Плательщик
				if (UseParam(_TTNPlatFlag))
				{
					sqlSub=sqlSub.Remove(0,sqlSub.Length);

					if (_TTNPlat.Length>0)
						sqlSub.AppendFormat(q + " AND (DD.КодЛица2 {0} IN ({1}))",(_TTNPlatIn.Equals("2")?"NOT":""),_TTNPlat);
					else
						sqlSub.AppendFormat(q + " AND (DD.КодЛица2 IS {0} NULL)",(_TTNPlatIn.Equals("2")?"NOT":""));

					q=sqlSub.ToString();
				}
				#endregion

				#region Продукты
				if (UseParam(_SaleResFlag))
				{
					sqlSub=sqlSub.Remove(0,sqlSub.Length);

					if (_SaleRes.Length>0)
						sqlSub.AppendFormat(q + " AND (DS.КодРесурса {0} IN ({1}))",(_SaleResIn.Equals("2")?"NOT":""),_SaleRes);
					else
						sqlSub.AppendFormat(q + " AND (DS.КодРесурса IS {0} NULL)",(_SaleResIn.Equals("2")?"NOT":""));

					q=sqlSub.ToString();
				}
				#endregion

				#region Количество реализованного
				if (UseParam(_KolTTNFlag))
				{
					sqlSub=sqlSub.Remove(0,sqlSub.Length);

					if (_KolTTNFrom.Length>0&&_KolTTNTo.Length>0)
						sqlSub.AppendFormat(q + " AND (DS.Количество BETWEEN {0} AND {1})", KolTTNFrom.ToString().Replace(',','.'), KolTTNTo.ToString().Replace(',','.'));
					else if (_KolTTNFrom.Length>0 && _KolTTNTo.Length==0)
						sqlSub.AppendFormat(q + " AND (DS.Количество >= {0})",KolTTNFrom.ToString().Replace(',','.'));
					else if (_KolTTNFrom.Length==0 && _KolTTNTo.Length>0)
						sqlSub.AppendFormat(q + " AND (DS.Количество <= {0})",KolTTNTo.ToString().Replace(',','.'));
					else
						sqlSub.AppendFormat(q + " AND (DS.Количество IS NULL)");

					q=sqlSub.ToString();
				}
				#endregion


				sql.AppendFormat("{0}" + q +")", (sql.Length>0?" AND ":""));
				_IdDDF="0";

			}
			#endregion

			return sql.ToString();
		}

		#endregion

		#region Выгрузка/Создание документов

		public void UploadDeliveryData( Lib.Web.DataObjectModel.Web.V3.Page page, string url )
		{
			Guid guid = NewGuid;

			string wsql = "";

			if( _CheckShipColFlag.Length > 0 ) wsql = UploadSimpleClause();

			//if (wsql.Length>0)
			SaveDeliveryData( guid, wsql );

			page.JS.Write(@"Kesco.windowOpen('{0}{1}','_blank', null, 'filter');", url, wsql.Length > 0 ? string.Format( "?shipguid={0}", guid.ToString() ) : "" );
		}

		public string SaveDeliveryData()
		{
			Guid guid = NewGuid;
			string res = guid.ToString();

			string wsql = "";

			if( _CheckShipColFlag.Length > 0 )
			{
				wsql = UploadSimpleClause();
				SaveDeliveryData( guid, wsql );
			}
			else
			{
				res = "";
			}

			return  res;
		}

		private string UploadSimpleClause()
		{
			return string.Format( "КодОтправкиВагона IN ({0})", _CheckShipColFlag );
		}


		private void SaveDeliveryData( Guid guid, string wsql )
		{
			StringBuilder sql = new StringBuilder();

			sql.Append( "INSERT ОтправкаВагоновВыгрузка(guid, КодОтправкиВагона, ОтправкаВагона, КодРесурса, Количество, КодЕдиницыИзмерения, КодОтправкиВагонаУчасток) " );
			sql.AppendFormat( "SELECT '{0}', КодОтправкиВагона, '' ОтправкаВагона,КодРесурса,Количество,КодЕдиницыИзмерения,КодУчасткаОтправкиВагона ", guid.ToString() );
			sql.Append( "FROM vwОтправкаВагоновУчастки DF (nolock) " );
			sql.Append( wsql.Length > 0 ? "WHERE " + wsql : "" );

			SqlCommand cm = new SqlCommand( sql.ToString() );
			SqlConnection cn = new SqlConnection( Kesco.Lib.Web.Config.Settings.DS_document );

			try
			{
				cm.Connection = cn;
				cn.Open();

				cm.ExecuteNonQuery();
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				if( !cn.State.Equals( ConnectionState.Closed ) ) cn.Close();
			}
		}


		private Guid NewGuid
		{
			get { return Guid.NewGuid(); }
		}

		#endregion

		#region Отчеты / Cводки

		public delegate void RenderItogDelegate( Lib.Web.DataObjectModel.Web.V3.Page page, TextWriter w, string sql );


		private void RenderHeaderDate( Lib.Web.DataObjectModel.Web.V3.Page page, TextWriter w )
		{
			//w.Write( "<script>document.write(Kesco_ClientToLocalTime('{0}','{1}'));</script>", DateTime.Now.ToUniversalTime().ToString( "yyyy-MM-dd HH:mm:ss" ), "dd.mm.yy hh:mi" );
		}


		public void RefreshItog( Lib.Web.DataObjectModel.Web.V3.Page page, string sql, string header, bool img, bool headerDate, bool filterDetails, RenderItogDelegate renderItog )
		{
			StringWriter wHeader = new StringWriter();
			StringWriter wFilter = new StringWriter();
			StringWriter wContent = new StringWriter();

			if( img ) wHeader.Write( "<IMG alt='' src='/styles/reports.gif' align=absmiddle>&nbsp;" );
			wHeader.Write( header );
			if( headerDate ) RenderHeaderDate( page, wHeader );
			if( filterDetails ) RenderFilterDetails( wFilter, false );
			wFilter.WriteLine( "<hr size=1 width=100%><br>" );
			renderItog( page, wContent, sql );

			page.JS.Write( "document.rptHeader={0};", page.AddJSArg( wHeader.ToString() ) );
			page.JS.Write( "document.filterContent={0};", page.AddJSArg( wFilter.ToString() ) );
			page.JS.Write( "document.prnContent={0};", page.AddJSArg( wContent.ToString() ) );
			page.JS.Write("Kesco.windowOpen('print.aspx', '_blank', null, 'filter');");
		}

		#region Средняя оборачиваемость вагонов

		public void RefreshAvgOborotVagonov( Lib.Web.DataObjectModel.Web.V3.Page page, string sql )
		{
			RefreshItog( page, sql, "Средняя оборачиваемость вагонов", true, true, true, new RenderItogDelegate( RenderAvgOborotVagonov ) );
		}


		private void RenderAvgOborotVagonov( Lib.Web.DataObjectModel.Web.V3.Page page, TextWriter w, string sql )
		{
			DataTable dt = new DataTable( "Full" );

			string sql_Filter = WhereClauseAdd( false );
			string sql_RptClause = " WHERE " + FQuery.q_rptОборотВагонов_Clause + ( sql_Filter.Length > 0 ? " AND " + sql_Filter : "" );

			FillDtByQuery( dt, string.Format( sql, sql_RptClause, sql_Filter.Length > 0 ? " WHERE " + sql_Filter : "" ) );

			if( dt.Rows.Count == 0 ) return;

			Table tbl = new Table();
			tbl.CellSpacing = 0;
			tbl.CellPadding = 0;

			TableRow rowHeader = page.AddNewRow( new HTML_TCell( "<nobr>Вагон / Дата отправления</nobr>", true, HorizontalAlign.Center ),
												 new HTML_TCell( "Оборот / сутки", false, HorizontalAlign.Center ) );

			rowHeader.CssClass = "GridHeader GridFirstRow GridRow";
			tbl.Rows.Add( rowHeader );

			string oldVagon = null;
			TableRow tblRow = null;

			foreach( DataRow row in dt.Select( "", "НомерВагона,ДатаОтправления" ) )
			{
				string newVagon = row[ "НомерВагона" ].ToString();

				if( newVagon != oldVagon )
				{
					object avg = dt.Compute( "sum(ДнейПослеОтправки)/count(ДнейПослеОтправки)",
											 String.Format( "НомерВагона='{0}' and ДнейПослеОтправки>0", newVagon ) );

					if( !System.Convert.IsDBNull( avg ) )
						tblRow = page.AddNewRow( new HTML_TCell( newVagon, true ),
												 new HTML_TCell( ( (double) avg ).ToString( "N2" ), false, HorizontalAlign.Right ) );
					else continue;

					tblRow.CssClass = "GridRow";
					tblRow.Font.Bold = true;
					tbl.Rows.Add( tblRow );
					oldVagon = newVagon;
					avg = 0;
				}

				tblRow = page.AddNewRow( new HTML_TCell( ( (DateTime) row[ "ДатаОтправления" ] ).ToString( "dd.MM.yyyy" ), true, HorizontalAlign.Right ),
										 new HTML_TCell( row[ "ДнейПослеОтправки" ].Equals( 0 ) ? "-" : row[ "ДнейПослеОтправки" ].ToString(), false, HorizontalAlign.Right ) );

				tblRow.CssClass = "GridRow";
				tbl.Rows.Add( tblRow );
			}

			object avgAll = dt.Compute( "sum(ДнейПослеОтправки)/count(ДнейПослеОтправки)", "ДнейПослеОтправки>0" );

			tblRow = page.AddNewRow( new HTML_TCell( "<nobr>Средний оборот вагонов</nobr>", true, HorizontalAlign.Center ),
									 new HTML_TCell( System.Convert.IsDBNull( avgAll ) ? "-" : ( (double) avgAll ).ToString( "N2" ), false, HorizontalAlign.Right ) );

			tblRow.Font.Bold = true;
			tblRow.CssClass = "GridRow";
			tbl.Rows.Add( tblRow );

			HtmlTextWriter wh = new HtmlTextWriter( w );
			tbl.RenderControl( wh );
		}

		#endregion

		#region Сводка

		public void RefreshSvodka( Lib.Web.DataObjectModel.Web.V3.Page page, string sql )
		{
			RefreshItog( page, sql, "Сводный отчет по отправленным вагонам", true, true, true, new RenderItogDelegate( RenderSvodka ) );
		}


		private void RenderSvodka( Lib.Web.DataObjectModel.Web.V3.Page page, TextWriter w, string sql )
		{
			DataTable dt = new DataTable( "Full" );
			string cssfrow = "GridHeader GridFirstRow GridRow";
			string cssrow = "GridRow";
			double НеРеализовано=0;
			double ВПути=0;

			string sql_Filter = WhereClauseAdd( false );
			FillDtByQuery( dt, string.Format( sql, sql_Filter.Length > 0 ? " WHERE " + sql_Filter : "" ) );

			if( dt.Rows.Count == 0 ) return;

			DataView dv = new DataView();
			dv.Table = dt;
			dv.Sort = "ГП, Ресурс, Год, Месяц, ТУзелОтправления";

			Table tbl = new Table();
			tbl.CellSpacing = 0;
			tbl.CellPadding = 0;

			TableRow tblRow = null;
			int rowspan = 0;
			int rowspanRes = 0;

			DataRowView row = null;

			for( int i = 0; i < dv.Count; i++ )
			{
				row = dv[ i ];

				if( i > 0 && (!dv[ i - 1 ][ "КодРесурса" ].Equals( dv[ i ][ "КодРесурса" ] )
								|| !dv[ i - 1 ][ "КодГП" ].Equals( dv[ i ][ "КодГП" ] )))
					tbl.Rows.Add( AddItogRow( page, dt, dv[ i - 1 ], cssrow ) );

				if( i == 0 || !dv[ i - 1 ][ "КодГП" ].Equals( dv[ i ][ "КодГП" ] ) )
				{
					if( i > 0 )
					{
						tblRow = page.AddNewRow( new HTML_TCell( "&nbsp;", true, 10 ) );
						tblRow.CssClass = cssrow;
						tbl.Rows.Add( tblRow );
					}

					rowspan = (int) dt.Compute( "Count([КодГП])", string.Format( "КодГП={0}", row[ "КодГП" ].ToString() ) );
					rowspanRes = CountDistinct( dt, string.Format( "КодГП={0}", row[ "КодГП" ].ToString() ), "КодРесурса" );

					tblRow = page.AddNewRow(
						new HTML_TCell_Vert( row[ "ГП" ].ToString(), true, rowspan + rowspanRes + 1 ),
						new HTML_TCell( "Продукт", true ),
						new HTML_TCell( "Месяц", false ),
						new HTML_TCell( "План<br>(заявлено)", false ),
						new HTML_TCell( "Станция<br>отправления", false ),
						new HTML_TCell( "Кол-во<br>отгружено", false ),
						new HTML_TCell( "Слито на<br>терминал", false ),
						new HTML_TCell( "Погружено", false ),
						new HTML_TCell( "Не погружено", false ),
						new HTML_TCell( "В пути", false ) );

					tblRow.CssClass = cssfrow;
					tbl.Rows.Add( tblRow );
				}

				if( i == 0 || !dv[ i - 1 ][ "КодРесурса" ].Equals( dv[ i ][ "КодРесурса" ] ) || !dv[ i - 1 ][ "КодГП" ].Equals( dv[ i ][ "КодГП" ] ) )
				{
					rowspanRes = int.Parse( dt.Compute( "Count([КодРесурса])", string.Format( "КодГП={0} AND КодРесурса={1}", row[ "КодГП" ].ToString(), row[ "КодРесурса" ].ToString() ) ).ToString() );

					НеРеализовано=(double)row[ "Слито" ]-(double)row[ "Погружено" ];
					ВПути = (double)row[ "Отгружено" ]-(double)row[ "Слито" ];
					tblRow = page.AddNewRow(
						new HTML_TCell_Vert( row[ "Ресурс" ].ToString(), true, rowspanRes + 1 ),
						new HTML_TCell_Month( "", false, (int) row[ "Месяц" ], (int) row[ "Год" ] ),
						new HTML_TCell_Num( row[ "Заявлено" ].ToString(), false ),
						new HTML_TCell( row[ "ТУзелОтправления" ].ToString(), false ),
						new HTML_TCell_Num( row[ "Отгружено" ].ToString(), false ),
						new HTML_TCell_Num( row[ "Слито" ].ToString(), false ),
						new HTML_TCell_Num( row[ "Погружено" ].ToString(), false ),
						new HTML_TCell_Num( Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(НеРеализовано, 0), false ),
						new HTML_TCell_Num( Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(ВПути, 0), false ) );

					tblRow.CssClass = cssrow;
					tbl.Rows.Add( tblRow );

				}
				else
				{
					НеРеализовано=(double)row[ "Слито" ]-(double)row[ "Погружено" ];
					ВПути = (double)row[ "Отгружено" ]-(double)row[ "Слито" ];
					tblRow = page.AddNewRow(
						new HTML_TCell_Month( "", false, (int) row[ "Месяц" ], (int) row[ "Год" ] ),
						new HTML_TCell_Num( row[ "Заявлено" ].ToString(), false ),
						new HTML_TCell( row[ "ТУзелОтправления" ].ToString(), false ),
						new HTML_TCell_Num( row[ "Отгружено" ].ToString(), false ),
						new HTML_TCell_Num( row[ "Слито" ].ToString(), false ),
						new HTML_TCell_Num( row[ "Погружено" ].ToString(), false ),
						new HTML_TCell_Num( Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(НеРеализовано, 0), false ),
						new HTML_TCell_Num( Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(ВПути, 0), false ) );

					tblRow.CssClass = cssrow;
					tbl.Rows.Add( tblRow );
				}

				if( i == dv.Count - 1 )
					tbl.Rows.Add( AddItogRow( page, dt, dv[ i ], cssrow ) );
			}

			HtmlTextWriter wh = new HtmlTextWriter( w );
			tbl.RenderControl( wh );
		}


		private TableRow AddItogRow( Lib.Web.DataObjectModel.Web.V3.Page page, DataTable dt, DataRowView row, string cssclass )
		{
			double sum_Заявлено = (double) dt.Compute( "Sum([Заявлено])", string.Format( "КодГП={0} AND КодРесурса={1}", row[ "КодГП" ].ToString(), row[ "КодРесурса" ].ToString() ) );
			double sum_Отгружено = (double) dt.Compute( "Sum([Отгружено])", string.Format( "КодГП={0} AND КодРесурса={1}", row[ "КодГП" ].ToString(), row[ "КодРесурса" ].ToString() ) );
			double sum_Слито = (double) dt.Compute( "Sum([Слито])",			string.Format( "КодГП={0} AND КодРесурса={1}", row[ "КодГП" ].ToString(), row[ "КодРесурса" ].ToString() ) );
			double sum_Погружено = (double) dt.Compute( "Sum([Погружено])", string.Format( "КодГП={0} AND КодРесурса={1}", row[ "КодГП" ].ToString(), row[ "КодРесурса" ].ToString() ) );

			TableRow r = page.AddNewRow( new HTML_TCell( "Итого", false ),
										 new HTML_TCell_Num( Kesco.Lib.Web.ConvertExtention.Convert.Double2Str( sum_Заявлено, 0 ), false ),
										 new HTML_TCell( "&nbsp;", false ),
										 new HTML_TCell_Num( Kesco.Lib.Web.ConvertExtention.Convert.Double2Str( sum_Отгружено, 0 ), false ),
										 new HTML_TCell_Num( Kesco.Lib.Web.ConvertExtention.Convert.Double2Str( sum_Слито, 0 ), false ),
										 new HTML_TCell_Num( Kesco.Lib.Web.ConvertExtention.Convert.Double2Str( sum_Погружено, 0 ), false ),
										 new HTML_TCell_Num( Kesco.Lib.Web.ConvertExtention.Convert.Double2Str( sum_Слито - sum_Погружено, 0 ), false ),
										 new HTML_TCell_Num( Kesco.Lib.Web.ConvertExtention.Convert.Double2Str( sum_Отгружено - sum_Слито, 0 ), false )
				);
			r.Font.Bold = true;
			r.CssClass = cssclass;

			return r;
		}

		#endregion

		#region Количественный анализ по контракту

		public void RefreshKontract( Lib.Web.DataObjectModel.Web.V3.Page page, string sql )
		{
			RefreshItog( page, sql, "Количественный анализ по договорам", true, true, true, new RenderItogDelegate( RenderKontract ) );
		}


		private void RenderKontract( Lib.Web.DataObjectModel.Web.V3.Page page, TextWriter w, string sql )
		{
			DataTable dt = new DataTable( "Full" );
			string cssfrow = "GridHeader GridFirstRow GridRow";
			string cssrow = "GridRow";

			string sql_Filter = WhereClauseAdd( false );
			FillDtByQuery( dt, string.Format( sql, sql_Filter.Length > 0 ? " WHERE " + sql_Filter : "" ) );

			if( dt.Rows.Count == 0 ) return;

			Table tbl = new Table();
			tbl.CellSpacing = 0;
			tbl.CellPadding = 0;

			TableRow tblRow = null;

			for( int i = 0; i < dt.Rows.Count; i++ )
			{
				string year = dt.Rows[ i ][ "Год" ].ToString();
				string month = dt.Rows[ i ][ "Месяц" ].ToString();

				// шапка нового блока в отчете
				if( i == 0 || year != dt.Rows[ i - 1 ][ "Год" ].ToString() || month != dt.Rows[ i - 1 ][ "Месяц" ].ToString() )
				{
					// пропуск строки перед вторым и следующими блоками
					if( i > 0 )
					{
						tblRow = page.AddNewRow( new HTML_TCell( "&nbsp;", true, 7 ) );
						tblRow.CssClass = cssrow;
						tbl.Rows.Add( tblRow );
					}

					HTML_TCell period = new HTML_TCell_Month( "", true, int.Parse( month ), int.Parse( year ) );
					period.ColumnSpan = 7;
					tblRow = page.AddNewRow( period );
					tblRow.CssClass = cssfrow;

					tbl.Rows.Add( tblRow );

					tblRow = page.AddNewRow(
						new HTML_TCell( "Контракт", true ),
						new HTML_TCell( "Продавец", false ),
						new HTML_TCell( "Покупатель", false ),
						new HTML_TCell( "Грузоотправитель", false ),
						new HTML_TCell( "Грузополучатель", false ),
						new HTML_TCell( "Продукт", false ),
						new HTML_TCell( "Кол-во", false ) );
					tblRow.CssClass = cssfrow;
					tbl.Rows.Add( tblRow );
				}

				tblRow = page.AddNewRow(
					new HTML_TCell( dt.Rows[ i ][ "Контракт" ].ToString(), true ),
					new HTML_TCell( dt.Rows[ i ][ "Продавец" ].ToString(), false ),
					new HTML_TCell( dt.Rows[ i ][ "Покупатель" ].ToString(), false ),
					new HTML_TCell( dt.Rows[ i ][ "ГО" ].ToString(), false ),
					new HTML_TCell( dt.Rows[ i ][ "ГП" ].ToString(), false ),
					new HTML_TCell( dt.Rows[ i ][ "Ресурс" ].ToString(), false ),
					new HTML_TCell_Num( dt.Rows[ i ][ "Количество" ].ToString(), false ) );
				tblRow.CssClass = cssrow;
				tbl.Rows.Add( tblRow );
			}

			HtmlTextWriter wh = new HtmlTextWriter( w );
			tbl.RenderControl( wh );
		}

		#endregion

		#region Реестр отгруженных вагонов
		public void RefreshReestr( Lib.Web.DataObjectModel.Web.V3.Page page, string sql)
		{
			OpenRSReport(page, sql, "RWReestr", Kesco.Lib.Web.Config.Settings.rpt_rwreestr);

		}
		#endregion

		#region Реестр отгруженных вагонов
		public void RefreshDeliverySvodka( Lib.Web.DataObjectModel.Web.V3.Page page, string sql)
		{
			OpenRSReport(page, sql, "DeliverySvodka", Kesco.Lib.Web.Config.Settings.rpt_deliverySvodka);
		}
		#endregion


		private void OpenRSReport(Lib.Web.DataObjectModel.Web.V3.Page page, string _sql, string _name, string _url)
		{
			string sql_Filter = WhereClauseAdd( false );

			SqlCommand cm=new SqlCommand();
			SqlConnection cn=new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document) ;
			cm.CommandText=@"INSERT УсловияДляОтчетов (КодСотрудника, Отчет, Условие)
SELECT ISNULL((SELECT КодСотрудника FROM Инвентаризация.dbo.Сотрудники WHERE LoginFull = SYSTEM_USER), 0), @Отчет, @Условие";
			cm.Parameters.Add("@Отчет",_name);
			cm.Parameters.Add("@Условие", string.Format(_sql," WHERE " + sql_Filter));

			try
			{
				cm.Connection=cn;
				cn.Open();
				cm.ExecuteNonQuery();
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				if (!cn.State.Equals(ConnectionState.Closed) ) cn.Close();
			}

			page.JS.Write(@"Kesco.windowOpen('{0}&DT={1}','_blank', null, 'filter');", _url,DateTime.Now.ToString("yyMMddHHmmss"));
		}

		//System.Web.UI.WebControls.TableRow AddNewRow(params DF.HTML_TCell[] args)
		//{
		//	System.Web.UI.WebControls.TableRow row = new System.Web.UI.WebControls.TableRow();
		//	for (int i=0; i<args.Length; i++)
		//		row.Cells.Add(args[i]);
		//	return row;
		//}


		public int CountDistinct( DataTable dt, string expr, string field )
		{
			StringCollection col = new StringCollection();
			foreach( DataRow dr in dt.Select( expr, field ) )
			{
				if( col.Contains( dr[ field ].ToString() ) ) continue;
				col.Add( dr[ field ].ToString() );
			}

			return col.Count;
		}


		private void FillDtByQuery( DataTable dt, string sql )
		{
			Env.Docs.Find( sql, dt );

			if( dt.Rows.Count == 0 )
				ShowException( "Отсутствуют данные, удовлетворяющие условиям фильтрации" );
		}


		private void ShowException( string msg )
		{
			throw new DetailedException( msg, null, false );
		}

		#endregion

		private static NumberFormatInfo nfi;


		static Filter()
		{
			nfi = (NumberFormatInfo) NumberFormatInfo.InvariantInfo.Clone();
			nfi.NumberDecimalSeparator = ",";
			nfi.NumberGroupSeparator = " ";

			defaultMapping = new StringDictionary();

			#region Const filter

			//дата отправления
			defaultMapping.Add( "DF1_1", "f1_1" );
			defaultMapping.Add( "DF1_2", "f1_2" );
			defaultMapping.Add( "DF1_3", "f1_3" );

			//номер вагона
			defaultMapping.Add( "DF2", "f2" );

			#endregion

			#region VKL1

			//жд реестры
			defaultMapping.Add( "DF3", "f3" );
			defaultMapping.Add( "DF3In", "f3in" );
			defaultMapping.Add( "DF3Flag", "f3f" );

			//заявки
			defaultMapping.Add( "DF44", "f44" );
			defaultMapping.Add( "DF44In", "f44in" );
			defaultMapping.Add( "DF44Flag", "f44f" );

			//продавец
			defaultMapping.Add( "DF42", "f42" );
			defaultMapping.Add( "DF42In", "f42in" );
			defaultMapping.Add( "DF42Flag", "f42f" );

			//покупатель
			defaultMapping.Add( "DF43", "f43" );
			defaultMapping.Add( "DF43In", "f43in" );
			defaultMapping.Add( "DF43Flag", "f43f" );


			//Контракты
			defaultMapping.Add( "DF33", "f33" );
			defaultMapping.Add( "DF33In", "f333in" );
			defaultMapping.Add( "DF33Flag", "f33f" );

			//жд накладные
			defaultMapping.Add( "DF4", "f4" );
			defaultMapping.Add( "DF4In", "f4in" );
			defaultMapping.Add( "DF4Flag", "f4f" );

			//грузоотправители
			defaultMapping.Add( "DF5", "f5" );
			defaultMapping.Add( "DF5In", "f5in" );
			defaultMapping.Add( "DF5Flag", "f5f" );

			//грузоотправители
			defaultMapping.Add( "DF6", "f6" );
			defaultMapping.Add( "DF6In", "f6in" );
			defaultMapping.Add( "DF6Flag", "f6f" );

			//Дата перехода границы
			defaultMapping.Add( "DF7_1", "f7_1" );
			defaultMapping.Add( "DF7_2", "f7_2" );
			defaultMapping.Add( "DF7_3", "f7_3" );
			defaultMapping.Add( "DF7Flag", "f7f" );

			//Пункт отправления
			defaultMapping.Add( "DF8", "f8" );
			defaultMapping.Add( "DF8In", "f8in" );
			defaultMapping.Add( "DF8Flag", "f8f" );

			//Пункт назначения
			defaultMapping.Add( "DF9", "f9" );
			defaultMapping.Add( "DF9In", "f9in" );
			defaultMapping.Add( "DF9Flag", "f9f" );

			//Продукты
			defaultMapping.Add( "DF10", "f10" );
			defaultMapping.Add( "DF10In", "f10in" );
			defaultMapping.Add( "DF10Flag", "f10f" );

			//вес груза
			defaultMapping.Add( "DF11_1", "f11_1" );
			defaultMapping.Add( "DF11_2", "f11_2" );
			defaultMapping.Add( "DF11Flag", "f11f" );

			//изменил
			defaultMapping.Add( "DF12", "f12" );
			defaultMapping.Add( "DF12In", "f12in" );
			defaultMapping.Add( "DF12Flag", "f12f" );

			//Дата изменено
			defaultMapping.Add( "DF13_1", "f13_1" );
			defaultMapping.Add( "DF13_2", "f13_2" );
			defaultMapping.Add( "DF13_3", "f13_3" );
			defaultMapping.Add( "DF13Flag", "f13f" );

			#endregion

			#region VKL2

			//акты перемещения
			defaultMapping.Add( "DF38", "f38" );
			defaultMapping.Add( "DF38In", "f38in" );
			defaultMapping.Add( "DF38Flag", "f38f" );

			//Дата слива
			defaultMapping.Add( "DF34_1", "f34_1" );
			defaultMapping.Add( "DF34_2", "f34_2" );
			defaultMapping.Add( "DF34_3", "f34_3" );
			defaultMapping.Add( "DF34Flag", "f34f" );

			//вес груза
			defaultMapping.Add( "DF35_1", "f35_1" );
			defaultMapping.Add( "DF35_2", "f35_2" );
			defaultMapping.Add( "DF35Flag", "f35f" );

			//склад до
			defaultMapping.Add( "DF36", "f36" );
			defaultMapping.Add( "DF36In", "f36in" );
			defaultMapping.Add( "DF36Flag", "f36f" );

			//склад после
			defaultMapping.Add( "DF37", "f37" );
			defaultMapping.Add( "DF37In", "f37in" );
			defaultMapping.Add( "DF37Flag", "f37f" );

			#endregion

			#region VKL3

			//акты слива
			defaultMapping.Add( "DF14", "f14" );
			defaultMapping.Add( "DF14In", "f14in" );
			defaultMapping.Add( "DF14Flag", "f14f" );

			//Дата слива
			defaultMapping.Add( "DF15_1", "f15_1" );
			defaultMapping.Add( "DF15_2", "f15_2" );
			defaultMapping.Add( "DF15_3", "f15_3" );
			defaultMapping.Add( "DF15Flag", "f15f" );

			//вес груза
			defaultMapping.Add( "DF16_1", "f16_1" );
			defaultMapping.Add( "DF16_2", "f16_2" );
			defaultMapping.Add( "DF16Flag", "f16f" );

			//склад до
			defaultMapping.Add( "DF17", "f17" );
			defaultMapping.Add( "DF17In", "f17in" );
			defaultMapping.Add( "DF17Flag", "f17f" );

			//склад после
			defaultMapping.Add( "DF18", "f18" );
			defaultMapping.Add( "DF18In", "f18in" );
			defaultMapping.Add( "DF18Flag", "f18f" );

			#endregion

			#region VKL4

			//Акт выполненных работ
			defaultMapping.Add( "DF22", "f22" );
			defaultMapping.Add( "DF22In", "f22in" );
			defaultMapping.Add( "DF22Flag", "f22f" );

			//Дата акта
			defaultMapping.Add( "DF23_1", "f23_1" );
			defaultMapping.Add( "DF23_2", "f23_2" );
			defaultMapping.Add( "DF23_3", "f23_3" );
			defaultMapping.Add( "DF23Flag", "f23f" );

			//Исполнитель
			defaultMapping.Add( "DF24", "f24" );
			defaultMapping.Add( "DF24In", "f24in" );
			defaultMapping.Add( "DF24Flag", "f24f" );

			//Заказчик
			defaultMapping.Add( "DF25", "f25" );
			defaultMapping.Add( "DF25In", "f25in" );
			defaultMapping.Add( "DF25Flag", "f25f" );

			//Услуги
			defaultMapping.Add( "DF26", "f26" );
			defaultMapping.Add( "DF26In", "f26in" );
			defaultMapping.Add( "DF26Flag", "f26f" );

			#endregion

			#region VKL5

			//ТТН
			defaultMapping.Add( "DF19", "f19" );
			defaultMapping.Add( "DF19In", "f19in" );
			defaultMapping.Add( "DF19Flag", "f19f" );

			//Дата ттн
			defaultMapping.Add( "DF20_1", "f20_1" );
			defaultMapping.Add( "DF20_2", "f20_2" );
			defaultMapping.Add( "DF20_3", "f20_3" );
			defaultMapping.Add( "DF20Flag", "f20f" );

			//Поставщик
			defaultMapping.Add( "DF39", "f39" );
			defaultMapping.Add( "DF39In", "f39in" );
			defaultMapping.Add( "DF39Flag", "f39f" );

			//Плательщик
			defaultMapping.Add( "DF40", "f40" );
			defaultMapping.Add( "DF40In", "f40in" );
			defaultMapping.Add( "DF40Flag", "f40f" );

			//Ресурсы
			defaultMapping.Add( "DF41", "f41" );
			defaultMapping.Add( "DF41In", "f41in" );
			defaultMapping.Add( "DF41Flag", "f41f" );

			//вес груза при реализации
			defaultMapping.Add( "DF21_1", "f21_1" );
			defaultMapping.Add( "DF21_2", "f21_2" );
			defaultMapping.Add( "DF21Flag", "f21f" );

			#endregion

			defaultMapping.Add( "DF27", "f27" );
			defaultMapping.Add( "DF28Flag", "f28f" );
			defaultMapping.Add( "DF29Flag", "f29f" );
			defaultMapping.Add( "DF30", "f30" );
			defaultMapping.Add( "DF31", "f31" );
			defaultMapping.Add( "DF32", "f32" );
		}


		public Filter() : base( "67", "Filter" )
		{
			Clear();
		}


		public void Clear()
		{
			_IdDDF = _GOWeselFlag = _GPWeselFlag = _FactUslFlag = _MrisSaleFlag =
				_KolFlag = _KolSlivFlag = _KolMoveFlag = _KolTTNFlag = _RWNklFlag = _ZVKFlag =_AktUslFlag = _AktSlivFlag = _AktMoveFlag =
					_RWReestrFlag = _KontractFlag =
					_DateSlivFlag = _DateMoveFlag = _DateTTNFlag = _DateBorderFlag = _GOFlag = _GPFlag =
						_SkladSlivToFlag = _SkladSlivFromFlag = _SkladMoveToFlag = _SkladMoveFromFlag =
						_DateChangeFlag = _EmplChangeFlag = _TTNFlag = _TTNPostFlag = _TTNPlatFlag = _SaleResFlag =
						_AktIspUslFlag = _AktZakUslFlag =_AktUslDateFlag =
					_RWProdFlag = _RWPokFlag =	"0";
		}


		public static Column GetColumn( string key )
		{
			for( int i = 0; i < columns.Length; i++ )
				if( columns[ i ].key.Equals( key ) ) return columns[ i ];
			return null;
		}


		public static Column[] columns = new Column[]
		{
			new Column_Delivery( "КодОтправкиВагона", "Код отправки", false, "КодОтправкиВагона", "КодОтправкиВагона" ),
			new Column_Delivery( "ОтправкаВагона", "Отправка", true, "ОтправкаВагона", "КодОтправкиВагона" ),
			new Column( "НомерВагона", "Номер вагона" ),
			new Column_Date( "ДатаОтправления", "Дата отправления" ),
			new Column_Resource( "Ресурс", "Ресурс", true, "КодРесурса" ),
			new Column_Amount( "Количество", "Вес груза", true, 3 ),
			new Column( "ЕдиницаРус", "Ед. изм.", true ),
			new Column( "Примечание", "Примечание" ),
			new Column_Empl( "ФИОИзменил", "Изменил", "ФИОИзменил", "Изменил" ),
			new Column_Change( "Изменено", "Изменено","КодОтправкиВагона" )
		};
	}
}