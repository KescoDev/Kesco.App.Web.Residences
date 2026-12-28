using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Resources
{
	public class ResourceSlanci : Kesco.Lib.Web.Entities.Entity
	{
		public static readonly int ID_SHIFT = 1000000;

		#region Свойтва объекта

		protected static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}

		public string _IdKesco
		{
			get { return GetProp( "idKesco" ); }
			set { SetProp( "idKesco", value.Trim() ); }
		}

		public string _Name
		{
			get { return GetProp( "name" ); }
			set { SetProp( "name", value.Trim() ); }
		}

		public string _NameRusLat
		{
			get { return GetProp( "nameRusLat" ); }
			set { SetProp( "nameRusLat", value.Trim() ); }
		}

		public string _Unit
		{
			get { return GetProp( "unit" ); }
			set { SetProp( "unit", value ); }
		}

		public string _UnitName
		{
			get { return GetProp( "unitName" ); }
			set { SetProp( "unitName", value ); }
		}

		public string _UnitKesco
		{
			get { return GetProp( "unitKesco" ); }
			set { SetProp( "unitKesco", value ); }
		}

		public string _Group
		{
			get { return GetProp( "group" ); }
			set { SetProp( "group", value ); }
		}

		public string _GroupName
		{
			get { return GetProp( "groupName" ); }
			set { SetProp( "groupName", value ); }
		}

		public string _GroupKesco
		{
			get { return GetProp( "groupKesco" ); }
			set { SetProp( "groupKesco", value ); }
		}

		public string _BuxAccount
		{
			get { return GetProp( "buxAccount" ); }
			set { SetProp( "buxAccount", value ); }
		}

		public string _NameLen
		{
			get { return GetProp( "nameLen" ); }
			set { SetProp( "nameLen", value ); }
		}

		#endregion

		public ResourceSlanci Parent
		{
			get { return _Group.Length == 0 ? null : new ResourceSlanci( _Group ); }
		}


		/// <summary>
		/// Идентификатор, используемый для 
		/// </summary>
		private string _IdSlanci
		{
			get
			{
				if( Math.Abs(ID) > ID_SHIFT )
					return ((Math.Abs(ID) - ID_SHIFT) * (-1)).ToString();
				else
					return _ID;
			}
		}

		/// <summary>
		/// Переопределение признака новой сущности, т.к. ключ в таблице - отрицательный!
		/// </summary>
		public override bool New
		{
			get { return _ID.Length == 0; }
		}

		public override void Load()
		{
			DataTable dt = new DataTable();
			Env.Resources.Find( "SELECT * FROM РесурсыСланцы (nolock) WHERE КодРесурсаСланцы=" + _IdSlanci, dt );
			if( dt.Rows.Count == 1 ) Populate( dt.Rows[ 0 ], DefaultMapping );
			else props[ "unavailable" ] = "1";
		}


		#region Direct DB affecting

		public string InsertSlanciResource( string unit, string accuracy, string specNDS, string parentId )
		{
			SqlConnection conn = new SqlConnection( Env.Resources.ConnectionString );

			string newId = "", oldId = _IdSlanci;

			#region 0. Рекурсивный перенос родителей

			if( Parent != null && Parent._IdKesco.Length == 0 )
			{
				string parentUnit = Parent._UnitKesco.Length > 0 ? Parent._UnitKesco : unit;
				parentId = Parent.InsertSlanciResource( parentUnit, accuracy, specNDS, parentId );
			}

			#endregion

			#region 1. Импорт ресурсов Сланцев в справочник Кеско перед сохранением позиции

			conn.Open();

			SqlCommand cmd = new SqlCommand( @"
INSERT INTO Справочники..vwРесурсыТекущегоСотрудника_Редактирование( РесурсРус, РесурсЛат, РесурсRL, КодЕдиницыИзмерения, Точность, СпецНДС, Parent)
VALUES( @РесурсРус, @РесурсЛат, @РесурсRL, @КодЕдиницыИзмерения, @Точность, @СпецНДС, @Parent)
SELECT IDENT_CURRENT('Ресурсы')", conn );
			try
			{
				cmd.Parameters.Add( "@РесурсРус", _Name );
				cmd.Parameters.Add( "@РесурсЛат", "" );
				cmd.Parameters.Add( "@РесурсRL", _NameRusLat );
				cmd.Parameters.Add( "@КодЕдиницыИзмерения", int.Parse( unit ) );
				cmd.Parameters.Add( "@Точность", Int16.Parse( accuracy ) );
				if(specNDS.Length > 0 )
					cmd.Parameters.Add( "@СпецНДС", Int16.Parse( specNDS ) );
				else
					cmd.Parameters.Add( "@СпецНДС", DBNull.Value );
				cmd.Parameters.Add( "@Parent", int.Parse( parentId ) );

				newId = cmd.ExecuteScalar().ToString();
			}
			finally
			{
				conn.Close();
			}

			#endregion

			#region 2. обновление данных в справочнике ресурсов Сланцев

			conn.Open();

			cmd = new SqlCommand( @"
UPDATE Справочники..РесурсыСланцы
SET КодРесурсаКеско = @КодРесурсаКеско, КодГруппыКеско = @КодГруппыКеско
WHERE КодРесурсаСланцы = @КодРесурсаСланцы

UPDATE Справочники..РесурсыСланцы
SET КодГруппыКеско = @КодГруппыКеско
WHERE КодГруппыСланцы IN ( SELECT КодГруппыСланцы FROM Справочники..РесурсыСланцы WHERE КодРесурсаСланцы = @КодРесурсаСланцы )
", conn );
			cmd.Parameters.Add( "@КодРесурсаКеско", int.Parse( newId ) );
			cmd.Parameters.Add( "@КодГруппыКеско", int.Parse( parentId ) );
			cmd.Parameters.Add( "@КодРесурсаСланцы", int.Parse( oldId ) );
			try
			{
				cmd.ExecuteNonQuery();

				// удаление объекта из контекста для загрузки обновленных свойств при следующем обращении
				Hashtable contextDict = GetContextDict();
				contextDict.Remove(prefix + oldId);
			}
			finally
			{
				conn.Close();
			}

			#endregion

			return newId;
		}

		#endregion


		static ResourceSlanci()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add( "КодРесурсаСланцы", "id" );
			defaultMapping.Add( "КодРесурсаКеско", "idKesco" );
			defaultMapping.Add( "РесурсСланцы", "name" );
			defaultMapping.Add( "РесурсСланцыRL", "nameRusLat" );
			defaultMapping.Add( "КодЕдИзмСланцы", "unit" );
			defaultMapping.Add( "ЕдИзмСланцы", "unitName" );
			defaultMapping.Add( "КодЕдИзмКеско", "unitKesco" );
			defaultMapping.Add( "КодГруппыСланцы", "group" );
			defaultMapping.Add( "ГруппаСланцы", "groupName" );
			defaultMapping.Add( "КодГруппыКеско", "groupKesco" );
			defaultMapping.Add( "БухСчетСланцы", "buxAccount" );
			defaultMapping.Add( "LENРесурсСланцы", "nameLen" );
		}


		public ResourceSlanci( string id ) : base( id, "ResourceSlanci", Env.Resources )
		{
			ContextLiver = true;
		}


	}
}