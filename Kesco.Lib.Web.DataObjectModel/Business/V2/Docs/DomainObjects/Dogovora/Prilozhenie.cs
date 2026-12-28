using System;
using System.Collections.Specialized;
using System.Data;
using Kesco.Lib.Web.DBManager;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Transactions;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Dogovora
{
	/// <summary>
	/// Документ "Приложение к договору"
	/// </summary>
	public class Prilozhenie : Dogovor
	{
		public const string _DogovorField = "677";

		/// <summary>
		/// Начало действия
		/// </summary>
		public override Kesco.Lib.Web.DocTypes.Field ValidFromField
		{
			get { return _Dogovor.Length == 0 ? null : Dogovor.GetFieldByColumnName( "Дата2" ); }
		}

		/// <summary>
		/// Окончание действия
		/// </summary>
		public override Kesco.Lib.Web.DocTypes.Field ValidTillField
		{
			get { return _Dogovor.Length == 0 ? null : Dogovor.GetFieldByColumnName( "Дата3" ); }
		}

		/// <summary>
		/// Валюта взаиморасчетов
		/// </summary>
		public override Kesco.Lib.Web.DocTypes.Field ValyutaField
		{
			get { return _Dogovor.Length == 0 ? null : Dogovor.GetFieldByColumnName( "КодРесурса2" ); }
		}

		/// <summary>
		/// Вид взаиморасчетов
		/// </summary>
		public override Kesco.Lib.Web.DocTypes.Field VidVzaimoraschetovField
		{
			get { return _Dogovor.Length == 0 ? null : Dogovor.GetFieldByColumnName( "Int1" ); }
		}

		/// <summary>
		/// Куратор
		/// </summary>
		public override Kesco.Lib.Web.DocTypes.Field KuratorField
		{
			get { return _Dogovor.Length == 0 ? null : Dogovor.GetFieldByColumnName( "КодСотрудника1" ); }
		}

		/// <summary>
		/// Сумма договора
		/// </summary>
		public override Kesco.Lib.Web.DocTypes.Field SummaField
		{
			get { return _Dogovor.Length == 0 ? null : Dogovor.GetFieldByColumnName( "Money1" ); }
		}

		/// <summary>
		/// Взаиморасчеты в УЕ
		/// </summary>
		public override Kesco.Lib.Web.DocTypes.Field UEField
		{
			get { return _Dogovor.Length == 0 ? null : Dogovor.GetFieldByColumnName( "Flag1" ); }
		}

		/// <summary>
		/// Формула
		/// </summary>
		public override Kesco.Lib.Web.DocTypes.Field FormulaField
		{
			get { return _Dogovor.Length == 0 ? null : Dogovor.GetFieldByColumnName( "Text100_3" ); }
		}

		/// <summary>
		/// Формула
		/// </summary>
		public override Kesco.Lib.Web.DocTypes.Field FormulaDescrField
		{
			get { return _Dogovor.Length == 0 ? null : Dogovor.GetFieldByColumnName( "Text300_2" ); }
		}

		public override Kesco.Lib.Web.DocTypes.Field Person1Field
		{
			get { return _Dogovor.Length == 0 ? null : Dogovor.GetFieldByColumnName( "КодЛица1" ); }
		}

		public override Kesco.Lib.Web.DocTypes.Field Person2Field
		{
			get { return _Dogovor.Length == 0 ? null : Dogovor.GetFieldByColumnName( "КодЛица2" ); }
		}

		public override Kesco.Lib.Web.DocTypes.Field Person3Field
		{
			get { return _Dogovor.Length == 0 ? null : Dogovor.GetFieldByColumnName( "КодЛица3" ); }
		}

		public override Kesco.Lib.Web.DocTypes.Field Person4Field
		{
			get { return _Dogovor.Length == 0 ? null : Dogovor.GetFieldByColumnName( "КодЛица4" ); }
		}

		public override Kesco.Lib.Web.DocTypes.Field Sklad1Field
		{
			get { return _Dogovor.Length == 0 ? null : Dogovor.GetFieldByColumnName( "КодСклада1" ); }
		}

		public override Kesco.Lib.Web.DocTypes.Field Sklad2Field
		{
			get { return _Dogovor.Length == 0 ? null : Dogovor.GetFieldByColumnName( "КодСклада2" ); }
		}

		public override Kesco.Lib.Web.DocTypes.Field Sklad3Field
		{
			get { return _Dogovor.Length == 0 ? null : Dogovor.GetFieldByColumnName( "КодСклада3" ); }
		}

		public override Kesco.Lib.Web.DocTypes.Field Sklad4Field
		{
			get { return _Dogovor.Length == 0 ? null : Dogovor.GetFieldByColumnName( "КодСклада4" ); }
		}


		/// <summary>
		/// Договор
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   DogovorField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "677" ); }
		}

		public string _Dogovor
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _GetBaseDocs( DogovorField._ID ) );
				if( col.Count > 0 ) return col[ 0 ];

				col = GetBaseDocs( Kesco.Lib.Web.DocTypes.DocType._Dogovor, true );
				if( col.Count == 1 )
					return col[ 0 ];
				else if( col.Count > 0 )
					throw new Exception( "Приложение к договору с кодом " + this._ID + " имеет в основании несколько договоров." );
				return "";
			}

			set
			{
				RemoveAllBaseDocs( DogovorField._ID );
				this._DataType = "";
				if( value.Length > 0 )
				{
					AddBaseDoc( value, DogovorField._ID );
					if( Dogovor != null && !Dogovor.DataUnavailable )
						this._DataType = Dogovor._Type;
				}
			}
		}

		//			get
		//			{
		//				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_GetBaseDocs(_DogovorField));
		//				
		//				//если приложение не имеет электронной формы, возвращаем договор(с максимальной датой) по связям
		//				if(DataUnavailable)
		//					foreach(string key in GetBaseDocs(Kesco.Lib.Web.DocTypes.DocType._Dogovor,true))
		//					{
		//						col.Add(key); 
		//						break;
		//					}
		//				
		//				return col.Count>0?col[0]:"";
		//			}
		//			set
		//			{
		//				_SetBaseDocs(_DogovorField,value); // присваеваем пустую строку или единственное значение
		//			}

		public Dogovor Dogovor
		{
			get { return _Dogovor.Length == 0 ? null : new Dogovor( _Dogovor ); }
		}


		public void FillFromDogovor()
		{
			if( _Dogovor.Length == 0 ) throw new Exception( "Не указан договор." );
			if( Dogovor.Unavailable ) throw new Exception( "Договор с кодом " + _Dogovor + " не доступен." );
			if( Dogovor.DataUnavailable ) throw new Exception( "Договор с кодом " + _Dogovor + " не имеет электронной формы." );

			DsoDoc dso = new DsoDoc();
			dso.LinkedDoc.Add( int.Parse( _Dogovor ), FOptItemFlags.DirectChildOf );
			dso.LinkedDoc.Enabled = true;

			dso.Type.Add( int.Parse( Kesco.Lib.Web.DocTypes.DocType._DogovorPrilozhenie ), FOptItemFlags.Equals );
			dso.Type.Enabled = true;

			dso.EForm.Exists.Enabled = true;

			DataTable dt = new DataTable();
			//Env.Docs.Find( dso.CmdText + " OPTION (MAXDOP 1)", dt );
            Env.Docs.Find(dso.CmdText, dt);

			Doc d = Dogovor;

			foreach( DataRow row in dt.Rows )
			{
				Doc d0 = new Doc( row[ 0 ].ToString() );
				d0.Populate( row, DefaultMapping );
				if( string.Compare( d0._Date, d._Date ) > 0 ) d = d0;
			}

			foreach( Kesco.Lib.Web.DocTypes.Field f in Dogovor.Type.Fields )
			{
				switch( f._FieldType )
				{
					case "41": //табличная часть
						CopyPositions( _Dogovor, _ID );
						break;
					case "21": //документы - основания
						_SetBaseDocs( f._ID, d._GetBaseDocs( f._ID ) );
						break;
					default:
						string key = DataMapping[ f.ColumnName ];
						SetProp( key, d.GetPropData( key ) );
						break;
				}
			}
		}


		private void CopyPositions( string _src, string _dst )
		{
			Dogovor src = new Dogovor( _src );
			Dogovor dst = new Dogovor( _dst );

			StringCollection col = new StringCollection();
			foreach( Position srcPos in src.Positions )
			{
				Position dstPos = new Position( Kesco.Lib.Web.Entities.Entity.GetNewID() );
				dstPos.LongLiver = true;
				col.Add( dstPos._ID );

				dstPos._Doc = dst._ID;
				dstPos._Resource = srcPos._Resource;
				dstPos._Unit = srcPos._Unit;
				dstPos._Kolichestvo = srcPos._Kolichestvo;
				dstPos._Scale = srcPos._Scale;
				dstPos._Cost = srcPos._Cost;
				dstPos._Summa = srcPos._Summa;
				dstPos._RateVAT = srcPos._RateVAT;
			}
			dst._Positions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
		}


		public Dogovor GetDogovor()
		{
			//поиск первого попавшегося прямого родительского документа типа договор
			DsoDoc filter = new DsoDoc();

			filter.Type.Add( 2039, FOptItemFlags.Equals | FOptItemFlags.DirectChildOf );
			filter.Type.Enabled = true;
			filter.LinkedDoc.Add( ID, FOptItemFlags.DirectChildOf );
			filter.LinkedDoc.Enabled = true;

			int index = 0;
			int count = 1;
			int[] ids = new int[count];

			Env.Docs.FindДокументы( filter, ids, ref index, ref count );

			if( count == 0 ) return null;
			return new Dogovor( ids[ 0 ].ToString() );
		}


		public override void FillTransaction( Transaction tran )
		{
			base.FillTransaction( tran );
			tran._DocDogovor = _Dogovor;
		}


		public Prilozhenie( string id ) : base( id )
		{
			if( this.New ) this._Type = Kesco.Lib.Web.DocTypes.DocType._DogovorPrilozhenie;
		}
	}
}