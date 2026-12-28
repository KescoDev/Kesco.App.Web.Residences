using System;
using System.Collections.Specialized;
using System.Data;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{
	public class DsoPerson : Kesco.Lib.Web.DBManager.DSO
	{
		#region КлассыОпций

		public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодЛица" );
			}


			public IDsOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код лица";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
			}
		}


		public class SearchTextOption : FOptText
		{
			protected override void RenderSqlWhereClauseItem()
			{
				string t = " " + ReplaceRusLat( SqlEscape( GetWords( Text ) ).Replace( " ", "% " ) );
				ds.w.Write( "' ' + КличкаRL like " + t + ")" );
			}


			private void RenderSearchByDetails( string t )
			{
				ds.w.Write( @"
' '+T0.ИНН+' '+T0.ОГРН+
' '+T0.ОКПО+' '+T0.БИК+
' '+T0.КорСчет+' '+T0.БИКРКЦ+
' '+T0.SWIFT+' '+T0.Примечание LIKE N'{0}'", t );

				ds.w.Write( " OR " );

				ds.w.Write( @"
EXISTS( SELECT * FROM vwКарточкиЮрЛиц TI WHERE TI.КодЛица=T0.КодЛица AND
' '+КраткоеНазваниеРус+' '+КраткоеНазваниеРусРП+ 
' '+КраткоеНазваниеЛат+' '+ПолноеНазвание+ 
' '+ОКОНХ+' '+ОКВЭД+' '+КПП+
' '+КодЖД+' '+АдресЮридический
' '+АдресЮридическийЛат LIKE N'{0}')", t );

				ds.w.Write( " OR " );

				ds.w.Write( @"
EXISTS( SELECT * FROM vwКарточкиФизЛиц TI WHERE TI.КодЛица=T0.КодЛица AND
' '+ФамилияРус+' '+ИмяРус+ 
' '+ОтчествоРус+' '+ФамилияЛат+ 
' '+ИмяЛат+' '+ОтчествоЛат LIKE N'{0}')", t );
			}


			protected override void RenderSqlLValue()
			{
				ds.w.Write( "КличкаRL" );
			}


			public override void RenderSqlWhereClause()
			{
				for( int j = 0; j < words.Count; j++ )
				{
					if( j > 0 ) ds.w.Write( " AND " );
					ds.w.Write( "' ' + КличкаRL LIKE '% ' + {0} + '%'", ReplaceRusLat( SqlEscape( words[ j ].Value ) ) );
				}
			}


			public SearchTextOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "Лицо";
				flags = FOptFlags.PersonSearchByName;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.PersonSearchByAll;
			}
		}


		public class CheckedOption : FOpt
		{
			public CheckedOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "лица проверены бухгалтерией";

				flags = FOptFlags.None;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;

				itemFlagsDefault = FOptItemFlags.None;
				itemFlagsMask = FOptItemFlags.None;
			}
		}


		public class TypeOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			public TypeOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "тип лица";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;

				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.None;
			}
		}


		public class BProjectOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			public BProjectOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "бизнес-проект";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;

				itemFlagsDefault = FOptItemFlags.Equals | FOptItemFlags.IsNull;
				itemFlagsMask = FOptItemFlags.None;
			}
		}


		public class ExceptOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			public ExceptOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "искать лица кроме указанных";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;

				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.None;
			}
		}


		public class LinkOption : FOpt
		{
			public class PersonOption : Kesco.Lib.Web.DBManager.FOptInt
			{
				public string ItemValue
				{
					get { return items.Count > 0 ? ( (FOptItem) items[ 0 ] ).value : ""; }
				}


				public PersonOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
				{
					flags = FOptFlags.None;
					flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;

					itemFlagsDefault = FOptItemFlags.Equals;
					itemFlagsMask = FOptItemFlags.None;

					is4Sql = false;
					is4User = true;
				}


				private string id2 = "personlink";

				public override void SaveToUrl( ref string url )
				{
					base.SaveToUrl( ref url );
					SaveToUrl2( ref url, id2 );
				}
			}


			public class TypeOption : Kesco.Lib.Web.DBManager.FOptInt
			{
				public string ItemValue
				{
					get { return items.Count > 0 ? ( (FOptItem) items[ 0 ] ).value : ""; }
				}


				public TypeOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
				{
					flags = FOptFlags.None;
					flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;

					itemFlagsDefault = FOptItemFlags.Equals;
					itemFlagsMask = FOptItemFlags.None;

					is4Sql = false;
					is4User = true;
				}


				private string id2 = "personlinktype";


				public override void SaveToUrl( ref string url )
				{
					base.SaveToUrl( ref url );
					SaveToUrl2( ref url, id2 );
				}
			}


			private PersonOption person;
			private TypeOption type;

			public PersonOption Person
			{
				get { return person; }
			}

			public TypeOption Type
			{
				get { return type; }
			}


			public override void RenderHelpComment()
			{
				base.RenderHelpComment();
				ds.w.Write( "группирует опции поиска по связи лица с другим лицом" );
			}


			public LinkOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				person = new PersonOption( filter, id + ".person" );
				type = new TypeOption( filter, id + ".type" );

				flags = FOptFlags.None;
				flagsMask = FOptFlags.None;

				is4Sql = true;
				is4User = false;
			}


			public override bool RenderSqlPrepClause()
			{
				if( !person.RenderSqlPrepClause() &&
					!type.RenderSqlPrepClause() ) return false;

				if( person.Count != 1 ) return false;
				return true;
			}


			public override void RenderSqlWhereClause()
			{
				if( Inverse ) ds.w.Write( " NOT" );

				ds.w.Write( " EXISTS (" );

				if( type.Count == 0 )
					ds.w.Write( @"
SELECT КодЛицаПотомка FROM Справочники.dbo.vwСвязиЛиц WHERE КодЛицаПотомка=T0.КодЛица AND КодЛицаРодителя={0} 
UNION
SELECT КодЛицаРодителя FROM Справочники.dbo.vwСвязиЛиц WHERE КодЛицаРодителя=T0.КодЛица AND КодЛицаПотомка={0}
", person.ItemValue );

				else
				{
					int _type = int.Parse( type.ItemValue ) / 10;
					_type = ( _type == 0 ) ? 1 : _type;

					if( ( int.Parse( type.ItemValue ) & 1 ) == 1 )
						ds.w.Write( " SELECT КодЛицаПотомка FROM Справочники.dbo.vwСвязиЛиц WHERE КодЛицаПотомка=T0.КодЛица AND КодЛицаРодителя={0} AND КодТипаСвязиЛиц ={1}", person.ItemValue, _type.ToString() );
					else
						ds.w.Write( " SELECT КодЛицаРодителя FROM Справочники.dbo.vwСвязиЛиц WHERE КодЛицаРодителя=T0.КодЛица AND КодЛицаПотомка={0} AND КодТипаСвязиЛиц ={1}", person.ItemValue, _type.ToString() );
				}

				ds.w.Write( ")" );
			}
		}


		public class INNOption : FOptText
		{
			public override void RenderSqlWhereClause()
			{
				ds.w.Write( "T0.Инн like N'%{0}%'", SqlEscape( Text ) );
			}


			public INNOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "Инн";

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
			}
		}


		public class KPPOption : FOptText
		{
			public override void RenderSqlWhereClause()
			{
				ds.w.Write( "КПП like N'%{0}%'", SqlEscape( Text ) );
			}


			public KPPOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "Кпп";

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
			}
		}


		public class BIKOption : FOptText
		{
			public override void RenderSqlWhereClause()
			{
				ds.w.Write( "T0.БИК like N'%{0}%'", SqlEscape( Text ) );
			}


			public BIKOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "БИК";

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}


		public class KSOption : FOptText
		{
			public override void RenderSqlWhereClause()
			{
				ds.w.Write( "T0.КорСчет like N'%{0}%'", SqlEscape( Text ) );
			}


			public KSOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "КорСчет";

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}


		public class SwiftOption : FOptText
		{
			public override void RenderSqlWhereClause()
			{
				ds.w.Write( "T0.SWIFT like N'%{0}%'", SqlEscape( Text ) );
			}


			public SwiftOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "Swift";
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}


		public class BankOfOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlWhereClauseItem()
			{
				if( curItem.IsNull ) ds.w.Write( " КодРаспорядителя IS NULL" );
				else ds.w.Write( " КодРаспорядителя={0}", curItem.value );
			}


			public override void RenderSqlWhereClause()
			{
				ds.w.Write( " EXISTS (SELECT * FROM vwСклады (nolock) WHERE КодТипаСклада<11 AND КодХранителя=T0.КодЛица AND" );
				this.RenderSqlWhereClauseItems();
				ds.w.Write( ")" );
			}


			public BankOfOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}


		public class BankOption : FOpt
		{
			public override void RenderSqlWhereClause()
			{
				ds.w.Write( " T0.БИК<>'' OR T0.SWIFT<>''" );
			}


			public BankOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "является банком";

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}

		#endregion

		private IDsOption ids;
		private SearchTextOption searchText;

		private CheckedOption @checked;
		private TypeOption type;
		private BProjectOption bproject;
		private ExceptOption except;
		private LinkOption link;

		private INNOption inn;
		private KPPOption kpp;
		private BIKOption bik;
		private KSOption ks;
		private SwiftOption swift;
		private BankOfOption bankOf;
		private BankOption bank;

		#region ACCESSORS

		public IDsOption IDs
		{
			get { return ids; }
		}

		public SearchTextOption SearchText
		{
			get { return searchText; }
		}


		public CheckedOption Checked
		{
			get { return @checked; }
		}

		public TypeOption Type
		{
			get { return type; }
		}

		public BProjectOption BProject
		{
			get { return bproject; }
		}

		public ExceptOption Except
		{
			get { return except; }
		}

		public LinkOption Link
		{
			get { return link; }
		}

		public INNOption INN
		{
			get { return inn; }
		}

		public KPPOption KPP
		{
			get { return kpp; }
		}

		public BIKOption BIK
		{
			get { return bik; }
		}

		public KSOption KS
		{
			get { return ks; }
		}

		public SwiftOption Swift
		{
			get { return swift; }
		}


		public BankOfOption BankOf
		{
			get { return bankOf; }
		}

		public BankOption Bank
		{
			get { return bank; }
		}

		#endregion

		protected override void RenderSqlPrepClause()
		{
			base.RenderSqlPrepClause();
			w.WriteLine( "SET NOCOUNT ON" );
		}


		protected override void RenderSqlSelectClause()
		{
			w.Write( "SELECT" );
			if( maxRecords > 0 ) w.Write( " TOP {0}", startRecord + maxRecords );
			w.Write( " * FROM vwЛица T0 (nolock) " );
		}


		protected override void RenderSqlHintsClause()
		{
			//w.WriteLine( " OPTION(MAXDOP 1, FORCE ORDER)" );
		}


		public DataTable GetData()
		{
			DataTable dt = new DataTable();
			Env.Persons.Find( GetSqlCommand().CommandText, dt );
			return dt;
		}

		#region DataInterpretation

		public override string GetID( DataRow row )
		{
			return row[ "КодЛица" ].ToString();
		}


		public override string GetName( DataRow row )
		{
			return row.IsNull( "Кличка" ) ? "" : (string) row[ "Кличка" ];
		}


		public PersonTypes GetPersonType( DataRow row )
		{
			return (PersonTypes) System.Convert.ToInt32( row[ "ТипЛица" ] );
		}


		public bool IsChecked( DataRow row )
		{
			return ( (byte) 1 ).Equals( row[ "Проверено" ] );
		}


		private bool IsEmptyString( string columnName, DataRow row )
		{
			return row.IsNull( columnName ) || row[ columnName ].Equals( string.Empty );
		}


		public bool HasINN( DataRow row )
		{
			return !IsEmptyString( "ИНН", row );
		}


		public bool HasBIK( DataRow row )
		{
			return !IsEmptyString( "БИК", row );
		}


		public bool HasKS( DataRow row )
		{
			return !IsEmptyString( "КорСчет", row );
		}


		public bool HasSWIFT( DataRow row )
		{
			return !IsEmptyString( "SWIFT", row );
		}


		public string GetINN( DataRow row )
		{
			return row.IsNull( "ИНН" ) ? "" : (string) row[ "ИНН" ];
		}


		public string GetOKPO( DataRow row )
		{
			return row.IsNull( "ОКПО" ) ? "" : (string) row[ "ОКПО" ];
		}


		public string GetBIK( DataRow row )
		{
			return row.IsNull( "БИК" ) ? "" : (string) row[ "БИК" ];
		}


		public string GetSwift( DataRow row )
		{
			return row.IsNull( "SWIFT" ) ? "" : (string) row[ "SWIFT" ];
		}


		public string GetKS( DataRow row )
		{
			return row.IsNull( "КорСчет" ) ? "" : (string) row[ "КорСчет" ];
		}


		public int GetArea( DataRow row )
		{
			return row.IsNull( "КодТерритории" ) ? 0 : (int) row[ "КодТерритории" ];
		}

		#endregion

		public DsoPerson() : base( Env.Persons )
		{
			ids = new IDsOption( this, "ids" );
			searchText = new SearchTextOption( this, "search" );

			@checked = new CheckedOption( this, "checked" );
			type = new TypeOption( this, "type" );
			bproject = new BProjectOption( this, "bproject" );
			except = new ExceptOption( this, "except" );
			link = new LinkOption( this, "link" );

			inn = new INNOption( this, "inn" );
			kpp = new KPPOption( this, "kpp" );
			bik = new BIKOption( this, "bik" );
			ks = new KSOption( this, "ks" );
			swift = new SwiftOption( this, "swift" );

			bankOf = new BankOfOption( this, "bankof" );
			bank = new BankOption( this, "bank" );
		}
	}


	[Flags]
	public enum PersonWhereSearch
	{
		Name = 1,
		Cards = 2,
		Contacts = 4,
		All = Name | Cards | Contacts,
	}


	//для поиска по конкретным полям
	public enum PersonAdvSeacrh
	{
		Inn = 1,
		Bik = 2,
		Ks = 3,
		Swift = 4,
		Kpp = 5
	}


	[Flags]
	public enum PersonHowSearch
	{
		Includes = 1,
		BeginsWith = 2
	}


	[Flags]
	public enum CheckType
	{
		Checked = 1,
		Unchecked = 2,
		All = Checked | Unchecked
	}


	[Flags]
	public enum PersonTypes
	{
		JP = 1,
		NP = 2,
		Bank = 4,
		All = JP | NP | Bank
	}


	public enum PersonTypesOld :byte
	{
		Natural = 0,
		Juridical = 1
	}


	public enum PersonLinkTypes
	{
		Undefined = 0,
		Работники = 1,
		МестаРаботы = 2,
		ПодчиненныеОрганизации = 21,
		ГоловныеОрганизаци = 22,
		Представители = 31,
		Руководители = 32,
		Собственность = 41,
		Владельцы = 42
	}


	public enum PersonSignRights :byte
	{
		No = 0,
		First = 1,
		Second = 2
	}


	public class DsoPersonSP : Kesco.Lib.Web.DBManager.DSO
	{
		private static StringDictionary personMapping;

		public static StringDictionary PersonMapping
		{
			get { return personMapping; }
		}


		public class SearchTextOption : FOptText
		{
			public SearchTextOption( Kesco.Lib.Web.DBManager.DSO dso, string id ) : base( dso, id )
			{
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
			}
		}


		public class WhereSearchOption : FOpt
		{
			private string _value = ( (int) PersonWhereSearch.Name ).ToString();

			public string _Value
			{
				get { return _value; }
				set { _value = value; }
			}

			public PersonWhereSearch Value
			{
				get { return (PersonWhereSearch) int.Parse( _value ); }
				set { _value = ( (int) value ).ToString(); }
			}


			public WhereSearchOption( Kesco.Lib.Web.DBManager.DSO dso, string id ) : base( dso, id )
			{
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
			}
		}


		public class AdvSearchOption : FOpt
		{
			private string _value = ( (int) PersonAdvSeacrh.Inn ).ToString();

			public string _Value
			{
				get { return _value; }
				set { _value = value; }
			}

			public PersonAdvSeacrh Value
			{
				get { return (PersonAdvSeacrh) int.Parse( _value ); }
				set { _value = ( (int) value ).ToString(); }
			}


			public AdvSearchOption( Kesco.Lib.Web.DBManager.DSO dso, string id ) : base( dso, id )
			{
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}


		public class HowSearchOption : FOpt
		{
			private string _value = ( (int) PersonHowSearch.Includes ).ToString();

			public string _Value
			{
				get { return _value; }
				set { _value = value; }
			}

			public PersonHowSearch Value
			{
				get { return (PersonHowSearch) int.Parse( _value ); }
				set { _value = ( (int) value ).ToString(); }
			}


			public HowSearchOption( Kesco.Lib.Web.DBManager.DSO dso, string id ) : base( dso, id )
			{
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
			}
		}


		public class TypeOption : FOpt
		{
			private string _value = ( (int) PersonTypes.All ).ToString();

			public string _Value
			{
				get { return _value; }
				set { _value = value; }
			}

			public PersonTypes Value
			{
				get { return (PersonTypes) int.Parse( _value ); }
				set { _value = ( (int) value ).ToString(); }
			}


			public TypeOption( Kesco.Lib.Web.DBManager.DSO dso, string id ) : base( dso, id )
			{
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
			}
		}


		public class BProjectOption : FOpt
		{
			private string _value = "";
			private bool subBProjects = false;

			public bool SubBProjects
			{
				get { return subBProjects; }
				set { subBProjects = value; }
			}

			public string _Value
			{
				get { return _value; }
				set { _value = value; }
			}


			public BProjectOption( Kesco.Lib.Web.DBManager.DSO dso, string id ) : base( dso, id )
			{
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
			}
		}


		public class AllBProjectOption : FOpt
		{
			public AllBProjectOption( Kesco.Lib.Web.DBManager.DSO dso, string id ) : base( dso, id )
			{
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
			}
		}


		public class CheckOption : FOpt
		{
			private string _value = ( (int) CheckType.Checked ).ToString();

			public string _Value
			{
				get { return _value; }
				set { _value = value; }
			}

			public CheckType Value
			{
				get { return (CheckType) int.Parse( _value ); }
				set { _value = ( (int) value ).ToString(); }
			}


			public CheckOption( Kesco.Lib.Web.DBManager.DSO dso, string id ) : base( dso, id )
			{
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
			}
		}


		public class OPFormaOption : FOpt
		{
			private string _value = "";

			public string _Value
			{
				get { return _value; }
				set { _value = value; }
			}


			public OPFormaOption( Kesco.Lib.Web.DBManager.DSO dso, string id ) : base( dso, id )
			{
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
			}
		}


		public class ThemesOption : FOpt
		{
			private string _value = "";

			public string _Value
			{
				get { return _value; }
				set { _value = value; }
			}


			private bool subThemes;

			public bool SubThemes
			{
				get { return subThemes; }
				set { subThemes = value; }
			}


			public ThemesOption( Kesco.Lib.Web.DBManager.DSO dso, string id ) : base( dso, id )
			{
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
			}
		}


		public class UsersOption : FOpt
		{
			private string _value = "";

			public string _Value
			{
				get { return _value; }
				set { _value = value; }
			}


			public UsersOption( Kesco.Lib.Web.DBManager.DSO dso, string id ) : base( dso, id )
			{
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
			}
		}


		public class AreaOption : FOpt
		{
			private string _value = "";

			public string _Value
			{
				get { return _value; }
				set { _value = value; }
			}


			public AreaOption( Kesco.Lib.Web.DBManager.DSO dso, string id ) : base( dso, id )
			{
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
			}
		}


		public class TUnitOption : FOpt
		{
			public TUnitOption( Kesco.Lib.Web.DBManager.DSO dso, string id ) : base( dso, id )
			{
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
			}
		}


		public class LinkOption : FOpt
		{
			private string _value = "";

			public string _Value
			{
				get { return _value; }
				set { _value = value; }
			}

			private PersonLinkTypes type = PersonLinkTypes.Undefined;

			public PersonLinkTypes Type
			{
				get { return type; }
				set { type = value; }
			}

			private PersonSignRights sign = PersonSignRights.No;

			public PersonSignRights Sign
			{
				get { return sign; }
				set { sign = value; }
			}

			private string _validAt = DateTime.MinValue.ToString( "yyyyMMdd" );

			public string _ValidAt
			{
				get { return _validAt; }
			}

			public DateTime ValidAt
			{
				get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _validAt ); }
				set { _validAt = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str( value ); }
			}

			public LinkOption( Kesco.Lib.Web.DBManager.DSO dso, string id ) : base( dso, id )
			{
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
			}
		}


		public class ValidAtOption : FOpt
		{
			private string _value = DateTime.Today.ToString( "yyyyMMdd" );

			public string _Value
			{
				get { return _value; }
				set { _value = value; }
			}

			public DateTime Value
			{
				get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime( _value ); }
				set { _value = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str( value ); }
			}


			public ValidAtOption( Kesco.Lib.Web.DBManager.DSO dso, string id ) : base( dso, id )
			{
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
			}
		}


		private SearchTextOption searchText;
		private WhereSearchOption whereSearch;
		private AdvSearchOption advSearch;
		private HowSearchOption howSearch;
		private TypeOption type;
		private BProjectOption bProject;
		private AllBProjectOption allBProject;
		private CheckOption check;
		private OPFormaOption opForma;
		private ThemesOption themes;
		private UsersOption users;
		private AreaOption area;
		private TUnitOption tUnion;
		private LinkOption link;
		private ValidAtOption validAt;

		public SearchTextOption SearchText
		{
			get { return searchText; }
		}

		public WhereSearchOption WhereSearch
		{
			get { return whereSearch; }
		}

		public AdvSearchOption AdvSearch
		{
			get { return advSearch; }
		}

		public HowSearchOption HowSearch
		{
			get { return howSearch; }
		}

		public TypeOption Type
		{
			get { return type; }
		}

		public BProjectOption BProject
		{
			get { return bProject; }
		}

		public AllBProjectOption AllBProject
		{
			get { return allBProject; }
		}

		public CheckOption Check
		{
			get { return check; }
		}

		public OPFormaOption OPForma
		{
			get { return opForma; }
		}

		public ThemesOption Themes
		{
			get { return themes; }
		}

		public UsersOption Users
		{
			get { return users; }
		}

		public AreaOption Area
		{
			get { return area; }
		}

		public TUnitOption TUnion
		{
			get { return tUnion; }
		}

		public LinkOption Link
		{
			get { return link; }
		}

		public ValidAtOption ValidAt
		{
			get { return validAt; }
		}


		public DataTable GetData()
		{
			DataTable dt = new DataTable();
			Env.Persons.Find( GetSqlCommand().CommandText, dt );
			return dt;
		}


		public DsoPersonSP() : base( Env.Persons )
		{
			searchText = new SearchTextOption( this, "Search" );
			whereSearch = new WhereSearchOption( this, "PersonWhereSearch" );
			advSearch = new AdvSearchOption( this, "PersonAdvSearch" );
			howSearch = new HowSearchOption( this, "PersonHowSearch" );
			type = new TypeOption( this, "PersonType" );
			bProject = new BProjectOption( this, "PersonBProject" );
			allBProject = new AllBProjectOption( this, "PersonAllBProject" );
			check = new CheckOption( this, "PersonCheck" );
			opForma = new OPFormaOption( this, "PersonOPForma" );
			themes = new ThemesOption( this, "PersonThemes" );
			users = new UsersOption( this, "PersonUsers" );
			area = new AreaOption( this, "PersonArea" );
			tUnion = new TUnitOption( this, "PersonTUnion" );
			link = new LinkOption( this, "PersonLink" );
			validAt = new ValidAtOption( this, "PersonValidAt" );
		}


		public override void RenderCmdText()
		{
			w.Write( "sp_Лица_Поиск " );
			int i = 0;

			if( searchText.Enabled ) w.Write( "{0} @Search='{1}'", i++ > 0 ? "," : "", FOptText.SqlEscape( searchText.Text ) );
			if( whereSearch.Enabled ) w.Write( "{0} @PersonWhereSearch={1}", i++ > 0 ? "," : "", whereSearch._Value );
			if( advSearch.Enabled ) w.Write( "{0} @PersonAdvSearch={1}", i++ > 0 ? "," : "", advSearch._Value );

			if( howSearch.Enabled ) w.Write( "{0} @PersonHowSearch={1}", i++ > 0 ? "," : "", howSearch._Value );
			if( type.Enabled ) w.Write( "{0} @PersonType={1}", i++ > 0 ? "," : "", type._Value );
			if( bProject.Enabled ) w.Write( "{0} @PersonBProject={1}", i++ > 0 ? "," : "", bProject._Value );
			if( bProject.Enabled ) w.Write( "{0} @PersonSubBProject={1}", i++ > 0 ? "," : "", bProject.SubBProjects ? "1" : "0" );
			if( allBProject.Enabled ) w.Write( "{0} @PersonAllBProject={1}", i++ > 0 ? "," : "", allBProject.Inverse ? "0" : "1" );
			if( check.Enabled ) w.Write( "{0} @PersonCheck={1}", i++ > 0 ? "," : "", check._Value );
			if( opForma.Enabled ) w.Write( "{0} @PersonOPForma={1}", i++ > 0 ? "," : "", opForma._Value );
			if( themes.Enabled ) w.Write( "{0} @PersonThemes={1}", i++ > 0 ? "," : "", themes._Value );
			if( themes.Enabled ) w.Write( "{0} @PersonSubThemes={1}", i++ > 0 ? "," : "", themes.SubThemes ? "1" : "0" );
			if( users.Enabled ) w.Write( "{0} @PersonUsers={1}", i++ > 0 ? "," : "", users._Value );
			if( area.Enabled ) w.Write( "{0} @PersonArea={1}", i++ > 0 ? "," : "", area._Value );
			if( tUnion.Enabled ) w.Write( "{0} @PersonTUnion={1}", i++ > 0 ? "," : "", tUnion.Inverse ? "0" : "1" );
			if( link.Enabled ) w.Write( "{0} @PersonLink={1}", i++ > 0 ? "," : "", link._Value );
			if( link.Enabled && link.Type != PersonLinkTypes.Undefined )
				w.Write( "{0} @PersonLinkType={1}", i++ > 0 ? "," : "", (int) link.Type );
			if( link.Enabled && link.ValidAt != DateTime.MinValue )
				w.Write( "{0} @PersonLinkValidAt='{1}'", i++ > 0 ? "," : "", link._ValidAt );
			if( link.Enabled && link.Sign != PersonSignRights.No )
				w.Write( "{0} @PersonSignType={1}", i++ > 0 ? "," : "", (int) link.Sign );

			if( validAt.Enabled ) w.Write( "{0} @PersonValidAt='{1}'", i++ > 0 ? "," : "", validAt._Value );
			if( maxRecords > 0 ) w.Write( "{0} @PersonSelectTop={1}", i++ > 0 ? "," : "", maxRecords );
		}


		public override void SaveToUrl( ref string url )
		{
			if( whereSearch.Enabled ) SaveParameter( ref url, "PersonWhereSearch", whereSearch._Value, whereSearch.Fixed );
			if( advSearch.Enabled ) SaveParameter( ref url, "PersonAdvSearch", advSearch._Value, advSearch.Fixed );

			if( howSearch.Enabled ) SaveParameter( ref url, "PersonHowSearch", howSearch._Value, howSearch.Fixed );

			if( type.Enabled ) SaveParameter( ref url, "PersonType", type._Value, type.Fixed );
			if( bProject.Enabled ) SaveParameter( ref url, "PersonBProject", bProject._Value, bProject.Fixed );
			if( bProject.Enabled ) SaveParameter( ref url, "PersonSubBProject", bProject.SubBProjects ? "1" : "0", bProject.Fixed );
			if( allBProject.Enabled ) SaveParameter( ref url, "PersonAllBProject", allBProject.Inverse ? "0" : "1", allBProject.Fixed );
			if( check.Enabled ) SaveParameter( ref url, "PersonCheck", check._Value, check.Fixed );
			if( opForma.Enabled ) SaveParameter( ref url, "PersonOPForma", opForma._Value, opForma.Fixed );
			if( themes.Enabled ) SaveParameter( ref url, "PersonThemes", themes._Value, themes.Fixed );
			if( themes.Enabled ) SaveParameter( ref url, "PersonSubThemes", themes.SubThemes ? "1" : "0", themes.Fixed );
			if( users.Enabled ) SaveParameter( ref url, "PersonUsers", users._Value, users.Fixed );
			if( area.Enabled ) SaveParameter( ref url, "PersonArea", area._Value, area.Fixed );
			if( tUnion.Enabled ) SaveParameter( ref url, "PersonTUnion", tUnion.Inverse ? "0" : "1", tUnion.Fixed );
			if( link.Enabled ) SaveParameter( ref url, "PersonLink", link._Value, link.Fixed );
			if( link.Enabled && link.Type != PersonLinkTypes.Undefined ) SaveParameter( ref url, "PersonLinkType", ( (int) link.Type ).ToString(), link.Fixed );
			if( validAt.Enabled ) SaveParameter( ref url, "PersonValidAt", validAt._Value, validAt.Fixed );
		}


		private void SaveParameter( ref string url, string key, string val, bool fx )
		{
			Match m = Regex.Match( url, "(\\?|&|^)_?" + key + "=([^&]{0,})(&|$)", RegexOptions.IgnoreCase );
			if( m.Success ) url = url.Remove( m.Index + 1, m.Value.Length - ( m.Index + 1 ) );

			if( !Regex.IsMatch( url, "(\\?|&);" ) )
				if( url.IndexOf( '?' ) > 0 ) url += "&";
				else url += "?";

			if( !fx ) url += "_";
			url += key + "=" + val;
		}


		protected override void RenderSqlSelectClause()
		{
		}


		static DsoPersonSP()
		{
			personMapping = new StringDictionary();
			personMapping.Add( "КодЛица", "id" );
			personMapping.Add( "Кличка", "name" );
			personMapping.Add( "ИНН", "inn" );
		}


		public void SetAdvSearch( PersonAdvSeacrh value )
		{
			this.AdvSearch.Value = value;
			this.AdvSearch.Enabled = this.AdvSearch.Fixed = true;
			this.WhereSearch.Value = PersonWhereSearch.Cards;
			this.WhereSearch.Enabled = this.WhereSearch.Fixed = true;
		}


		public override string GetID( DataRow row )
		{
			return row[ "КодЛица" ].ToString();
		}


		public override string GetName( DataRow row )
		{
			return row.IsNull( "Кличка" ) ? "" : (string) row[ "Кличка" ];
		}


		/*
		CREATE PROCEDURE dbo.sp_Лица_Поиск(
		@Search nvarchar(100)		= Null,
		@PersonWhereSearch int		= 1,
		@PersonHowSearch int		= 1,
		@PersonType int				= Null,
		@PersonBProject int			= Null,
		@PersonSubBProject tinyint	= 0,
		@PersonAllBProject tinyint	= Null,
		@PersonCheck int			= Null,
		@PersonOPForma int			= Null,
		@PersonThemes varchar(50)	= Null,
		@PersonUsers varchar(50)	= Null,
		@PersonSubThemes tinyint	= 0,
		@PersonArea int				= Null,
		@PersonTUnion tinyint		= Null,
		@PersonLink int				= Null,
		@PersonLinkType int			= Null,
		@PersonValidAt datetime		= Null )
		*/
	}

}