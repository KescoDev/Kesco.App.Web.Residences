using System;

using Kesco.Lib.Web.DocTypes;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SZ
{
	public class SZ4_ : SZ_
	{
		public override Field DataPlatezhaField { get { return new Field("552"); } }    //Дата оплаты

		public override Field SummaField { get { return new Field("553"); } }   //Сумма
		public override Field ValyutaField { get { return null; } }             //валюта суммы
		public override Field ValyutaPlatezhaField { get { return null; } }             //валюта оплаты
		public override Field ConvertTypeField { get { return null; } }             //Конвертация в рубли
		public override Field ConvertKursField { get { return null; } }             //доп.% или курс конвертации

		//лица и счета
		public override Field PlatelschikField { get { return new Field("557"); } }     //Плательщик
		public override Field PoluchatelField { get { return new Field("558"); } }      //Получатель
		public override Field PoluchatelRSField { get { return new Field("560"); } }    //р./с.
		public override Field PoluchatelBankRSField { get { return null; } }                //р/с банка (типа K или N)

		public override Field NaznacheniePlatezhaField { get { return new Field("563"); } }     //Назначение платежа
		public override Field StavkaNDSField { get { return null; } }               //ставка НДС


		public override Field DogovorField { get { return null; } }             //договор
		public override Field DokumentyOsnovaniyaField { get { return new Field("74"); } }
		public override Field PasportSdelkiField { get { return null; } }             //Паспорт сделки
		public override Field OrderCodeField => null;

		public Field PoluchatelOKATOField { get { return new Field("649"); } }          //Получатель ОКАТО
		public Field PoluchatelOKTMOField { get { return new Field("1797"); } } //Получатель OKTMO

		public Field VidNalogaField { get { return new Field("554"); } }                //Валюта суммы
		public Field KBKField { get { return new Field("561"); } }              //КБК
		public Field PeriodField { get { return new Field("562"); } }           //Период
		public Field PayerStatusField { get { return new Field("1519"); } }         //Статус налогоплательщика

		public string _PayerStatus { get { return GetPropData(PayerStatusField); } set { SetProp(PayerStatusField, value); } }

		public override string _Valyuta { get { return Env.RusCurrencyID.ToString(); } set { } }
		public override string _ValyutaPlatezha { get { return Env.RusCurrencyID.ToString(); } set { } }

		public string _PoluchatelOKATO { get { return GetPropData(PoluchatelOKATOField); } set { SetProp(PoluchatelOKATOField, value); } }
		public string _PoluchatelOKTMO { get { return GetPropData(PoluchatelOKTMOField); } set { SetProp(PoluchatelOKTMOField, value); } }

		public string _VidNaloga { get { return GetPropData(VidNalogaField); } set { SetProp(VidNalogaField, value); } }
		public string _KBK { get { return GetPropData(KBKField); } set { SetProp(KBKField, value); } }
		public string _Period { get { return GetPropData(PeriodField); } set { SetProp(PeriodField, value); } }


		public Persons.NalogType NalogType { get { return _VidNaloga.Length > 0 ? new Persons.NalogType(_VidNaloga) : null; } }


		public SZ4_(string id) : base(id)
		{
			this._Type = DocType._SZ4;
		}
	}
}
