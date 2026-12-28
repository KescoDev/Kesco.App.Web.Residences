using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Transactions;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Processing
{
	/// <summary>
	/// Процессинг много - ко многим
	/// </summary>
	public class MultiPrc : Base
	{
		/// <summary>
		/// Матрица для процессинга много - ко многим
		/// </summary>
		public class MultiM
		{
			#region описание словарей / коллекций

			/// <summary>
			/// Информация по паре сырье-продукт (коэффициенты, Id полуфабриката, его количество)
			/// </summary>
			public class MaterialProductInfo
			{
				/// <summary>
				/// Id сырья
				/// </summary>
				public int materialId;
				/// <summary>
				/// Id продукта
				/// </summary>
				public int productId;
				/// <summary>
				/// плановый выход продукта
				/// </summary>
				public decimal planFactor
				{
					get { return ( productPlan != 0 ? materialPlan / productPlan : 0 ); }
				}
				/// <summary>
				/// плановый выход продукта из сырья
				/// </summary>
				public decimal materialPlan;
				/// <summary>
				/// плановый выход продукта из сырья
				/// </summary>
				public decimal productPlan;
				/// <summary>
				/// расчетный выход продукта из сырья
				/// </summary>
				public decimal realFactor;
				/// <summary>
				/// Id полуфабриката
				/// </summary>
				public int pfId;
				/// <summary>
				/// количество полуфабриката
				/// </summary>
				public decimal pf;


				public MaterialProductInfo( int material, int product )
				{
					materialId = material;
					productId = product;
					materialPlan = 0;
					productPlan = 1;
					realFactor = 0;
					pfId = 0;
					pf = 0;
				}
			}


			/// <summary>
			/// Словарь со следующими типами: key - int, value - decimal
			/// </summary>
			public class IntDecimalDictionary : DictionaryBase
			{
				public decimal this[ int key ]
				{
					get { return( (decimal) Dictionary[ key ] ); }
					set { Dictionary[ key ] = value; }
				}

				public ICollection Keys
				{
					get { return( Dictionary.Keys ); }
				}

				public ICollection Values
				{
					get { return( Dictionary.Values ); }
				}

				public void Add( int key, decimal value )
				{
					Dictionary.Add( key, value );
				}

				public bool Contains( int key )
				{
					return( Dictionary.Contains( key ) );
				}

				public void Remove( int key )
				{
					Dictionary.Remove( key );
				}

				protected override void OnInsert( Object key, Object value )
				{
					CheckTypes( key, value );
				}

				protected override void OnRemove( Object key, Object value )
				{
					if( key.GetType() != System.Type.GetType( "System.Int32" ) )
						throw new ArgumentException( "key must be of type int.", "key" );
				}

				protected override void OnSet( Object key, Object oldValue, Object newValue )
				{
					CheckTypes( key, newValue );
				}

				protected override void OnValidate( Object key, Object value )
				{
					CheckTypes( key, value );
				}

				private void CheckTypes( Object key, Object value )
				{
					if( key.GetType() != System.Type.GetType( "System.Int32" ) )
						throw new ArgumentException( "key must be of type int.", "key" );

					if( value.GetType() != System.Type.GetType( "System.Decimal" ) )
						throw new ArgumentException( "value must be of type decimal.", "value" );
				}
			}


			/// <summary>
			/// Словарь со следующими типами: key - int, value - структура с информацией
			/// </summary>
			public class IntClassDictionary : DictionaryBase
			{
				public MaterialProductInfo this[ int key ]
				{
					get { return( (MaterialProductInfo) Dictionary[ key ] ); }
					set { Dictionary[ key ] = value; }
				}

				public ICollection Keys
				{
					get { return( Dictionary.Keys ); }
				}

				public ICollection Values
				{
					get { return( Dictionary.Values ); }
				}

				public void Add( int key, MaterialProductInfo value )
				{
					Dictionary.Add( key, value );
				}

				public bool Contains( int key )
				{
					return( Dictionary.Contains( key ) );
				}

				public void Remove( int key )
				{
					Dictionary.Remove( key );
				}

				protected override void OnInsert( Object key, Object value )
				{
					CheckTypes( key, value );
				}

				protected override void OnRemove( Object key, Object value )
				{
					if( key.GetType() != System.Type.GetType( "System.Int32" ) )
						throw new ArgumentException( "key must be of type int.", "key" );
				}

				protected override void OnSet( Object key, Object oldValue, Object newValue )
				{
					CheckTypes( key, newValue );
				}

				protected override void OnValidate( Object key, Object value )
				{
					CheckTypes( key, value );
				}

				private void CheckTypes( Object key, Object value )
				{
					if( key.GetType() != System.Type.GetType( "System.Int32" ) )
						throw new ArgumentException( "key must be of type int.", "key" );

					if( value.GetType() != System.Type.GetType( "Kesco.Business.V2.Docs.Processing.MultiPrc+MultiM+MaterialProductInfo" ) )
						throw new ArgumentException( "value must be of type MaterialProductInfo.", "value" );
				}
			}


			/// <summary>
			/// Словарь со следующими типами: key - int, value - StuffInfo
			/// </summary>
			public class IntArrayDictionary : DictionaryBase
			{

				public StuffInfo this[ int key ]
				{
					get { return( (StuffInfo) Dictionary[ key ] ); }
					set { Dictionary[ key ] = value; }
				}

				public ICollection Keys
				{
					get { return( Dictionary.Keys ); }
				}

				public ICollection Values
				{
					get { return( Dictionary.Values ); }
				}

				public void Add( int key, StuffInfo value )
				{
					Dictionary.Add( key, value );
				}

				public bool Contains( int key )
				{
					return( Dictionary.Contains( key ) );
				}

				public void Remove( int key )
				{
					Dictionary.Remove( key );
				}

				protected override void OnInsert( Object key, Object value )
				{
					CheckTypes( key, value );
				}

				protected override void OnRemove( Object key, Object value )
				{
					if( key.GetType() != System.Type.GetType( "System.Int32" ) )
						throw new ArgumentException( "key must be of type int.", "key" );
				}

				protected override void OnSet( Object key, Object oldValue, Object newValue )
				{
					CheckTypes( key, newValue );
				}

				protected override void OnValidate( Object key, Object value )
				{
					CheckTypes( key, value );
				}

				private void CheckTypes( Object key, Object value )
				{
					if( key.GetType() != System.Type.GetType( "System.Int32" ) )
						throw new ArgumentException( "key must be of type int.", "key" );

					if( value.GetType() != System.Type.GetType( "Kesco.Business.V2.Docs.Processing.MultiPrc+MultiM+StuffInfo" ) )
						throw new ArgumentException( "value must be of type StuffInfo.", "value" );
				}
			}


			/// <summary>
			/// Информация по сырью, поступающему на вход
			/// </summary>
			public class StuffInfo : IntClassDictionary
			{
				/// <summary>
				/// Количество сырья
				/// </summary>
				public string _StuffAmount;
				/// <summary>
				/// Количество сырья
				/// </summary>
				public decimal StuffAmount
				{
					get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( _StuffAmount, 0 ); }
				}
			}

			#endregion

			/// <summary>
			/// Словарь использования данного сырья по продуктам.
			/// Ключ - Id сырья, значение - словарь коэффициентов использования сырья в продуктах.
			/// </summary>
			public IntArrayDictionary StuffDistribution = new IntArrayDictionary();

			public static decimal Round( decimal d, int decimals )
			{
				return Kesco.Lib.Web.ConvertExtention.Convert.Round( d, decimals );
			}


			/// <summary>
			/// Признак загрузки матрицы продуктов
			/// </summary>
			public bool loading = false;
			private MultiPrc prc;

			private const int MAX_Materials = 30;
			private const int MAX_Products = 30;
			private const int MAX_Sklads = 20;

			/// <summary>
			/// Сырье
			/// </summary>
			private ArrayList materials = new ArrayList();
			/// <summary>
			/// Производимые продукты
			/// </summary>
			private ArrayList products = new ArrayList();
			/// <summary>
			/// Склады по договору
			/// </summary>
			private ArrayList sklads = new ArrayList();

			/// <summary>
			/// массив с фактическим выходом продукта по складам [ продукт, склад ]
			/// </summary>
			private decimal[,] StoreProduct = new decimal [ MAX_Products, MAX_Sklads ];

			/// <summary>
			/// Склад сырья и полуфабрикатов
			/// </summary>
			public int StoreMaterialId = 0;

			/// <summary>
			/// массив с фактическим входом сырья по складам [ сырье ]
			/// </summary>
			private decimal[] StoreMaterial = new decimal[ MAX_Materials ];

			/// <summary>
			/// Сырье
			/// </summary>
			public ArrayList Materials
			{
				get { return materials; }
			}

			/// <summary>
			/// Производимые продукты
			/// </summary>
			public ArrayList Products
			{
				get { return products; }
			}

			/// <summary>
			/// Склады по договору
			/// </summary>
			public ArrayList Stores
			{
				get { return sklads; }
			}


			/// <summary>
			/// Получение индекса материала
			/// </summary>
			private int GetIndexOfMaterial( int material )
			{
				int i = materials.IndexOf( material );
				if( i < 0 ) i = materials.Add( material );
				if( i >= MAX_Materials ) throw new Exception( "Превышено максимально допустимое число (" + MAX_Materials + ") выходов сырья в процессинге." );
				return i;
			}


			/// <summary>
			/// Получение индекса продукта
			/// </summary>
			private int GetIndexOfProduct( int product )
			{
				int i = products.IndexOf( product );
				if( i < 0 ) i = products.Add( product );
				if( i >= MAX_Products ) throw new Exception( "Превышено максимально допустимое число (" + MAX_Products + ") продуктов выхода в процессинге." );
				return i;
			}


			/// <summary>
			/// Получение индекса склада
			/// </summary>
			private int GetIndexOfSklad( int sklad )
			{
				int i = sklads.IndexOf( sklad );
				if( i < 0 ) i = sklads.Add( sklad );
				if( i >= MAX_Sklads ) throw new Exception( "Превышено максимально допустимое число (" + MAX_Sklads + ") складов выхода в переработке." );
				return i;
			}


			/// <summary>
			/// добавление сырья в матрицу сырья-продуктов
			/// </summary>
			/// <param name="materialId">идентификатор сырья</param>
			/// <param name="index">индекс, на который будем добавлять сырье. -1 означает добавление в конец</param>
			public void AddMaterial( int materialId, int index )
			{
				if( index == -1 )
					materials.Add( materialId );
				else
				{
					materials.Insert( index, materialId );

					for( int i = materials.Count - 1; i > index; i-- )
						StoreMaterial[ i ] = StoreMaterial[ i - 1 ];

					StoreMaterial[ index ] = 0;
				}

				if( !StuffDistribution.Contains( materialId ) )
					StuffDistribution.Add( materialId, new StuffInfo() );

				foreach( int product in Products )
					if( !StuffDistribution[ materialId ].Contains( product ) )
					{
						MaterialProductInfo mpInfo = new MaterialProductInfo( materialId, product );
						StuffDistribution[ materialId ].Add( product, mpInfo );
					}

				// проставление плановых коэффициетнов
				if( Products.Count > 0 )
					foreach( int productId in Products )
					{
						// для полуфабрикатов проставляем коэффициенты по чистому сырью
						if( prc.IsPF( materialId.ToString() ) )
						{
							// для полуфабрикатов, не относящихся к продукту, коэффициенты не сохраняем
							if( prc.ResourcePF[ materialId.ToString() ].EndsWith( "_" + productId ) )
							{
								string pureMaterial = prc.ResourcePF[ materialId.ToString() ].Split( '_' )[0];
								if( prc.ProductsByPlan.ContainsKey( pureMaterial + "_" + productId ) )
								{
									string[] arPlans = prc.ProductsByPlan[ pureMaterial + "_" + productId ].Split( '_' );
									StuffDistribution[ materialId ][ productId ].materialPlan = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( arPlans[ 0 ] );
									StuffDistribution[ materialId ][ productId ].productPlan = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( arPlans[ 1 ] );
									// для полуфабрикатов коэффициенты всегда равны плановому
									StuffDistribution[ materialId ][ productId ].realFactor = StuffDistribution[ materialId ][ productId ].planFactor;
								}
							}
						}
						// Для обычного чистого сырья
						else if( prc.ProductsByPlan.ContainsKey( materialId + "_" + productId ) )
						{
							string[] arTmp = prc.ProductsByPlan[ materialId + "_" + productId ].Split( '_' );
							StuffDistribution[ materialId ][ productId ].materialPlan = System.Convert.ToDecimal( arTmp[ 0 ] );
							StuffDistribution[ materialId ][ productId ].productPlan = System.Convert.ToDecimal( arTmp[ 1 ] );
						}

						// Проставление Id полуфабриката в матрице, если добавленное сырье образует п/ф
						if( prc.ResourcePF.ContainsValue( materialId + "_" + productId ) )
							foreach( string pfId in prc.ResourcePF.Keys )
								if( prc.ResourcePF[ pfId ] == materialId + "_" + productId )
								{
									StuffDistribution[ materialId ][ productId ].pfId = int.Parse( pfId );
									break;
								}
					}
			}


			/// <summary>
			/// добавление продукта в матрицу сырья-продуктов
			/// </summary>
			/// <param name="productId">идентификатор продукта</param>
			public void AddProduct( int productId )
			{
				products.Add( productId );

				foreach( int material in Materials )
				{
					if( !StuffDistribution.Contains( material ) )
						StuffDistribution.Add( material, new StuffInfo() );

					if( !StuffDistribution[ material ].Contains( productId ) )
					{
						MaterialProductInfo mpInfo = new MaterialProductInfo( material, productId );
						StuffDistribution[ material ].Add( productId, mpInfo );
					}
				}

				// проставление плановых коэффициетнов
				if( Materials.Count > 0 )
					foreach( int materialId in Materials )
					{
						// для полуфабрикатов проставляем коэффициенты по чистому сырью
						if( prc.IsPF( materialId.ToString() ) )
						{
							// для полуфабрикатов, не относящихся к продукту, коэффициенты не сохраняем
							if( prc.ResourcePF[ materialId.ToString() ].EndsWith( "_" + productId ) )
							{
								string pureMaterial = prc.ResourcePF[ materialId.ToString() ].Split( '_' )[0];
								if( prc.ProductsByPlan.ContainsKey( pureMaterial + "_" + productId ) )
								{
									string[] arPlans = prc.ProductsByPlan[ pureMaterial + "_" + productId ].Split( '_' );
									StuffDistribution[ materialId ][ productId ].materialPlan = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( arPlans[ 0 ] );
									StuffDistribution[ materialId ][ productId ].productPlan = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( arPlans[ 1 ] );
									// для полуфабрикатов коэффициенты всегда равны плановому
									StuffDistribution[ materialId ][ productId ].realFactor = StuffDistribution[ materialId ][ productId ].planFactor;
								}
							}
						}
						// Для обычного чистого сырья
						else if( prc.ProductsByPlan.ContainsKey( materialId + "_" + productId ) )
						{
							string[] arTmp = prc.ProductsByPlan[ materialId + "_" + productId ].Split( '_' );
							StuffDistribution[ materialId ][ productId ].materialPlan = System.Convert.ToDecimal( arTmp[ 0 ] );
							StuffDistribution[ materialId ][ productId ].productPlan = System.Convert.ToDecimal( arTmp[ 1 ] );
						}

						// Проставление Id полуфабриката в матрице, если добавленное сырье образует п/ф
						if( prc.ResourcePF.ContainsValue( materialId + "_" + productId ) )
							foreach( string pfId in prc.ResourcePF.Keys )
								if( prc.ResourcePF[ pfId ] == materialId + "_" + productId )
								{
									StuffDistribution[ materialId ][ productId ].pfId = int.Parse( pfId );
									break;
								}
					}
			}


			/// <summary>
			/// Задание коэффициентов использования сырья в продукте
			/// </summary>
			/// <param name="stuff">Id сырья</param>
			/// <param name="product">Id продукта</param>
			/// <param name="real">расчетный коэффициент</param>
			/// <param name="materialPlan">плановый коэффициент (доля сырья)</param>
			/// <param name="productPlan">плановый коэффициент (доля продукта)</param>
			public void SetPP( int stuff, int product, decimal real, decimal materialPlan, decimal productPlan )
			{
				SetPP( stuff, product, real );
				SetPPP( stuff, product, materialPlan, productPlan );
			}


			/// <summary>
			/// Задание расчетного коэффициента использования сырья в продукте
			/// </summary>
			/// <param name="stuff">Id сырья</param>
			/// <param name="product">Id продукта</param>
			/// <param name="real">расчетный коэффициент</param>
			public void SetPP( int stuff, int product, decimal real )
			{
				// добавление коэффициента в словари
				StuffInfo productDict;
				if( StuffDistribution.Contains( stuff ) )
					productDict = StuffDistribution[ stuff ];
				else
				{
					productDict = new StuffInfo();
					// создание коэффициентов по сырью для всех продуктов
					foreach( int p in Products )
					{
						MaterialProductInfo mpInfo = new MaterialProductInfo( stuff, product );
						productDict.Add( p, mpInfo );
					}

					StuffDistribution.Add( stuff, productDict );
				}

				if( !productDict.Contains( product ) )
					productDict.Add( product, new MaterialProductInfo( stuff, product ) );

				StuffDistribution[ stuff ][ product ].realFactor = real;
			}


			/// <summary>
			/// Задание планового коэффициента использования сырья в продукте
			/// </summary>
			/// <param name="stuff">Id сырья</param>
			/// <param name="product">Id продукта</param>
			/// <param name="materialPlan">плановый коэффициент (доля сырья)</param>
			/// <param name="productPlan">плановый коэффициент (доля продукта)</param>
			public void SetPPP( int stuff, int product, decimal materialPlan, decimal productPlan )
			{
				StuffDistribution[ stuff ][ product ].materialPlan = materialPlan;
				StuffDistribution[ stuff ][ product ].productPlan = productPlan;
			}


			/// <summary>
			/// Получение расходного коэффициента сырья в продукте
			/// </summary>
			/// <param name="stuff">сырье</param>
			/// <param name="product">продукт</param>
			/// <returns>коэффициент</returns>
			public decimal GetPPP( int stuff, int product )
			{
				return StuffDistribution[ stuff ][ product ].planFactor;
			}


			/// <summary>
			/// Получение расходного коэффициента сырья в продукте
			/// </summary>
			/// <param name="stuff">сырье</param>
			/// <param name="product">продукт</param>
			/// <returns>коэффициент</returns>
			public decimal GetPP( int stuff, int product )
			{
				return StuffDistribution[ stuff ][ product ].realFactor;
			}


			/// <summary>
			/// планируемое содержание сырья в продукте
			/// </summary>
			/// <param name="stuff">сырье</param>
			/// <param name="product">продукт</param>
			/// <returns>выход продукта по сырью</returns>
			public decimal GetPA( int stuff, int product )
			{
				if( GetPP( stuff, product ) == 0 )
					return 0;
				else
					return Round( StuffDistribution[ stuff ].StuffAmount / GetPP( stuff, product ), 3 );
			}


			/// <summary>
			/// Планируемый общий выход продукта
			/// </summary>
			/// <param name="product">продукт</param>
			/// <returns>общий выход продукта</returns>
			public decimal GetPA( int product )
			{
				decimal total = 0;
				foreach( int stuff in StuffDistribution.Keys )
					total += GetPA( stuff, product );

				return Round( total, 3 );
			}


			/// <summary>
			/// Задание фактического выхода продукта на складе
			/// </summary>
			/// <param name="material">сырье</param>
			/// <param name="sklad">склад</param>
			/// <returns>количество сырья</returns>
			public void SetStoreMaterial( int material, int sklad, decimal fact )
			{
				StoreMaterialId = sklad;
				StoreMaterial[ GetIndexOfMaterial( material ) ] = fact;
			}


			/// <summary>
			/// Задание фактического выхода продукта на складе
			/// </summary>
			/// <param name="product">продукт</param>
			/// <param name="sklad">склад</param>
			/// <returns>количество продукта</returns>
			public void SetStoreProduct( int product, int sklad, decimal fact )
			{
				StoreProduct[ GetIndexOfProduct( product ), GetIndexOfSklad( sklad ) ] = fact;
			}


			/// <summary>
			/// Фактический вход сырья на склад
			/// </summary>
			/// <param name="material">сырье</param>
			/// <returns>количество сырья</returns>
			public decimal GetStoreMaterial( int material )
			{
				return StoreMaterial[ GetIndexOfMaterial( material ) ];
			}


			/// <summary>
			/// Фактический выход продукта на склад
			/// </summary>
			/// <param name="product">продукт</param>
			/// <param name="sklad">склад</param>
			/// <returns>количество продукта</returns>
			public decimal GetStoreProduct( int product, int sklad )
			{
				return StoreProduct[ GetIndexOfProduct( product ), GetIndexOfSklad( sklad ) ];
			}


			/// <summary>
			/// Количество использованного в производстве сырья (направлено - п/ф)
			/// </summary>
			/// <param name="material">сырье</param>
			/// <returns>количество сырья</returns>
			public decimal GetMaterialSumm( int material )
			{
				return GetStoreMaterial( material ) - GetMaterialPFSumm( material );
			}


			public decimal GetProductSumm( int product )
			{
				decimal d = 0;
				foreach( int sklad in sklads )
					d += GetStoreProduct( product, sklad );
				return d;
			}


			/// <summary>
			/// подсчет суммарных полуфабрикатов в пересчете на сырье
			/// </summary>
			/// <param name="material">Id сырья</param>
			public decimal GetMaterialPFSumm( int material )
			{
				decimal d = 0;
				if( StuffDistribution.Contains( material ) )
					foreach( int product in products )
						if( StuffDistribution[ material ].Contains( product ) )
							d += StuffDistribution[ material ][ product ].pf;
				return d;
			}


			/// <summary>
			/// Перерасчет коэффициентов на основании заполненной информации
			/// </summary>
			/// <param name="material">Id сырья</param>
			public void RecalcMatrixByMaterial( int material )
			{
				// временный словарь для обновления исходного - не позволяет в итераторе менять его самого
				StringDictionary tmp = new StringDictionary();

				foreach( int product in StuffDistribution[ material ].Keys )
				{
					decimal totalP = GetProductSumm( product );

					if( prc.IsPF( material.ToString() ) )
					{
						// для полуфабрикатов коэффициенты всегда равны плановому
						string k = "";
						string pureMaterial = prc.ResourcePF[ material.ToString() ].Split( '_' )[0];
						if( prc.ProductsByPlan.ContainsKey( pureMaterial + "_" + product ) )
							k = prc.ProductsByPlan[ pureMaterial + "_" + product ];

						tmp.Add( material + "_" + product, k + "|" + k );

						// пересчет коэффициентов чистого сырья, относящегося к измененному полуфабрикату
						if( k != "" && StuffDistribution.Contains( int.Parse( pureMaterial ) ) )
						{
							string[] arPlans = k.Split( '_' );
							decimal plan = System.Convert.ToDecimal( arPlans[ 0 ] )/System.Convert.ToDecimal( arPlans[ 1 ] );
							decimal pureK = GetMaterialSumm( int.Parse( pureMaterial ) ) / ( totalP - GetMaterialSumm( material ) / plan );
							tmp.Add( pureMaterial + "_" + product, "|" + pureK + "_1" );
						}
					}
					else
					{
						decimal usedM = GetMaterialSumm( material );
						if( totalP == 0 ) continue;

						decimal pfProduct = 0;		// количество продукта, полученного из полуфабрикатов

						// для чистого сырья - считаем с учетом возможного полуфабриката, относящегося к данному сырью
						foreach( int stuff in StuffDistribution.Keys )
							if( material != stuff
								&& prc.IsPF( stuff.ToString() )
								&& prc.ResourcePF[ stuff.ToString() ] == ( material + "_" + product )
								&& prc.ProductsByPlan.ContainsKey( material + "_" + product ) )
							{
								string[] arPlans = prc.ProductsByPlan[ material + "_" + product ].Split( '_' );
								decimal k = System.Convert.ToDecimal( arPlans[0] ) / System.Convert.ToDecimal( arPlans[1] );
								if( k != 0 )
									pfProduct += GetStoreMaterial( stuff ) / k;
							}

						tmp.Add( material + "_" + product.ToString(), "|" + ( usedM /(totalP - pfProduct ) ) + "_1" );
					}
				}

				foreach( string p in tmp.Keys )
				{
					string[] arId = p.Split( '_' );
					string[] arK = tmp[ p ].Split( '|' );
					if( arK[ 0 ] != "" )
					{
						string[] arKplan = arK[ 0 ].Split( '_' );
						StuffDistribution[ int.Parse( arId[ 0 ] ) ][ int.Parse( arId[ 1 ] ) ].materialPlan = System.Convert.ToDecimal( arKplan[0] );
						StuffDistribution[ int.Parse( arId[ 0 ] ) ][ int.Parse( arId[ 1 ] ) ].productPlan = System.Convert.ToDecimal( arKplan[1] );
					}

					if( arK[ 1 ] != "" )
					{
						string[] arKreal = arK[ 1 ].Split( '_' );
						if( StuffDistribution.Contains( int.Parse( arId[ 0 ] ) ) && StuffDistribution[ int.Parse( arId[ 0 ] ) ].Contains( int.Parse( arId[ 1 ] ) ) )
							StuffDistribution[ int.Parse( arId[ 0 ] ) ][ int.Parse( arId[ 1 ] ) ].realFactor =
								System.Convert.ToDecimal( arKreal[0] )/ System.Convert.ToDecimal( arKreal[ 1 ] );
					}
				}
			}


			/// <summary>
			/// Перерасчет коэффициентов на основании заполненной информации
			/// </summary>
			/// <param name="product">Id продукта</param>
			public void RecalcMatrixByProduct( int product )
			{
				foreach( int stuff in StuffDistribution.Keys )
					if( prc.IsPF( stuff.ToString() ) )
					{
						// для полуфабрикатов, не относящихся к продукту, коэффициенты не сохраняем
						if( prc.IsPF( stuff.ToString() ) && !prc.ResourcePF[ stuff.ToString() ].EndsWith( "_" + product ) )
							continue;

						// для полуфабрикатов коэффициенты всегда равны плановому
						string pureMaterial = prc.ResourcePF[ stuff.ToString() ].Split( '_' )[0];
						if( prc.ProductsByPlan.ContainsKey( pureMaterial + "_" + product ) )
						{
							string[] arPlans = prc.ProductsByPlan[ pureMaterial + "_" + product ].Split( '_' );
							StuffDistribution[ stuff ][ product ].materialPlan = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( arPlans[ 0 ] );
							StuffDistribution[ stuff ][ product ].productPlan = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal( arPlans[ 1 ] );
							StuffDistribution[ stuff ][ product ].realFactor = StuffDistribution[ stuff ][ product ].planFactor;
						}
					}
					else
					{
						decimal totalP = GetProductSumm( product );
						if( totalP == 0 ) return;

						decimal usedM = GetMaterialSumm( stuff );
						decimal pfProduct = 0;		// количество продукта, полученного из полуфабрикатов

						// для чистого сырья - считаем с учетом возможного полуфабриката, относящегося к данному сырью
						foreach( int material in StuffDistribution.Keys )
							if( material != stuff
								&& prc.IsPF( material.ToString() )
								&& prc.ResourcePF[ material.ToString() ] == ( stuff + "_" + product )
								&& prc.ProductsByPlan.ContainsKey( stuff + "_" + product ) )
							{
								string[] arPlans = prc.ProductsByPlan[ stuff + "_" + product ].Split( '_' );
								decimal k = System.Convert.ToDecimal( arPlans[0] ) / System.Convert.ToDecimal( arPlans[1] );
								if( k != 0 )
									pfProduct += GetStoreMaterial( material ) / k;
							}

						StuffDistribution[ stuff ][ product ].realFactor = usedM / ( totalP - pfProduct );
					}
			}


			/// <summary>
			/// Удаление продукта из матрицы сырья-продуктов
			/// </summary>
			/// <param name="product">идентификатор продукта</param>
			public void RemoveProduct( int product )
			{
				foreach( int stuffId in StuffDistribution.Keys )
				{
					if( StuffDistribution[ stuffId ].Contains( product ) )
						StuffDistribution[ stuffId ].Remove( product );
				}

				// очистка складов
				int index = products.IndexOf( product );

				for( int s = 0; s < Stores.Count; s++ )
				{
					int count = products.Count;
					for( int i = index; i < count - 1; i++ )
						StoreProduct[ i, s ] = StoreProduct[ i + 1, s ];

					StoreProduct[ products.Count - 1, s ] = 0;	//последняя запись
				}

				products.RemoveAt( index );
			}


			/// <summary>
			/// Удаление сырья из матрицы сырья-продуктов
			/// </summary>
			/// <param name="stuff">идентификатор сырья</param>
			public void RemoveStuff( int stuff )
			{
				if( StuffDistribution.Contains( stuff ) )
					StuffDistribution.Remove( stuff );

				// очистка складов
				int index = materials.IndexOf( stuff );

				for( int i = index; i < materials.Count - 1; i++ )
					StoreMaterial[ i ] = StoreMaterial[ i + 1 ];

				StoreMaterial[ materials.Count - 1 ] = 0;	//последняя запись

				materials.RemoveAt( index );
			}


			/// <summary>
			/// Удаление склада из матрицы
			/// </summary>
			/// <param name="store">идентификатор склада</param>
			public void RemoveStore( int store )
			{
				int storeIndex = GetIndexOfSklad( store );
				int storesCount = Stores.Count;
				Stores.RemoveAt( storeIndex );

				// очищаем выходы продуктов на данный склад
				foreach( int product in products )
				{
					int p = products.IndexOf( product );
					for( int s = storeIndex; s < storesCount - 1; s++ )
						StoreProduct[ p, s ] = StoreProduct[ p, s + 1 ];

					StoreProduct[ p, storesCount - 1 ] = 0;

					RecalcMatrixByProduct( product );
				}
			}


			public string SaveToString()
			{
				System.Text.StringBuilder sb = new System.Text.StringBuilder();
				StringWriter w = new StringWriter( sb );

				foreach( int m in materials ) w.Write( m + "," );
				if( sb.Length > 0 ) sb.Length--;
				w.WriteLine();
				foreach( int p in products ) w.Write( p + "," );
				if( sb.Length > 0 ) sb.Length--;
				w.WriteLine();
				foreach( int s in sklads ) w.Write( s + "," );
				if( sb.Length > 0 ) sb.Length--;
				w.WriteLine();

				w.Write( "{0}+", StoreMaterialId );
				for( int mi = 0; mi < StoreMaterial.GetLength( 0 ); mi++ )
					if( StoreMaterial[ mi ] != 0 )
						w.Write( "{0}:{1},", mi, StoreMaterial[ mi ].ToString().Replace( ',', '.' ) );
				if( sb.Length > 0 ) sb.Length--;
				w.WriteLine();
				for( int pi = 0; pi < StoreProduct.GetLength( 0 ); pi++ )
					for( int si = 0; si < StoreProduct.GetLength( 1 ); si++ )
						if( StoreProduct[ pi, si ] != 0 ) w.Write( "{0}:{1}:{2},", pi, si, StoreProduct[ pi, si ].ToString().Replace( ',', '.' ) );
				if( sb.Length > 0 ) sb.Length--;
				w.WriteLine();

				// матрица коэффициентов использования сырья в продуктах
				foreach( int stuff in StuffDistribution.Keys )
				{
					w.Write( "{0}+{1}:", stuff, StuffDistribution[ stuff ]._StuffAmount );
					IntClassDictionary productDict = StuffDistribution[ stuff ];
					foreach( int product in productDict.Keys )
						w.Write( "{0}={1}={2}={3}={4}={5}+", product, productDict[ product ].realFactor,
							productDict[ product ].materialPlan, productDict[ product ].productPlan,
							productDict[ product ].pfId, productDict[ product ].pf );
					if( sb.Length > 0 ) sb.Length--;

					w.Write( ";", stuff );
				}
				if( sb.Length > 0 ) sb.Length--;
				w.WriteLine();

				return w.ToString();
			}


			public void LoadFromString( string s )
			{
				if( s.Length == 0 )
				{
					prc.LoadMultiM();
					s = prc._Matrix;
				}
				string l;
				string[] arr;
				StringReader r = new StringReader( s );

				l = r.ReadLine();
				materials.Clear();
				foreach( string k in l.Split( ',' ) )
					if( k.Length > 0 )
						materials.Add( int.Parse( k ) );

				l = r.ReadLine();
				products.Clear();
				foreach( string k in l.Split( ',' ) )
					if( k.Length > 0 )
						products.Add( int.Parse( k ) );

				l = r.ReadLine();
				sklads.Clear();
				foreach( string k in l.Split( ',' ) )
					if( k.Length > 0 )
						sklads.Add( int.Parse( k ) );

				l = r.ReadLine();
				string[] ar = l.Split( '+' );
				if( ar[ 0 ] != "" )
					StoreMaterialId = int.Parse( ar[ 0 ] );
				if( ar.Length > 1 )
					foreach( string k in ar[ 1 ].Split( ',' ) )
						if( k.Length > 0 )
						{
							arr = k.Split( ':' );
							StoreMaterial[ int.Parse( arr[ 0 ] ) ] = decimal.Parse( arr[ 1 ].Replace( '.', ',' ) );
						}

				l = r.ReadLine();
				foreach( string k in l.Split( ',' ) )
					if( k.Length > 0 )
					{
						arr = k.Split( ':' );
						StoreProduct[ int.Parse( arr[ 0 ] ), int.Parse( arr[ 1 ] ) ] = decimal.Parse( arr[ 2 ].Replace( '.', ',' ) );
					}

				// матрица коэффициентов использования сырья в продуктах
				l = r.ReadLine();
				if( l != "" )
					foreach( string k in l.Split( ';' ) )
					{
						ar = k.Split( ':' );

						StuffInfo productDict = new StuffInfo();
						string[] arStuff = ar[ 0 ].Split( '+' );
						StuffDistribution.Add( int.Parse( arStuff[ 0 ] ), productDict );
						productDict._StuffAmount = arStuff[ 1 ];

						// коэффициенты выхода сырья по продуктам
						if( ar.Length == 2 )
							foreach( string st in ar[ 1 ].Split( '+' ) )
							{
								string[] arProduct = st.Split( '=' );
								MaterialProductInfo mpInfo = new MaterialProductInfo( int.Parse( arStuff[ 0 ] ), int.Parse( arProduct[ 0 ] ) );
								mpInfo.realFactor = decimal.Parse( arProduct[ 1 ] );
								mpInfo.materialPlan = decimal.Parse( arProduct[ 2 ] );
								mpInfo.productPlan = decimal.Parse( arProduct[ 3 ] );
								mpInfo.pfId = int.Parse( arProduct[ 4 ] );
								mpInfo.pf = decimal.Parse( arProduct[ 5 ] );
								productDict.Add( int.Parse( arProduct[ 0 ] ), mpInfo );
							}
					}
			}


			public MultiM( MultiPrc prc )
			{
				this.prc = prc;
			}
		}

		#region Кеши для работы с полуфабрикатами

		/// <summary>
		/// Кеш ПродуктыВыходаПоПлану. Ключ - сырьеId_продуктId, значение - коэффициент.
		/// </summary>
		public StringDictionary ProductsByPlan = new StringDictionary();
		/// <summary>
		/// Кеш РесурсыПолуфабрикаты. Ключ - полуфабрикатId, значение - сырьеId_продуктId.
		/// </summary>
		public StringDictionary ResourcePF = new StringDictionary();

		/// <summary>
		/// Проверка того, что ресурс является полуфабрикатом
		/// </summary>
		/// <param name="resourceId">идентификатор ресурса</param>
		/// <returns>true - полуфабрикат для какого-то ресурса</returns>
		public bool IsPF( string resourceId )
		{
			return ResourcePF.ContainsKey( resourceId );
		}


		/// <summary>
		/// Загрузка кешей с полуфабрикатами
		/// </summary>
		protected void LoadCashes()
		{
			#region ПродуктыВыходаПоПлану

			if( ProductsByPlan.Count == 0 )
				if( HttpContext.Current.Session[ "PlanProducts" ] != null )
				{
					foreach( string row in HttpContext.Current.Session[ "PlanProducts" ].ToString().Split( ';' ) )
					{
						string[] ar = row.Split( ':' );
						ProductsByPlan.Add( ar[ 0 ], ar[ 1 ] );
					}
				}
				else
				{
					DataTable dt = new DataTable();

					string PlanProducts = "";

					Kesco.Lib.Web.DataObjectModel.Env.Resources.Find( "SELECT КодСырья, КодПродукта, КоэфСырьеПлан, КоэфПродуктПлан FROM ПродуктыВыходаПоПлану", dt );
					foreach( DataRow row in dt.Rows )
					{
						// Получение строкового представления вещественного числа с 6-ю знаками после запятой
						System.Globalization.NumberFormatInfo nfi = (System.Globalization.NumberFormatInfo) System.Globalization.NumberFormatInfo.CurrentInfo.Clone();
						nfi.CurrencySymbol = "";
						nfi.CurrencyDecimalDigits = 6;
						nfi.CurrencyGroupSeparator = " ";
						string n6string = System.Convert.ToDecimal( row[ 2 ] ).ToString( "C", nfi ) + "_" + System.Convert.ToDecimal( row[ 3 ] ).ToString( "C", nfi );

						ProductsByPlan.Add( row[ 0 ] + "_" + row[ 1 ], n6string );
						PlanProducts += row[ 0 ] + "_" + row[ 1 ] + ":" + n6string + ";";
					}

					HttpContext.Current.Session[ "PlanProducts" ] = PlanProducts.TrimEnd( ';' );
				}

			#endregion

			#region РесурсыПолуфабрикаты

			if( ResourcePF.Count == 0 )
				if( HttpContext.Current.Session[ "PFLinks" ] != null )
				{
					foreach( string row in HttpContext.Current.Session[ "PFLinks" ].ToString().Split( ';' ) )
					{
						string[] ar = row.Split( ':' );
						ResourcePF.Add( ar[ 0 ], ar[ 1 ] );
					}
				}
				else
				{
					DataTable dt = new DataTable();

					string PFLinks = "";

					Kesco.Lib.Web.DataObjectModel.Env.Resources.Find( "SELECT КодРесурсаПолуфабриката, КодРесурсаСырья, КодРесурсаПродукта FROM РесурсыПолуфабрикаты", dt );
					foreach( DataRow row in dt.Rows )
					{
						ResourcePF.Add( row[ 0 ].ToString(), row[ 1 ] + "_" + row[ 2 ] );
						PFLinks += row[ 0 ] + ":" + row[ 1 ] + "_" + row[ 2 ] + ";";
					}

					HttpContext.Current.Session[ "PFLinks" ] = PFLinks.TrimEnd( ';' );
				}

			#endregion
		}

		#endregion


		#region Описание полей документа и соответствующих свойств объекта

		/// <summary>
		/// Поле документа "Признак нового процессинга 'много-ко-многим'"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   FlagNewField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "1620" ); }
		}
		/// <summary>
		/// Признак нового процессинга 'много-ко-многим'
		/// </summary>
		public string _FlagNew
		{
			get { return GetPropData( FlagNewField ); }
			set { SetProp( FlagNewField, value ); }
		}
		/// <summary>
		/// Признак нового процессинга 'много-ко-многим'
		/// </summary>
		public bool FlagNew
		{
			get { return _FlagNew == "1"; }
		}

		/// <summary>
		/// Договор переработки
		/// </summary>
		public override Kesco.Lib.Web.DocTypes.Field DogovorField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "835" ); }
		}

		/// <summary>
		/// Заказчик
		/// </summary>
		public override Kesco.Lib.Web.DocTypes.Field ZakazchikField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "832" ); }
		}

		/// <summary>
		/// Завод
		/// </summary>
		public override Kesco.Lib.Web.DocTypes.Field ZavodField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "833" ); }
		}

		/// <summary>
		/// Месяц
		/// </summary>
		public override Kesco.Lib.Web.DocTypes.Field MonthField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "834" ); }
		}

		/// <summary>
		/// Поле "Акт сдачи в переработку"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   Act1Field
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "838" ); }
		}

		/// <summary>
		/// Id Акта сдачи в переработку
		/// </summary>
		public string _Act1
		{
			get { return _GetBaseDoc( Act1Field._ID ); }
			set { _SetBaseDocs( Act1Field._ID, value ); }
		}

		/// <summary>
		/// Акт сдачи в переработку
		/// </summary>
		public Akt1 Act1
		{
			get { return _Act1.Length > 0 ? new Akt1( _Act1 ) : null; }
		}


		/// <summary>
		/// Поле "Акт выработки"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   Act2Field
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "839" ); }
		}

		/// <summary>
		/// Id Акта выработки
		/// </summary>
		public string _Act2
		{
			get { return _GetBaseDoc( Act2Field._ID ); }
			set { _SetBaseDocs( Act2Field._ID, value ); }
		}

		/// <summary>
		/// Акт выработки
		/// </summary>
		public Akt2 Act2
		{
			get { return _Act2.Length > 0 ? new Akt2( _Act2 ) : null; }
		}


		/// <summary>
		/// Движения на складах
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   PositionsField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "836" ); }
		}


		/// <summary>
		/// Поле "Количество потерь при переработке использованных полуфабрикатов"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   IHLossFAField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "937" ); }
		}

		/// <summary>
		/// Количество потерь при переработке использованных полуфабрикатов
		/// </summary>
		public string _IHLossFA
		{
			get { return GetPropData( IHLossFAField ); }
			set { SetProp( IHLossFAField, value ); }
		}


		/// <summary>
		/// Поле "Планируемый процент потерь"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   LossPPField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "935" ); }
		}

		/// <summary>
		/// Планируемый процент потерь
		/// </summary>
		public string _LossPP
		{
			get
			{
				string s = GetPropData( LossPPField );

				if( Regex.IsMatch( s, "\\.\\d{8,}" ) )
				{
					double dbls = Kesco.Lib.Web.ConvertExtention.Convert.Str2Double( s );
					dbls = Kesco.Lib.Web.ConvertExtention.Convert.Round( dbls, 7 );
					s = Kesco.Lib.Web.ConvertExtention.Convert.Double2Str( dbls, 0 );
				}
				return s;
			}
			set { SetProp( LossPPField, value ); }
		}


		/// <summary>
		/// Поле "Фактический процент потерь при переработке получившихся полуфабрикатов"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   OHLossFPField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "936" ); }
		}

		/// <summary>
		/// Фактический процент потерь при переработке получившихся полуфабрикатов
		/// </summary>
		public string _OHLossFP
		{
			get { return GetPropData( OHLossFPField ); }
			set { SetProp( OHLossFPField, value ); }
		}


		/// <summary>
		/// Поле "Сумма НДС"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   SummaNDSField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "934" ); }
		}

		/// <summary>
		/// Сумма НДС
		/// </summary>
		public string _SummaNDS
		{
			get { return GetPropData( SummaNDSField ); }
			set { SetProp( SummaNDSField, value ); }
		}


		/// <summary>
		/// Поле "Всего"
		/// </summary>
		public Kesco.Lib.Web.DocTypes.Field   VsegoField
		{
			get { return new Kesco.Lib.Web.DocTypes.Field( "933" ); }
		}

		/// <summary>
		/// Всего
		/// </summary>
		public string _Vsego
		{
			get { return GetPropData( VsegoField ); }
			set { SetProp( VsegoField, value ); }
		}


		public string _Matrix
		{
			get { return GetProp( "matrix", new Kesco.Lib.Web.Entities.LoadDelegate( LoadMultiM ) ); }
			set { SetProp( "matrix", value ); }
		}

		public string _Positions
		{
			get { return GetProp( "mris", new Kesco.Lib.Web.Entities.LoadDelegate( LoadPositions ) ); }
			set { SetProp( "mris", value ); }
		}

		public string _SkladHalfStuff
		{
			get { return V2.Persons.Sklad2._HalfStuff; }
		}

		public string _SkladProizvodstvo
		{
			get { return V2.Persons.Sklad2._Proizvodstvo; }
		}

		#endregion

		public MultiM GetMultiM()
		{
			LoadCashes();

			MultiM mtx = new MultiM( this );
			mtx.LoadFromString( _Matrix );
			return mtx;
		}


		public MRIS.MRIS[] Positions
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Positions );
				MRIS.MRIS[] arr = new MRIS.MRIS[col.Count];
				for( int i = 0; i < col.Count; i++ ) arr[ i ] = new MRIS.MRIS( col[ i ] );
				return arr;
			}
		}


		public void LoadPositions()
		{
			DataTable dt = new DataTable();
			module.Find( "SELECT * FROM vwДвиженияНаСкладах (nolock) WHERE КодДокумента=" + _ID + " ORDER BY Порядок", dt );

			MRIS.MRIS sl;
			StringCollection col = new StringCollection();

			for( int i = 0; i < dt.Rows.Count; i++ )
			{
				sl = new MRIS.MRIS( dt.Rows[ i ][ "КодДвиженияНаСкладе" ].ToString() );
				sl.Populate( dt.Rows[ i ], MRIS.MRIS.DefaultMapping );
				col.Add( sl._ID );
			}
			props[ "mris" ] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( col );
		}


		/// <summary>
		/// Переопределение признака подписанного документа:
		/// подпись в связанном акте выработки делает процессинг подписаным
		/// </summary>
		public override bool Signed
		{
			get
			{
				if( base.Signed ) return true;
				if( _Act2.Length > 0 ) return this.Act2.Signed;
				return false;
			}
		}


		/// <summary>
		/// Загрузка матрицы, т.е. загрузка движений ресурсов на складах и расходных коэффициентов
		/// </summary>
		public void LoadMultiM()
		{
			string sql;
			DataTable dt = new DataTable();

			MultiM mtx = new MultiM( this );
			mtx.loading = true;

			#region 0. Загрузка коэффициентов распределения

			dt = new DataTable();
			sql = string.Format( @"
SELECT КодСырья, КодРесурса, КоэфСырье/КоэфПродукт, IsNull( КоэфСырьеПлан, 0 ) СырьеПлан, IsNull( КоэфПродуктПлан, 0 ) ПродуктПлан
FROM vwПродуктыВыходаПроцессингов
WHERE КодПроцессинга = {0}
ORDER BY КодСырья, КодРесурса", _ID );
			module.Find( sql, dt );
			foreach( DataRow row in dt.Rows )
				mtx.SetPP( (int) row[ 0 ], (int) row[ 1 ], System.Convert.ToDecimal( row[ 2 ] ), System.Convert.ToDecimal( row[ 3 ] ), System.Convert.ToDecimal( row[ 4 ] ) );

			#endregion

			#region 1. получение входяещго в производство сырья (чистого и полуфабрикатов)

			dt = new DataTable();
			sql = string.Format( @"
SELECT КодРесурса, Количество, КодСкладаОтправителя
FROM vwДвиженияНаСкладах ДНС (nolock)
WHERE КодДокумента = {0} AND КодСкладаПолучателя = {1}
ORDER BY Порядок", _ID, _SkladProizvodstvo );
			module.Find( sql, dt );
			foreach( DataRow row in dt.Rows )
			{
				mtx.SetStoreMaterial( (int) row[ 0 ], (int) row[ 2 ], System.Convert.ToDecimal( row[ 1 ] ) );

				int stuffId = int.Parse( row[ 0 ].ToString() );
				if( mtx.StuffDistribution.Contains( stuffId ) )
					mtx.StuffDistribution[ stuffId ]._StuffAmount = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str( System.Convert.ToDecimal( row[ 1 ] ), 0 );
			}

			#endregion

			#region 2. получение чистого продукта, выходящего из производства

			dt = new DataTable();
			sql = string.Format( @"
SELECT КодРесурса, Количество, КодСкладаПолучателя
FROM vwДвиженияНаСкладах ДНС (nolock)
WHERE КодДокумента = {0} AND КодСкладаОтправителя = {1}
	AND NOT EXISTS(
		SELECT * FROM Справочники.dbo.РесурсыПолуфабрикаты
		WHERE КодРесурсаПолуфабриката = ДНС.КодРесурса )", _ID, _SkladProizvodstvo );
			module.Find( sql, dt );
			foreach( DataRow row in dt.Rows )
				mtx.SetStoreProduct( (int) row[ 0 ], (int) row[ 2 ], System.Convert.ToDecimal( row[ 1 ] ) );

			#endregion

			#region 3. загрузка связей полуфабрикатов и исходного (уже загруженного) сырья / продуктов

			string materials = "", products = "";

			foreach( int materialId in mtx.Materials )
				materials += ( materials != "" ? "," : "" ) + materialId;

			foreach( int productId in mtx.Products )
				products += ( products != "" ? "," : "" ) + productId;

			if( materials != "" && products != "" )
			{
				dt = new DataTable();
				sql = string.Format( @"
SELECT КодРесурсаПолуфабриката, КодРесурсаСырья, КодРесурсаПродукта
FROM Справочники.dbo.РесурсыПолуфабрикаты
WHERE КодРесурсаСырья IN ( {0} )
	AND КодРесурсаПродукта IN ( {1} )
ORDER BY КодРесурсаСырья, КодРесурсаПродукта", materials, products );
				module.Find( sql, dt );
				foreach( DataRow row in dt.Rows )
					mtx.StuffDistribution[ (int) row[ 1 ] ][ (int) row[ 2 ] ].pfId = (int) row[ 0 ];
			}

			#endregion

			#region 4. получение полуфабрикатов, выходящих из производства

			dt = new DataTable();
			sql = string.Format( @"
SELECT ДНС.КодРесурса, РПФ.КодРесурсаСырья, РПФ.КодРесурсаПродукта, ДНС.Количество, ДНС.КодСкладаПолучателя
FROM vwДвиженияНаСкладах ДНС (nolock)
	INNER JOIN Справочники.dbo.РесурсыПолуфабрикаты РПФ ON РПФ.КодРесурсаПолуфабриката = ДНС.КодРесурса
WHERE КодДокумента = {0} AND КодСкладаОтправителя = {1}", _ID, _SkladProizvodstvo );
			module.Find( sql, dt );
			foreach( DataRow row in dt.Rows )
				if( mtx.StuffDistribution.Contains( (int) row[ 1 ] ) && mtx.StuffDistribution[ (int) row[ 1 ] ].Contains( (int) row[ 2 ] ) )
				{
					mtx.StuffDistribution[ (int) row[ 1 ] ][ (int) row[ 2 ] ].pf = System.Convert.ToDecimal( row[ 3 ] );
					mtx.StoreMaterialId = (int) row[ 4 ];
				}

			#endregion

			mtx.loading = false;

			props[ "matrix" ] = mtx.SaveToString();
			if( props.ContainsKey( "@matrix" ) && props[ "@matrix" ].Equals( "" ) ) props.Remove( "@matrix" );
		}


		protected override void RenderCmdTextSavePositions( StringWriter w )
		{
			MultiM mtx = new MultiM( this );
			mtx.LoadFromString( _Matrix );

			#region vwПродуктыВыходаПроцессингов

			// получение оригинальных значений коэффициентов в ПродуктыВыходаПроцессигнов
			DataTable dt = new DataTable();
			string sql = string.Format( @"
SELECT КодСырья, КодРесурса, КоэфСырье/КоэфПродукт, IsNull( КоэфСырьеПлан, 0 )/IsNull( CASE WHEN КоэфПродуктПлан = 0 THEN 1 ELSE КоэфПродуктПлан END, 1 ) План
FROM vwПродуктыВыходаПроцессингов
WHERE КодПроцессинга={0} ORDER BY КодСырья, КодРесурса", _ID );
			module.Find( sql, dt );

			MultiM.StuffInfo originalProducts = new MultiM.StuffInfo();
			MultiM.IntArrayDictionary originalStuffs = new MultiM.IntArrayDictionary();
			foreach( DataRow row in dt.Rows )
			{
				int stuff = (int) row[ 0 ];
				int product = (int) row[ 1 ];
				decimal real = System.Convert.ToDecimal( row[ 2 ] );
				decimal plan = System.Convert.ToDecimal( row[ 3 ] );

				if( originalStuffs.Contains( stuff ) )
					originalProducts = originalStuffs[ stuff ];
				else
				{
					originalProducts = new MultiM.StuffInfo();
					originalStuffs.Add( stuff, originalProducts );
				}

				if( originalProducts.Contains( product ) )
				{
					originalProducts[ product ].realFactor = real;
					originalProducts[ product ].materialPlan = plan;
					originalProducts[ product ].productPlan = 1;
				}
				else
				{
					MultiM.MaterialProductInfo mpInfo = new MultiM.MaterialProductInfo( stuff, product );
					mpInfo.realFactor = real;
					mpInfo.materialPlan = plan;
					mpInfo.productPlan = 1;
					originalProducts.Add( product, mpInfo );
				}
			}

			// далее для всех продуктов выхода процессингов формируем запрос на добавление новых коэффициентов
			string sInsert = "";
			StringDictionary dUpdate = new StringDictionary();
			int i = 0;
			foreach( int s in mtx.StuffDistribution.Keys )
				foreach( int p in mtx.StuffDistribution[ s ].Keys )
					if( originalStuffs.Contains( s ) && originalStuffs[ s ].Contains( p ) )
					{
						// проверка на совпадение коэффициента
						if( originalStuffs[ s ][ p ].realFactor != mtx.StuffDistribution[ s ][ p ].realFactor ||
							originalStuffs[ s ][ p ].planFactor != mtx.StuffDistribution[ s ][ p ].planFactor )
							dUpdate.Add( s.ToString() + "_" + p.ToString(), "" );
					}
					else
					{
						string sProduct, sMaterial;

						if( IsPF( s.ToString() ) )
						{
							// для полуфабрикатов, не относящихся к продукту, коэффициенты не сохраняем
							if( !ResourcePF[ s.ToString() ].EndsWith( "_" + p ) )
								continue;

							sProduct = mtx.StuffDistribution[ s ][ p ].productPlan.ToString( "F6" ).Replace( ",", "." );
							sMaterial = mtx.StuffDistribution[ s ][ p ].materialPlan.ToString( "F6" ).Replace( ",", "." );
						}
						else
						{
							decimal kReal = mtx.GetMaterialSumm( s ) / mtx.GetProductSumm( p );
							// для коэффициентов чистых продуктов, при расчете которых использовались полуфабрикаты
							if( kReal.ToString( "F6" ).Replace( ",", "." ) != mtx.StuffDistribution[ s ][ p ].realFactor.ToString( "F6" ).Replace( ",", "." ) )
							{
								sProduct = "1";
								sMaterial = mtx.StuffDistribution[ s ][ p ].realFactor.ToString( "F6" ).Replace( ",", "." );
							}
							else
							{
								sProduct = mtx.GetProductSumm( p ).ToString( "F6" ).Replace( ",", "." );
								sMaterial = mtx.GetMaterialSumm( s ).ToString( "F6" ).Replace( ",", "." );
							}
						}

						if( i++ > 0 ) sInsert += "UNION ";

						sInsert += String.Format( "SELECT @id, {0}, {1}, {2}, {3}, {4}, {5}, {6}\n",
							s, p, sProduct, sMaterial,
							mtx.StuffDistribution[ s ][ p ].materialPlan.ToString( "F6" ).Replace( ",", "." ),
							mtx.StuffDistribution[ s ][ p ].productPlan.ToString( "F6" ).Replace( ",", "." ),
							mtx.Materials.IndexOf( s ) );
					}

			if( sInsert != "" )
			{
				w.Write( "\nINSERT vwПродуктыВыходаПроцессингов(КодПроцессинга, КодСырья, КодРесурса, КоэфПродукт, КоэфСырье, КоэфСырьеПлан, КоэфПродуктПлан, Порядок)\n" );
				w.Write( sInsert );
				RenderCmdTextOnError( w );
				modifiedCounter++;
			}

			// либо изменение существовавших, но измененных
			foreach( string s in dUpdate.Keys )
			{
				string[] ar = s.Split( '_' );
				string sProduct, sMaterial;

				if( IsPF( ar[0].ToString() ) )
				{
					// для полуфабрикатов, не относящихся к продукту, коэффициенты не сохраняем
					if( !ResourcePF[ s.ToString() ].EndsWith( "_" + ar[1] ) )
						continue;

					sProduct = mtx.StuffDistribution[ int.Parse( ar[0] ) ][ int.Parse( ar[1] ) ].productPlan.ToString( "F6" ).Replace( ",", "." );
					sMaterial = mtx.StuffDistribution[ int.Parse( ar[0] ) ][ int.Parse( ar[1] ) ].materialPlan.ToString( "F6" ).Replace( ",", "." );
				}
				else
				{
					decimal kReal = mtx.GetMaterialSumm( int.Parse( ar[0] ) ) / mtx.GetProductSumm( int.Parse( ar[1] ) );
					// для коэффициентов чистых продуктов, при расчете которых использовались полуфабрикаты
					if( kReal.ToString( "F6" ).Replace( ",", "." ) != mtx.StuffDistribution[ int.Parse( ar[0] ) ][ int.Parse( ar[1] ) ].realFactor.ToString( "F6" ).Replace( ",", "." ) )
					{
						sProduct = "1";
						sMaterial = mtx.StuffDistribution[ int.Parse( ar[0] ) ][ int.Parse( ar[1] ) ].realFactor.ToString( "F6" ).Replace( ",", "." );
					}
					else
					{
						sProduct = mtx.GetProductSumm( int.Parse( ar[1] ) ).ToString( "F6" ).Replace( ",", "." );
						sMaterial = mtx.GetMaterialSumm( int.Parse( ar[0] ) ).ToString( "F6" ).Replace( ",", "." );
					}
				}

				w.Write( "\n" );
				w.Write( "\nUPDATE vwПродуктыВыходаПроцессингов SET" );
				w.Write( " КоэфПродукт={0},", sProduct );
				w.Write( " КоэфСырье={0},", sMaterial );
				w.Write( " КоэфСырьеПлан={0},", mtx.StuffDistribution[ int.Parse( ar[0] ) ][ int.Parse( ar[1] ) ].materialPlan.ToString( "F6" ).Replace( ",", "." ) );
				w.Write( " КоэфПродуктПлан={0}", mtx.StuffDistribution[ int.Parse( ar[0] ) ][ int.Parse( ar[1] ) ].productPlan.ToString( "F6" ).Replace( ",", "." ) );
				w.Write( "\nWHERE КодПроцессинга=@id AND КодСырья={0} AND КодРесурса={1}", ar[0], ar[1] );

				RenderCmdTextOnError( w );
				modifiedCounter++;
			}

			// удаление отсутствующих коэффициентов
			foreach( int s in originalStuffs.Keys )
				if( mtx.StuffDistribution.Contains( s ) )
				{
					foreach( int p in originalStuffs[ s ].Keys )
						if( !mtx.StuffDistribution[ s ].Contains( p ) || mtx.StuffDistribution[ s ][ p ].realFactor == 0 )
						{
							w.Write( "\nDELETE vwПродуктыВыходаПроцессингов WHERE КодПроцессинга=@id AND КодСырья={0} AND КодРесурса={1}", s, p );
							RenderCmdTextOnError( w );
							modifiedCounter++;
						}
				}
				else
				{
					foreach( int p in originalStuffs[ s ].Keys )
					{
						w.Write( "\nDELETE vwПродуктыВыходаПроцессингов WHERE КодПроцессинга=@id AND КодСырья={0} AND КодРесурса={1}", s, p );
						RenderCmdTextOnError( w );
						modifiedCounter++;
					}
				}

			#endregion

			#region vwДвиженияНаСкладах

			StringWriter _w = new StringWriter();

			// получение оригинальных движений на складах
			dt = new DataTable();
			module.Find( @"SELECT КодДвиженияНаСкладе,КодСкладаОтправителя,КодСкладаПолучателя,КодРесурса,Количество,Порядок
							FROM vwДвиженияНаСкладах (nolock) WHERE КодДокумента=" + _ID, dt );
			foreach( DataRow row in dt.Rows )
			{
				_w.Write( "$b{0},{1},{2}", row[ 0 ], row[ 1 ], row[ 2 ] );
				_w.Write( ",{0},{1},{2}", row[ 3 ], System.Convert.ToDecimal( row[ 4 ] ).ToString( "F3" ).Replace( ",", "." ), row[ 5 ] );
			}

			// формирование текущих данных
			foreach( int m in mtx.Materials )
			{
				// вход на склады
				decimal d;
				if( ( d = mtx.GetStoreMaterial( m ) ) != 0 )
				{
					_w.Write( "$B{0},{1},{2}", 0, mtx.StoreMaterialId, _SkladProizvodstvo );
					_w.Write( ",{0},{1},{2}", m, d.ToString( "F3" ).Replace( ",", "." ), mtx.Materials.IndexOf( m ) );
				}
			}

			// выход на склады
			foreach( int p in mtx.Products )
			{
				decimal d;
				foreach( int s in mtx.Stores )
					if( ( d = mtx.GetStoreProduct( p, s ) ) != 0 )
					{
						_w.Write( "$B{0},{1},{2}", 0, _SkladProizvodstvo, s );
						_w.Write( ",{0},{1},{2}", p, d.ToString( "F3" ).Replace( ",", "." ), mtx.Products.IndexOf( p ) );
					}
			}

			// выход полуфабрикатов
			if( mtx.StoreMaterialId != 0 )
				foreach( int m in mtx.Materials )
					if( mtx.StuffDistribution.Contains( m ) )
						foreach( int p in mtx.Products )
							if( mtx.StuffDistribution[ m ].Contains( p ) )
								if( mtx.StuffDistribution[ m ][ p ].pf != 0 && mtx.StuffDistribution[ m ][ p ].pfId != 0)
								{
									_w.Write( "$B{0},{1},{2}", 0, _SkladProizvodstvo, mtx.StoreMaterialId );
									_w.Write( ",{0},{1},{2}", mtx.StuffDistribution[ m ][ p ].pfId,
										mtx.StuffDistribution[ m ][ p ].pf.ToString( "F3" ).Replace( ",", "." ), 0 );
								}

			string data = _w.ToString();

			// находим ID для B
			foreach( Match m0 in Regex.Matches( data, "\\$B\\d+,(-?\\d+),(-?\\d+),(\\d+)" ) )
			{
				string pattern = string.Format( "\\$b(\\d+),{0},{1},{2}", m0.Groups[ 1 ].Value, m0.Groups[ 2 ].Value, m0.Groups[ 3 ].Value );
				Match m = Regex.Match( data, pattern );
				if( m.Success ) data = Regex.Replace( data, "\\" + m0.Value, m.Value.ToUpper() );
			}

			MatchCollection col = Regex.Matches( data, "\\$B0,(-?\\d+,-?\\d+,(\\d+),-?\\d+\\.\\d+,\\d+)" );
			if( col.Count > 0 )
			{
				i = 0;
				w.Write( "\nINSERT vwДвиженияНаСкладах(ТипТранзакции, КодДокумента, КодСкладаОтправителя, КодСкладаПолучателя, КодРесурса, Количество, Порядок, РесурсРус, КодЕдиницыИзмерения, ДатаДвижения)" );
				foreach( Match m0 in col )
				{
					if( i++ > 0 ) w.Write( " UNION" );
					V2.Resources.Resource rc = new V2.Resources.Resource( m0.Groups[ 2 ].Value );
					w.Write( "\nSELECT {0},@id,{1}", V2.Transactions.TransactionType._Proizvodstvo, m0.Groups[ 1 ].Value );
					w.Write( ",'{0}',{1}, {2}", rc._Name.Replace( "'", "''" ), V2.Resources.Unit._Tonna, Kesco.Lib.Web.Entities.Entity.GetSqlLiteral( this.Date ) );
				}
				RenderCmdTextOnError( w );
				modifiedCounter++;
			}

			col = Regex.Matches( data, "\\$B(\\d+),(-?\\d+),(-?\\d+),(\\d+),(-?\\d+\\.\\d+),(\\d+)" );
			foreach( Match m0 in col )
			{
				if( m0.Groups[ 1 ].Value.Equals( "0" ) || Regex.IsMatch( data, "\\" + m0.Value.ToLower() ) ) continue;

				V2.Resources.Resource rc = new V2.Resources.Resource( m0.Groups[ 4 ].Value );

				w.Write( "\nUPDATE vwДвиженияНаСкладах SET" );

				w.Write( " ТипТранзакции={0},", V2.Transactions.TransactionType._Proizvodstvo );
				w.Write( " КодДокумента=@id," );
				w.Write( " КодСкладаОтправителя={0},", m0.Groups[ 2 ].Value );
				w.Write( " КодСкладаПолучателя={0},", m0.Groups[ 3 ].Value );
				w.Write( " КодРесурса={0},", rc._ID );
				w.Write( " Количество={0},", m0.Groups[ 5 ].Value );
				w.Write( " Порядок={0},", m0.Groups[ 6 ].Value );
				w.Write( " РесурсРус='{0}',", rc._Name.Replace( "'", "''" ) );
				w.Write( " КодЕдиницыИзмерения={0},", V2.Resources.Unit._Tonna );
				w.Write( " ДатаДвижения={0}", Kesco.Lib.Web.Entities.Entity.GetSqlLiteral( this.Date ) );

				w.Write( "\nWHERE КодДвиженияНаСкладе={0}", m0.Groups[ 1 ].Value );

				RenderCmdTextOnError( w );
				modifiedCounter++;
			}

			StringCollection scDelete = new StringCollection();
			foreach( Match m0 in Regex.Matches( data, "\\$b(\\d+)," ) )
				if( !Regex.IsMatch( data, "\\$B" + m0.Groups[ 1 ].Value + "," ) ) scDelete.Add( m0.Groups[ 1 ].Value );
			if( scDelete.Count > 0 )
			{
				w.Write( "\nDELETE vwДвиженияНаСкладах WHERE КодДвиженияНаСкладе IN ({0})", Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( scDelete ) );
				RenderCmdTextOnError( w );
				modifiedCounter++;
			}

			#endregion
		}


		public override void FillTransaction( Transaction tran )
		{
			base.FillTransaction ( tran );

			StringCollection col = null;
			
			Transaction trn = new Transaction("-1");

			if( DataUnavailable ) return;

			V2.Docs.MRIS.MRIS mrisTran = null;

			col =  Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( _Positions );

			if( col.Count == 0 ) return;
			if( col.Count == 1 ) trn = tran;

			for( int i = 0; i < col.Count; i++ )
			{
				mrisTran = new MRIS.MRIS( col[i] );
				if( mrisTran.Unavailable ) continue;

				trn._Type = Transactions.TransactionType._Proizvodstvo;
				trn._Date = _Date;

				trn._DocPodtverzhdenie = _ID;

				trn._PersonBefore = _Zakazchik;
				trn._PersonAfter = _Zakazchik;
				
				if( !Zakazchik.Unavailable ) trn._BusinessProjectBefore = trn._BusinessProjectAfter = Zakazchik._BProject;
				trn._DocDogovor = _Dogovor;

				trn._Description = _Description;

				trn._Summ = "0";
				trn._SummRUB = "0";
				trn._Currency = "183";

				trn._StoreBefore = mrisTran._SkladFrom;
				trn._StoreAfter = mrisTran._SkladTo;
				trn._Resource = mrisTran._Resource;

				trn._Quantity =  Kesco.Lib.Web.ConvertExtention.Convert.Double2Str( mrisTran.Kolichestvo / mrisTran.Resource.ConvertionCoefficient( mrisTran.Unit, mrisTran.Resource.Unit ), 0 );

				if( i != col.Count - 1 )
				{
					trn.Save();
					trn = new Transaction("-1");
					if( i == col.Count - 2 ) trn = tran;
				}
			}
		}


		public MultiPrc( string id ) : base( id )
		{
			_Type = Kesco.Lib.Web.DocTypes.DocType._Processing;
		}
	}
}