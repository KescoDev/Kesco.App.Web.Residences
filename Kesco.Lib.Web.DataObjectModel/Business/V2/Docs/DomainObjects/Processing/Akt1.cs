using System;
using System.Collections.Specialized;
using System.Data;
using System.IO;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Processing
{
	/// <summary>
	/// Акт приема-передачи в переработку
	/// </summary>
	public abstract class Base : Doc
	{
		/// <summary>
		/// Договор переработки
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field DogovorField { get; }

		/// <summary>
		/// Заказчик
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field ZakazchikField { get; }

		/// <summary>
		/// Завод
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field ZavodField { get; }

		/// <summary>
		/// Месяц
		/// </summary>
		public abstract Kesco.Lib.Web.DocTypes.Field MonthField { get; }

		public string _Zakazchik
		{
			get { return GetPropData( ZakazchikField ); }
			set { SetProp( ZakazchikField, value ); }
		}

		public string _Zavod
		{
			get { return GetPropData( ZavodField ); }
			set { SetProp( ZavodField, value ); }
		}

		public string _Month
		{
			get { return GetPropData( MonthField ); }
			set { SetProp( MonthField, value ); }
		}

		public string _Dogovor
		{
			get { return _GetBaseDoc( DogovorField._ID ); }
			set { _SetBaseDocs( DogovorField._ID, value ); }
		}

		public Dogovora.Dogovor Dogovor
		{
			get { return _Dogovor.Length > 0 ? new Dogovora.Dogovor( _Dogovor ) : null; }
		}

		public Person Zakazchik
		{
			get { return _Zakazchik.Length > 0 ? new Person( _Zakazchik ) : null; }
		}

		public Person Zavod
		{
			get { return _Zavod.Length > 0 ? new Person( _Zavod ) : null; }
		}

		public DateTime Month
		{
			get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _Month, DateTime.Today ); }
		}


		public Base( string id ) : base( id )
		{
		}
	}


	public abstract class BaseAkt : Base
	{
		public abstract string _Processings { get; set; }


		public virtual string _GetMatchingProcessings()
		{
			StringCollection col = new StringCollection();

			Prc prc;
			DataTable dt = new DataTable();

			module.Find( "SELECT * FROM vwДокументыДокументыДанные WHERE КодТипаДокумента = " + Kesco.Lib.Web.DocTypes.DocType._Processing, dt );

			foreach( DataRow row in dt.Rows )
			{
				prc = new Prc( row[ "КодДокумента" ].ToString() );

				prc.Populate( row, DefaultMapping );
				prc.Populate( row, DataMapping );
				col.Add( prc._ID );
			}

			return Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
		}


		public Prc[] GetMatchingProcessings()
		{
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _GetMatchingProcessings() );
			Prc[] arr = new Prc[col.Count];
			for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Prc( col[ i ] );
			return arr;
		}


		protected override void RenderCmdTextSavePositions( StringWriter w )
		{
			base.RenderCmdTextSavePositions( w );
			RenderCmdTextSaveProcessings( w );

		}


		protected abstract void SetAktInPrc( Prc prc, string _akt );


		private void RenderCmdTextSaveProcessings( StringWriter w )
		{
			return;
			/*
			int order = 0;
			StringCollection del;
			StringCollection ins;

			//MRIS
			del = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _ProcessingsOriginal ); //deleted (по аналогии с тригерами)
			ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Processings ); //inserted
			w.Write( "--prc del: " + Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( del ) );
			w.Write( "--prc ins: " + Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( ins ) );
			StringCollection all = new StringCollection();

			Prc prc;

			//для всех
			foreach( string _prc in del )
			{
				if( !ins.Contains( _prc ) )
				{
					//удаляем
					prc = new Prc( _prc );
					SetAktInPrc( prc, "" );
				}
				if( !all.Contains( _prc ) ) all.Add( _prc );
			}
			//RenderCmdTextSaveProcessingsRemove(w,_pos);

			foreach( string _prc in ins )
			{
				if( !del.Contains( _prc ) )
				{
					//добавляем
					prc = new Prc( _prc );
					SetAktInPrc( prc, _ID );
					//	RenderCmdTextSaveProcessingsAdd(w,_pos);
				}
				if( !all.Contains( _prc ) ) all.Add( _prc );
			}

			w.Write( "\nDECLARE @id0 int\nSET @id0=@id" );
			int i = 0;
			foreach( string _prc in all )
			{
				prc = new Prc( _prc );

				if( prc.Unavailable ) throw new Exception( "" );

				if( New )
				{
					if( prc._Act1.Equals( _ID ) ) prc._Act1 = "@id0";
					if( prc._Act2.Equals( _ID ) ) prc._Act2 = "@id0";
				}

				w.Write( "\n" );
				prc.RenderCmdTextSave1( w );

				if( New )
				{
					if( prc._Act1.Equals( "@id0" ) ) prc._Act1 = _ID;
					if( prc._Act2.Equals( "@id0" ) ) prc._Act2 = _ID;
				}

			}
			w.Write( "\n\nSET @id=@id0" );
			*/
		}


		public BaseAkt( string id ) : base( id )
		{
		}
	}


	public class Akt1 : BaseAkt
	{
		public override Kesco.Lib.Web.DocTypes.Field DogovorField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "900" ); }
		}

		public override Kesco.Lib.Web.DocTypes.Field ZakazchikField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "899" ); }
		}

		public override Kesco.Lib.Web.DocTypes.Field ZavodField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "898" ); }
		}

		public override Kesco.Lib.Web.DocTypes.Field MonthField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "904" ); }
		}

		private static string _Act1Field;


		protected override void SetAktInPrc( Prc prc, string _akt )
		{
			prc._Act1 = _akt;
		}


		public override string _Processings
		{
			get { return _GetSequelDocs( _Act1Field ); }
			set { _SetSequelDocs( _Act1Field, value ); }
		}

		static Akt1()
		{
			_Act1Field = new Prc( "" ).Act1Field._ID;
		}


		public Akt1( string id ) : base( id )
		{
			_Type = Kesco.Lib.Web.DocTypes.DocType._ProcessingAkt1;
		}
	}
}