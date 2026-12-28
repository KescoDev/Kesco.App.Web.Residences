using System;
using System.Configuration;
using System.Data;
using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.DocTypes;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SZ
{
	public class SZ5_:SZ_
	{
		public override Kesco.Lib.Web.DocTypes.Field DataPlatezhaField			{get{return new Kesco.Lib.Web.DocTypes.Field("564");}}

		public override Kesco.Lib.Web.DocTypes.Field SummaField				{get{return new Kesco.Lib.Web.DocTypes.Field("565");}}
		public override Kesco.Lib.Web.DocTypes.Field ValyutaField				{get{return null;}}
		public override Kesco.Lib.Web.DocTypes.Field ValyutaPlatezhaField		{get{return null;}}
		public override Kesco.Lib.Web.DocTypes.Field ConvertTypeField			{get{return null;}}
		public override Kesco.Lib.Web.DocTypes.Field ConvertKursField			{get{return null;}}

		public override Kesco.Lib.Web.DocTypes.Field PlatelschikField			{get{return new Kesco.Lib.Web.DocTypes.Field("566");}}
		public override Kesco.Lib.Web.DocTypes.Field PoluchatelField			{get{return new Kesco.Lib.Web.DocTypes.Field("567");}}
		public override Kesco.Lib.Web.DocTypes.Field PoluchatelRSField			{get{return new Kesco.Lib.Web.DocTypes.Field("569");}}
		public override Kesco.Lib.Web.DocTypes.Field PoluchatelBankRSField		{get{return null;}}

		public override Kesco.Lib.Web.DocTypes.Field StavkaNDSField			{get{return null;}}
		public override Kesco.Lib.Web.DocTypes.Field NaznacheniePlatezhaField	{get{return new Kesco.Lib.Web.DocTypes.Field("570");}}

		//документы-основания (нет)
		public override Kesco.Lib.Web.DocTypes.Field DogovorField				{get{return null;}}
		public override Kesco.Lib.Web.DocTypes.Field DokumentyOsnovaniyaField	{get{return new Kesco.Lib.Web.DocTypes.Field("74");}}
		public override Kesco.Lib.Web.DocTypes.Field PasportSdelkiField		{get{return null;}}

        public override Field OrderCodeField => null;

        /// <summary>
        /// Получатель ОКАТО
        /// </summary>
        public Kesco.Lib.Web.DocTypes.Field   PoluchatelOKATOField		{get{return new Kesco.Lib.Web.DocTypes.Field("650");}}

        /// <summary>
        /// Получатель ОКАТО
        /// </summary>
        public Kesco.Lib.Web.DocTypes.Field   PoluchatelOKTMOField { get { return new Kesco.Lib.Web.DocTypes.Field("1798"); } }	

		/// <summary>
		/// Период
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PeriodField				{get{return new Kesco.Lib.Web.DocTypes.Field("571");}}

		public Kesco.Lib.Web.DocTypes.Field   RegNum1Field				{get{return new Kesco.Lib.Web.DocTypes.Field("657");}}
		public Kesco.Lib.Web.DocTypes.Field   RegNum2Field				{get{return new Kesco.Lib.Web.DocTypes.Field("656");}}
		public Kesco.Lib.Web.DocTypes.Field   RegNum3Field				{get{return new Kesco.Lib.Web.DocTypes.Field("655");}}
		public Kesco.Lib.Web.DocTypes.Field   RegNum4Field				{get{return new Kesco.Lib.Web.DocTypes.Field("654");}}
		public Kesco.Lib.Web.DocTypes.Field   RegNum5Field				{get{return new Kesco.Lib.Web.DocTypes.Field("653");}}
		public Kesco.Lib.Web.DocTypes.Field   RegNum6Field				{get{return new Kesco.Lib.Web.DocTypes.Field("652");}}
		public Kesco.Lib.Web.DocTypes.Field   RegNum7Field				{get{return new Kesco.Lib.Web.DocTypes.Field("651");}}

		public Kesco.Lib.Web.DocTypes.Field   Summa1Field				{get{return new Kesco.Lib.Web.DocTypes.Field("658");}}
		public Kesco.Lib.Web.DocTypes.Field   Summa2Field				{get{return new Kesco.Lib.Web.DocTypes.Field("659");}}
		public Kesco.Lib.Web.DocTypes.Field   Summa3Field				{get{return new Kesco.Lib.Web.DocTypes.Field("660");}}
		public Kesco.Lib.Web.DocTypes.Field   Summa4Field				{get{return new Kesco.Lib.Web.DocTypes.Field("661");}}
		public Kesco.Lib.Web.DocTypes.Field   Summa5Field				{get{return new Kesco.Lib.Web.DocTypes.Field("662");}}
		public Kesco.Lib.Web.DocTypes.Field   Summa6Field				{get{return new Kesco.Lib.Web.DocTypes.Field("663");}}
		public Kesco.Lib.Web.DocTypes.Field   Summa7Field				{get{return new Kesco.Lib.Web.DocTypes.Field("664");}}

		public Kesco.Lib.Web.DocTypes.Field   Summa8Field				{get{return new Kesco.Lib.Web.DocTypes.Field("1521");}}

		/// <summary>
		/// Статус налогоплательщика
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PayerStatusField			{get{return  new Kesco.Lib.Web.DocTypes.Field("1520");}}

		public string _PayerStatus						{get{return GetPropData(PayerStatusField);}		set{SetProp(PayerStatusField,value);}}
		public string _SumDistrib						{get{return GetPropData(Summa8Field);}		set{SetProp(Summa8Field,value);}}


        public static string nalogName1 = "П.ф 6%";
        public static string nalogName2 = "П.ф. страховая часть";
        public static string nalogName3 = "П.ф. накоп-ая часть";
        public static string nalogName4 = "ФСС";
        public static string nalogName5 = "ТФОМС";
        public static string nalogName6 = "ФФОМС";
        public static string nalogName7 = "Налог на доходы";
        public static string nalogName8 = "ОПС (вредные условия труда по спецоценке)";
        public static string nalogName9 = "ОПС (основной и пониженный тариф)";
        public static string nalogName10 = "ВниМ";
        public static string nalogName11 = "ОМС";
        public static string nalogName12 = "ОПС (тяжелые условия труда по спецоценке)";


        //string domain =Settings.domain;
//		public static string KBK1 = "000 0 00 00000 00 0000 000";//"182 1 02 01010 01 1000 110";
//
//		public static string KBK2 = "392 1 02 02010 06 1000 160";//"182 1 02 02010 06 1000 160";
//		public static string KBK3 = "392 1 02 02020 06 1000 160";//"182 1 02 02020 06 1000 160";
//		public static string KBK4 = "000 0 00 00000 00 0000 000";//"182 1 02 01020 07 1000 110";
//
//		public static string KBK5 = "392 1 02 02110 09 1000 160";
//		public static string KBK6 = "392 1 02 02100 08 1000 160";
//
//		public static string KBK7 = "000 0 00 00000 00 0000 000";//"182 1 01 02021 01 1000 110";

        public static string KBK1 = ConfigurationManager.AppSettings["KBK1"];
        public static string KBK2 = ConfigurationManager.AppSettings["KBK2"];
        public static string KBK3 = ConfigurationManager.AppSettings["KBK3"];
        public static string KBK4 = ConfigurationManager.AppSettings["KBK4"];
        public static string KBK5 = ConfigurationManager.AppSettings["KBK5"];
        public static string KBK6 = ConfigurationManager.AppSettings["KBK6"];
        public static string KBK7 = ConfigurationManager.AppSettings["KBK7"];
        public static string KBK8 = ConfigurationManager.AppSettings["KBK8"];
        public static string KBK9 = ConfigurationManager.AppSettings["KBK9"];
        public static string KBK10 = ConfigurationManager.AppSettings["KBK10"];
        public static string KBK11 = ConfigurationManager.AppSettings["KBK11"];
        public static string KBK12 = ConfigurationManager.AppSettings["KBK12"];

		public static Kesco.Lib.Web.DocTypes.Field[] summaFields = new Kesco.Lib.Web.DocTypes.Field[]
		{
			new Kesco.Lib.Web.DocTypes.Field("658"),
			new Kesco.Lib.Web.DocTypes.Field("659"),
			new Kesco.Lib.Web.DocTypes.Field("660"),
			new Kesco.Lib.Web.DocTypes.Field("661"),
			new Kesco.Lib.Web.DocTypes.Field("662"),
			new Kesco.Lib.Web.DocTypes.Field("663"),
			new Kesco.Lib.Web.DocTypes.Field("664"),


            new Kesco.Lib.Web.DocTypes.Field("658"),
            new Kesco.Lib.Web.DocTypes.Field("659"),
            new Kesco.Lib.Web.DocTypes.Field("661"),
            new Kesco.Lib.Web.DocTypes.Field("663"),   
            new Kesco.Lib.Web.DocTypes.Field("664")
		};

		public static string[] nalogNames = new string[]
		{
			nalogName1,
			nalogName2,
			nalogName3,
			nalogName4,
			nalogName5,
			nalogName6,
			nalogName7,
			nalogName8,
			nalogName9,
			nalogName10,
			nalogName11,
			nalogName12
		};

		public static string[] KBKs = new string[]
		{
			KBK1,
			KBK2,
			KBK3,
			KBK4,
			KBK5,
			KBK6,
			KBK7,
			KBK8,
			KBK9,
			KBK10,
			KBK11,
			KBK12
		};


		public string _RegNum1	{get{return GetPropData(RegNum1Field);}		set{SetProp(RegNum1Field,value);}}
		public string _RegNum2	{get{return GetPropData(RegNum2Field);}		set{SetProp(RegNum2Field,value);}}
		public string _RegNum3	{get{return GetPropData(RegNum3Field);}		set{SetProp(RegNum3Field,value);}}
		public string _RegNum4	{get{return GetPropData(RegNum4Field);}		set{SetProp(RegNum4Field,value);}}
		public string _RegNum5	{get{return GetPropData(RegNum5Field);}		set{SetProp(RegNum5Field,value);}}
		public string _RegNum6	{get{return GetPropData(RegNum6Field);}		set{SetProp(RegNum6Field,value);}}
		public string _RegNum7	{get{return GetPropData(RegNum7Field);}		set{SetProp(RegNum7Field,value);}}

		public string _Summa1	{get{return GetPropData(Summa1Field);}		set{SetProp(Summa1Field,value);}}
		public string _Summa2	{get{return GetPropData(Summa2Field);}		set{SetProp(Summa2Field,value);}}
		public string _Summa3	{get{return GetPropData(Summa3Field);}		set{SetProp(Summa3Field,value);}}
		public string _Summa4	{get{return GetPropData(Summa4Field);}		set{SetProp(Summa4Field,value);}}
		public string _Summa5	{get{return GetPropData(Summa5Field);}		set{SetProp(Summa5Field,value);}}
		public string _Summa6	{get{return GetPropData(Summa6Field);}		set{SetProp(Summa6Field,value);}}
		public string _Summa7	{get{return GetPropData(Summa7Field);}		set{SetProp(Summa7Field,value);}}

		public string _Period	{get{return GetPropData(PeriodField);}		set{SetProp(PeriodField,value);}}
		public string _PoluchatelOKATO	{get{return GetPropData(PoluchatelOKATOField);}		set{SetProp(PoluchatelOKATOField,value);}}
        public string _PoluchatelOKTMO { get { return GetPropData(PoluchatelOKTMOField); } set { SetProp(PoluchatelOKTMOField, value); } }


		public SZ5_ GetPrevious()
		{
			DataTable dt = new DataTable();

			object[] args = new object[]{
											_ID.Length>0?_ID:"0",
											_Type,
											PlatelschikField._ColumnName,
											_Platelschik,
											DataPlatezhaField._ColumnName,
											_DataPlatezha.Length>0?_DataPlatezha: Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Today)
										};

            string query = string.Format(@"SELECT TOP 1 vwДокументы.КодДокумента FROM vwДокументы  (nolock)
INNER JOIN vwДокументыДанные (nolock) ON vwДокументыДанные.КодДокумента=vwДокументы.КодДокумента
WHERE vwДокументы.КодДокумента<>{0} AND vwДокументы.КодТипаДокумента={1}
AND vwДокументыДанные.{2}={3} AND {4}<='{5}' ORDER BY {4} DESC",args);

			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(query,dt);
			return (dt.Rows.Count==1)?new SZ5_(dt.Rows[0][0].ToString()):null;
		}


		public SZ5_( string id ) : base( id )
		{
			this._Type = Kesco.Lib.Web.DocTypes.DocType._SZ5;
		}
	}
}
