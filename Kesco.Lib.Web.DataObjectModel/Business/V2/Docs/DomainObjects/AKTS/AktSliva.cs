using System;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Text;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Transactions;
using Kesco.Lib.Web.DocTypes;
using Kesco.Lib.Web.Entities;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS
{
	/// <summary>
	/// јкт слива. Ѕизнес-объект
	/// </summary>
	public class AktSliva : Doc
	{
		#region Fields Private
		StringCollection _delCollection = new StringCollection();
		#endregion

		#region Fields
		public  Field OwnerField {get{return new Kesco.Lib.Web.DocTypes.Field("1118");}} //Organization
		public  Field KeeperField {get{return new Kesco.Lib.Web.DocTypes.Field("1711");}} //’ранитель склада получател€
		#endregion

		#region Properties

		public bool isClear = true;

		public string _Owner
		{
			get { return GetPropData(OwnerField); } 
			set { SetProp(OwnerField, value); }
		}

		public string _Keeper
		{
			get { return GetPropData(KeeperField); } 
			set { SetProp(KeeperField, value); }
		}

		public V2.Person Owner
		{
			get { return _Owner.Length == 0 ? null : new V2.Person(_Owner); } 
		}
	
		public string _SkladFrom
		{
			get { return Pos0._SkladFrom; }
			set
			{
				foreach ( MRIS.MRIS pos in this.Positions )
				{
					pos._SkladFrom = value;
				}
			}
		}

		public string _SkladTo
		{
			get
			{
				return Pos0._SkladTo;
			}
			set
			{
//				foreach ( MRIS.MRIS pos in this.Positions )
//				{
//					if ( pos._SkladTo != "-3" )
//						pos._SkladTo = value;
//				}
				Pos0._SkladTo = value;
			}
		}

	
		public string _Pos0	
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);
				if ( col.Count < 1 ) 
					InitPositions(col);
				
				return col[0];
			}
		}	

		public MRIS.MRIS Pos0 {get{return new MRIS.MRIS(_Pos0);}}

		#endregion

		#region Constructor
		public AktSliva(string id) : base(id)
		{
			_Type=Kesco.Lib.Web.DocTypes.DocType._AktSliva;
		}
		#endregion

		protected void InitPositions(StringCollection col)
		{			
			if ( col == null || col.Count == 0 )
			{
				MRIS.MRIS sl = new MRIS.MRIS(Kesco.Lib.Web.Entities.Entity.GetNewID());
				col.Add(sl._ID);
			}
			else if ( col.Count > 1 )
			{
				string s = col[0];
				col.Clear(); 
				col.Add(s);
			}
			
			_Positions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		#region Insert Update Delete
		protected override void RenderCmdTextSavePositions(StringWriter w)
		{
			StringCollection ins = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);	 //inserted
			
			if ( ins.Count > 0 ) 
				RenderCmdTextSaveAktSliva(w);

			foreach ( string _pos in ins )
			{
				int i = int.Parse(_pos);
				if ( i > 0 )
				{
					RenderCmdTextUpdateAktSliva(w, _pos); // TODO: —делать обновление складов одним запросом
				}
			}
			
			foreach(string _pos in _delCollection)
			{
				RenderCmdTextDelete(w, _pos);
			}
			_delCollection.Clear();
		}

		void RenderCmdTextSaveAktSliva(TextWriter w)
		{
			StringBuilder str = new StringBuilder();
			foreach ( MRIS.MRIS m in Positions )
			{
				if ( m.ID < 0 )
				{
					str.AppendFormat("SELECT {0},{1},{2},{3},{4},{5},	{6},{7},{8},{9},{10}, {11} UNION ALL ",
						"@id",
						m._SkladTo.Length > 0 ? m._SkladTo : "NULL",
						m._SkladFrom.Length > 0 ? m._SkladFrom : "NULL",
						m._Resource.Length > 0 ? m._Resource : "NULL",
						Entity.GetSqlLiteral(m._ResourceLat),
						Entity.GetSqlLiteral(m._ResourceRus),

						m._Kolichestvo.Length > 0 ? m._Kolichestvo.Replace(',','.') : "NULL",
						m._Unit.Length > 0 ? m._Unit : "NULL",
						V2.Transactions.TransactionType._Peremeschenie, /* m._TypeTransaction */
						m._Delivery.Length > 0 ? m._Delivery : "NULL",
						m._Upakovka.Length > 0 ? m._Upakovka : "NULL",
						m._DateMove.Length > 0 ? Kesco.Lib.Web.Entities.Entity.GetSqlLiteral( m.DateMove ) : Kesco.Lib.Web.Entities.Entity.GetSqlLiteral( this.Date )
						);
				}
			}

			if ( str.Length > 0 )
			{
				w.Write(@"
INSERT vwƒвижени€Ќа—кладах(
	 одƒокумента,
	 од—кладаѕолучател€,
	 од—кладаќтправител€,
	 од–есурса,
	–есурсЋат,
	–есурс–ус,

	 оличество,
	 од≈диницы»змерени€,
	“ип“ранзакции,
	 одќтправки¬агона,
	 од”паковки,
	ƒатаƒвижени€ )"
					);

				w.Write(str.ToString().Substring(0, str.Length - 10));
			}
		}
		void RenderCmdTextUpdateAktSliva(StringWriter w, string _move)
		{
			int n = 0;
			int colpos = -1;
			int pos = w.GetStringBuilder().Length;
			
			w.Write("\nUPDATE vwƒвижени€Ќа—кладах SET");
			RenderCmdTextSaveAktSlivaInsertUpdateParameters(w, ref colpos, ref n, _move);

			w.Write("\nWHERE  одƒвижени€Ќа—кладе=" + _move);
			RenderCmdTextOnError(w); 

			if ( n == 0 )
				w.GetStringBuilder().Length = pos; //отмен€ем чего записали

			else modifiedCounter += n;
		}
			
