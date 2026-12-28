#if !CLEAR
using System;

namespace Kesco.Lib.Web.DataObjectModel._1C
{
	[Serializable]
	public class PlatezhnoePoruchenie
	{

		public bool IsExists;
		public string Код;
		public int Рар_КодДокументаОУ;
		public int Рар_НомерДокумента;

		public int Организация;
		public int Контрагент;
		public int СчетОрганизации;
		public int СчетКонтрагента;

		public string ТекстПлательщика;
		public string ТекстПолучателя;
		public string ИННПлательщика;
		public string ИННПолучателя;
		public string КПППлательщика;
		public string КПППолучателя;


		public string Вид;
		public string Назначение;
		public string Очередность;
		public decimal Сумма;
		
		
		public PlatezhnoePoruchenie()
		{
			IsExists = false;
		}
	}
}

#endif