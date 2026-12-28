using System.Collections.Specialized;
using System.Data;
using Kesco.Lib.Web.Entities;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
	public class Role: Kesco.Lib.Web.Entities.Entity
	{
		/// <summary>
		/// Имеет полный доступ к лицам в справочнике лиц, проверяет и фиксирует финансово-юридическую информацию о лице, заносит лицо в "Абакус"
		/// </summary>
		public const string _АдминистраторЛиц="11";
		/// <summary>
		/// Имеет доступ ко всем лицам в справочнике лиц
		/// </summary>
		public const string _Секретарь="12";
		/// <summary>
		/// Вносит курсы валют, переносит их в Абакус
		/// </summary>
		public const string _ОтветственныйЗаКурсыВалют="14";
		/// <summary>
		/// Создаёт и изменяет финансовые транзакции, определяет порядок формирования финансовых отчётов, определяет статьи затрат и движения денежных средств
		/// </summary>
		public const string _АдминистраторФинансовыхТранзакций="15";
		/// <summary>
		/// Видит все финансовые транзакции
		/// </summary>
		public const string _Финансист="16";
		public const string _АдминистраторДоговоров="17";
		public const string _АдминистраторДокументов="20";
		public const string _АдминистраторФаксов="21";
		public const string _ОтправительФаксов="22";
		public const string _НаблюдательДокументов="23";
		public const string _НаблюдательСообщенийПоДокументам="24";
		public const string _Кадровик="31";
		public const string _АдминистраторДоступа="32";
		public const string _Охранник="33";
		public const string _НаблюдательУслугСвязи="41";
		public const string _АдминистраторТарифовСвязи="42";
		public const string _СпециалистПоХеджированию="51";
		public const string _НаблюдательХеджирования="52";
        public const string _АдминистраторХеджирования = "53";
        public const string _СотрудникСлужбыПоддержки = "101";
        public const string _ДежурныйИнженер = "102";
        public const string _Специалист_по_инвентаризации_оборудования = "43";
        public const string _Исполнитель_заявок="103";

        /// <summary>
        /// Имеет доступ ко всем бухгалтерским проводкам только для просмотра
        /// </summary>
        public const string _Аудитор = "62";
		/// <summary>
		/// Ведёт учёт в 1С Управление рестораном
		/// </summary>
		public const string _УчётчикРесторана = "65";
		/// <summary>
		/// Имеет доступ ко всем бухгалтерским проводкам, изменяет книги покупок и продаж
		/// </summary>
		public const string _Бухгалтер = "66";
		/// <summary>
		/// Начисляет зарплату в 1С Зарплата и Управление Персоналом
		/// </summary>
		public const string _БухгалтерПоЗПиУправлениеПерсоналом = "67";
		/// <summary>
		/// Выполняет роль главного бухгалтера 1С (разрешает ручные проводки, закрывает месяц и т.п.)
		/// </summary>
		public const string _ГлавБух1С = "68";
		/// <summary>
		/// Настраивает связи документов оперативного учёта с документами 1С
		/// </summary>
		public const string _Администратор1С = "69";


		static StringDictionary defaultMapping;
		public static StringDictionary DefaultMapping	{get{return defaultMapping;}}
		
		public string _Name		{get{return GetProp("name");}}
		public string _Description	{get{return GetProp("dercr");}}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find("SELECT * FROM vwРоли WHERE КодРоли="+_ID,dt);
			if (dt.Rows.Count==1) Populate(dt.Rows[0],DefaultMapping);
			else props[ strPropUnavailable ] = strValTrue;
		}


		public string _GetEmployees()
		{
			DataTable dt = new DataTable();
			module.Find("SELECT КодСотрудника FROM Инвентаризация.dbo.РолиСотрудников WHERE КодРоли="+_ID,dt);
			StringCollection col = new StringCollection();
			for(int i=0;i<dt.Rows.Count;i++)
				col.Add(dt.Rows[i][0].ToString());

			return Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}


		static Role()
		{
			defaultMapping=new StringDictionary();
			defaultMapping.Add("КодРоли","id");
			defaultMapping.Add("Роль","name");
			defaultMapping.Add("Описание","dercr");
		}


		public Role( string id ) : base( id,"Role", Kesco.Lib.Web.DataObjectModel.Env.Corporate )
		{
			ContextLiver = true;
		}
	}
}
