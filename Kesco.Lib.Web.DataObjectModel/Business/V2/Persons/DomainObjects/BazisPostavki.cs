using System;
using System.Data;
using System.Collections.Specialized;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2
{
	/// <summary>
	/// Базис поставки
	/// </summary>
	public class BazisPostavki : Kesco.Lib.Web.Entities.Entity
	{
		private static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}

		public string _Name				{ get { return GetProp ( "name" ); }	set{ SetProp( "name", value ); } }
		public string _Inkoterms		{ get { return GetProp ( "inko" ); }	set{ SetProp( "inko", value ); } }
		public string _Inkoterms2010	{ get { return GetProp ( "inko2010" ); }set{ SetProp( "inko2010", value ); } }
		public string _NameLat			{ get { return GetProp ( "namelat" ); }	set{ SetProp( "namelat", value ); } }
		public string _TR				{ get { return GetProp ( "tr" ); }		set{ SetProp( "tr", value ); } }
		public string _TRCost			{ get { return GetProp ( "trcost" ); }	set{ SetProp( "trcost", value ); } }
		public string _Description		{ get { return GetProp ( "bzdescr" ); }	set{ SetProp( "bzdescr", value ); } }
		public V2.VidTransporta TR		{ get { return _TR.Length == 0 ? null : new V2.VidTransporta( _TR ); } }


		public static void FillItems( NameValueCollection items )
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( "SELECT * FROM БазисыПоставок ORDER BY КодВидаТранспорта,Название", dt );

			foreach( DataRow row in dt.Rows )
			{
				BazisPostavki b = new BazisPostavki( row[ "КодБазисаПоставки" ].ToString() );
				b.Populate( row, defaultMapping );
				items.Add( b._ID, b._Name );
			}
		}


		public override void Load()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find( "SELECT * FROM БазисыПоставок WHERE КодБазисаПоставки=" + _ID, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], defaultMapping );
			else props[ strPropUnavailable ] = strValTrue;
		}


		/// <summary>
		/// Получение актуального названия инкотермс на дату
		/// </summary>
		/// <param name="date">дата, на которую формируется название инкотермс</param>
		public string GetIncoterms( DateTime date )
		{
			if( date < Kesco.Lib.Web.Config.Settings.incoterms_date )
				return ( _Inkoterms2010.Trim().Length > 0 ? _Inkoterms2010 : _Inkoterms );
			else
				return _Inkoterms;
		}


		static BazisPostavki()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( "КодБазисаПоставки", "id" );
			defaultMapping.Add( "Инкотермс", "inko" );
			defaultMapping.Add( "Инкотермс2010", "inko2010" );
			defaultMapping.Add( "Название", "name" );
			defaultMapping.Add( "НазваниеЛат", "namelat" );
			defaultMapping.Add( "КодВидаТранспорта", "tr" );
			defaultMapping.Add( "Описание", "bzdescr" );
			defaultMapping.Add( "ТранспортВЦене", "trcost" );
		}


		public BazisPostavki( string id ) : base( id, "BazisPostavki", Kesco.Lib.Web.DataObjectModel.Env.Persons )
		{
			ContextLiver = true;
		}
	}
}