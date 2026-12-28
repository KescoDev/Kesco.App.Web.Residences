using System.Data;
using System.IO;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	/// <summary>
	/// »нтерфейс, реализующий методы получени€ данных дл€ select контрола
	/// </summary>
	public interface IDso4Select
	{
        /// <summary>
        /// ѕолучение URL адресов формы детализированного поиска и детализированного просмотра дл€ источника данных
        /// </summary>
        /// <param name="detailsUrl">URL формы с детальной информацией</param>
        /// <param name="advSearchUrl">URL формы расширенного поиска</param>
        void GetSettings(out string detailsUrl, out string advSearchUrl);

        /// <summary>
        /// ѕолучение данных по заданному критерию поиска и с учЄтом максимального кол-ва отображаемых записей
        /// </summary>
        /// <param name="searchText">текст, который используетс€ дл€ фильтрации полученных данных</param>
        /// <param name="maxRecords">максимальное количество возвращаемых строк</param>
        DataTable GetData( string searchText, int maxRecords );

		/// <summary>
		/// ѕолучение набора данных по заданному идентификатору
		/// </summary>
		/// <param name="id">идентификатор объекта</param>
		DataTable GetData( string id );

		/// <summary>
		/// ѕолучение идентификатора элемента (записи)
		/// </summary>
		/// <param name="row">исходна€ запись данных</param>
		/// <returns>идентификатор</returns>
		string GetID( DataRow row );

		/// <summary>
		/// ѕолучение наименовани€ элемента
		/// </summary>
		/// <param name="row">исходна€ запись данных</param>
		/// <returns>наименование элемента</returns>
		string GetName( DataRow row );

		/// <summary>
		/// –ендеринг строки заголовка дл€ выпадающего списка
		/// </summary>
		/// <param name="w">поток дл€ вывода</param>
		void RenderHeader( TextWriter w, ref int h );

		/// <summary>
		/// –ендеринг строки с данными дл€ выпадающего списка
		/// </summary>
		/// <param name="w">поток дл€ вывода</param>
		/// <param name="row">исходна€ запись данных</param>
		void RenderCurrentItem( TextWriter w, DataRow row, ref int h );

		bool HasEnabledNotFixedOptions();

		void SaveToUrl( ref string url );

        void SetSearchText(string searchText);
		/// <summary>
		/// »спользовать при формировании SQL запроса часть ORDER BY
		/// </summary>
		/// <param name="use">true - использовать; false - не использовать</param>
		void UseOrderBy( bool use );
	}
}