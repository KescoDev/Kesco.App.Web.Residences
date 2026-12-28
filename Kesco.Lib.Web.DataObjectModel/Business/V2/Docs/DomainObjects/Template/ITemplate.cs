using System.IO;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.DomainObjects
{
	/// <summary>
	/// Интерфейс нужен для фабрики классов. Шаблоны печатных форм должны его реализовывать.
	/// </summary>
	public interface ITemplate
	{
		/// <summary>
		/// Формирование печатной формы
		/// </summary>
		void Render( TextWriter w );


		/// <summary>
		/// Изменение значений полей ПФ на основании новых данных ЭФ
		/// </summary>
		void UpdateHTMLFieldsValue(bool clearBlueFields);
	}
}
