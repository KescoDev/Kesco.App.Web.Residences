namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Shipment
{
	/// <summary>
	/// Запросы для сводных отчетов по активности, связанной с отправками
	/// </summary>
	public class RWReportQueries
	{
		/// <summary>
		/// Отчет "Оказанные услуги по отправкам".
		/// Параметр - Ids отправок через запятую.
		/// </summary>
		public static string AktUslReport = @"
IF object_id('tempdb..#Услуги') IS NOT NULL DROP TABLE #Услуги

CREATE TABLE #Услуги (КодДокумента int,
				НомерДокумента nvarchar(50),
				ДатаДокумента datetime,
				КодВалюты int,
				Валюта nvarchar(10),
				КодИсполнителя int,
				Исполнитель nvarchar(50),
				КодЗаказчика int,
				Заказчик nvarchar(50),
				КодРесурса int,
				Ресурс nvarchar(300),
				Всего money)

INSERT #Услуги(КодДокумента, КодРесурса, Ресурс, Всего)
SELECT КодДокумента, КодРесурса, РесурсРус, SUM(Всего) Всего
FROM vwОказанныеУслуги (nolock)
WHERE КодУчасткаОтправкиВагона IN ( {0} )
GROUP BY КодДокумента, КодРесурса, РесурсРус

IF object_id('tempdb..#ДопИнфо') IS NOT NULL DROP TABLE #ДопИнфо
CREATE TABLE #ДопИнфо (Код int, Текст nvarchar(50), Дата datetime)

INSERT #ДопИнфо
SELECT КодДокумента, НомерДокумента, ДатаДокумента
FROM vwДокументы (nolock) WHERE КодДокумента IN (SELECT КодДокумента FROM #Услуги)

UPDATE #Услуги
SET НомерДокумента = Текст,
	ДатаДокумента = Дата
FROM #Услуги INNER JOIN #ДопИнфо ON #Услуги.КодДокумента=#ДопИнфо.Код

UPDATE #Услуги
SET КодВалюты = КодРесурса1,
	КодИсполнителя = КодЛица1,
	КодЗаказчика = КодЛица2
FROM #Услуги INNER JOIN vwДокументыДанные (nolock) ON #Услуги.КодДокумента=vwДокументыДанные.КодДокумента

DELETE #ДопИнфо INSERT #ДопИнфо (Код, Текст)
SELECT КодЛица, Кличка FROM Справочники.dbo.vwЛица (nolock) WHERE КодЛица IN(SELECT КодИсполнителя FROM #Услуги UNION SELECT КодЗаказчика FROM #Услуги)

UPDATE #Услуги SET Исполнитель=Текст FROM #Услуги INNER JOIN #ДопИнфо ON #Услуги.КодИсполнителя=#ДопИнфо.Код
UPDATE #Услуги SET Заказчик=Текст FROM #Услуги INNER JOIN #ДопИнфо ON #Услуги.КодЗаказчика=#ДопИнфо.Код

DELETE #ДопИнфо INSERT #ДопИнфо (Код, Текст)
SELECT Ресурсы.КодРесурса, Ресурсы.РесурсРус FROM #Услуги INNER JOIN Справочники.dbo.Ресурсы Ресурсы ON #Услуги.КодВалюты = Ресурсы.КодРесурса
UPDATE #Услуги SET Валюта=Текст FROM #Услуги INNER JOIN #ДопИнфо ON #Услуги.КодВалюты=#ДопИнфо.Код

SELECT * FROM #Услуги

IF object_id('tempdb..#ДопИнфо') IS NOT NULL DROP TABLE #ДопИнфо
IF object_id('tempdb..#Услуги') IS NOT NULL DROP TABLE #Услуги";


		public static string TtnReport_WhereClause = @"
SELECT КодОтправкиВагона 
FROM vwОтправкаВагоновУчастки
WHERE КодУчасткаОтправкиВагона IN ( {0} )";

		public static string TtnReport = @"
IF object_id('tempdb..#Движения') IS NOT NULL DROP TABLE #Движения 

CREATE TABLE #Движения (КодДокумента int,
						НомерДокумента nvarchar(50),
						ДатаДокумента datetime,
						КодТипаДокумента int,
						ТипДокумента nvarchar(100),
						КодВалюты int,
						Валюта nvarchar(10),
						КодПоставщика int,
						Поставщик nvarchar(50),
						КодПолучателя int,
						Получатель nvarchar(50),
						КодРесурса int,
						Ресурс nvarchar(300),
						Количество money,
						КодЕдиницыИзмерения int,
						ЕдиницаИзмерения nvarchar(50),
						СуммаБезНДС money,
						СуммаНДС money,
						Всего money )

INSERT #Движения( КодДокумента, КодРесурса, Ресурс, Количество, КодЕдиницыИзмерения, СуммаБезНДС, СуммаНДС, Всего )
SELECT КодДокумента, КодРесурса, РесурсРус, SUM(ROUND(Количество,3)) Количество, КодЕдиницыИзмерения, SUM(ISNULL(СуммаБезНДС, 0)) СуммаБезНДС, SUM(ISNULL(СуммаНДС, 0)) СуммаНДС, SUM(ISNULL(Всего, 0)) Всего
FROM vwДвиженияНаСкладах (nolock)
WHERE КодОтправкиВагона IN (
	{0}
)
GROUP BY КодДокумента, КодРесурса, РесурсРус, КодЕдиницыИзмерения

IF object_id('tempdb..#ДопИнфо') IS NOT NULL DROP TABLE #ДопИнфо
CREATE TABLE #ДопИнфо (Код int, Текст nvarchar(50), Дата datetime, Тип int)

INSERT #ДопИнфо
SELECT КодДокумента, НомерДокумента, ДатаДокумента, КодТипаДокумента
FROM vwДокументы (nolock) WHERE КодДокумента IN (SELECT КодДокумента FROM #Движения)

UPDATE #Движения
SET НомерДокумента = Текст,
	ДатаДокумента = Дата,
	КодТипаДокумента = Тип
FROM #Движения INNER JOIN #ДопИнфо ON #Движения.КодДокумента=#ДопИнфо.Код

UPDATE #Движения
SET КодВалюты = КодРесурса1,
	КодПоставщика = КодЛица1,
	КодПолучателя = КодЛица2
FROM #Движения INNER JOIN vwДокументыДанные (nolock) ON #Движения.КодДокумента=vwДокументыДанные.КодДокумента

UPDATE #Движения
SET ТипДокумента = ТипыДокументов.ТипДокумента
FROM #Движения INNER JOIN ТипыДокументов (nolock) ON #Движения.КодТипаДокумента=ТипыДокументов.КодТипаДокумента

DELETE #ДопИнфо INSERT #ДопИнфо (Код, Текст)
SELECT КодЛица, Кличка FROM Справочники.dbo.vwЛица (nolock) WHERE КодЛица IN(SELECT КодПоставщика FROM #Движения UNION SELECT КодПолучателя FROM #Движения)

UPDATE #Движения SET Поставщик=Текст FROM #Движения INNER JOIN #ДопИнфо ON #Движения.КодПоставщика=#ДопИнфо.Код
UPDATE #Движения SET Получатель=Текст FROM #Движения INNER JOIN #ДопИнфо ON #Движения.КодПолучателя=#ДопИнфо.Код

DELETE #ДопИнфо INSERT #ДопИнфо (Код, Текст)
SELECT Ресурсы.КодРесурса, Ресурсы.РесурсРус FROM #Движения INNER JOIN Справочники.dbo.Ресурсы Ресурсы ON #Движения.КодВалюты = Ресурсы.КодРесурса
UPDATE #Движения SET Валюта=Текст FROM #Движения INNER JOIN #ДопИнфо ON #Движения.КодВалюты = #ДопИнфо.Код

DELETE #ДопИнфо INSERT #ДопИнфо (Код, Текст)
SELECT ЕдиницыИзмерения.КодЕдиницыИзмерения, ЕдиницыИзмерения.ЕдиницаРус FROM #Движения INNER JOIN Справочники.dbo.ЕдиницыИзмерения ЕдиницыИзмерения ON #Движения.КодЕдиницыИзмерения = ЕдиницыИзмерения.КодЕдиницыИзмерения
UPDATE #Движения SET ЕдиницаИзмерения=Текст FROM #Движения INNER JOIN #ДопИнфо ON #Движения.КодЕдиницыИзмерения=#ДопИнфо.Код

SELECT * FROM #Движения

IF object_id('tempdb..#ДопИнфо') IS NOT NULL DROP TABLE #ДопИнфо
IF object_id('tempdb..#Движения') IS NOT NULL DROP TABLE #Движения";
	}
}
