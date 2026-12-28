using System;
using System.Data;
using System.IO;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select
{
	/// <summary>
	/// Источник данных для выбора в Select контроле участка отправок
	/// </summary>
	public class DeliveryPosition : DSODeliveryPosition, IDso4Select
	{
		/// <summary>
		/// Получение настроек для источника данных по участкам отправок
		/// </summary>
		/// <param name="detailsUrl">URL формы с детальной информацией по участку отправки</param>
		/// <param name="advSearchUrl">URL формы расширенного поиска</param>
		public void GetSettings( out string detailsUrl, out string advSearchUrl )
		{
			// Т.к. для участка отправки не нужно использовать расширенный поиск и выводить детальную
			// информацию (при выбранном значении выводится текстовый контрол) - не задаем соответствующие URL
			detailsUrl = null;
			advSearchUrl = null;
		}


		/// <summary>
		/// Получение таблицы с данными участков отправки
		/// </summary>
		/// <param name="searchText">текст, который используется для фильтрации полученных данных</param>
		/// <param name="maxRecords">максимальное количество возвращаемых строк</param>
		public DataTable GetData( string searchText, int maxRecords )
		{
			this.startRecord = 0;
			this.maxRecords = maxRecords;

			this.SearchText.Text = searchText;
			this.SearchText.Enabled = true;

			DataTable dt = new DataTable();
			Env.Docs.Find( this, dt );
			return dt;
		}


		/// <summary>
		/// Получение таблицы с данными участков отправки
		/// </summary>
		/// <param name="id">идентификатор отправки</param>
		public DataTable GetData( string id )
		{
			DeliveryPosition dso = (DeliveryPosition) Activator.CreateInstance( GetType() );

			dso.IDs.Add( id );
			dso.IDs.Enabled = true;

			DataTable dt = new DataTable();
			Env.Docs.Find( dso.GetSqlCommand().CommandText, dt );

			return dt;
		}


		public void RenderHeader( TextWriter w, ref int h )
		{
			h += 18;
			w.Write( "<td>Участок отправки</td>" );
		}


		public virtual void RenderCurrentItem( TextWriter w, DataRow row, ref int h )
		{
			w.Write( "<td nowrap>{0}</td>",
				row[ "НомерВагона" ].ToString() + " - " + row[ "НомерДокумента" ].ToString() +
				" (" + DateTime.Parse( row[ "ДатаОтправления" ].ToString() ).ToString( "d" ) + ")"
			);
		}
	}
}