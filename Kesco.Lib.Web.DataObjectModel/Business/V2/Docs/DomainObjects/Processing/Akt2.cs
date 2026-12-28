using System.Collections.Specialized;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Processing
{
	/// <summary>
	///Акт выработки
	/// </summary>
	public class Akt2 : BaseAkt
	{
		public override Kesco.Lib.Web.DocTypes.Field DogovorField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "574" ); }
		}

		public override Kesco.Lib.Web.DocTypes.Field ZakazchikField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "572" ); }
		}

		public override Kesco.Lib.Web.DocTypes.Field ZavodField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "573" ); }
		}

		public override Kesco.Lib.Web.DocTypes.Field MonthField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "903" ); }
		}


		protected override void SetAktInPrc( Prc prc, string _akt )
		{
			prc._Act2 = _akt;
		}


		public Kesco.Lib.Web.DocTypes.Field   ProcessingField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1621" ); }
		}


		public override string _Processings
		{
			get { return _GetBaseDocs( ProcessingField._ID ); }
			set { _SetBaseDocs( ProcessingField._ID, value ); }
		}


		public Doc[] Processings
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Processings );
				Doc[] arr = new Doc[ col.Count ];
				for( int i = 0; i < arr.Length; i++ ) arr[ i ] = new Doc( col[ i ] );
				return arr;
			}
		}


		public override string _GetMatchingProcessings()
		{
			return _Processings;
		}


		public Akt2( string id ) : base( id )
		{
			_Type = Kesco.Lib.Web.DocTypes.DocType._ProcessingAkt2;
		}
	}
}