namespace Kesco.Lib.Web.Corporate
{
    public class SQLQueries
    {
        public static string q_Сотрудники_РуководительСотрудника =
           @"SELECT dbo.fn_НепосредственныйРуководитель({0}) Руководитель";

        public static string q_Сотрудники_КодСотрудника =
            @"SELECT * FROM Сотрудники WHERE КодСотрудника = {0}";

        public static string q_Сотрудники_LoginFull =
            @"SELECT * FROM Сотрудники WHERE LoginFull = '{0}'";

        public static string fn_ТекущиеРоли =
            @"SELECT * FROM fn_ТекущиеРоли()";

        public static string fn_ТекущийСотрудник =
            @"SELECT * FROM fn_ТекущийСотрудник()";

        public static string q_РолиСотрудников_КодСотрудника =
            @"SELECT * FROM РолиСотрудников WHERE КодСотрудника = {0}";

        public static string q_ФотографииСотрудников_КодСотрудника =
            @"SELECT * FROM ФотографииСотрудников WHERE КодСотрудника = {0}";

        public static string q_РабочиеМеста_КодСотрудника =
            @"SELECT * FROM РабочиеМеста WHERE КодСотрудника = {0}";

        public static string q_КомпьютерезированныеРабочиеМеста_КодСотрудника =
          @"
SELECT * FROM РабочиеМеста 
WHERE КодСотрудника = {0} AND EXISTS(SELECT * FROM vwРасположения WHERE РабочиеМеста.КодРасположения = vwРасположения.КодРасположения AND vwРасположения.РабочееМесто=1)
";

        public static string fn_РабочиеДни =
            @"DECLARE @От datetime, @До datetime 
SET @От = '{0}'
SET @До = '{1}'
SET @До = DATEADD(day,1, @До)
SELECT dbo.fn_РабочиеДни(@От, @До, 188) N";
    }
}