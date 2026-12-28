namespace Kesco.Lib.Web.DocTypes
{
    public class SQLQueries
    {
        public static string q_ТипыДокументов_НепосредственныеПотомки =
            @"SELECT * FROM ТипыДокументов WHERE Parent = {0}";

        public static string q_ТипыДокументов_ВсеРодители =
            @"SELECT * FROM ТипыДокументов WHERE L < {0} AND R > {1}";

        public static string q_ТипыДокументов_ТипДокумента =
            @"SELECT * FROM ТипыДокументов WHERE КодТипаДокумента = {0}";

        public static string q_ТипыДокументов_СообщенияПодписи =
            @"
DECLARE @КодСотрудника int, @Язык char(2)
SET @КодСотрудника = 0
SET @Язык='en'

SELECT @КодСотрудника = КодСотрудника, @Язык = Язык FROM Инвентаризация.dbo.Сотрудники WHERE SID=SUSER_SID()

SELECT TOP 1 CASE WHEN @Язык = 'ru' THEN ТекстСообщения ELSE 
	CASE WHEN @Язык = 'et' THEN ТекстСообщенияEt ELSE ТекстСообщенияEn END
END ТекстСообщения
FROM ТипыДокументовСообщенияПодписи
WHERE КодСотрудника IN(0, @КодСотрудника) AND КодТипаДокумента = {0} AND ТипПодписи = {1} 
ORDER BY КодСотрудника DESC";

        public static string q_ПоляДокументов_ТипДокумента =
            @"SELECT * FROM ПоляДокументов WHERE КодТипаДокумента = {0} ORDER BY ПорядокПоляДокумента";

        public static string q_ПоляДокументов_ПолеДокумента =
            @"SELECT * FROM ПоляДокументов WHERE КодПоляДокумента = {0}";

        public static string q_ТипыПолей_ТипПоля =
            @"SELECT * FROM ТипыПолей WHERE КодТипаПоля = {0}";

        public static string q_ПечатныеФормы_ТипДокумента =
            @"SELECT * FROM ПечатныеФормы WHERE КодТипаДокумента = {0}";

        public static string q_СвязиТиповДокументов_Вытекающие =
            @"
DECLARE @Types TABLE(ТипДокументаВСвязях int, КодТипаДокумента int, SearchType int)
DECLARE @BaseTypeId int

SET @BaseTypeId = {0}

INSERT INTO @Types
-- тип основания - равен
SELECT @BaseTypeId, @BaseTypeId, 0
UNION ALL
-- тип основания - потомок указанного в СвязиТиповДокументов родителя
SELECT Pr.КодТипаДокумента, Ch.КодТипаДокумента, 1
FROM ТипыДокументов Pr
	INNER JOIN (SELECT * FROM ТипыДокументов WHERE КодТипаДокумента = @BaseTypeId) Ch ON Pr.L <= Ch.L AND Ch.R <= Pr.R
UNION ALL
-- тип основания - синоним потомков
SELECT Syn.КодТипаДокумента, Ch.КодТипаДокумента, 3
FROM ТипыДокументов Pr
	INNER JOIN (SELECT * FROM ТипыДокументов WHERE КодТипаДокумента = @BaseTypeId) Ch ON Pr.L <= Ch.L AND Ch.R <= Pr.R
	INNER JOIN ТипыДокументов Syn ON Syn.Parent = Pr.Parent

SELECT DISTINCT
	Типы.КодТипаДокумента as КодТипаДокументаОснования,
	Связи.ТипДокументаОснования,	-- м.б. дочерним, синонимом - зависит от РежимПоискаОснования
	Связи.КодТипаДокументаВытекающего,
	Связи.ТипДокументаВытекающего,
	Связи.ВыводитьСписокВОсновании,
	Связи.ПорядокВыводаВОсновании,
	Связи.ТипСвязи,
	Связи.РежимПоискаОснования,
	Связи.КодПоляДокумента,
	ПоляДокументов.ПолеДокумента, ПоляДокументов.ПолеДокументаEn
FROM СвязиТиповДокументов Связи
	INNER JOIN @Types Типы ON Типы.ТипДокументаВСвязях = КодТипаДокументаОснования AND Типы.SearchType = РежимПоискаОснования AND Типы.КодТипаДокумента = @BaseTypeId
	INNER JOIN ПоляДокументов ON ПоляДокументов.КодПоляДокумента = Связи.КодПоляДокумента
	INNER JOIN ТипыДокументов ON ТипыДокументов.КодТипаДокумента = Связи.КодТипаДокументаВытекающего
WHERE ВыводитьСписокВОсновании = 1 AND ТипыДокументов.НаличиеФормы >= 1";
    }
}