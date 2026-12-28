namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs
{
	/// <summary>
	/// Интерфейс для описания свойств позиции табличной части документов реализации:
	/// акта выполненных работ/услуг, счета на предоплату, движений товаров согласно ТТН.
	/// </summary>
	public interface ITradePosition
	{
		string _IDPos		{ get;}
		string _Resource	{ get; set; }
		string _Kolichestvo	{ get; set; }
		string _Unit		{ get; set; }
		string _MCoef		{ get; set; }
		string _CostOutNDS	{ get; set; }
		string _SummaOutNDS	{ get; set; }
		string _Vsego		{ get; set; }
		string _SummaNDS	{ get; set; }
		string _StavkaNDS	{ get; set; }
	}
}