using System;
using System.Data;
using System.Data.SqlClient;
using Kesco.Lib.Web.DBManager;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;



namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons.Processings
{
	/// <summary>
	/// Фильтрация процессингов
	/// </summary>
	public class DsoProcessing: Kesco.Lib.Web.DBManager.DSO
	{
		
		#region классы опций

		public class IDsOption:FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодПроцессинга");
			}


			public IDsOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				description="код процессинга";

				flags=FOptFlags.MatchAnyItem;
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.Equals|FOptItemFlags.Less|FOptItemFlags.More;
			}
		}
		
		
		
		public class NumberOption:FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодПроцессинга");
			}
			 
		
			public NumberOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Номер процессинга";
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.Equals|FOptItemFlags.Less|FOptItemFlags.More;
			}	
		}

		public class AktOption:FOptDoc
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодАктаВыработки");
			}
			 
		
			public AktOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Акт выработки";
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed;
				itemFlagsDefault=FOptItemFlags.Equals|FOptItemFlags.IsNull;
				itemFlagsMask=FOptItemFlags.Equals|FOptItemFlags.IsNull;
			}	
		}

		public class ValuePostavkiOption:FOptFloat
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.ОбъемПоставки");
			}
			 
		
			public ValuePostavkiOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Объем поставки";
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.MatchAnyItem;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.Equals|FOptItemFlags.Less|FOptItemFlags.More|FOptItemFlags.IsNull;
			}	
		}

		public class ValueProcessingOption:FOptFloat
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.ОбъемПереработанного");
			}
			 
		
			public ValueProcessingOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Объем переработанного";
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.MatchAnyItem;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.Equals|FOptItemFlags.Less|FOptItemFlags.More|FOptItemFlags.IsNull;
			}	
		}

		public class CostProcessingOption:FOptFloat
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.СтоимостьПереработки");
			}
			 
		
			public CostProcessingOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Стоимость переработки";
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.MatchAnyItem;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.Equals|FOptItemFlags.Less|FOptItemFlags.More|FOptItemFlags.IsNull;
			}	
		}

		
		public class StuffOption:FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодСырья");
			}
			 
			public StuffOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Сырье";
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed;
				itemFlagsDefault=FOptItemFlags.Equals|FOptItemFlags.IsNull;
				itemFlagsMask=FOptItemFlags.Equals|FOptItemFlags.IsNull;
			}	
		}

		
		public class MesyatsPostavkiOption:FOptDateTime 
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.МесяцПоставки");
			}
			 
			public MesyatsPostavkiOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Месяц поставки";
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.MatchAnyItem;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.Equals|FOptItemFlags.Less|FOptItemFlags.More;
		
			}	
		}

		public class MonthExitOption:FOptDateTime 
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.МесяцВыхода");
			}
			 
			public MonthExitOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Месяц выхода";
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.MatchAnyItem;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.Equals|FOptItemFlags.Less|FOptItemFlags.More|FOptItemFlags.IsNull;
		
			}	
		}

		
		public class DogovorOption:FOptDoc
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодДоговораПереработки");
			}
			 
		
			public DogovorOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Договор переработки";
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed;
				itemFlagsDefault=FOptItemFlags.Equals|FOptItemFlags.IsNull;
				itemFlagsMask=FOptItemFlags.Equals|FOptItemFlags.IsNull;
			}	
		}

		public class PrilozhenieOption:FOptDoc
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодПриложенияКДоговору");
			}
			 
		
			public PrilozhenieOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Приложение к договору переработки";
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed;
				itemFlagsDefault=FOptItemFlags.Equals|FOptItemFlags.IsNull;
				itemFlagsMask=FOptItemFlags.Equals|FOptItemFlags.IsNull;
			}	
		}

		
		public class ZavodOption:FOptPerson
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодЗавода");
			}
			 
		
			public ZavodOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Завод";
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed;
				itemFlagsDefault=FOptItemFlags.Equals|FOptItemFlags.IsNull;
				itemFlagsMask=FOptItemFlags.Equals|FOptItemFlags.IsNull;
			}	
		}

		public class ZakazchikOption:FOptPerson
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодЗаказчика");
			}
			 
		
			public ZakazchikOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Заказчик";
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed;
				itemFlagsDefault=FOptItemFlags.Equals|FOptItemFlags.IsNull;
				itemFlagsMask=FOptItemFlags.Equals|FOptItemFlags.IsNull;
			}	
		}

		
		#endregion

		IDsOption ids;
		NumberOption number;
		AktOption akt;
		ValuePostavkiOption valuePostavki;
		ValueProcessingOption valueProcessing;
		CostProcessingOption costProcessing;
		StuffOption stuff;
		MesyatsPostavkiOption mesyatsPostavki;
		MonthExitOption monthExit;

		DogovorOption dogovor;
		PrilozhenieOption prilozhenie;
		ZavodOption zavod;
		ZakazchikOption zakazchik;


		public IDsOption IDs
		{
			get{return ids;}
		}
		
		public AktOption Akt
		{
			get{return akt;}
		}

		public NumberOption Number
		{
			get{return number;}
		}

		public ValuePostavkiOption ValuePostavki
		{
			get{return valuePostavki;}
		}
		public ValueProcessingOption ValueProcessing
		{
			get{return valueProcessing;}
		}
		public CostProcessingOption CostProcessing
		{
			get{return costProcessing;}
		}

		public StuffOption Stuff
		{
			get{return stuff;}
		}


		public MesyatsPostavkiOption MesyatsPostavki
		{
			get{return mesyatsPostavki;}
		}

		public MonthExitOption MonthExit
		{
			get{return monthExit;}
		}


		public DogovorOption Dogovor
		{
			get{return dogovor;}
		}

		public PrilozhenieOption Prilozhenie
		{
			get{return prilozhenie;}
		}

		public ZavodOption Zavod
		{
			get{return zavod;}
		}

		public ZakazchikOption Zakazchik
		{
			get{return zakazchik;}
		}

		
		
		public DsoProcessing():base(Kesco.Lib.Web.DataObjectModel.Env.Persons)
		{
			ids=new IDsOption(this,"id");
			number = new NumberOption(this,"ProcessingNumber");
			akt = new AktOption(this,"ProcessingAkt");
			valuePostavki = new ValuePostavkiOption(this,"ProcessingValuePostavki"); 
			valueProcessing = new ValueProcessingOption(this,"ProcessingValueProcessing"); 
			costProcessing = new CostProcessingOption(this,"ProcessingCostProcessing"); 
			stuff= new StuffOption(this,"ProcessingStuff");
			mesyatsPostavki = new MesyatsPostavkiOption(this,"ProcessingMesyatsPostavki");
			monthExit = new MonthExitOption(this,"ProcessingMonthExit");

			dogovor = new DogovorOption(this,"ProcessingDogovor");
			prilozhenie = new PrilozhenieOption(this,"ProcessingPrilozhenie");
			zavod = new ZavodOption(this,"ProcessingZavod");
			zakazchik = new ZakazchikOption(this,"ProcessingZakazchik");


		}


		protected override void RenderSqlSelectClause()
		{
			w.Write("SELECT");
			if(maxRecords>0) w.Write(" TOP {0}",startRecord+maxRecords);
			w.WriteLine(@"
T0.КодПроцессинга, T0.КодАктаВыработки, 
                      Документы.dbo.ТипыДокументов.ТипДокумента + '№' + Документы.dbo.vwДокументы.НомерДокумента + ' от ' + CONVERT(varchar, 
                      Документы.dbo.vwДокументы.ДатаДокумента) AS [Акт выработки], T0.КодЗавода, Завод.Кличка AS Завод, T0.КодЗаказчика, 
                      Заказчик.Кличка AS Заказчик, T0.КодСырья, dbo.Ресурсы.РесурсРус AS Сырье, dbo.ЕдиницыИзмерения.ЕдиницаРус AS Ед, 
                      T0.ОбъемПоставки AS Поставлено, T0.МесяцПоставки, DATENAME(m, T0.МесяцПоставки) + ' ' + DATENAME(yy, T0.МесяцПоставки) 
                      + ' г.' AS [Месяц поставки], T0.МесяцВыхода, DATENAME(m, T0.МесяцВыхода) + ' ' + DATENAME(yy, T0.МесяцВыхода) + ' г.' AS [Месяц выхода], 
                      T0.ОбъемПереработанного AS Переработано, T0.СтоимостьПереработки AS [Стоимость переработки], T0.СтавкаНДС AS [Ставка НДС], 
                      T0.СуммаНДС AS [Сумма НДС], T0.Примечание, T0.Изменил AS КодИзменил, Инвентаризация.dbo.Сотрудники.ФИО AS Изменил, T0.Изменено, 
                      T0.КодДоговораПереработки, T0.КодПриложенияКДоговору
FROM         dbo.vwЛица Заказчик INNER JOIN
                      dbo.Процессинги T0 INNER JOIN
                      dbo.Ресурсы ON T0.КодСырья = dbo.Ресурсы.КодРесурса INNER JOIN
                      dbo.ЕдиницыИзмерения ON T0.КодЕдиницыИзмерения = dbo.ЕдиницыИзмерения.КодЕдиницыИзмерения INNER JOIN
                      dbo.vwЛица Завод ON T0.КодЗавода = Завод.КодЛица ON Заказчик.КодЛица = T0.КодЗаказчика LEFT OUTER JOIN
                      Инвентаризация.dbo.Сотрудники ON T0.Изменил = Инвентаризация.dbo.Сотрудники.КодСотрудника LEFT OUTER JOIN
                      Документы.dbo.ТипыДокументов INNER JOIN
                      Документы.dbo.vwДокументы ON Документы.dbo.ТипыДокументов.КодТипаДокумента = Документы.dbo.vwДокументы.КодТипаДокумента ON 
                      T0.КодАктаВыработки = Документы.dbo.vwДокументы.КодДокумента
");
		}

		public override string GetID(DataRow row)
		{
			return row["КодПроцессинга"].ToString();
		}
		public override string GetName(DataRow row)
		{
			return "№" +(int)row["КодПроцессинга"] + " за " +  ((DateTime)row["МесяцВыхода"]).ToString("y"); 
		}
	
	}
}
