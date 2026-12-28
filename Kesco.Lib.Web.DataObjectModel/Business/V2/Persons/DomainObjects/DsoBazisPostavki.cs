using System;
using Kesco.Lib.Web.DataObjectModel.Business.V2;
using System.Data;
using System.Text;
using Kesco.Lib.Web.DBManager;
using Kesco.Lib.Log;
using V4 = Kesco.Lib.Web.DataObjectModel.Web.V4;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{
	public class DsoBazisPostavki : Kesco.Lib.Web.DBManager.DSO
	{
		#region классы опций

		public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодБазисаПоставки" );
			}


			public IDsOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код базиса поставки";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
			}
		}


		public class SearchTextOption : FOptText
		{
			private string sql = "";


			public override bool RenderSqlPrepClause()
			{
				if( !base.RenderSqlPrepClause() ) return false;
				string tsearch = Text;
				if( tsearch.Length > 0 )
				{
					tsearch = "%" + SqlEscape( GetWords( tsearch, "[^ ]+" ) ).Replace( " ", "%" ) + "%";

					sql = "((T0.Инкотермс + ' ' + T0.Инкотермс2010 + ' ' + T0.Название + ' ' + T0.НазваниеЛат) LIKE +'" + tsearch + "')";
				}
				return sql.Length > 0;
			}


			public override void RenderSqlWhereClause()
			{
				ds.w.Write( "(" );
				ds.w.Write( sql );
				ds.w.Write( ")" );
			}


			public SearchTextOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "базис поставки";
				rl = true;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}


		public class InkoOption : FOptText
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( " T0.Инкотермс " );
			}


			public InkoOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "базис поставки";
				rl = false;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}


		public class TROption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодВидаТранспорта" );
			}


			public TROption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Код вида транспорта";
				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.None;
			}
		}

		#endregion

		private IDsOption ids;
		private SearchTextOption searchText;
		private InkoOption inko;
		private TROption tr;

		public IDsOption IDs
		{
			get { return ids; }
		}

		public SearchTextOption SearchText
		{
			get { return searchText; }
		}

		public InkoOption Inko
		{
			get { return inko; }
		}

		public TROption TR
		{
			get { return tr; }
		}


		/// <summary>
		/// Дата, на которую выводятся сокращенные названия инкотермс
		/// </summary>
		public DateTime BaseDate = new DateTime();


		protected override void RenderSqlSelectClause()
		{
			w.WriteLine( "SELECT * FROM БазисыПоставок T0" );
		}


		public override string GetID( System.Data.DataRow row )
		{
			return row[ "КодБазисаПоставки" ].ToString();
		}


		public override string GetName( System.Data.DataRow row )
		{
			StringBuilder b = new StringBuilder();
			b.Append( "[" + GetIncoterms( row ) + "] " + (string) row[ "Название" ] );

			return b.ToString();
		}


		public DataTable GetData()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( GetSqlCommand().CommandText, dt );
			return dt;
		}


		/// <summary>
		/// Получение аббревиатуры инкотермс в зависимости от даты в BaseDate
		/// </summary>
		/// <param name="row">строка с данными</param>
		/// <returns>аббревиатуры инкотермс</returns>
		protected string GetIncoterms( System.Data.DataRow row )
		{
			// проверка на то, что для базиса была задана дата. Без нее корректно вывести инкотермс невозможно
			if( BaseDate == new DateTime() )
				throw new DetailedException( "Программист, укажи дату, на которую выводятся названия инкотермсов!", null, "DsoBazisPostavki.BaseDate" );

			if( BaseDate < Kesco.Lib.Web.Config.Settings.incoterms_date )
				return ( row[ "Инкотермс2010" ].ToString().Trim().Length > 0 ? row[ "Инкотермс2010" ].ToString() : row[ "Инкотермс" ].ToString() );
			else
				return row[ "Инкотермс" ].ToString();
		}


		public DsoBazisPostavki() : base( Kesco.Lib.Web.DataObjectModel.Env.Persons )
		{
			ids = new IDsOption( this, "id" );
			searchText = new SearchTextOption( this, "Search" );

			inko = new InkoOption( this, "Inko" );
			tr = new TROption( this, "TR" );
		}
	}
}