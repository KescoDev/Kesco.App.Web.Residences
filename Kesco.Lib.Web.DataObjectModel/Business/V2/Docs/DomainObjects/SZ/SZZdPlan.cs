

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SZ
{
	/// <summary>
	/// Служебная записка на заказ ЖД плана
	/// </summary>
	public class SzZdPlan : V2.Docs.BaseRWPlan
	{
		public override Kesco.Lib.Web.DocTypes.Field MonthShipField { get { return new Kesco.Lib.Web.DocTypes.Field( "1174" ); } }

		public override Kesco.Lib.Web.DocTypes.Field ProdavetsField { get { return new Kesco.Lib.Web.DocTypes.Field( "1175" ); } }

		public override Kesco.Lib.Web.DocTypes.Field ProdavetsNameField { get { return new Kesco.Lib.Web.DocTypes.Field( "1668" ); } }

		public override Kesco.Lib.Web.DocTypes.Field PokupatelField { get { return new Kesco.Lib.Web.DocTypes.Field( "1176" ); } }

		public override Kesco.Lib.Web.DocTypes.Field PokupatelNameField { get { return new Kesco.Lib.Web.DocTypes.Field( "1669" ); } }

		public override Kesco.Lib.Web.DocTypes.Field DogovorField { get { return new Kesco.Lib.Web.DocTypes.Field( "1177" ); } }

		public override Kesco.Lib.Web.DocTypes.Field ResourceField { get { return new Kesco.Lib.Web.DocTypes.Field( "1178" ); } }

		public override Kesco.Lib.Web.DocTypes.Field KolichestvoField { get { return new Kesco.Lib.Web.DocTypes.Field( "1180" ); } }

		public override Kesco.Lib.Web.DocTypes.Field UnitField { get { return new Kesco.Lib.Web.DocTypes.Field( "1179" ); } }

		public override Kesco.Lib.Web.DocTypes.Field GPField { get { return new Kesco.Lib.Web.DocTypes.Field( "1181" ); } }

		public override Kesco.Lib.Web.DocTypes.Field GPNameField { get { return new Kesco.Lib.Web.DocTypes.Field( "1670" ); } }

		public override Kesco.Lib.Web.DocTypes.Field GPRwIdField { get { return new Kesco.Lib.Web.DocTypes.Field( "1182" ); } }

		public override Kesco.Lib.Web.DocTypes.Field GPOkpoField { get { return new Kesco.Lib.Web.DocTypes.Field( "1185" ); } }

		public override Kesco.Lib.Web.DocTypes.Field GPAddressField { get { return new Kesco.Lib.Web.DocTypes.Field( "1186" ); } }

		public override Kesco.Lib.Web.DocTypes.Field GPWeselField { get { return new Kesco.Lib.Web.DocTypes.Field( "1183" ); } }

		public override Kesco.Lib.Web.DocTypes.Field GPBorderWeselField { get { return new Kesco.Lib.Web.DocTypes.Field( "1184" ); } }

		public override Kesco.Lib.Web.DocTypes.Field GPNoteField { get { return new Kesco.Lib.Web.DocTypes.Field( "1187" ); } }

		public override Kesco.Lib.Web.DocTypes.Field AgentRFField { get { return new Kesco.Lib.Web.DocTypes.Field( "1188" ); } }

		public override Kesco.Lib.Web.DocTypes.Field AgentRFNameField { get { return new Kesco.Lib.Web.DocTypes.Field( "1691" ); } }

		public override Kesco.Lib.Web.DocTypes.Field AgentRFOkpoField { get { return new Kesco.Lib.Web.DocTypes.Field( "1671" ); } }

		public override Kesco.Lib.Web.DocTypes.Field AgentRFAddressField { get { return new Kesco.Lib.Web.DocTypes.Field( "1225" ); } }

		public override Kesco.Lib.Web.DocTypes.Field AgentsAbroadField { get { return new Kesco.Lib.Web.DocTypes.Field( "1689" ); } }

		public override Kesco.Lib.Web.DocTypes.Field CountryField { get { return new Kesco.Lib.Web.DocTypes.Field( "1191" ); } }

		public override Kesco.Lib.Web.DocTypes.Field PrimechanieField { get { return new Kesco.Lib.Web.DocTypes.Field( "1190" ); } }

		public override Kesco.Lib.Web.DocTypes.Field AdvNoteStandartField { get { return new Kesco.Lib.Web.DocTypes.Field( "1218" ); } }

		/// <summary>
		/// Поле "Экспедиторы за территорией РФ" (текст)
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   AgentOutBorderField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1189" ); }
		}
		/// <summary>
		/// Экспедиторы за территорией РФ (текст)
		/// </summary>
		public string _AgentOutBorder
		{
			get { return GetPropData( AgentOutBorderField ); }
			set { SetProp( AgentOutBorderField, value ); }
		}


		public void FillFromDoc( string idDoc )
		{
			if( idDoc == null || !System.Text.RegularExpressions.Regex.IsMatch( idDoc, "^\\d+$" ) )
				return;

			V2.Docs.Doc d = new Doc( idDoc );
			if( d.Unavailable || d.DataUnavailable )
				return;

			switch( d._Type )
			{
				//копирование документа
				case Kesco.Lib.Web.DocTypes.DocType._SZ_ZD_Plan:
					V2.Docs.SZ.SzZdPlan doc = new V2.Docs.SZ.SzZdPlan( idDoc );
					_Date = doc._Date;
					_MonthShip = doc._MonthShip;
					_Pokupatel = doc._Pokupatel;
					_PokupatelName = doc._PokupatelName;
					_Prodavets = doc._Prodavets;
					_ProdavetsName = doc._ProdavetsName;
					_Dogovor = doc._Dogovor;
					_Resource = doc._Resource;
					_Unit = doc._Unit;
					_Kolichestvo = doc._Kolichestvo;
					_GP = doc._GP;
					_GPName = doc._GPName;
					_GPRwId = doc._GPRwId;
					_GPOkpo = doc._GPOkpo;
					_GPAddress = doc._GPAddress;
					_GPWesel = doc._GPWesel;
					_GPBorderWesel = doc._GPBorderWesel;
					_GPNote = doc._GPNote;
					_AgentRF = doc._AgentRF;
					_AgentRFName = doc._AgentRFName;
					_AgentRFOkpo = doc._AgentRFOkpo;
					_AgentRFAddress = doc._AgentRFAddress;
					_Country = doc._Country;
					_AdvNoteStandart = doc._AdvNoteStandart;
					_Primechanie = doc._Primechanie;
					_Description = doc._Description;

					break;
			}
		}


		public SzZdPlan( string id ) : base( id )
		{
			this._Type = Kesco.Lib.Web.DocTypes.DocType._SZ_ZD_Plan;
		}

	}
}