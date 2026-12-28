namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Deliveries
{
	/// <summary>
	/// Запросы для фильтра отправок
	/// </summary>
	public class FQuery
	{
		#region Главный запрос поиска
		/// <summary>
		/// Главный запрос поиска
		/// </summary>
		public static string MainQuery=@"
SELECT
	DV.*,
	ED.ЕдиницаРус,
	EMP.ФИО ФИОИзменил
FROM vwОтправкаВагонов DV (nolock)
	INNER JOIN Справочники.dbo.ЕдиницыИзмерения ED ON DV.КодЕдиницыИзмерения=ED.КодЕдиницыИзмерения
	INNER JOIN (SELECT КодСотрудника, ФИО FROM Инвентаризация.dbo.Сотрудники) EMP ON DV.Изменил=EMP.КодСотрудника
WHERE EXISTS(SELECT * FROM vwОтправкаВагоновУчастки DF (nolock) WHERE DV.КодОтправкиВагона=DF.КодОтправкиВагона {0} )";

		#endregion

		public static string ДокументыДанные_Exists=@"
		EXISTS(SELECT * FROM vwДокументыДокументыДанные DD (nolock) WHERE {0})";

		public static string ДвиженияНаСкладах_Exists=@"
		EXISTS(SELECT * FROM vwДвиженияНаСкладах DS (nolock) {0}  WHERE DS.КодОтправкиВагона=DF.КодОтправкиВагона {1} ";

		public static string ОказанныеУслуги_Exists=@"
		EXISTS(SELECT * FROM vwОказанныеУслуги DU (nolock) {0}  WHERE DU.КодУчасткаОтправкиВагона=DF.КодУчасткаОтправкиВагона {1} ";

		public static string Документы_Join=@"
		INNER JOIN vwДокументы D (nolock) ON DS.КодДокумента=D.КодДокумента";

		public static string ДокументыДанные_Услуги_Join=@"
		INNER JOIN vwДокументыДокументыДанные DD (nolock) ON DU.КодДокумента=DD.КодДокумента";

		public static string ДокументыДанные_Реализация_Join=@"
		INNER JOIN vwДокументыДокументыДанные DD (nolock) ON DS.КодДокумента=DD.КодДокумента";

		#region Получение актов услуг
		/// <summary>
		/// Получение актов услуг
		/// </summary>
		public static string UslQuery=@"
SELECT
	ДДД.КодДокумента,
	ДДД.ДатаДокумента,
	ISNULL(' №' + NULLIF(НомерДокумента,'') + ' ','') + 'от ' + CONVERT(varchar,ДатаДокумента,104) Документ,
	ДДД.КодЛица1,
	ИСП.Кличка Исполнитель,
	ДДД.КодЛица2,
	ЗАК.Кличка Заказчик,
	ОУ.КодРесурса КодУслуги,
	ОУ.РесурсРус Услуга,
	ЦенаБезНДС,
	НДС.СтавкаНДС,
	СуммаНДС,
	Всего,
	ВАЛ.РесурсРус Валюта,
	ОУ.Порядок
FROM vwОказанныеУслуги ОУ (nolock)
	INNER JOIN vwДокументыДокументыДанные ДДД (nolock) ON ОУ.КодДокумента=ДДД.КодДокумента
	INNER JOIN Справочники.dbo.vwЛица ИСП (nolock) ON ИСП.КодЛица=ДДД.КодЛица1
	INNER JOIN Справочники.dbo.vwЛица ЗАК (nolock) ON ЗАК.КодЛица=ДДД.КодЛица2
	INNER JOIN Справочники.dbo.Ресурсы ВАЛ (nolock) ON ВАЛ.КодРесурса=ДДД.КодРесурса1
	INNER JOIN Справочники.dbo.СтавкиНДС НДС ON НДС.КодСтавкиНДС=ОУ.КодСтавкиНДС
WHERE ОУ.КодУчасткаОтправкиВагона=@КодУчасткаОтправкиВагона ";

		#endregion

		#region Отчеты

public static string q_rptРеестрОтгруженныхВагонов = @"SELECT КодОтправкиВагона, КодУчасткаОтправкиВагона, ДатаОтправления ДатаОтправленияУчасток, НомерДокумента, НомерВагона,
КодРесурса КодРесурсаУчасток, Количество КоличествоУчасток, КодЕдиницыИзмерения КодЕдиницыИзмеренияУчасток, КодТУзлаОтправления, КодТУзлаНазначения
FROM vwОтправкаВагоновУчастки DF (nolock)
 {0}";

		public static string q_rptСводкаРеализацииИОтправки = @"SELECT КодОтправкиВагона, КодУчасткаОтправкиВагона, ДатаОтправления ДатаОтправленияУчасток
FROM vwОтправкаВагоновУчастки DF (nolock)
 {0}";


		public static string q_rptСреднийОборотВагонов = @"
		SELECT DISTINCT НомерВагона, ДатаОтправления, ДнейПослеОтправки FROM (SELECT Base.*,
								ISNULL(DATEDIFF(d, (SELECT TOP 1 DF.ДатаОтправления
													FROM vwОтправкаВагоновУчастки DF (nolock)
													{0}
													ORDER BY DF.ДатаОтправления DESC),Base.ДатаОтправления),0) ДнейПослеОтправки
		FROM vwОтправкаВагоновУчастки Base (nolock) ) DF {1} ";
		public static string q_rptОборотВагонов_Clause = @" DF.НомерВагона=Base.НомерВагона AND DF.ДатаОтправления<Base.ДатаОтправления ";

		public static string q_rptСводкаПоКоличеству = @"
SET NOCOUNT ON
DECLARE @ТТН int, @АктСлива int, @ЗаявкаЖДПлан int, @КодПоляСлужебкиЖДПлан int

SET @ТТН=2145
SET @АктСлива=2349
SET @ЗаявкаЖДПлан=2321
SET @КодПоляСлужебкиЖДПлан=1213

--получение информации по отправкам(используется фильтр отправок)

IF object_id('tempdb..#Tbl') IS NOT NULL DROP TABLE #Tbl
CREATE TABLE #Tbl(	КодОтправкиВагона int PRIMARY KEY,
			НомерДокумента nvarchar(50),
			Год int,
			Месяц int,
			КодГП int,
			ГП nvarchar(50),
			КодТУзлаОтправления int,
			ТУзелОтправления varchar(300),
			КодРесурса int,
			Ресурс nvarchar(300),
			КодЕдиницыИзмерения int,
			Отгружено float,
			Слито float,
			Погружено float
		)

INSERT #Tbl( КодОтправкиВагона, НомерДокумента, Год, Месяц, ГП, КодТУзлаОтправления, ТУзелОтправления, КодРесурса, Ресурс, КодЕдиницыИзмерения, Отгружено, Слито, Погружено )
SELECT 	КодОтправкиВагона		КодОтправкиВагона,
	ОТ.НомерДокумента		НомерДокумента,
	YEAR(ОТ.ДатаОтправления)	Год,
	MONTH(ОТ.ДатаОтправления)	Месяц,
	''				ГП,
	ОТ.КодТУзлаОтправления		КодТУзлаОтправления,
	ОТ.ТУзелОтправления		ТУзелОтправления,
	ОТ.КодРесурса			КодРесурса,
	''				Ресурс,
	ОТ.КодЕдиницыИзмерения		КодЕдиницыИзмерения,
	ОТ.Количество			Отгружено,
	0 Слито,
	0 Погружено
FROM (SELECT DF.*, УЗО.Название ТУзелОтправления FROM dbo.vwОтправкаВагоновУчастки DF (nolock)
		INNER JOIN Справочники.dbo.ТранспортныеУзлы УЗО ON DF.КодТУзлаОтправления = УЗО.КодТранспортногоУзла
{0} ) ОТ
WHERE ОТ.НомерДокумента <> ''

--получение информации о грузополучателе
UPDATE #Tbl
SET КодГП = ДД.КодЛица4
FROM #Tbl
	INNER JOIN vwДокументыДокументыДанные ДД (nolock) ON  #Tbl.НомерДокумента = ДД.НомерДокумента
WHERE ДД.КодТипаДокумента = 2144

DELETE #Tbl WHERE КодГП IS NULL
IF object_id('tempdb..#Справочники') IS NOT NULL DROP TABLE #Справочники
CREATE TABLE #Справочники(Код int, Кличка nvarchar(300))

INSERT #Справочники SELECT КодЛица, Кличка FROM Справочники.dbo.vwЛица (nolock) WHERE КодЛица IN (SELECT КодГП FROM #Tbl)
UPDATE #Tbl SET ГП=#Справочники.Кличка FROM #Tbl X INNER JOIN #Справочники ON X.КодГП= #Справочники.Код
------------------------------------------

--получение информации о ресурсе
DELETE #Справочники INSERT #Справочники SELECT КодРесурса, РесурсРус FROM Справочники.dbo.Ресурсы (nolock) WHERE КодРесурса IN (SELECT КодРесурса FROM #Tbl)
UPDATE #Tbl SET Ресурс=#Справочники.Кличка FROM #Tbl X INNER JOIN #Справочники ON X.КодРесурса= #Справочники.Код
------------------------------------------

--получение информации по движением на складах
IF object_id('tempdb..#ДНС') IS NOT NULL DROP TABLE #ДНС
IF object_id('tempdb..#СлитоПогружено') IS NOT NULL DROP TABLE #СлитоПогружено
CREATE TABLE #ДНС (КодДокумента int, КодСкладаПолучателя int, КодОтправкиВагона int, Количество float)
CREATE TABLE #СлитоПогружено (КодОтправкиВагона int, Слито float, Погружено float)

INSERT #ДНС
SELECT ДНС.КодДокумента, ДНС.КодСкладаПолучателя, ДНС.КодОтправкиВагона, ДНС.Количество
FROM vwДвиженияНаСкладах ДНС (nolock)
WHERE EXISTS(SELECT 1 FROM #Tbl WHERE ДНС.КодОтправкиВагона=#Tbl.КодОтправкиВагона)

INSERT #СлитоПогружено
SELECT 	#ДНС.КодОтправкиВагона,
	CASE WHEN КодТипаДокумента=@АктСлива THEN #ДНС.Количество ELSE 0 END Слито,
	CASE WHEN КодТипаДокумента=@ТТН THEN #ДНС.Количество ELSE 0 END Погружено
FROM #ДНС INNER JOIN vwДокументы Д (nolock) ON #ДНС.КодДокумента=Д.КодДокумента
WHERE КодТипаДокумента=@АктСлива OR (КодТипаДокумента=@ТТН AND #ДНС.КодСкладаПолучателя IS NULL)

UPDATE #Tbl
SET 	Слито=X.Слито, Погружено = X.Погружено
FROM #Tbl
	INNER JOIN (SELECT КодОтправкиВагона, SUM(Слито) Слито, SUM(Погружено) Погружено
			FROM #СлитоПогружено
			GROUP BY КодОтправкиВагона) X ON #Tbl.КодОтправкиВагона=X.КодОтправкиВагона
--------------------------------
IF object_id('tempdb..#Rpt') IS NOT NULL DROP TABLE #Rpt
CREATE TABLE #Rpt(	КодГП int, ГП nvarchar(50), КодРесурса int, Ресурс nvarchar(300),	Год int, Месяц int, КодТУзлаОтправления int, ТУзелОтправления varchar(300),
			Заявлено float, Отгружено float, Слито float, Погружено float,
			КодЕдиницыИзмерения int	)

INSERT #Rpt
SELECT	КодГП, ГП, КодРесурса, Ресурс, Год, Месяц, КодТУзлаОтправления, ТУзелОтправления,
	0 Заявлено, SUM(ROUND(Отгружено,3)) Отгружено, SUM(ROUND(Слито,3)) Слито ,SUM(ROUND(Погружено,3)) Погружено,
	КодЕдиницыИзмерения
FROM #Tbl
GROUP BY КодГП, ГП, КодРесурса, Ресурс, КодЕдиницыИзмерения, Год, Месяц, КодТУзлаОтправления, ТУзелОтправления


--поиск заявок
IF object_id('tempdb..#ZvkPlan') IS NOT NULL DROP TABLE #ZvkPlan
CREATE TABLE #ZvkPlan (КодЗаявки int PRIMARY KEY, КодРесурса int, КодГП int, Месяц int, Год int, Количество float)

--определяем заявки на заказ ЖД плана по данным отчета
INSERT #ZvkPlan(КодЗаявки, Месяц, Год)
SELECT КодДокумента,  MONTH(ДД.Дата2) Месяц, YEAR(ДД.Дата2) Год
FROM vwДокументыДокументыДанные ДД (nolock)
WHERE КодТипаДокумента=@ЗаявкаЖДПлан --заявка на заказ плана
	AND EXISTS(SELECT 1 FROM #Rpt WHERE MONTH(ДД.Дата2)=Месяц AND YEAR(ДД.Дата2)=Год)

--получаем количество заявленного продукта
UPDATE #ZvkPlan
SET 	КодРесурса = Y.КодРесурса, КодГП = Y.КодГП, Количество = Y.Количество
FROM #ZvkPlan
	INNER JOIN (SELECT КодДокументаВытекающего КодЗаявки, ДД.Float1 Количество, ДД.КодРесурса1 КодРесурса, ДД.КодЛица4 КодГП
			FROM vwДокументыДанные ДД (nolock)
				INNER JOIN vwСвязиДокументов Связи (nolock) ON Связи.КодДокументаОснования = ДД.КодДокумента
			WHERE КодПоляДокумента = @КодПоляСлужебкиЖДПлан AND КодДокументаВытекающего IN (SELECT КодЗаявки FROM #ZvkPlan)
				AND EXISTS(SELECT 1 FROM #Rpt WHERE #Rpt.КодРесурса=ДД.КодРесурса1 AND #Rpt.КодГП=ДД.КодЛица4)
			) Y ON #ZvkPlan.КодЗаявки=Y.КодЗаявки

DELETE #ZvkPlan WHERE ISNULL(Количество,0) = 0 -- не учитываем заявки не удовлетворяющие критериям
DELETE #ZvkPlan WHERE NOT EXISTS(SELECT 1 FROM ПодписиДокументов (nolock) WHERE КодДокумента = #ZvkPlan.КодЗаявки) -- не учитываем не подписанные заявки

UPDATE #Rpt SET Заявлено = X.Заявлено
FROM #Rpt
	INNER JOIN (SELECT Месяц, Год, КодРесурса, КодГП, SUM(ROUND(ISNULL(Количество,0),3)) Заявлено
			FROM #ZvkPlan Y
			GROUP BY Месяц, Год, КодРесурса, КодГП) X ON #Rpt.Месяц = X.Месяц
									AND #Rpt.Год = X.Год
									AND #Rpt.КодРесурса=X.КодРесурса
									AND #Rpt.КодГП=X.КодГП
SELECT * FROM #Rpt

IF object_id('tempdb..#ДНС') IS NOT NULL DROP TABLE #ДНС
IF object_id('tempdb..#СлитоПогружено') IS NOT NULL DROP TABLE #СлитоПогружено
IF object_id('tempdb..#Справочники') IS NOT NULL DROP TABLE #Справочники
IF object_id('tempdb..#Tbl') IS NOT NULL DROP TABLE #Tbl
IF object_id('tempdb..#ZvkPlan') IS NOT NULL DROP TABLE #ZvkPlan
IF object_id('tempdb..#Rpt') IS NOT NULL DROP TABLE #Rpt
";

		public static string q_rptКоличественныйАнализПоДоговорам = @"
CREATE TABLE #Tbl(	Год int,
			Месяц int,
			КодДокумента int,
			НомерДокумента nvarchar(50),
			Контракт nvarchar(50),
			КодПродавца int,
			Продавец nvarchar(50),
			КодПокупателя int,
			Покупатель nvarchar(50),
			КодГО int,
			ГО nvarchar(50),
			КодГП int,
			ГП nvarchar(50),
			КодРесурса int,
			Ресурс nvarchar(300),
			Единица nvarchar(50),
			Количество float,
			КодЕдиницыИзмерения int
		)


INSERT #Tbl(Год, Месяц, НомерДокумента, Контракт, Продавец, Покупатель, ГО, ГП, КодРесурса, Ресурс, Единица, Количество, КодЕдиницыИзмерения)
SELECT 	YEAR(ОТ.ДатаОтправления)	Год,
	MONTH(ОТ.ДатаОтправления)	Месяц,
	ОТ.НомерДокумента		НомерДокумента,
	''				Контракт,
	''				Продавец,
	''				Покупатель,
	''				ГО,
	''				ГП,
	ОТ.КодРесурса			КодРесурса,
	ОТ.Ресурс,
	''				Единица,
	ОТ.Количество			Количество,
	ОТ.КодЕдиницыИзмерения		КодЕдиницыИзмерения
FROM (SELECT DF.*, УЗО.Название ТУзелОтправления, РесурсРус Ресурс FROM dbo.vwОтправкаВагоновУчастки DF (nolock)
		INNER JOIN Справочники.dbo.Ресурсы Ресурсы ON Ресурсы.КодРесурса=DF.КодРесурса
		INNER JOIN Справочники.dbo.ТранспортныеУзлы УЗО ON DF.КодТУзлаОтправления = УЗО.КодТранспортногоУзла
{0} ) ОТ
WHERE ОТ.НомерДокумента <> ''


UPDATE #Tbl
SET 	КодДокумента=ДД.КодДокумента,
	КодПродавца = ДД.КодЛица1,
	КодПокупателя = ДД.КодЛица2,
	КодГО = ДД.КодЛица3,
	КодГП = ДД.КодЛица4
FROM #Tbl INNER JOIN vwДокументыДокументыДанные ДД (nolock) ON ДД.КодТипаДокумента = 2144 AND #Tbl.НомерДокумента = ДД.НомерДокумента


CREATE TABLE #Справочники(Код int, Кличка nvarchar(50))
INSERT #Справочники
SELECT КодЛица, Кличка FROM Справочники.dbo.vwЛица (nolock) WHERE КодЛица IN (SELECT КодПродавца FROM #Tbl UNION SELECT КодПокупателя FROM #Tbl
										UNION SELECT КодГО FROM #Tbl UNION SELECT КодГП FROM #Tbl)

UPDATE #Tbl SET Продавец=#Справочники.Кличка FROM #Tbl X INNER JOIN #Справочники ON X.КодПродавца= #Справочники.Код
UPDATE #Tbl SET Покупатель=#Справочники.Кличка FROM #Tbl X INNER JOIN #Справочники ON X.КодПокупателя= #Справочники.Код
UPDATE #Tbl SET ГО=#Справочники.Кличка FROM #Tbl X INNER JOIN #Справочники ON X.КодГО= #Справочники.Код
UPDATE #Tbl SET ГП=#Справочники.Кличка FROM #Tbl X INNER JOIN #Справочники ON X.КодГП= #Справочники.Код

DELETE #Справочники INSERT #Справочники
SELECT X.КодДокументаВытекающего, vwДокументы.НомерДокумента
FROM vwДокументы (nolock)
	INNER JOIN (SELECT КодДокументаОснования, КодДокументаВытекающего
			FROM vwСвязиДокументов Связи (nolock)
				INNER JOIN #Tbl ON Связи.КодДокументаВытекающего=#Tbl.КодДокумента AND КодПоляДокумента=916) X ON vwДокументы.КодДокумента=X.КодДокументаОснования

UPDATE #Tbl
SET Контракт=Кличка FROM #Tbl INNER JOIN #Справочники ON #Tbl.КодДокумента=#Справочники.Код

UPDATE #Tbl
SET Единица=ЕИ.ЕдиницаРус FROM #Tbl
				INNER JOIN Справочники.dbo.Ресурсы Ресурсы (nolock) ON #Tbl.КодРесурса=Ресурсы.КодРесурса
				INNER JOIN Справочники.dbo.ЕдиницыИзмерения ЕИ  ON Ресурсы.КодЕдиницыИзмерения=ЕИ.КодЕдиницыИзмерения



SELECT	Год, Месяц, Контракт, Продавец, Покупатель, ГО, ГП, КодРесурса,	Ресурс + ' (' + Единица + ')' as Ресурс,
	SUM(ROUND(Справочники.dbo.fn_UnitConverter(КодРесурса, КодЕдиницыИзмерения, null) * Количество,3)) Количество
FROM #Tbl
GROUP BY Год, Месяц, Контракт, Продавец, Покупатель, ГО, ГП, КодРесурса, Ресурс, Единица
ORDER BY Год, Месяц, Контракт, Продавец, Покупатель, ГО, ГП, КодРесурса, Ресурс

DROP TABLE #Справочники
DROP TABLE #Tbl ";

		#endregion

	}
}
