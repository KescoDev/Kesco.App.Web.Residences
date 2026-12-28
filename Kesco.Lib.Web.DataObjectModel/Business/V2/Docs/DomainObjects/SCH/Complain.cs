using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH
{
	public class Complain: Doc
	{
		public Complain(string id):base(id)
		{
			this._Type=Kesco.Lib.Web.DocTypes.DocType._Complain;
		}
	
		public Kesco.Lib.Web.DocTypes.Field   CurrencyField		{get{return new Kesco.Lib.Web.DocTypes.Field("10011");}}  //Валюта
		public string _Currency	{get{return GetPropData(CurrencyField);}		set{SetProp(CurrencyField,value);}}
		public override Resources.Currency Currency {get{return _Currency.Length==0?null:new Resources.Currency(_Currency);}}

		public Kesco.Lib.Web.DocTypes.Field   ComplainerField   {get{return new Kesco.Lib.Web.DocTypes.Field("10006");}}  //Жалобщик
		public string _Complainer	{get{return GetPropData(ComplainerField);}	set{SetProp(ComplainerField,value);}}
		public V2.Person Complainer	{get{ return _Complainer.Length==0?null:new V2.Person(_Complainer);}}
	
		public Kesco.Lib.Web.DocTypes.Field   ComplainerEmlField			{get{return new Kesco.Lib.Web.DocTypes.Field("10007");}}  //Лицо заявителя
		public string _ComplainerEml	{get{return GetPropData(ComplainerEmlField);}		set{SetProp(ComplainerEmlField,value);}}
		public V2.Person ComplainerEml	{get{ return _ComplainerEml.Length==0?null:new V2.Person(_ComplainerEml);}}

		public Kesco.Lib.Web.DocTypes.Field   OffenderField   {get{return new Kesco.Lib.Web.DocTypes.Field("10008");}}  //Нарушитель
		public string _Offender	{get{return GetPropData(OffenderField);}	set{SetProp(OffenderField,value);}}
		public V2.Person Offender	{get{ return _Complainer.Length==0?null:new V2.Person(_Offender);}}
	
		public Kesco.Lib.Web.DocTypes.Field   OffenderEmlField			{get{return new Kesco.Lib.Web.DocTypes.Field("10009");}}  //Лицо нарушителя
		public string _OffenderEml	{get{return GetPropData(OffenderEmlField);}		set{SetProp(OffenderEmlField,value);}}
		public V2.Person OffenderEml	{get{ return _OffenderEml.Length==0?null:new V2.Person(_OffenderEml);}}

		public Kesco.Lib.Web.DocTypes.Field   ComplainText			{get{return new Kesco.Lib.Web.DocTypes.Field("10010");}}  //Содержание жалобы
		public string _ComplainText {get{return GetPropData(ComplainText);}		set{SetProp(ComplainText,value);}}
	}
}
