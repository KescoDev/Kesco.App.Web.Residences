using System;

using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS
{
	public class AktPriemaOC : Doc
	{
		//Дата проводки
		public Kesco.Lib.Web.DocTypes.Field   DateProvodkiField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1469" ); }
		}

		public string _DateProvodki
		{
			get { return GetPropData( DateProvodkiField ); }
			set { SetProp( DateProvodkiField, value ); }
		}

		public DateTime DateProvodki
		{
			get { return _DateProvodki.Length == 0 ? DateTime.Today : Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _DateProvodki ); }
		}

		//Организация
		public Kesco.Lib.Web.DocTypes.Field   FirmField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1446" ); }
		}

		public string _Firm
		{
			get { return GetPropData( FirmField ); }
			set { SetProp( FirmField, value ); }
		}

		public V2.Person Firm
		{
			get { return _Firm.Length == 0 ? null : new V2.Person( _Firm ); }
		}

		//Организация наименование
		public Kesco.Lib.Web.DocTypes.Field FirmNameField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ( "1449" ); }
		}

		public string _FirmName
		{
			get { return GetPropData( FirmNameField ); }
			set { SetProp( FirmNameField, value ); }
		}

		//SN
		public Kesco.Lib.Web.DocTypes.Field SNField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ( "1448" ); }
		}

		public string _SN
		{
			get { return GetPropData( SNField ); }
			set { SetProp( SNField, value ); }
		}

		//Инв номер
		public Kesco.Lib.Web.DocTypes.Field InvNumField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ( "1459" ); }
		}

		public string _InvNum
		{
			get { return GetPropData( InvNumField ); }
			set { SetProp( InvNumField, value ); }
		}

		//Оборудование
		public Kesco.Lib.Web.DocTypes.Field EquipmentField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ( "1447" ); }
		}
/*
		public string _Equipment
		{
			get { return GetPropData( EquipmentField ); }
			set { SetProp( EquipmentField, value ); }
		}

		public V2.Corporate.Equipment Equipment
		{
			get { return _Equipment.Length == 0 ? null : new V2.Corporate.Equipment( _Equipment ); }
		}
*/

		//Оборудование наименование
		public Kesco.Lib.Web.DocTypes.Field EquipmentNameField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ( "1450" ); }
		}

		public string _EquipmentName
		{
			get { return GetPropData( EquipmentNameField ); }
			set { SetProp( EquipmentNameField, value ); }
		}

		//Ресурс
		public Kesco.Lib.Web.DocTypes.Field ResourceField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field ( "1481" ); }
		}

		public string _Resource
		{
			get { return GetPropData( ResourceField ); }
			set { SetProp( ResourceField, value ); }
		}


		public override void Save( string saveAs, string signType, string signEmployee4 )
		{
			if( !Firm.Unavailable )
				_FirmName = Firm._Name;

			if( !Equipment.Unavailable )
				_Resource = Equipment._Resource;
			base.Save( saveAs, signType, signEmployee4 );
		}


		public AktPriemaOC( string id ) : base( id )
		{
			_Type = Kesco.Lib.Web.DocTypes.DocType._AktPriemaOC;
		}
	}
}