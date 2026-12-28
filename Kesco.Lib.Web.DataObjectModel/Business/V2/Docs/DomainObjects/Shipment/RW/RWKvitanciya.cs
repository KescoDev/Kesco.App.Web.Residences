using System.Collections.Specialized;
using System.IO;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SZ;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Persons;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Shipment
{
	/// <summary>
	/// ЖД Квитанция
	/// </summary>
	public class RWKvitanciya : RWDocument
	{
		public override Kesco.Lib.Web.DocTypes.Field GOPersonField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "942" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field GOPersonWeselField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "945" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field GOPersonNoteField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "957" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field GOPersonDataField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "955" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field GPPersonField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "943" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field GPPersonWeselField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "946" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field GPPersonNoteField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "958" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field GPPersonDataField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "956" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field PrimechanieField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "959" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field DogovorField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "953" ); }
		}
		public override Kesco.Lib.Web.DocTypes.Field PrilozhenieField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "954" ); }
		}

		public Kesco.Lib.Web.DocTypes.Field   PersonField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1081" ); }
		}

		public Kesco.Lib.Web.DocTypes.Field   StorePersonField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1082" ); }
		}

		/// <summary>
		/// Служебная записка
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   SZField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1085" ); }
		}

		public string _SZ
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _GetBaseDocs( SZField._ID ) );
				return col.Count > 0 ? col[ 0 ] : "";

			}
			set
			{
				RemoveAllBaseDocs( SZField._ID );
				if( value.Length > 0 ) AddBaseDoc( value, SZField._ID );
			}
		}

		public OTG SZ
		{
			get { return _SZ.Length == 0 ? null : new OTG( _SZ ); }
		}


		public string _Person
		{
			get { return GetPropData( PersonField ); }
			set { SetProp( PersonField, value ); }
		}

		public Person Person
		{
			get { return _Person.Length == 0 ? null : new Person( _Person ); }
		}


		public string _StorePerson
		{
			get { return GetPropData( StorePersonField ); }
			set { SetProp( StorePersonField, value ); }
		}

		public Sklad2 StorePerson
		{
			get { return _StorePerson.Length == 0 ? null : new Sklad2( _StorePerson ); }
		}


		protected override void RenderCmdTextSavePositions( StringWriter w )
		{
			RenderCmdTextSaveShipments( w );
		}


		public RWKvitanciya( string id ) : base( id )
		{
			_Type = Kesco.Lib.Web.DocTypes.DocType._RWKvitanciya;
		}
	}
}