//		void RenderCmdTextSaveAktSliva(StringWriter w, string _move)
//		{
//			int n=0;int colpos=-1;int pos = w.GetStringBuilder().Length;
//			
//			w.Write("\nINSERT vwƒвижени€Ќа—кладах(");
//			colpos=w.GetStringBuilder().Length;
//			w.Write("\n)VALUES(");
//			RenderCmdTextSaveAktSlivaInsertUpdateParameters(w,ref colpos, ref n, _move);
//			w.Write(")");
//			RenderCmdTextOnError(w); 
//			//w.Write("\nSET @moveID=SCOPE_IDENTITY()");
//
//			if(n>0)	modifiedCounter+=n;
//			else w.GetStringBuilder().Length=pos;
//		}

		void RenderCmdTextSaveAktSlivaInsertUpdateParameters(StringWriter w, ref int colpos, ref int n, string _sliv)
		{	
			MRIS.MRIS sliv = new MRIS.MRIS (_sliv);
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
			
			sliv._TypeTransaction = "13"; // 13 - перемещение

			RenderCmdTextParameter(w, ref colpos, ref n, " одƒокумента", "@id");
			if(sliv.IsPropModified("skladto"))		RenderCmdTextParameter(w,ref colpos,ref n,	" од—кладаѕолучател€", sliv._SkladTo);
			if(sliv.IsPropModified("skladfrom"))	RenderCmdTextParameter(w,ref colpos,ref n,	" од—кладаќтправител€", sliv._SkladFrom);

//													RenderCmdTextParameter(w,ref colpos,ref n,	" од–есурса", sliv.Delivery._Resource);
//													RenderCmdTextParameter(w,ref colpos,ref n,	"–есурс–ус", sliv.Delivery.Resource._Name, "st");
//													RenderCmdTextParameter(w,ref colpos,ref n,	"–есурсЋат", sliv.Delivery.Resource._Name, "st");

			RenderCmdTextParameter(w,ref colpos,ref n,	" од–есурса", sliv._Resource);
			RenderCmdTextParameter(w,ref colpos,ref n,	"–есурс–ус", sliv.Resource._Name, "st");
			RenderCmdTextParameter(w,ref colpos,ref n,	"–есурсЋат", sliv.Resource._Name, "st");

													RenderCmdTextParameter(w,ref colpos,ref n,	" оличество", sliv._Kolichestvo.Replace(',','.'));
			if(sliv.IsPropModified("unit"))			RenderCmdTextParameter(w,ref colpos,ref n,	" од≈диницы»змерени€", sliv._Unit);
			if(sliv.IsPropModified("ttr"))			RenderCmdTextParameter(w,ref colpos,ref n,	"“ип“ранзакции", sliv._TypeTransaction);
			if(sliv.IsPropModified("shipment"))		RenderCmdTextParameter(w,ref colpos,ref n,	" одќтправки¬агона", sliv._Delivery);

			RenderCmdTextParameter(w,ref colpos,ref n,	"ƒатаƒвижени€", (sliv._DateMove.Length > 0 ? sliv._DateMove : this._Date ), "dt" );
			RenderCmdTextParameter(w, ref colpos, ref n, "»зменил", p._CurrentEmployee); //добавл€ем всегда
			RenderCmdTextParameter(w, ref colpos, ref n, "»зменено", "GetUTCDate()");	   //добавл€ем всегда

			n -= 3;
		}

		void RenderCmdTextDelete(StringWriter w, string _move)
		{
			w.Write("\nDELETE vwƒвижени€Ќа—кладах WHERE  одƒвижени€Ќа—кладе=" + _move);
			RenderCmdTextOnError(w); 
			modifiedCounter++;
		}
		#endregion

		#region PositionDeliveries
		public string _Positions
		{
			get { return GetProp("positions", new Kesco.Lib.Web.Entities.LoadDelegate(LoadPositions)); }
			set { SetProp("positions", value); }
		}

		public MRIS.MRIS[] Positions
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);
				MRIS.MRIS[] arr = new MRIS.MRIS[col.Count];
				for ( int i = 0; i < col.Count; i++ )
					arr[i] = new MRIS.MRIS(col[i]);
				return arr;
			}
		}

		public MRIS.MRIS[] VisiblePositions
		{
			get
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_Positions);

				MRIS.MRIS toAdd;
				int visibleCount = 0;
				for ( int i = 0; i < col.Count; i++ )
				{
					toAdd = new MRIS.MRIS(col[i]);
					if ( toAdd._SkladTo != V2.Persons.Sklad2._Poteri )
						visibleCount++;
				}

				int j = 0;
				MRIS.MRIS[] arr = new MRIS.MRIS[visibleCount];
				for ( int i = 0; i < col.Count; i++ )
				{
					toAdd = new MRIS.MRIS(col[i]);
					if ( toAdd._SkladTo != V2.Persons.Sklad2._Poteri )
					{
						arr[j] = toAdd;
						j++;
					}
				}
				return arr;
			}
		}

		public void LoadPositions()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwƒвижени€Ќа—кладах (nolock) WHERE  одƒокумента=" + _ID, dt);
			
			MRIS.MRIS n;
			StringCollection col = new StringCollection();
			
			for ( int i = 0; i < dt.Rows.Count; i++ )
			{				
				n = new MRIS.MRIS (dt.Rows[i][" одƒвижени€Ќа—кладе"].ToString());
				n.Populate(dt.Rows[i], MRIS.MRIS.DefaultMapping);
				col.Add(n._ID);				
			}	
			
			props["positions"] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		public void ReloadPositions()
		{
			//props.Remove("positions");
			//props.Remove("@positions");

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM vwƒвижени€Ќа—кладах (nolock) WHERE  одƒокумента=" + _ID, dt);
			
			MRIS.MRIS n;
			StringCollection col = new StringCollection();
			
			for ( int i = 0; i < dt.Rows.Count; i++ )
			{				
				n = new MRIS.MRIS (dt.Rows[i][" одƒвижени€Ќа—кладе"].ToString());
				//n.Populate(dt.Rows[i],MRIS.MRIS.DefaultMapping);
				n._Kolichestvo = GetCellValue(dt.Rows[i]," оличество");
				n._Unit = GetCellValue(dt.Rows[i]," од≈диницы»змерени€");
				n._Resource = GetCellValue(dt.Rows[i]," од–есурса");
				n._Delivery = GetCellValue(dt.Rows[i]," одќтправки¬агона");
				n._SkladTo = GetCellValue(dt.Rows[i]," од—кладаѕолучател€");

				col.Add(n._ID);				
			}	
			
			props["positions"] = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		public MRIS.MRIS FindPositionByID(string id)
		{
			MRIS.MRIS m = null;

			foreach ( MRIS.MRIS mt in Positions )
			{
				if ( mt._ID == id )
				{
					m = mt;
					break;
				}
			}
			return m;
		}

		public MRIS.MRIS FindPoteriByOtpravkaID(string delivery_id)
		{

			foreach ( MRIS.MRIS mt in this.Positions )
			{
				if ( mt.Delivery._ID == delivery_id && mt._SkladTo == V2.Persons.Sklad2._Poteri && mt._Document == this._ID )
				{
					return mt;
				}
			}
			return null;
		}

		public void CancelLastPostions()
		{
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(this._Positions);
			if ( col.Count > 0 )
			{
				int last = col.Count - 1;
				string s = col[last];
				
				if ( int.Parse(s) < 0 )
				{
					col.RemoveAt(last);	
				}
			}
			this._Positions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		public void FillPositionsByGuid(Guid guid, bool add)
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(string.Format(@"
SELECT ovv.*, res.–есурс–ус, res.–есурсЋат FROM ќтправка¬агонов¬ыгрузка ovv
	INNER JOIN —правочники.dbo.–есурсы res ON res. од–есурса = ovv. од–есурса
WHERE ovv.guid = '{0}'", guid.ToString()), dt);

			MRIS.MRIS n;
			StringCollection col = new StringCollection();
			
			for ( int i = 0; i < dt.Rows.Count; i++ )
			{
				DataRow row = dt.Rows[i];

				n = new MRIS.MRIS(Kesco.Lib.Web.Entities.Entity.GetNewID());
				n._Delivery = row[" одќтправки¬агона"].ToString();
				n._Resource = row[" од–есурса"].ToString();
				n._ResourceRus = row["–есурс–ус"].ToString();
				n._ResourceLat = row["–есурсЋат"].ToString();
				n._Kolichestvo = row[" оличество"].ToString();
				n._Unit = row[" од≈диницы»змерени€"].ToString();
				n.LongLiver = true;

				col.Add(n._ID);
			}
			if ( add )
				this._Positions = this._Positions + "," + Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			else
			this._Positions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			
			Kesco.Lib.Web.DataObjectModel.Env.Docs.ExecuteScalar(string.Format("DELETE FROM ќтправка¬агонов¬ыгрузка WHERE guid='{0}'",guid.ToString()));
		}

		#endregion

		public void GetItogoKol(out string Kolichestvo, out string poteri, out string KolichestvoUpakovka)
		{
			Kolichestvo = "";
			poteri = "";
			KolichestvoUpakovka = "";
			double kol = 0d, kol2 = 0d,
				kolUpakovka = 0d;
			string _Unit = "",
				_Upakovka = "";
			bool countUpakovka = true;
			bool countKol = true;

			foreach ( MRIS.MRIS pos in VisiblePositions )
			{
				if ( pos._Unit.Length == 0 || pos._Kolichestvo.Length == 0 || pos._Resource.Length == 0 ) // || pos._Upakovka.Length == 0
					continue;

				_Unit = _Unit.Length == 0 ? pos._Unit : _Unit;

				if ( !_Unit.Equals(pos._Unit) )
				{
					kol = 0d;
					kol2 = 0d;
					countKol = false;
				}
				
				if ( countKol )
				{
					kol += pos.Kolichestvo;
					if ( pos._SkladTo != V2.Persons.Sklad2._Poteri )
						kol2 += pos.Kolichestvo - Kesco.Lib.Web.ConvertExtention.Convert.Str2Double(pos.Delivery._Kolichestvo);
				}

				if ( pos._Upakovka.Length == 0 )
				{
					kolUpakovka = 0d;
					countUpakovka = false;
				}

				if ( countUpakovka )
				{
					_Upakovka = _Upakovka.Length == 0 ? pos.Upakovka._Unit : _Upakovka;
					if ( _Upakovka.Equals(pos.Upakovka._Unit) )
						kolUpakovka += pos.KolichestvoUpakovka;
					else
					{
						kolUpakovka = 0d;
						countUpakovka = false;
					}
				}
			}
			if ( kol != 0d )
				Kolichestvo = Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(kol, 0);
			if ( kol2 < 0d )
				poteri = Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(kol2, 0);
			else
				poteri = "";
			if ( kolUpakovka != 0d )
				KolichestvoUpakovka = Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(kolUpakovka, 0);
		}


		#region Public Methods
		public void DeletePos( string id )
		{
			if ( !_delCollection.Contains(id) )
				_delCollection.Add(id);

			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(this._Positions);
			col.Remove(id);
			this._Positions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		/// <summary>
		/// √руппировка видимых пользователю позиций акта по ресурсам
		/// </summary>
		public MRIS.MRIS[] GetGroupedVisiblePositions()
		{
			// группировка позиций акта по ресурсам
			int visiblePositionsLength = this.VisiblePositions.Length;
			MRIS.MRIS[] tempArray = new MRIS.MRIS[visiblePositionsLength];
			int tempArrayCount = 0;
			if ( visiblePositionsLength > 0 )
			{
				tempArray[0] = new MRIS.MRIS("0");
				this.VisiblePositions[0].CopyTo(tempArray[0]);
				tempArrayCount = 1;
				bool exist = true;
					
				for ( int i = 1; i < visiblePositionsLength; i++ )
				{
					bool bbreak = false;
					for ( int j = 0; j < tempArrayCount && !bbreak; j++ )
					{
						if ( ( this.VisiblePositions[i].Resource._Edited == tempArray[j].Resource._Edited ) && ( this.VisiblePositions[i].Resource._Name == tempArray[j].Resource._Name ) ) // если ресурсы совпадают по имени и времени редактировани€
						{
							double kol = tempArray[j].Kolichestvo + this.VisiblePositions[i].Kolichestvo / this.VisiblePositions[i].Resource.ConvertionCoefficient(this.VisiblePositions[i].Unit, this.VisiblePositions[i].Resource.Unit); // привести к базовой единице измерени€ и подсуммировать
							tempArray[j].SetProp("Kolichestvo", kol.ToString());
							exist = true; // ресурс уже есть
							bbreak = true; // ресурс найден, прервать цикл
						}
						else
						{
							exist = false; // ресурса в группировке еще нет
						}
					}
					if ( !exist && !bbreak ) // среди позиций обнаружен новый ресурс
					{
						tempArray[tempArrayCount] = new MRIS.MRIS("-" + (i+9999).ToString());
						this.VisiblePositions[i].CopyTo(tempArray[tempArrayCount]); // добавить новую
						double convertedKol = tempArray[tempArrayCount].Kolichestvo / tempArray[tempArrayCount].Resource.ConvertionCoefficient(tempArray[tempArrayCount].Unit, tempArray[tempArrayCount].Resource.Unit);
						tempArray[tempArrayCount].SetProp("Kolichestvo", convertedKol.ToString());
						tempArrayCount++;
						bbreak = true;
					}
				}
			}
			MRIS.MRIS[] positionsGrouped = new MRIS.MRIS[tempArrayCount]; // позиции акта, сгруппированные по ресурсу
			Array.Copy(tempArray, positionsGrouped, tempArrayCount);
			return positionsGrouped;
		}


		/// <summary>
		/// √руппировка всех позиций акта по ресурсам и складам отправител€ и получател€
		/// </summary>
		public MRIS.MRIS[] GetGroupedPositions()
		{
			// группировка позиций акта по ресурсам и складам отправител€ и получател€
			int positionsLength = this.Positions.Length;
			MRIS.MRIS[] tempArray = new MRIS.MRIS[positionsLength];
			int tempArrayCount = 0;
			if ( positionsLength > 0 )
			{
				tempArray[0] = new MRIS.MRIS("0");
				this.Positions[0].CopyTo(tempArray[0]);
				tempArrayCount = 1;
				bool exist = true;
					
				for ( int i = 1; i < positionsLength; i++ )
				{
					bool bbreak = false;
					for ( int j = 0; j < tempArrayCount && !bbreak; j++ )
					{
						if ( ( this.Positions[i].Resource._Edited == tempArray[j].Resource._Edited ) && ( this.Positions[i].Resource._Name == tempArray[j].Resource._Name ) && (this.Positions[i]._SkladFrom == tempArray[j]._SkladFrom) && (this.Positions[i]._SkladTo == tempArray[j]._SkladTo) ) // если ресурсы совпадают по имени и времени редактировани€ и совпадают склады
						{
							double kol = tempArray[j].Kolichestvo + this.Positions[i].Kolichestvo / this.Positions[i].Resource.ConvertionCoefficient(this.Positions[i].Unit, this.Positions[i].Resource.Unit); // привести к базовой единице измерени€ и подсуммировать
							tempArray[j].SetProp("Kolichestvo", kol.ToString());
							exist = true; // ресурс уже есть
							bbreak = true; // ресурс найден, прервать цикл
						}
						else
						{
							exist = false; // ресурса в группировке еще нет
						}
					}
					if ( !exist && !bbreak ) // среди позиций обнаружен новый ресурс
					{
						tempArray[tempArrayCount] = new MRIS.MRIS("-" + (i+9999).ToString());
						this.Positions[i].CopyTo(tempArray[tempArrayCount]); // добавить новую
						double convertedKol = tempArray[tempArrayCount].Kolichestvo / tempArray[tempArrayCount].Resource.ConvertionCoefficient(tempArray[tempArrayCount].Unit, tempArray[tempArrayCount].Resource.Unit);
						tempArray[tempArrayCount].SetProp("Kolichestvo", convertedKol.ToString());
						tempArrayCount++;
						bbreak = true;
					}
				}
			}
			MRIS.MRIS[] positionsGrouped = new MRIS.MRIS[tempArrayCount]; // позиции акта, сгруппированные по ресурсу
			Array.Copy(tempArray, positionsGrouped, tempArrayCount);
			return positionsGrouped;
		}


		/// <summary>
		/// ѕолучение имени склада из Kesco.Lib.Web.DataObjectModel.Env.Resources
		/// </summary>
		public string GetSkladName(string id)
		{
			if ( id != null )
				return Kesco.Lib.Web.DataObjectModel.Env.Resources.ExecuteScalar(String.Format("SELECT [—клад] FROM [vw—клады] WHERE [ од—клада] = {0}", id)).ToString();
			else
				return null;
		}

		#endregion

		/// <summary>
		/// ¬ызов sp_“ранзакцииѕоƒокументу_Ins_јкт—лива
		/// </summary>
		public override void FillTransaction(Transaction tran)
		{
			#region SQL-верси€ создани€ финопераций
//			SqlCommand cm = new SqlCommand("sp_“ранзакцииѕоƒокументу_Ins_јкт—лива");
//			cm.CommandType = CommandType.StoredProcedure;
//			cm.Parameters.Add("@ одƒокумента", this._ID);
//			cm.Connection = new SqlConnection(Settings.DS_document);
//			try
//			{
//				cm.Connection.Open();
//				cm.ExecuteNonQuery();
//			}
//			catch ( Exception ex )
//			{
//				throw ex;
//			}
//			finally
//			{
//				cm.Connection.Close();
//			}
			#endregion
			#region C#-верси€ создани€ финопераций
			base.FillTransaction (); // ???

			Transaction trn = new Transaction("-1");

			if ( !DataUnavailable )
			{
				V2.Docs.MRIS.MRIS mrisTran = null;

				MRIS.MRIS[] arr = GetGroupedPositions();

				if ( arr.Length == 0 ) 
					return;

				if ( arr.Length == 1 ) 
					trn = tran;

				for ( int i = 0; i < arr.Length; i++ ) 
				{
					mrisTran = arr[i];
					if ( mrisTran.Unavailable ) 
						continue;

					trn._Type = Transactions.TransactionType._Peremeschenie;
					trn._Date = _Date; 

					trn._DocPodtverzhdenie = _ID;
					
					trn._PersonBefore = _Owner; 
					trn._PersonAfter = _Owner;

					if ( !Owner.Unavailable ) 
						trn._BusinessProjectBefore = trn._BusinessProjectAfter = Owner._BProject;
					
					trn._Description = _Description;

					trn._Summ = "0";
					trn._SummRUB = "0";
					trn._Currency = "183";

					trn._StoreBefore = mrisTran._SkladFrom;
					trn._StoreAfter = mrisTran._SkladTo; 
					trn._Resource = mrisTran._Resource;

					trn._Quantity = Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(mrisTran.Kolichestvo / mrisTran.Resource.ConvertionCoefficient(mrisTran.Unit, mrisTran.Resource.Unit), 0);
					
					if ( i != arr.Length-1 )
					{
						trn.Save();
						trn = new Transaction("-1");
						if ( i == arr.Length-2 ) 
							trn = tran;
					}
				}
			}
			#endregion
		}
	}
}
