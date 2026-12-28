using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH.Invoice
{
	/// <summary>
	/// документ Invoice
	/// соответствует документу Счет-Фактура, но в 1С не переносится
	/// </summary>
	public class InvoiceDocument : InvoiceBase
	{
		#region описание полей документа

		// Переопределение Id полей
		public override Kesco.Lib.Web.DocTypes.Field ProdavetsField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1130" ); } }
		public override Kesco.Lib.Web.DocTypes.Field ProdavetsRSField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1131" ); } }
		public override Kesco.Lib.Web.DocTypes.Field PokupatelField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1132" ); } }
		public override Kesco.Lib.Web.DocTypes.Field PokupatelRSField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1161" ); } }
		public override Kesco.Lib.Web.DocTypes.Field GOField			{ get { return new Kesco.Lib.Web.DocTypes.Field( "1133" ); } }
		public override Kesco.Lib.Web.DocTypes.Field GPField			{ get { return new Kesco.Lib.Web.DocTypes.Field( "1134" ); } }
		public override Kesco.Lib.Web.DocTypes.Field ValyutaField		{ get { return new Kesco.Lib.Web.DocTypes.Field( "1135" ); } }
		public override Kesco.Lib.Web.DocTypes.Field DogovorField		{ get { return new Kesco.Lib.Web.DocTypes.Field( "1146" ); } }
		public override Kesco.Lib.Web.DocTypes.Field PrilozhenieField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1147" ); } }
		public override Kesco.Lib.Web.DocTypes.Field PrimechanieField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1162" ); } }
		public override Kesco.Lib.Web.DocTypes.Field BasisField		{ get { return new Kesco.Lib.Web.DocTypes.Field( "1164" ); } }
		public override Kesco.Lib.Web.DocTypes.Field BasisNameField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1699" ); } }
		public override Kesco.Lib.Web.DocTypes.Field DestinationField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1165" ); } }
		public override Kesco.Lib.Web.DocTypes.Field RukovoditelFirstField			{ get { return new Kesco.Lib.Web.DocTypes.Field( "1495" ); } }
		public override Kesco.Lib.Web.DocTypes.Field RukovoditelFirstLatField		{ get { return new Kesco.Lib.Web.DocTypes.Field( "1592" ); } }
		public override Kesco.Lib.Web.DocTypes.Field RukovoditelFirstPostField		{ get { return new Kesco.Lib.Web.DocTypes.Field( "1496" ); } }
		public override Kesco.Lib.Web.DocTypes.Field RukovoditelFirstPostLatField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1599" ); } }
		public override Kesco.Lib.Web.DocTypes.Field RukovoditelSecondField		{ get { return new Kesco.Lib.Web.DocTypes.Field( "1497" ); } }
		public override Kesco.Lib.Web.DocTypes.Field RukovoditelSecondLatField		{ get { return new Kesco.Lib.Web.DocTypes.Field( "1593" ); } }
		public override Kesco.Lib.Web.DocTypes.Field RukovoditelSecondPostField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1498" ); } }
		public override Kesco.Lib.Web.DocTypes.Field RukovoditelSecondPostLatField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1600" ); } }
		public override Kesco.Lib.Web.DocTypes.Field OsnovanieField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1145" ); } }
		public override Kesco.Lib.Web.DocTypes.Field HTMLTextField		{ get { return new Kesco.Lib.Web.DocTypes.Field( "1148" ); } }
		public override Kesco.Lib.Web.DocTypes.Field LangField			{ get { return new Kesco.Lib.Web.DocTypes.Field( "1709" ); } }

		/// <summary>
		/// Поле документа "Счет, инвойс проформа"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   SchetField			{ get { return new Kesco.Lib.Web.DocTypes.Field( "1638" ); } }
		/// <summary>
		/// Поле документа "Платежные документы"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PlatezhkiField		{ get { return new Kesco.Lib.Web.DocTypes.Field( "1639" ); } }
		/// <summary>
		/// Поле документа "Аккредитив"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   AkkredField			{ get { return new Kesco.Lib.Web.DocTypes.Field( "1665" ); } }
		/// <summary>
		/// Поле документа "Коносамент"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   BillOfLadingField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1667" ); } }

		/// <summary>
		/// Поле документа "Дата оплаты"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   DateDueField		{ get { return new Kesco.Lib.Web.DocTypes.Field( "1622" ); } }
		/// <summary>
		/// Поле документа "Уступка права требования"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   AssignClaimsField	{ get { return new Kesco.Lib.Web.DocTypes.Field( "1666" ); } }

		/// <summary>
		/// Поле документа "Необходимо оплатить"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   ToBePaidField			{ get { return new Kesco.Lib.Web.DocTypes.Field( "1763" ); } }

		#endregion

		#region данные полей документа

		/// <summary>
		/// Id документов "Счет, инвойс проформа"
		/// </summary>
		public string _Schets		{ get { return _GetBaseDocs( SchetField._ID ); }		set{_SetBaseDocs( SchetField._ID, value ); } }
		/// <summary>
		/// Id документов "Платежные документы"
		/// </summary>
		public string _Platezhki	{ get { return _GetBaseDocs( PlatezhkiField._ID ); }	set{_SetBaseDocs( PlatezhkiField._ID, value ); } }
		/// <summary>
		/// Id документа "Аккредитив"
		/// </summary>
		public string _Akkred		{ get { return _GetBaseDocs( AkkredField._ID ); }		set{_SetBaseDocs( AkkredField._ID, value ); } }
		/// <summary>
		/// Id документа "Коносамент"
		/// </summary>
		public string _BillOfLading	{ get { return _GetBaseDocs( BillOfLadingField._ID ); }	set{_SetBaseDocs( BillOfLadingField._ID, value ); } }

		/// <summary>
		/// Дата оплаты
		/// </summary>
		public string _DateDue		{ get { return GetPropData( DateDueField ); }			set{ SetProp( DateDueField, value ); } }
		/// <summary>
		/// Уступка права требования
		/// </summary>
		public string _AssignClaims	{ get { return GetPropData( AssignClaimsField ); }		set{ SetProp( AssignClaimsField, value ); } }

		/// <summary>
		/// Необходимо оплатить
		/// </summary>
		public string _ToBePaid			{ get { return GetPropData( ToBePaidField ); }		set{ SetProp( ToBePaidField, value ); } }

		#endregion

		#region представление данных полей документа

		public override IInvoicePosition[] GetPositions()
		{
			ArrayList arr = new ArrayList();
			if( _Osnovanie.Length > 0 )
			{
				DataTable tblMRIS = V2.Docs.SCH.Nakladnaya.GetMrisSales( _Osnovanie );
				foreach( DataRow row in tblMRIS.Rows )
					arr.Add( new InvoicePositionAdapter4MRIS( row ) );

				DataTable tblUsls = V2.Docs.AKTS.AktUsl.GetUslsGroup( _Osnovanie );
				foreach( DataRow row in tblUsls.Rows )
					arr.Add( new InvoicePositionAdapter4Usls( row ) );
			}

			return (IInvoicePosition[])arr.ToArray(typeof(IInvoicePosition));
		}

		/// <summary>
		/// Аккредитив
		/// </summary>
		public V2.Docs.Doc Akkred { get { return _Akkred.Length==0?null:new V2.Docs.Doc(_Akkred);}}
		/// <summary>
		/// Коносамент
		/// </summary>
		public V2.Docs.Doc BillOfLading { get { return _BillOfLading.Length==0?null:new V2.Docs.Doc(_BillOfLading);}}

		public DateTime DateDue
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _DateDue, DateTime.MinValue ); }
		}

		/// <summary>
		/// Платежные документы
		/// </summary>
		public Doc[] Platezhki
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Platezhki);
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
				return arr;
			}
		}

		/// <summary>
		/// Счета
		/// </summary>
		public Doc[] Schets
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Schets);
				Doc[] arr = new Doc[col.Count];
				for(int i=0;i<arr.Length;i++) arr[i]=new Doc(col[i]);
				return arr;
			}
		}

		#endregion

		public InvoiceDocument( string id ) : base( id )
		{
			_Type = Kesco.Lib.Web.DocTypes.DocType._Invoice;
		}
	}
}
