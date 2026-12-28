using System.IO;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.DomainObjects;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH.Invoice
{
	/// <summary>
	/// Базовые элементы Invoice-ов
	/// </summary>
	public abstract class InvoiceBase : V2.Docs.Doc
	{
		#region описание полей документа

		/// <summary>
		/// Поле документа "Продавец"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field ProdavetsField { get; }

		/// <summary>
		/// Поле документа "Р/c продавца"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field ProdavetsRSField { get; }

		/// <summary>
		/// Поле документа "Покупатель"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field PokupatelField { get; }

		/// <summary>
		/// Поле документа "Р/c покупателя"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field PokupatelRSField { get; }

		/// <summary>
		/// Поле документа "Валюта"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field ValyutaField { get; }

		/// <summary>
		/// Поле документа "Грузоотправитель"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field GOField { get; }

		/// <summary>
		/// Поле документа "Грузополучатель"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field GPField { get; }

		/// <summary>
		/// Поле документа "Договор"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field DogovorField { get; }

		/// <summary>
		/// Поле документа "Приложение"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field PrilozhenieField { get; }

		/// <summary>
		/// Поле документа "Примечание"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field PrimechanieField { get; }

		/// <summary>
		/// Поле документа "Базис поставки"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field BasisField { get; }

		/// <summary>
		/// Поле документа "Пункт назначения"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field DestinationField { get; }

		/// <summary>
		/// Поле документа "Название базиса поставки"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field BasisNameField { get; }

		/// <summary>
		/// Поле документа "ФИО 1-го подписанта"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field RukovoditelFirstField { get; }

		/// <summary>
		/// Поле документа "ФИО 1-го подписанта Лат"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field RukovoditelFirstLatField { get; }

		/// <summary>
		/// Поле документа "Должность 1-го подписанта"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field RukovoditelFirstPostField { get; }

		/// <summary>
		/// Поле документа "Должность 1-го подписанта лат"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field RukovoditelFirstPostLatField { get; }

		/// <summary>
		/// Поле документа "ФИО 2-го подписанта"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field RukovoditelSecondField { get; }

		/// <summary>
		/// Поле документа "ФИО 2-го подписанта Лат"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field RukovoditelSecondLatField { get; }

		/// <summary>
		/// Поле документа "Должность 2-го подписанта"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field RukovoditelSecondPostField { get; }

		/// <summary>
		/// Поле документа "Должность 2-го подписанта лат"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field RukovoditelSecondPostLatField { get; }

		/// <summary>
		/// Поле документа "Реализация" (основание - Акт, ТТН)
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field OsnovanieField { get; }

		/// <summary>
		/// Поле документа "HTMLText"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field HTMLTextField { get; }

		/// <summary>
		/// Поле документа "Шаблон печатной формы"
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field LangField { get; }

		#endregion

		#region данные полей документа

		/// <summary>
		/// Id продавца
		/// </summary>
		public string _Prodavets
		{
			get { return GetPropData( ProdavetsField ); }
			set { SetProp( ProdavetsField, value ); }
		}

		/// <summary>
		/// Id Р/c продавца
		/// </summary>
		public string _ProdavetsRS
		{
			get { return GetPropData( ProdavetsRSField ); }
			set { SetProp( ProdavetsRSField, value ); }
		}

		/// <summary>
		/// Id покупателя
		/// </summary>
		public string _Pokupatel
		{
			get { return GetPropData( PokupatelField ); }
			set { SetProp( PokupatelField, value ); }
		}

		/// <summary>
		/// Id Р/c покупателя
		/// </summary>
		public string _PokupatelRS
		{
			get { return GetPropData( PokupatelRSField ); }
			set { SetProp( PokupatelRSField, value ); }
		}

		/// <summary>
		/// Id валюты
		/// </summary>
		public string _Valyuta
		{
			get { return GetPropData( ValyutaField ); }
			set { SetProp( ValyutaField, value ); }
		}

		/// <summary>
		/// Id грузоотправителя
		/// </summary>
		public string _GO
		{
			get { return GetPropData( GOField ); }
			set { SetProp( GOField, value ); }
		}

		/// <summary>
		/// Id грузополучателя
		/// </summary>
		public string _GP
		{
			get { return GetPropData( GPField ); }
			set { SetProp( GPField, value ); }
		}

		/// <summary>
		/// Id договора
		/// </summary>
		public string _Dogovor
		{
			get { return _GetBaseDoc( DogovorField._ID ); }
			set { _SetBaseDocs( DogovorField._ID, value ); }
		}

		/// <summary>
		/// Id приложения
		/// </summary>
		public string _Prilozhenie
		{
			get { return _GetBaseDoc( PrilozhenieField._ID ); }
			set { _SetBaseDocs( PrilozhenieField._ID, value ); }
		}

		/// <summary>
		/// Примечание
		/// </summary>
		public string _Primechanie
		{
			get { return GetPropData( PrimechanieField ); }
			set { SetProp( PrimechanieField, value ); }
		}

		/// <summary>
		/// Id базиса
		/// </summary>
		public string _Basis
		{
			get { return GetPropData( BasisField ); }
			set { SetProp( BasisField, value ); }
		}

		/// <summary>
		/// Название базиса поставки
		/// </summary>
		public string _BasisName
		{
			get { return GetPropData( BasisNameField ); }
			set { SetProp( BasisNameField, value ); }
		}

		/// <summary>
		/// Id станции назначения
		/// </summary>
		public string _Destination
		{
			get { return GetPropData( DestinationField ); }
			set { SetProp( DestinationField, value ); }
		}

		/// <summary>
		/// ФИО 1-го подписанта
		/// </summary>
		public string _RukovoditelFirst
		{
			get { return GetPropData( RukovoditelFirstField ); }
			set { SetProp( RukovoditelFirstField, value ); }
		}

		/// <summary>
		/// ФИО 1-го подписанта Лат
		/// </summary>
		public string _RukovoditelFirstLat
		{
			get { return GetPropData( RukovoditelFirstLatField ); }
			set { SetProp( RukovoditelFirstLatField, value ); }
		}

		/// <summary>
		/// Должность 1-го подписанта
		/// </summary>
		public string _RukovoditelFirstPost
		{
			get { return GetPropData( RukovoditelFirstPostField ); }
			set { SetProp( RukovoditelFirstPostField, value ); }
		}

		/// <summary>
		/// Должность 1-го подписанта лат
		/// </summary>
		public string _RukovoditelFirstPostLat
		{
			get { return GetPropData( RukovoditelFirstPostLatField ); }
			set { SetProp( RukovoditelFirstPostLatField, value ); }
		}

		/// <summary>
		/// ФИО 2-го подписанта
		/// </summary>
		public string _RukovoditelSecond
		{
			get { return GetPropData( RukovoditelSecondField ); }
			set { SetProp( RukovoditelSecondField, value ); }
		}

		/// <summary>
		/// ФИО 2-го подписанта Лат
		/// </summary>
		public string _RukovoditelSecondLat
		{
			get { return GetPropData( RukovoditelSecondLatField ); }
			set { SetProp( RukovoditelSecondLatField, value ); }
		}

		/// <summary>
		/// Должность 2-го подписанта
		/// </summary>
		public string _RukovoditelSecondPost
		{
			get { return GetPropData( RukovoditelSecondPostField ); }
			set { SetProp( RukovoditelSecondPostField, value ); }
		}

		/// <summary>
		/// Должность 2-го подписанта лат
		/// </summary>
		public string _RukovoditelSecondPostLat
		{
			get { return GetPropData( RukovoditelSecondPostLatField ); }
			set { SetProp( RukovoditelSecondPostLatField, value ); }
		}

		/// <summary>
		/// Id документа реализации (основание - Акт, ТТН)
		/// </summary>
		public string _Osnovanie
		{
			get { return _GetBaseDoc( OsnovanieField._ID ); }
			set{ _SetBaseDocs( OsnovanieField._ID, value ); }
		}

		/// <summary>
		/// HTMLText
		/// </summary>
		public override string _HTMLText
		{
			get { return GetPropData( HTMLTextField ); }
			set { SetProp( HTMLTextField, value ); }
		}

		/// <summary>
		/// Id шаблона печатной формы
		/// </summary>
		public string _TemplateId
		{
			get { return GetPropData( LangField ); }
			set { SetProp( LangField, value ); }
		}

		#endregion

		#region представление данных полей документа

		/// <summary>
		/// Продавец
		/// </summary>
		public V2.Person Prodavets
		{
			get { return _Prodavets.Length == 0 ? null : new V2.Person( _Prodavets ); }
		}

		/// <summary>
		/// Р/c продавца
		/// </summary>
		public V2.Persons.Sklad2 ProdavetsRS
		{
			get { return _ProdavetsRS.Length == 0 ? null : new V2.Persons.Sklad2( _ProdavetsRS ); }
		}

		/// <summary>
		/// Покупатель
		/// </summary>
		public V2.Person Pokupatel
		{
			get { return _Pokupatel.Length == 0 ? null : new V2.Person( _Pokupatel ); }
		}

		/// <summary>
		/// Р/c покупателя
		/// </summary>
		public V2.Persons.Sklad2 PokupatelRS
		{
			get { return _PokupatelRS.Length == 0 ? null : new V2.Persons.Sklad2( _PokupatelRS ); }
		}

		/// <summary>
		/// Валюта
		/// </summary>
		public override V2.Resources.Currency Currency
		{
			get { return _Valyuta.Length == 0 ? null : new V2.Resources.Currency( _Valyuta ); }
		}

		/// <summary>
		/// Грузоотправитель
		/// </summary>
		public V2.Person GO
		{
			get { return _GO.Length == 0 ? null : new V2.Person( _GO ); }
		}

		/// <summary>
		/// Грузополучатель
		/// </summary>
		public V2.Person GP
		{
			get { return _GP.Length == 0 ? null : new V2.Person( _GP ); }
		}

		/// <summary>
		/// Договор
		/// </summary>
		public V2.Docs.Dogovora.Dogovor Dogovor
		{
			get { return _Dogovor.Length == 0 ? null : new V2.Docs.Dogovora.Dogovor( _Dogovor ); }
		}

		/// <summary>
		/// Приложение
		/// </summary>
		public V2.Docs.Doc Prilozhenie
		{
			get { return _Prilozhenie.Length == 0 ? null : new V2.Docs.Doc( _Prilozhenie ); }
		}


		/// <summary>
		/// Документ реализации (основание - Акт, ТТН)
		/// </summary>
		public V2.Docs.Doc Osnovanie
		{
			get { return _Osnovanie.Length == 0 ? null : new V2.Docs.Doc( _Osnovanie ); }
		}

		/// <summary>
		/// Позиции документа
		/// </summary>
		public abstract IInvoicePosition[] GetPositions();

		#endregion

		#region TextHTML

		public override void RenderHTML( TextWriter w, HTMLRendererParameters p )
		{
			ITemplate templ;

			if( _TemplateId.Length > 0 )
			{
				_HTMLText = TemplateBase.GetTemplateHTML( _TemplateId );
				templ = new TemplateBase( this );
				templ.UpdateHTMLFieldsValue( true );
				w.Write( _HTMLText );
			}
			else
			{
				templ = new TemplateError( this );
				templ.Render( w );
			}
		}


		public override void UpdateHTML( TextWriter w, bool streamText, bool clearBlueFields )
		{
			TemplateBase templ = new TemplateBase( this );
			templ.UpdateHTMLFieldsValue( clearBlueFields );
			if( streamText ) w.Write( _HTMLText );
		}

		#endregion

		public InvoiceBase( string id ) : base( id )
		{
		}
	}
}