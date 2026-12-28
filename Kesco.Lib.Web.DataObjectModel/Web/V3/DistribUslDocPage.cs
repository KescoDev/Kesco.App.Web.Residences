using System;
using System.Data;
using System.Collections;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Web.UI;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Persons;
using Kesco.Lib.Web.Entities;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class DistribUslDocPage : Page
	{

		#region Fields
		Data data;
		#endregion

		#region Declare controls
		V3.Resource Res;
		String Vagon,ResRus,ResLat;
		List ResGroup;
		V3.Date Date1;
		V3.Date Date2;

		System.Web.UI.WebControls.CheckBox Agent1;
		System.Web.UI.WebControls.CheckBox Agent2;
		#endregion

		#region Properties
		protected bool IsCheckAgent2
		{
			get
			{
				return El.GetAttribute("Agent2").Equals("1");
			}
			set
			{
				El.SetAttribute("Agent2",value ? "1" : "0");
			}
		}

		protected bool IsGuid
		{
			get
			{
				return Request.QueryString["shipguid"]!=null;
			}
		}

		protected string ResourceID
		{
			get
			{
				return this.IsGuid ? ResGroup.Value : Res.Value;
			}
		}
		protected int DocId
		{
			get
			{
				return Request["docid"]!=null && Request["docid"].Length>0 ? int.Parse(Request["docid"]) : 0;
			}
		}
		protected DateTime DateFilt1
		{
			set
			{
				El.SetAttribute("DateFilt1",value.ToString());
			}
			get
			{
				string date = El.GetAttribute("DateFilt1");
				return date.Length==0 ? DateTime.MinValue : DateTime.Parse(date);
			}
		}
		protected DateTime DateFilt2
		{
			set
			{
				El.SetAttribute("DateFilt2",value.ToString());
			}
			get
			{
				string date = El.GetAttribute("DateFilt2");
				return date.Length==0 ? DateTime.MinValue : DateTime.Parse(date);
			}
		}
		#endregion

		[Serializable]
		private class Data
		{
			#region Fields
			public int IDDoc;
			public int ResID;
			public DataTable ost;
			public bool LastPeriod=false;
			public bool Uchastok=false;
			public bool IsCheckNabor = false;
			public Hashtable ostDocs=new Hashtable();
			public Hashtable htUchastki=new Hashtable();

			/// <summary>
			/// ѕриходЅезЌабора‘акт
			/// </summary>
			public decimal OstatokFaktSum {get{return ost.Rows.Count==0?0m:(decimal)ost.Compute("Sum(‘акт—умма)","");}}
			/// <summary>
			/// ѕриходЅезЌабора–асчет
			/// </summary>
			public decimal OstatokRaschetSum {get{return ost.Rows.Count==0?0m:(decimal)ost.Compute("Sum(–асчет—умма)","");}}


			public int Scale = 0;
			public int ScaleUnit=0;

			public decimal ¬сегоЌабрать
			{
				get
				{
					object sum=DvDoc.Compute("Sum( оличество)","");
					return sum==DBNull.Value?0m:System.Convert.ToDecimal(sum);
				}
			}
			public DataTable DvDoc;
			public DataTable NaborDoc;
			public DataTable DeliveryTemp;

			public decimal Ќабрано
			{
				get
				{
					object sum=NaborDoc.Compute("Sum( оличество)","");
					return sum==DBNull.Value?0m:System.Convert.ToDecimal(sum);
				}
			}

			//текуща€ строка дл€ набора
			public Guid CurrentDv;
			//ƒата получени€ остатков
			public DateTime Date;

			public bool NaborExist = false;
			#endregion

			#region Properties
			public DateTime DateFilt1 = DateTime.MinValue;
			public DateTime DateFilt2 = DateTime.MinValue;
			public int IDResource;

			[NonSerialized()]
			private Business.V2.Resources.Resource res=null;
			public Business.V2.Resources.Resource Resource
			{
				get
				{
					if(res==null)
						res=new Business.V2.Resources.Resource(IDResource.ToString());
					return res;
				}
			}


			//------------------------------------------------------------
			public int IDCurrency;
			[NonSerialized()]
			private Business.V2.Resources.Currency currency=null;
			public Business.V2.Resources.Currency Currency
			{
				get
				{
					if(currency==null)
						currency=new Business.V2.Resources.Currency(IDCurrency.ToString());
					return currency;
				}
			}


			//------------------------------------------------------------
			public int IDPerson;
			public int IDPersonZak;

			[NonSerialized()]
			private Business.V2.Person person=null;
			public Business.V2.Person Person
			{
				get
				{
					if(person==null)
						person=new Business.V2.Person(IDPerson.ToString());
					return person;
				}
			}


			[NonSerialized()]
			private Business.V2.Person personZak=null;
			public Business.V2.Person PersonZak
			{
				get
				{
					if(personZak==null)
						personZak = new Business.V2.Person(IDPersonZak.ToString());
					return personZak;
				}
			}

			private bool _isGuid;
			public bool IsGuid
			{
				get
				{
					return _isGuid;
				}
			}

			private string _tempGuid;
			public string TempGuid
			{
				get
				{
					return _tempGuid;
				}
			}

			private string _rowFilterOst = "";
			public string RowFilterOst
			{
				get
				{
					return _rowFilterOst;
				}
			}
			#endregion

			//------------------------------------------------------------
			#region Fill DataTable
			private void GetOstatki()
			{
				ost.Clear();
				SqlCommand cmd = new SqlCommand( "sp_ќстаткиƒл€Ќабора”слуг" );
				cmd.CommandType = CommandType.StoredProcedure;

				if( !IsGuid )
					cmd.Parameters.Add( "@ од–есурса", IDResource);
				cmd.Parameters.Add( "@ од¬алюты", IDCurrency );
				cmd.Parameters.Add( "@ одЋица«аказчика", IDPerson );
				if( LastPeriod )
					cmd.Parameters.Add( "@¬ключать”слуги«аѕредыдущийѕериод", 1 );
				cmd.Parameters.Add( "@ƒата", Date );

				Env.Docs.Find( cmd, ost );

				string dateFilt = GetDateFilter();
				if(dateFilt.Length>0)
				{
					DataRow []rows = ost.Select(dateFilt);
					for(int i=0;i<rows.Length;i++)
					{
						ost.Rows.Remove(rows[i]);
					}
					ost.AcceptChanges();
				}

				foreach(DataRow row in this.NaborDoc.Rows)
				{
					DataRow []ostRows = ost.Select(string.Format("Guidќказанной”слуги='{0}'",row["Guidќказанной”слуги¬ход€щей"]));
					if(ostRows.Length == 1)
					{
						ostRows[0]["«агруженое оличество"] = row[" оличество"];
						ostRows[0]["«агружена€—умма"] = row["—умма"];
						ostRows[0]["ћой"] = true;
					}
				}
				ost.AcceptChanges();
			}

			private void FillDvDoc(int  одƒокумента, int  од–есурса)
			{
				DvDoc.Clear();

				string sql=@"
SELECT d.Guidќказанной”слуги, d. од”часткаќтправки¬агона, ISNULL(t.Ќомерƒокумента,'''') ќтправка¬агона,
	d. оличество, d.—уммаЅезЌƒ— —умма, d. од≈диницы»змерени€
FROM vwќказанные”слуги d (nolock)
	INNER JOIN vwќтправка¬агонов”частки t ON d. од”часткаќтправки¬агона  = t. од”часткаќтправки¬агона
WHERE d. од–есурса=@ од–есурса AND d. одƒокумента=@ одƒокумента
UNION ALL
SELECT d.Guidќказанной”слуги, 0  од”часткаќтправки¬агона, '' ќтправка¬агона,
	d. оличество, d.—уммаЅезЌƒ— —умма, d. од≈диницы»змерени€
FROM vwќказанные”слуги d (nolock) WHERE  од”часткаќтправки¬агона IS NULL AND d. од–есурса=@ од–есурса AND d. одƒокумента=@ одƒокумента
ORDER BY ќтправка¬агона";

				SqlCommand cmd = new SqlCommand( sql );
				cmd.Parameters.Add("@ одƒокумента", одƒокумента);
				cmd.Parameters.Add("@ од–есурса", од–есурса);
				Env.Docs.Find( cmd, DvDoc );
			}

			private void FillNaborDoc(int  одƒокумента, int  од–есурса)
			{
				if(!IsGuid)
				{
					NaborDoc.Clear();

					string sql=@"
SELECT d. одƒокумента, d. од–есурса, d.–есурс–ус, d.–есурсЋат, d.Guidќказанной”слуги,n. одЌабора”слуг,Guidќказанной”слуги¬ход€щей,ISNULL(d. од”часткаќтправки¬агона,0)  од”часткаќтправки¬агона,
	n. оличество,n.—умма,n.ѕроизвольное оличество
FROM Ќаборы”слуг n
	INNER JOIN vwќказанные”слуги d ON n.Guidќказанной”слуги»сход€щей = d.Guidќказанной”слуги
WHERE d. од–есурса = @ од–есурса AND d. одƒокумента = @ одƒокумента";

					SqlCommand cmd = new SqlCommand( sql );
					cmd.Parameters.Add("@ одƒокумента", одƒокумента);
					cmd.Parameters.Add("@ од–есурса", од–есурса);
					Env.Docs.Find( cmd, NaborDoc);
				}
			}
			private void FillDeliveryTemp(string guid)
			{
				if(guid!=null && guid.Length>0)
				{
					DeliveryTemp.Clear();

					SqlCommand cmd = new SqlCommand( "SELECT * FROM ќтправка¬агонов¬ыгрузка (nolock) WHERE guid=@guid" );
					cmd.Parameters.Add("@guid",guid);
					Env.Docs.Find( cmd, DeliveryTemp);
				}
			}
			private void FilterNaborWithDelivery()
			{
				if(ost.Rows.Count > 0 && DeliveryTemp.Rows.Count>0)
				{
					string delivery = GetListDelivery();
					if(delivery.Length>0)
					{
						_rowFilterOst = string.Format(" од”часткаќтправки¬агона IN ({0})",delivery);
						_tempGuid = null;
					}
				}
			}
			private string GetListDelivery()
			{
				string res = "";

				foreach(DataRow row in DeliveryTemp.Rows)
				{
					res += row[" одќтправки¬агона”часток"].ToString()+",";
				}

				return res.Length>0 ? res.TrimEnd(',') : res;
			}
			#endregion

			#region Constructor
			public Data(int iddoc,int idres,string guid)
			{
				Business.V2.Docs.AKTS.AktUsl doc=new Business.V2.Docs.AKTS.AktUsl(iddoc.ToString());
				this.IDDoc=iddoc;
				this.ResID = idres;
				this.IDCurrency=int.Parse(doc._Currency);
				this.IDPerson=int.Parse(doc._Ispolnitel);
				this.IDPersonZak=int.Parse(doc._Zakazchik);
				this.Date=doc.Date;

				this.LastPeriod=false;
				this.Scale = Currency.UnitScale;

				ost=new DataTable();
				DataColumn pk0=ost.Columns.Add("Guidќказанной”слуги",typeof(Guid));
				//ost.Columns.Add("Guidќказанной”слуги",typeof(Guid)).Unique = true;
				ost.Columns.Add(" од≈диницы»змерени€",typeof(int));
				ost.Columns.Add(" одƒокумента",typeof(int));
				ost.Columns.Add("ƒатаƒокумента",typeof(DateTime));
				ost.Columns.Add(" од”часткаќтправки¬агона",typeof(int));
				ost.Columns.Add("÷енаЅезЌƒ—",typeof(decimal));
				ost.Columns.Add(" од—тавкиЌƒ—",typeof(int));
				ost.Columns.Add("“ипѕодписи",typeof(int));
				ost.Columns.Add("ѕриход оличество",typeof(decimal));
				ost.Columns.Add("ѕриход—умма",typeof(decimal));
				ost.Columns.Add("ѕроизвольное оличество",typeof(bool));
				ost.Columns.Add("‘акт—умма",typeof(decimal));
				ost.Columns.Add("–асчет—умма",typeof(decimal));
				ost.Columns.Add("‘акт оличество",typeof(decimal));
				ost.Columns.Add("–асчет оличество",typeof(decimal));
				ost.Columns.Add("«агруженое оличество",typeof(decimal));
				ost.Columns.Add("«агружена€—умма",typeof(decimal));
				ost.Columns.Add(" од–есурса",typeof(int));
				ost.Columns.Add("ƒоступное оличество",typeof(decimal),"IIF(“ипѕодписи=1,‘акт оличество,–асчет оличество+ISNULL(«агруженое оличество,0))");
				ost.Columns.Add("ƒоступна€—умма",typeof(decimal),"IIF(“ипѕодписи=1,‘акт—умма,–асчет—умма+ISNULL(«агружена€—умма,0))");
				ost.Columns.Add("ћой",typeof(bool)).DefaultValue = false;
				ost.Columns.Add("–есурс–ус",typeof(string)).DefaultValue = "";
				ost.Columns.Add("–есурсЋат",typeof(string)).DefaultValue = "";
				ost.Constraints.Add("pk",pk0,true);


				DvDoc=new DataTable();
				DataColumn pk2=DvDoc.Columns.Add("Guidќказанной”слуги",typeof(Guid));
				//DvDoc.Columns.Add("Guidќказанной”слуги",typeof(Guid)).Unique = true;
				DvDoc.Columns.Add(" од”часткаќтправки¬агона",typeof(int));
				DvDoc.Columns.Add("ќтправка¬агона",typeof(string));
				DvDoc.Columns.Add(" оличество",typeof(decimal));
				DvDoc.Columns.Add("—умма",typeof(decimal)); //Ѕез Ќƒ—
				DvDoc.Columns.Add(" од≈диницы»змерени€",typeof(int));
				DvDoc.Columns.Add("÷енаЅезЌƒ—",typeof(decimal));
				DvDoc.Columns.Add(" од—тавкиЌƒ—",typeof(int));
				DvDoc.Columns.Add("—уммаЌƒ—",typeof(decimal));
				DvDoc.Columns.Add("—уммаЅезЌƒ—",typeof(decimal));
				DvDoc.Columns.Add("¬сего",typeof(decimal));
				DvDoc.Constraints.Add("pk",pk2,true);

				NaborDoc=new DataTable();
				NaborDoc.Columns.Add("Guidќказанной”слуги¬ход€щей",typeof(Guid));//.Unique=true;
				NaborDoc.Columns.Add(" од”часткаќтправки¬агона",typeof(int));
				NaborDoc.Columns.Add(" оличество",typeof(decimal));
				NaborDoc.Columns.Add("—умма",typeof(decimal)).DefaultValue = 0m;
				NaborDoc.Columns.Add("ѕроизвольное оличество",typeof(bool)).DefaultValue = false;
				NaborDoc.Columns.Add(" одЌабора”слуг",typeof(int));
				NaborDoc.Columns.Add(" одƒокумента",typeof(int));
				NaborDoc.Columns.Add("—уммаЌабранна€",typeof(decimal),"SUM(—умма)");
				NaborDoc.Columns.Add("–есурс–ус",typeof(string)).DefaultValue = "";
				NaborDoc.Columns.Add("–есурсЋат",typeof(string)).DefaultValue = "";
				//DataColumn pk3=NaborDoc.Columns.Add(" одЌабора”слуг",typeof(int));
				//NaborDoc.Constraints.Add("pk",pk3,true);

				DeliveryTemp = new DataTable();

				_isGuid = guid!=null && guid.Length>0;
				_tempGuid = guid;
			}
			#endregion

			public void Init(string idRes)//, int idUsl
			{
				if(idRes.Length>0)
					this.IDResource=int.Parse(idRes);
				else
					this.IDResource=-1000;

				if(IsGuid && DeliveryTemp.Rows.Count==0)
				{
					if(this.TempGuid!=null && this.TempGuid.Length>0)
					{
						GetOstatki();
						FillDeliveryTemp(this.TempGuid);
						FilterNaborWithDelivery();
					}
				}
				else
				{
					//получим движени€ нашего документа по заданному ресурсу
					FillDvDoc(IDDoc,this.IDResource);
					if(this.DvDoc.Rows.Count==1)
						this.CurrentDv = (Guid)this.DvDoc.Rows[0]["Guidќказанной”слуги"];

					FillNaborDoc(IDDoc,this.IDResource);

					//ѕриход без набора
					GetOstatki();
				}

				//запишем в HashTable список документов
				string idUchastok="";
				Business.V2.Docs.Doc doc;
				foreach( DataRow r in ost.Rows )
				{
					if(r[" од”часткаќтправки¬агона"]!=DBNull.Value)
						idUchastok+=(idUchastok.Length==0?"":",")+r[" од”часткаќтправки¬агона"].ToString();
					if(!ostDocs.ContainsKey(r[" одƒокумента"]))
					{
						doc = new Business.V2.Docs.Doc(r[" одƒокумента"].ToString() );
						if( doc.Unavailable )
							ostDocs.Add(r[" одƒокумента"],"#"+r[" одƒокумента"].ToString());
						else
							ostDocs.Add(r[" одƒокумента"],"є "+doc._Number+" от "+doc.Date.ToShortDateString());
					}
				}

				//запишем в HashTable список участков
				htUchastki.Clear();
				if(idUchastok.Length>0)
				{
					DataTable dt=new DataTable();
					Env.Docs.Find( @"
SELECT t. од”часткаќтправки¬агона, CONVERT(varchar, v.Ќомер¬агона)+' - '+t.Ќомерƒокумента+' ('+convert(varchar,v.ƒатаќтправлени€,104)+')'
FROM vwќтправка¬агонов”частки t
	INNER JOIN vwќтправка¬агонов v ON t. одќтправки¬агона = v. одќтправки¬агона
WHERE t. од”часткаќтправки¬агона IN(" + idUchastok + ")", dt);

					foreach( DataRow r in dt.Rows )
						htUchastki.Add(r[0],r[1]);
				}

				// –асходЅезЌабора
				//MRIS.GetDebit(IdSklad, IdResource, IdUnit, IDDoc, date, out this.RashodBezNaboraFakt, out this.RashodBezNaboraRaschet);
			}

			private decimal GetStavkaNDS(int stavkaId)
			{
                var sNds = new Business.V2.StavkaNds(stavkaId.ToString());
                return sNds.Unavailable ? 0 : sNds.Value;
            }
			public string GetNaborID()
			{
				FillDvDoc(this.IDDoc,this.IDResource);
				FillNaborDoc(this.IDDoc,this.IDResource);

				string res = "";

				//¬озвращаем новый код услуги котора€ идет первой, затем идет коды наборов
				if(DvDoc.Rows.Count>0)
				{
					res = DvDoc.Rows[0]["Guidќказанной”слуги"].ToString() + ",";
					foreach(DataRow row in NaborDoc.Rows)
					{
						res += row[" одЌабора”слуг"].ToString() + ",";
					}
					if(res.Length>0) res = res.TrimEnd(',');
				}
				return res;
			}
			public decimal GetNaborVal(Guid Guidќказанной”слуги,string “ипЌабора, string —умма оличество)
			{
				object _nabor=NaborDoc.Compute("Sum("+—умма оличество+")", “ипЌабора+"='"+Guidќказанной”слуги.ToString()+"'");
				return _nabor==DBNull.Value?0m:(decimal)_nabor;
			}

			public decimal GetNaborVal(Guid Guidќказанной”слуги»сход€щей,Guid Guidќказанной”слуги¬ход€щей, string —умма оличество)
			{
				DataRow r=NaborDoc.Rows.Find(new object[]{Guidќказанной”слуги¬ход€щей,Guidќказанной”слуги»сход€щей});
				if(r==null) return 0m;
				return (decimal)r[—умма оличество];
			}
			public decimal GetMaxVal(Guid Guidќказанной”слуги¬ход€щей)
			{
				DataRow ostRow=ost.Rows.Find(Guidќказанной”слуги¬ход€щей);
				return (decimal)ostRow["ƒоступное оличество"];
			}

			public decimal GetMaxSum(Guid Guidќказанной”слуги¬ход€щей)
			{
				DataRow ostRow=ost.Rows.Find(Guidќказанной”слуги¬ход€щей);
				return (decimal)ostRow["ƒоступна€—умма"];
			}


			/// <summary>
			/// ѕроверка того, что услуги перевыставл€ютс€ от одного и того же исполнител€
			/// </summary>
			/// <returns>сообщение об ошибке - нельз€ перевыставл€ть от разных исполнителей</returns>
			public string CheckIspolnitel()
			{
				string res = "", guids = "";

				foreach(DataRow r in this.NaborDoc.Rows)
					guids += "'" + r["Guidќказанной”слуги¬ход€щей"] + "',";
				guids = guids.TrimEnd( ',' );

				if( guids != "" )
				{
					string sql = @"
SELECT COUNT( DISTINCT ƒƒ. одЋица1 )
FROM vwќказанные”слуги ¬х
	INNER JOIN Ќаборы”слуг n ON n.Guidќказанной”слуги¬ход€щей = ¬х.Guidќказанной”слуги
	INNER JOIN vwќказанные”слуги ¬ых ON n.Guidќказанной”слуги»сход€щей = ¬ых.Guidќказанной”слуги
	INNER JOIN vwƒокументыƒанные ƒƒ ON ƒƒ. одƒокумента = ¬ых. одƒокумента
WHERE ¬ых. од–есурса = {0} AND ¬ых. одƒокумента <> {1} AND ƒƒ. одЋица1 <> {2}
	AND ¬х.Guidќказанной”слуги IN ( {3} ) ";
					DataTable dt = new DataTable();

					Env.Docs.Find( System.String.Format( sql, IDResource, IDDoc, IDPerson, guids ), dt );

				if( dt.Rows.Count > 0 && (int)dt.Rows[0][0] > 0 )
					res = "ќдна из выбранных услуг уже частично перевыставлена другим исполнителем! ѕеревыставл€ть услугу можно только от имени одного лица.";
				}

				return res;
			}


			public void CheckNaborAll(bool isChecked)
			{
				DataRow []rows = GetOstatkiFilter();
				if(rows.Length>0)
				{
					if(isChecked)
					{
						NaborDoc.Rows.Clear();

						//foreach(DataRow ostRow in ost.Rows)
						foreach(DataRow ostRow in rows)
						{
							DataRow nr=NaborDoc.NewRow();

							nr[" одЌабора”слуг"] = -1;
							nr["Guidќказанной”слуги¬ход€щей"] = ostRow["Guidќказанной”слуги"];
							nr[" од”часткаќтправки¬агона"] = ostRow[" од”часткаќтправки¬агона"]==DBNull.Value?0:(int)ostRow[" од”часткаќтправки¬агона"];
							nr["ѕроизвольное оличество"] = ostRow["ѕроизвольное оличество"];
							nr["–есурс–ус"] = ostRow["–есурс–ус"];
							nr["–есурсЋат"] = ostRow["–есурсЋат"];

							nr[" оличество"] = (decimal)ostRow["ƒоступное оличество"] == 0m ? 1m : (decimal)ostRow["ƒоступное оличество"];
							nr["—умма"] = (decimal)ostRow["ƒоступна€—умма"];

							NaborDoc.Rows.Add(nr);
						}
					}
					else
					{
						NaborDoc.Rows.Clear();
					}

					NaborDoc.AcceptChanges();
				}
			}
			public void CheckNabor(Guid Guidќказанной”слуги¬ход€щей,bool isChecked)
			{
				//DataRow ostRow=this.ost.Rows.Find( одќказанной”слуги¬ход€щей);
				DataRow []rows = this.ost.Select(string.Format("Guidќказанной”слуги='{0}'",Guidќказанной”слуги¬ход€щей.ToString()));
				DataRow ostRow = rows[0];

				int  од”часткаќтправки¬агона=ostRow[" од”часткаќтправки¬агона"]==DBNull.Value?0:(int)ostRow[" од”часткаќтправки¬агона"];

				DataRow[] r = NaborDoc.Select(string.Format("Guidќказанной”слуги¬ход€щей='{0}'",Guidќказанной”слуги¬ход€щей));

				if(r.Length==0)
				{
					DataRow nr=NaborDoc.NewRow();
					nr[" одЌабора”слуг"] = -1;
					nr["Guidќказанной”слуги¬ход€щей"] = Guidќказанной”слуги¬ход€щей;
					nr[" од”часткаќтправки¬агона"] =  од”часткаќтправки¬агона;
					nr["ѕроизвольное оличество"] = ostRow["ѕроизвольное оличество"];

					nr["–есурс–ус"] = ostRow["–есурс–ус"];
					nr["–есурсЋат"] = ostRow["–есурсЋат"];

					nr[" оличество"] = (decimal)ostRow["ƒоступное оличество"];
					nr["—умма"] = (decimal)ostRow["ƒоступна€—умма"];

					if((decimal)nr[" оличество"]>=0m && (decimal)nr["—умма"]>0m)
					{
						NaborDoc.Rows.Add(nr);
					}
				}
				else
				{
					if(!isChecked)
					{
						if(r.Length>0) NaborDoc.Rows.Remove(r[0]);
					}
					else
					{
						r[0][" оличество"] = (decimal)ostRow["ƒоступное оличество"] == 0m ? 1m : (decimal)ostRow["ƒоступное оличество"];
						r[0]["—умма"] = (decimal)ostRow["ƒоступна€—умма"];
					}
				}
				NaborDoc.AcceptChanges();
			}

			public string SetNaborKol(Guid Guidќказанной”слуги¬ход€щей,string val)
			{
				if(val.Length==0) val="1";

				decimal kol=decimal.Parse(val);
				if(kol<=0) return " оличество должно быть больше нул€!";

				decimal maxVal=GetMaxVal(Guidќказанной”слуги¬ход€щей);
				if(kol<0)
					return " оличество должно быть больше либо равно нулю: ";

				bool FreeKol = kol>maxVal;

				DataRow[] rows = NaborDoc.Select(string.Format("Guidќказанной”слуги¬ход€щей='{0}'",Guidќказанной”слуги¬ход€щей));
				if(rows.Length==0)
				{
					if(kol>0m)
					{
						DataRow []ostRows = this.ost.Select(string.Format("Guidќказанной”слуги='{0}'",Guidќказанной”слуги¬ход€щей.ToString()));

						DataRow nr=NaborDoc.NewRow();
						nr[" одЌабора”слуг"]=-1;
						nr["Guidќказанной”слуги¬ход€щей"]=Guidќказанной”слуги¬ход€щей;
						nr["ѕроизвольное оличество"]=FreeKol;
						nr[" оличество"]=kol;
						nr["—умма"] = 0m;
						nr["–есурс–ус"] = ostRows.Length==1 ? ostRows[0]["–есурс–ус"] : "";
						nr["–есурсЋат"] = ostRows.Length==1 ? ostRows[0]["–есурсЋат"] : "";

						NaborDoc.Rows.Add(nr);
					}
				}
				else
				{
					decimal sum = 0;
					if(rows[0]["—умма"]!=System.DBNull.Value)
						sum = (decimal)rows[0]["—умма"];

					if(kol==0m || sum==0m)
					{
						NaborDoc.Rows.Remove(rows[0]);
					}
					else
					{
						rows[0]["ѕроизвольное оличество"] = FreeKol;
						rows[0][" оличество"] = kol;

						if(rows[0]["—умма"] == System.DBNull.Value)
							rows[0]["—умма"] = 0;
					}
				}
				NaborDoc.AcceptChanges();
				return "";
			}

			public string SetNaborSum(Guid Guidќказанной”слуги¬ход€щей,string val)
			{
				if(val.Length==0) val="0";

				decimal sum=decimal.Parse(val);
				if(sum<0) return "—умма не может быть меньше нул€!";

				decimal maxVal=GetMaxSum(Guidќказанной”слуги¬ход€щей);
				if(sum>maxVal)
					return "ћаксимальное значение: "+maxVal.ToString("N"+this.Scale);

				DataRow[] rows = NaborDoc.Select(string.Format("Guidќказанной”слуги¬ход€щей='{0}'",Guidќказанной”слуги¬ход€щей));
				if(rows.Length==0)
				{
					if(sum>0m)
					{
						DataRow []ostRows = this.ost.Select(string.Format("Guidќказанной”слуги='{0}'",Guidќказанной”слуги¬ход€щей.ToString()));

						DataRow nr=NaborDoc.NewRow();
						nr[" одЌабора”слуг"]=-1;
						nr["Guidќказанной”слуги¬ход€щей"]=Guidќказанной”слуги¬ход€щей;
						nr["—умма"] = sum;
						nr[" оличество"] = 1m;
						nr["–есурс–ус"] = ostRows.Length==1 ? ostRows[0]["–есурс–ус"] : "";
						nr["–есурсЋат"] = ostRows.Length==1 ? ostRows[0]["–есурсЋат"] : "";

						NaborDoc.Rows.Add(nr);
					}
				}
				else
				{
					if(sum==0m)
					{
						NaborDoc.Rows.Remove(rows[0]);
					}
					else
					{
						rows[0]["—умма"] = sum;

						if(System.Convert.IsDBNull(rows[0][" оличество"]))
						{
							rows[0][" оличество"] = 1;
						}
						else if((decimal)rows[0][" оличество"]<=0)
						{
							rows[0][" оличество"] = 1;
						}
					}
				}
				NaborDoc.AcceptChanges();
				return "";
			}
			private bool CountDvDoc()
			{
				bool err = false;

				this.DvDoc.Clear();

				if(this.Uchastok) //таблична€ часть акта услуг така€ же как и наборы
				{
					foreach(DataRow r in this.NaborDoc.Rows)
					{
						DataRow ostRow = this.ost.Rows.Find(r["Guidќказанной”слуги¬ход€щей"]);
						if(ostRow!=null)
						{
							DataRow dr = this.DvDoc.NewRow();
							dr["Guidќказанной”слуги"] = r["Guidќказанной”слуги¬ход€щей"];//Guidќказанной”слуги;
							dr[" од”часткаќтправки¬агона"] = ostRow[" од”часткаќтправки¬агона"]==DBNull.Value?0:ostRow[" од”часткаќтправки¬агона"];

							if(r[" оличество"] == System.DBNull.Value)
								dr[" оличество"] = 1;
							else
								dr[" оличество"] = (decimal)r[" оличество"]==0 ? 1 : r[" оличество"];

							dr["÷енаЅезЌƒ—"] =  (decimal)dr[" оличество"]==0 ? 0 : (decimal)r["—умма"] / (decimal)dr[" оличество"];//ostRow["÷енаЅезЌƒ—"];
							dr[" од—тавкиЌƒ—"] = ostRow[" од—тавкиЌƒ—"];
							dr["—уммаЅезЌƒ—"] = (decimal)r["—умма"];
							dr[" од≈диницы»змерени€"]=ostRow[" од≈диницы»змерени€"];

							decimal stavka = GetStavkaNDS((int)dr[" од—тавкиЌƒ—"]);

							//нужно рассчитать
							dr["—уммаЌƒ—"] = (decimal)dr["—уммаЅезЌƒ—"] * stavka;
							dr["¬сего"] = (decimal)dr["—уммаЌƒ—"]+(decimal)dr["—уммаЅезЌƒ—"];
							if((decimal)dr[" оличество"]>0m)
							{
								this.DvDoc.Rows.Add(dr);
							}
							else
							{
								err = true;
							}
						}
					}
				}
				else
				{
					//Ќужно доделать
					foreach(DataRow r in this.NaborDoc.Rows)
					{
						DataRow ostRow=this.ost.Rows.Find(r["Guidќказанной”слуги¬ход€щей"]);
						if(ostRow!=null)
						{
							DataRow dr = this.DvDoc.NewRow();
							dr["Guidќказанной”слуги"] = r["Guidќказанной”слуги¬ход€щей"];//Guidќказанной”слуги;
							dr[" од”часткаќтправки¬агона"] = 0;

							if(r[" оличество"] == System.DBNull.Value)
								dr[" оличество"] = 1;
							else
								dr[" оличество"] = r[" оличество"];

							dr["÷енаЅезЌƒ—"] = (decimal)dr[" оличество"]==0 ? 0 : (decimal)r["—умма"] / (decimal)dr[" оличество"];//ostRow["÷енаЅезЌƒ—"];
							dr[" од—тавкиЌƒ—"] = ostRow[" од—тавкиЌƒ—"];
							dr["—уммаЅезЌƒ—"] = r["—умма"];
							dr[" од≈диницы»змерени€"] = ostRow[" од≈диницы»змерени€"];

							decimal stavka = GetStavkaNDS((int)dr[" од—тавкиЌƒ—"]);

							//нужно рассчитать
							dr["—уммаЌƒ—"] = (decimal)dr["—уммаЅезЌƒ—"] * stavka;
							dr["¬сего"] = (decimal)dr["—уммаЌƒ—"]+(decimal)dr["—уммаЅезЌƒ—"];
							if((decimal)dr[" оличество"]>0m)
							{
								this.DvDoc.Rows.Add(dr);
							}
							else
							{
								err = true;
							}
						}
					}
				}
				return err;
			}
			private void DeleteUsl()
			{
				SqlConnection conn = new SqlConnection(Kesco.Lib.Web.DataObjectModel.Env.Docs.ConnectionString);
				SqlCommand cmd = new SqlCommand(@"
				DELETE FROM vwќказанные”слуги WHERE јгент1=1 AND  одƒокумента=@ одƒокумента AND  од–есурса=@ од–есурса
				",conn);
				/*
				 * DELETE FROM Ќаборы”слуг WHERE EXISTS(SELECT * FROM vwќказанные”слуги WHERE јгент1=1 AND  одƒокумента=@ одƒокумента AND  од–есурса=@ од–есурса)
				 * DELETE FROM Ќаборы”слуг WHERE  одќказанной”слуги»сход€щей IN (SELECT Guidќказанной”слуги FROM vwќказанные”слуги
												WHERE јгент1=1 AND  одƒокумента=@ одƒокумента AND  од–есурса=@ од–есурса)

				 * */
				cmd.Parameters.Add("@ одƒокумента",this.IDDoc);
				cmd.Parameters.Add("@ од–есурса",this.IDResource);

				try
				{
					conn.Open();
					cmd.ExecuteNonQuery();
				}
				catch(Exception ex)
				{
					throw ex;
				}
				finally
				{
					if(conn.State == ConnectionState.Open)
						conn.Close();
				}
			}
			public void Save(bool agent2)
			{
				SqlConnection conn = new SqlConnection(Kesco.Lib.Web.DataObjectModel.Env.Docs.ConnectionString);

				try
				{
					//throw new Exception("Ќе реализовано!");
					if(CountDvDoc())
					{
						throw new Exception("ѕри сохраненнии были найдены ошибки!");
					}

					if(!IsGuid)
						DeleteUsl();//”дал€ем старые услуги

					int ѕор€док = AktUsl.GetMaxOrderPosition(this.IDDoc);

					string unionAll = " UNION ALL ";
					string uslQuery = @"INSERT INTO vwќказанные”слуги
					( одƒокумента, јгент1, јгент2,  од”часткаќтправки¬агона,  од–есурса, –есурс–ус, –есурсЋат,
					 оличество,  од≈диницы»змерени€, ÷енаЅезЌƒ—,  од—тавкиЌƒ—, —уммаЌƒ—, —уммаЅезЌƒ—, ¬сего, ѕор€док,Guidќказанной”слуги)";
					StringBuilder uslSel = new StringBuilder();

					string naborQuery = "INSERT INTO Ќаборы”слуг(Guidќказанной”слуги¬ход€щей,Guidќказанной”слуги»сход€щей,—умма, оличество,ѕроизвольное оличество)";
					StringBuilder naborSel = new StringBuilder();

					DataRow []rows = this.NaborDoc.Select(IsGuid ? "" : this.RowFilterOst);
					for(int i=0;i<rows.Length;i++)
					{
						DataRow row = rows[i];
						DataRow[] dvRows = DvDoc.Select(string.Format("Guidќказанной”слуги='{0}'",row["Guidќказанной”слуги¬ход€щей"]));

						string  од”часткаќтправки¬агона = "NULL";

						if(dvRows.Length==1)
						{
							DataRow r = dvRows[0];

							if(IsGuid)
							{
								DataRow[] ostRows = ost.Select(string.Format("Guidќказанной”слуги='{0}'",row["Guidќказанной”слуги¬ход€щей"]));
								if(ostRows.Length==1)
								{
									DataRow rOst = ostRows[0];
									if((int)rOst[" од”часткаќтправки¬агона"]!=0)
									{
										 од”часткаќтправки¬агона = rOst[" од”часткаќтправки¬агона"].ToString();
									}
								}
							}
							else
							{
								if((int)r[" од”часткаќтправки¬агона"]!=0)
								{
									 од”часткаќтправки¬агона = r[" од”часткаќтправки¬агона"].ToString();
								}
							}

							ѕор€док++;

							string  оличество = (decimal)r[" оличество"]==0m ? "1.0" : r[" оличество"].ToString().Replace(',','.');
							string  од≈диницы»змерени€ = System.Convert.IsDBNull(r[" од≈диницы»змерени€"]) ? "NULL" : r[" од≈диницы»змерени€"].ToString();
							string ÷енаЅезЌƒ— = System.Convert.IsDBNull(r["÷енаЅезЌƒ—"]) ? "0" : r["÷енаЅезЌƒ—"].ToString().Replace(',','.');
							string  од—тавкиЌƒ— = System.Convert.IsDBNull(r[" од—тавкиЌƒ—"]) ? "0" : r[" од—тавкиЌƒ—"].ToString();
							string —уммаЌƒ— = System.Convert.IsDBNull(r["—уммаЌƒ—"]) ? "0" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(r["—уммаЌƒ—"].ToString()), 2), 2);
							string —уммаЅезЌƒ— = System.Convert.IsDBNull(r["—уммаЅезЌƒ—"]) ? "0" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(r["—уммаЅезЌƒ—"].ToString()), 2), 2);
							string ¬сего = System.Convert.IsDBNull(r["¬сего"]) ? "0" : Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(r["¬сего"].ToString()), 2), 2);

							string ЌаборGuidќказанной”слуги¬ход€щей = row["Guidќказанной”слуги¬ход€щей"].ToString();

							string Ќабор оличество = row[" оличество"].ToString().Replace(',','.');
							string Ќабор—умма = row["—умма"].ToString().Replace(',','.');
							string Ќаборѕроизвольное оличество = (bool)row["ѕроизвольное оличество"] ? "1" : "0";
							string –есурс–ус = row["–есурс–ус"].ToString();
							string –есурсЋат = row["–есурсЋат"].ToString();


							string јгент2 = agent2 ? "1" : "0";

							Guid newGuid = Guid.NewGuid(); //Ќовый GUID дл€ услуг и наборов

							uslSel.AppendFormat(@"SELECT {0}  одƒокумента,{1} јгент1,{2} јгент2,{3}  од”часткаќтправки¬агона,
							{4}  од–есурса,{5} –есурс–ус,{6} –есурсЋат, {7}  оличество,{8}  од≈диницы»змерени€,{9} ÷енаЅезЌƒ—,
							{10}  од—тавкиЌƒ—,{11} —уммаЌƒ—,{12} —уммаЅезЌƒ—,{13} ¬сего,{14} ѕор€док,'{15}' Guidќказанной”слуги ",
							this.IDDoc,"1",јгент2, од”часткаќтправки¬агона,
							this.IDResource, Entity.GetSqlLiteral( –есурс–ус ), Entity.GetSqlLiteral( –есурсЋат ), оличество, од≈диницы»змерени€,÷енаЅезЌƒ—,
							 од—тавкиЌƒ—,—уммаЌƒ—,—уммаЅезЌƒ—,¬сего,ѕор€док,newGuid);
							uslSel.Append(unionAll);

							naborSel.AppendFormat("SELECT '{0}' ЌаборGuidќказанной”слуги¬ход€щей,'{1}',{2} Ќабор—умма,{3} Ќабор оличество,{4} Ќаборѕроизвольное оличество ",
							ЌаборGuidќказанной”слуги¬ход€щей,newGuid,Ќабор—умма,Ќабор оличество,Ќаборѕроизвольное оличество);
							naborSel.Append(unionAll);
						}
					}

					if(uslSel.Length>0)
					{
						string query = "";

						uslQuery+=uslSel.Remove(uslSel.Length-unionAll.Length,unionAll.Length);
						naborQuery+=naborSel.Remove(naborSel.Length-unionAll.Length,unionAll.Length);

						query = @"
						SET XACT_ABORT ON
						BEGIN TRAN
						";

						query += uslQuery +"\n\r"+ naborQuery;

						query += @"
						COMMIT
						SET XACT_ABORT OFF";

						Kesco.Lib.Web.DataObjectModel.Env.Docs.ExecuteScalar(query);
					}
				}
				catch(Exception ex)
				{
					throw new Log.DetailedException(ex.Message,ex.InnerException,ex.Source,false);
				}
				finally
				{
					if(conn.State == ConnectionState.Open)
						conn.Close();
				}
			}
			public DataRow[] GetOstatkiFilter()
			{
				DataRow[] rows;

				if(RowFilterOst!=null && RowFilterOst.Length>0)
				{
					if(this.IDResource==-1000)
					{
						rows = this.ost.Select(RowFilterOst);
					}
					else
					{
						rows = this.ost.Select(RowFilterOst + " AND  од–есурса="+this.IDResource.ToString());
					}
				}
				else
				{
					if(this.IDResource==-1000)
					{
						rows = this.ost.Select("");
					}
					else
					{
						rows = this.ost.Select(" од–есурса="+this.IDResource.ToString());
					}

				}

				return rows;
			}
			public DataTable GetResourceGroup()
			{
				DataTable dt = new DataTable();

				string idList = GetUslugiIdList();
				if (idList.Length>0)
					Env.Docs.Find( string.Format(@"SELECT DISTINCT  од–есурса, –есурс–ус FROM vwќказанные”слуги WHERE Guidќказанной”слуги in ({0})",idList), dt );

				return dt;
			}

			public string GetUslugiIdList()
			{
				string res = "";

				DataRow [] rows  = ost.Select(RowFilterOst);

				foreach(DataRow row in rows)
				{
					res += string.Format("'{0}',",row["Guidќказанной”слуги"]);
				}

				return res.Length>0 ? res.TrimEnd(',') : res;
			}
			public string GetDateFilter()
			{
				string flt = "";

				if(this.DateFilt1!=DateTime.MinValue && this.DateFilt2!=DateTime.MinValue)
				{
					flt = string.Format("NOT (ƒатаƒокумента>=#{0}# AND ƒатаƒокумента<=#{1}#)",this.DateFilt1.ToString("yyyy-MM-dd"),
																							this.DateFilt2.ToString("yyyy-MM-dd"));
				}
				else if(this.DateFilt1!=DateTime.MinValue)
				{
					flt = string.Format("NOT ƒатаƒокумента>=#{0}#",this.DateFilt1.ToString("yyyy-MM-dd"));
				}
				else if(this.DateFilt2!=DateTime.MinValue)
				{
					flt = string.Format("NOT ƒатаƒокумента<=#{0}#",this.DateFilt2.ToString("yyyy-MM-dd"));
				}

				return flt;
			}
		}


		#region Constructor
		public DistribUslDocPage()
		{
			// TODO: Add constructor logic here
		}
		#endregion

		#region Override metods
		protected override void V3_Init()
		{
			base.V3_Init();

			if( !postRequest && Request[ "docid" ] == null )
				throw new Kesco.Lib.Log.DetailedException("Ќе указан документ (docid)", null, false);

			Res = new Resource();
			Res.ID = "res";
			Res.Page = this;
			Res.Width = new System.Web.UI.WebControls.Unit( "100%" );
			v3Controls.Add( Res.ID, Res );
			Res.V3EV_Changed +=new ChangedEventHandler(Res_V3EV_Changed);
			Res.ReadOnly = this.IsGuid;
			Res.DataSource.Root.Add(3);
			Res.DataSource.Root.Fixed=Res.DataSource.Root.Enabled=true;

			ResGroup = new List();
			ResGroup.ID = "resGroup";
			ResGroup.Page = this;
			ResGroup.Width = new System.Web.UI.WebControls.Unit( "100%" );
			ResGroup.V3EV_Changed+=new ChangedEventHandler(ResGroup_V3EV_Changed);
			v3Controls.Add( ResGroup.ID, ResGroup);

			ResRus = new String();
			ResRus.ID = "ResRus";
			ResRus.Page = this;
			ResRus.Width = new System.Web.UI.WebControls.Unit( "100%" );
			ResRus.NextControl = "ResLat";
			v3Controls.Add( ResRus.ID, ResRus );

			ResLat = new String();
			ResLat.ID = "ResLat";
			ResLat.Page = this;
			ResLat.Width = new System.Web.UI.WebControls.Unit( "100%" );
			ResLat.NextControl = "Vagon";
			v3Controls.Add( ResLat.ID, ResLat );

			Vagon = new String();
			Vagon.ID = "vagon";
			Vagon.Page = this;
			Vagon.Width = new System.Web.UI.WebControls.Unit( "100%" );
			Vagon.NextControl = "Vagon";
			v3Controls.Add( Vagon.ID, Vagon );

			Agent1 = new System.Web.UI.WebControls.CheckBox();
			Agent1.ID = "Agent1";
			Agent1.Checked = true;
			Agent1.Enabled = false;
			Agent1.Visible = false;
			Agent1.ToolTip = "»сполнитель €вл€етс€ агентом";

			Agent2 = new System.Web.UI.WebControls.CheckBox();
			Agent2.ToolTip = "«аказчик €вл€етс€ агентом";
			Agent2.Attributes["onclick"]="doSrvCmd('CheckAgent2',this.checked?1:0)";
			Agent2.ID = "Agent2";

			Date1 = new Date();
			Date1.Page = this;
			Date1.ID = "Date1";
			Date1.V3EV_Changed+=new ChangedEventHandler(Date1_V3EV_Changed);
			v3Controls.Add( Date1.ID, Date1 );

			Date2 = new Date();
			Date2.Page = this;
			Date2.ID = "Date2";
			Date2.V3EV_Changed+=new ChangedEventHandler(Date2_V3EV_Changed);
			v3Controls.Add( Date2.ID, Date2 );

			if( postRequest )
			{
				data=(Data)Kesco.Lib.Web.ConvertExtention.Convert.ConvertFromString64(El.GetAttribute("data"));

				if( El.Attributes[ "Scale" ] != null )
					data.Scale = int.Parse( El.GetAttribute( "Scale" ) );

				data.DateFilt1 = El.HasAttribute("DateFilt1") ? DateTime.Parse(El.GetAttribute("DateFilt1")) : DateTime.MinValue;
				data.DateFilt2 = El.HasAttribute("DateFilt2") ? DateTime.Parse(El.GetAttribute("DateFilt2")) : DateTime.MinValue;
			}
			else
			{
				if( Request["Res"]!=null)
				{
					Res.Value=Request["Res"];
				}

				if(ResourceID.Length>0)
				{
					Business.V2.Resources.Resource r=new Business.V2.Resources.Resource(ResourceID);
					ResRus.Value=r._Name;
					ResLat.Value=r._NameLat;
				}
				else
				{
					ResRus.Value=ResLat.Value="";
				}

				//--------------------------------------------------------------

				data = new Data(
					int.Parse(Request["docid"]),
					Request["res"] == null ? 0 : int.Parse(Request["res"]),
					Request["shipguid"] == null ? null : Request["shipguid"].ToString());
				//data.Init(Res.Value);
				data.Init(ResourceID);
				data.Uchastok = true;

				IsCheckAgent2 = false;

				if( Request["dvID"]!=null)
					data.CurrentDv=new Guid(Request[ "dvID" ]);

				if(this.IsGuid)
				{
					FillComboBox();
					if(ResGroup.Items.Count==0)
					{
						Response.Redirect( Request.Path+"?docid="+DocId.ToString(), false );
					}
				}
				SaveData();

				if(this.IsGuid)
					ClearDataGuid(Request["shipguid"].ToString());
			}
		}
		private void ClearDataGuid(string s)
		{
			SqlConnection conn = new SqlConnection(Kesco.Lib.Web.DataObjectModel.Env.Docs.ConnectionString);
			SqlCommand cmd = new SqlCommand(@"DELETE FROM ќтправка¬агонов¬ыгрузка WHERE guid=@guid",conn);
			cmd.Parameters.Add("@guid",s);

			try
			{
				conn.Open();
				cmd.ExecuteNonQuery();
			}
			catch(Exception ex)
			{
				throw ex;
			}
			finally
			{
				if(conn.State == ConnectionState.Open)
					conn.Close();
			}
		}

		protected override void Render( HtmlTextWriter w )
		{
			w.Write( "<base target='_self'>" );
			w.Write( "<title>Ќабор услуг</title>" );
			w.Write( "<style type=\"text/css\">" );
			w.Write( Styles.ToString() );
			w.Write(".nmb{background-color:white;text-align:right;padding-right:2px;}");
			w.Write(".gn{font-weight:bold;COLOR: green;text-align:right}");
			w.Write(".rn{font-weight:bold;COLOR: red;text-align:right}");
			w.Write( "\n</style>" );

			RenderHeader(w);
			w.Write(@"<input id='btnFind' style='HEIGHT: 25px; WIDTH:150px' onclick='if(document.activeElement==this) doSrvCmd(""Find"");' type='button' value='Ќайти'>");

			//таблица остатков
			w.Write("<div id='divMainTable'>");
			RenderOstatkiTable(w);
			w.Write("</div>");

			// нопки ѕодтверждаю ќтмена
			w.Write(@"<input id='OK' style='BACKGROUND: url(/Styles/ok.gif) buttonface no-repeat left center; HEIGHT: 25px' onclick='if(document.activeElement==this) docSave();' type='button' value='ѕодтверждаю'>
				<input type='button' style='BACKGROUND: url(/Styles/cancel.gif) buttonface no-repeat left center; HEIGHT: 25px' id='btCancel' value='  «акрыть' onclick='if(document.activeElement==this) window.close();'>");

			RenderClientCode( w );
			w.Write( @"
<script language='javascript'>
<!--
defaultScale="+data.Scale+";");
			w.Write(@"
	function onUnload()
	{
		if(dirty && confirm('—охранить изменени€?'))
		{
			doSrvCmd('Ok');
		}
	}
	function docSave()
	{
		dirty = false;
		doSrvCmd('Ok');
	}
	var dirty = false;
	document.body.onunload = onUnload;

	function openNabor(dvID,typeNabor)
	{
		var rez=Kesco.windowShowModalDialog('DistribDoc.aspx?dvID='+dvID+'&type='+typeNabor,null,'resizable:1');
		if(rez!=null)
		{
			//doSrvCmd('Reload');
		}
	}

	function filterGrid(type)
	{
		doSrvCmd('SetFilterDocs',type);
	}
	function n_keydown()
	{
		if(event.srcElement.type!='number') return;
		var el=event.srcElement;
		var k=event.keyCode;
		if(k==13 && el.ok!=null && el.oldVal!=el.innerText)
			eval(el.ok);
		if(!(k>=48 && k<=57 || k>=96 && k<=105 || k==8 || k==37 || k==39 || k==46 || k==110 || k==190 || k==191))
			event.returnValue=false;
		if((k==110 || k==190 || k==191))
		{
			event.returnValue=false;
			var sc=el.scale!=undefined?el.scale:window.defaultScale;
			if(sc>0 && el.innerText.indexOf(',')==-1)
				document.selection.createRange().text=',';
		}
	}
	function n_focus()
	{
		var el=event.srcElement;
		if(el.type=='number')
			el.oldVal=el.innerText;
	}

	function n_ok()
	{
		dirty = true;
		var el=event.srcElement;
		if(el.type=='number' && el.ok!=null && el.oldVal!=el.innerText) eval(el.ok);
	}
	function SetNaborKol()
	{
		dirty = true;
		var el=event.srcElement;
		doSrvCmd('SetNaborKol',el.parentElement.parentElement.dvNabor,el.innerText)
	}
	function SetNaborSum()
	{
		dirty = true;
		var el=event.srcElement;
		doSrvCmd('SetNaborSum',el.parentElement.parentElement.dvNabor,el.innerText)
	}
	function cn()
	{
		dirty = true;
		var el=event.srcElement;
		doSrvCmd('CheckNabor',el.parentNode.parentNode.dvNabor,el.checked?'1':'0');//dvNabor  одќказанной”слуги¬ход€щей
	}

	function changeAccess(id)
	{
		doSrvCmd('ChangeAccess',id);
	}

//-->
</script>");

		}

		private void RenderHeader(TextWriter wr)
		{
			Page page = V3.Page.GetFromContext();
			HtmlTextWriter w = new HtmlTextWriter(wr);

			w.Write("<div id='divHeader'>");

			w.Write( @"
			<table width='100%'>" );

			//»сполнитель
			w.Write("<tr><td>»сполнитель:</td><td width='70%'>");
			page.RenderLinkPerson( w, data.IDPerson.ToString());
			w.Write(data.Person._Name );
			page.RenderLinkEnd( w );
			w.Write("&nbsp;");
			Agent1.RenderControl(w);
			w.Write("</td></tr>" );

			//«аказчикь
			w.Write("<tr><td>«аказчик:</td><td width='70%'>");
			page.RenderLinkPerson( w, data.IDPersonZak.ToString());
			w.Write(data.PersonZak._Name );
			page.RenderLinkEnd( w );
			w.Write("&nbsp;");
			Agent2.RenderControl(w);
			w.Write("</td></tr>" );

			//ресурс
			if(IsGuid)
			{
				w.Write("<tr><td>”слуга:</td><td><span id='{0}'>",ResGroup.ID);
				ResGroup.RenderContent(w);
				w.Write("</span></td></tr>");
			}
			else
			{
				w.Write("<tr><td>”слуга:</td><td><span id='{0}'>",Res.ID);
				Res.RenderContent(w);
				w.Write("</span></td></tr>");
			}

			w.Write("<tr><td align=right>–ус:</td><td><span id='{0}'>",ResRus.ID);
			ResRus.RenderContent(w);
			w.Write("</span></td></tr>");

			w.Write("<tr><td align=right>Ћат:</td><td><span id='{0}'>",ResLat.ID);
			ResLat.RenderContent(w);
			w.Write("</span></td></tr>");

			w.Write("<tr><td align=left>ƒата документа от:</td><td><span id='{0}'>",Date1.ID);
			Date1.RenderContent(w);
			w.Write("</span></td></tr>");

			w.Write("<tr><td align=left>ƒата документа до:</td><td><span id='{0}'>",Date2.ID);
			Date2.RenderContent(w);
			w.Write("</span></td></tr>");

			//Ќомер вагона
			//w.Write("<tr><td>Ќомер вагона:</td><td><span id='{0}'>",Vagon.ID);
			//Vagon.RenderControl( w );
			//w.Write("</span></td></tr>");

			//¬алюта
			w.Write("<tr><td>¬алюта:</td>");
			w.Write("<td>{0}</td>",data.Currency.Name);
			w.Write("</tr>");

			w.Write("</table>" );

			w.Write("</div>");
		}

		protected override void V3_ProcessClientCommand(string name )
		{
			string rez;

			switch( name )
			{
				case "SetLastPeriod":
					data.LastPeriod=ElCmd.GetAttribute("arg0").Equals("1");
					data.Init(ResourceID);
					RefreshOstatkiTable();
					SaveData();
					break;
				case "SetUchastok":
					data.Uchastok=ElCmd.GetAttribute("arg0").Equals("1");
					SaveData();
					break;
				case "SetCurrentDv":
					data.CurrentDv=new Guid(ElCmd.GetAttribute("arg0"));
					RefreshOstatkiTable();
					SaveData();
					break;
				case "SetNaborKol":
					rez = data.SetNaborKol(new Guid(ElCmd.GetAttribute( "arg0")), ElCmd.GetAttribute("arg1"));
					if(rez.Length>0) V3CS_Alert(rez);
					RefreshOstatkiTable();
					SaveData();
					break;
				case "SetNaborSum":
					rez = data.SetNaborSum(new Guid(ElCmd.GetAttribute( "arg0")), ElCmd.GetAttribute("arg1"));
					if(rez.Length>0) V3CS_Alert(rez);
					RefreshOstatkiTable(); SaveData();
					break;
				case "Ok":
					try
					{
						string s = data.CheckIspolnitel();
						if( s == "" )
						{
							RefreshWithWait("SaveWithWait");
							data.Save(IsCheckAgent2);
							this.V3CS_Close(data.GetNaborID());
						}
						else throw new Exception( s );
					}
					catch(Exception ex)
					{
						RefreshOstatkiTable();
						V3CS_Alert(ex.Message);
					}
					break;
				case "Find":
					data.Init(ResourceID);
					RefreshOstatkiTable();
					SaveData();
					break;
				case "CheckNabor":
					data.CheckNabor(new Guid(ElCmd.GetAttribute("arg0")),ElCmd.GetAttribute("arg1").Equals("1"));
					RefreshOstatkiTable(); SaveData();
					break;
				case "CheckAllNabor":
					data.IsCheckNabor = ElCmd.GetAttribute("arg0").Equals("1");
					data.CheckNaborAll(data.IsCheckNabor);
					RefreshOstatkiTable(); SaveData();
					break;
				case "ChangeAccess":
					ChangeAccess( ElCmd.GetAttribute( "arg0" ) );
					break;
				case "CheckAgent2":
					IsCheckAgent2 = ElCmd.GetAttribute("arg0").Equals("1");
					break;
				case "RefreshWithWait":
					RefreshWithWait(ElCmd.GetAttribute("arg0"));
					break;
				default: base.V3_ProcessClientCommand( name );
					break;
			}
		}

		#endregion

		#region Events controls
		private void Res_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			data.Init(ResourceID);
			if(Res.Value.Length>0)
			{
				Business.V2.Resources.Resource r=new Business.V2.Resources.Resource(Res.Value);
				ResRus.Value=r._Name;
				ResLat.Value=r._NameLat;
			}
			else
			{
				ResRus.Value=ResLat.Value="";
			}
			ResRus.RefreshRequired=ResLat.RefreshRequired=true;
			RefreshOstatkiTable();
			SaveData();
		}
		private void ResGroup_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			data.Init(ResourceID);
			if(e.NewValue.Length>0)
			{
				Business.V2.Resources.Resource r=new Business.V2.Resources.Resource(e.NewValue);
				ResRus.Value=r._Name;
				ResLat.Value=r._NameLat;
			}
			else
			{
				ResRus.Value=ResLat.Value="";
			}
			ResRus.RefreshRequired=ResLat.RefreshRequired=true;
			RefreshOstatkiTable();
			SaveData();
		}
		private void Date1_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if(e.NewValue.Length>0)
			{
				DateTime date = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(e.NewValue);
				if(DateFilt2 != DateTime.MinValue && DateFilt2 < date)
				{
					Date1.Value = "";
					DateFilt1 = DateTime.MinValue;
					Date1.SetFocus();
					RefreshHeader();
				}
				else
				{
					DateFilt1 = date;
				}
			}
			else
			{
				DateFilt1 = DateTime.MinValue;
			}
		}
		private void Date2_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if(e.NewValue.Length>0)
			{
				DateTime date = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(e.NewValue);
				if(DateFilt1 > date)
				{
					Date2.Value = "";
					DateFilt2 = DateTime.MinValue;
					Date2.SetFocus();
					RefreshHeader();
				}
				else
				{
					DateFilt2 = date;
				}
			}
			else
			{
				DateFilt2 = DateTime.MinValue;
			}
		}
		#endregion

		#region Refresh method
		private void RefreshOstatkiTable()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderOstatkiTable(w);
			JS.Write("document.all('divMainTable').innerHTML={0};",AddJSArg(w.ToString()));
		}
		private void RefreshHeader()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderHeader(w);
			JS.Write("document.all('divHeader').innerHTML={0};",AddJSArg(w.ToString()));
		}
		private void RenderOstatkiTable( TextWriter w )
		{
			string formatSum="N"+data.Scale;
			string formatKol="N"+data.ScaleUnit;

			//„екбокс показывать остатки предыдущих периодов
			w.Write("<input type='checkbox'{0} onclick='doSrvCmd(\"SetLastPeriod\",this.checked?1:0)' id='cb0'><label FOR='cb0'>ѕоказать услуги за предыдущий период</label>", data.LastPeriod?" checked":"");
			//	if(data.htUchastki.Count>0)
			w.Write("<input type='checkbox'{0} onclick='doSrvCmd(\"SetUchastok\",this.checked?1:0)' id='cb1'><label FOR='cb1'>ѕеревыставл€ть по участкам отправки вагонов</label>", data.Uchastok?" checked":"");


			w.Write("<input type='checkbox'{0} onclick='doSrvCmd(\"CheckAllNabor\",this.checked?1:0)' id='cb2'><label FOR='cb2'>¬ыбрать все наборы</label>",data.IsCheckNabor?" checked":"");

			w.Write("<br><b>Ќабранна€ сумма: {0:N2}</b>",data.NaborDoc.Rows.Count>0 ? data.NaborDoc.Rows[0]["—уммаЌабранна€"] : 0);
			//Ўапка таблицы
			w.Write(@"<table cellSpacing=0 cellPadding=0 width='100%' border=1 style='border-collapse:collapse' onkeydown='n_keydown()' onbeforedeactivate='n_ok()' onfocusin='n_focus()'>
						<tr align='center'>
							<td width='50%' height='20'>&nbsp;</td>
							<td width='11%' height='20'>ѕриход</td>
							<td width='11%' height='20'>‘акт</td>
							<td width='11%' height='20'>–асчет</td>
							<td width='17%' height='20' colspan=2>Ќабор</td>
							</tr>");
			w.Write("<tr>");
			w.Write("<td><b>ќказанные услуги на {0}</b></td>",data.Date.ToShortDateString());
			w.Write("<td></td>");
			w.Write("<td nowrap align=right {0}>{1}</td>", data.OstatokFaktSum<0?"style='COLOR:red'":"",data.OstatokFaktSum.ToString(formatSum));
			w.Write("<td nowrap align=right style='COLOR:dimGray'>{0}</td>",data.OstatokRaschetSum.ToString(formatSum));
			w.Write("<td colspan=2></td>");
			w.Write("</tr>");

			w.Write("<tr>");
			w.Write("<td><b>¬сего набрать</b></td>");
			w.Write("<td></td>");
			w.Write("<td></td>");
			w.Write("<td></td>");
			w.Write("<td style='width:70%'></td>");
			//			w.Write(@"<td nowrap align='right' width='17%' style='BORDER-RIGHT-STYLE: none;'>&nbsp;<span id='{0}'>", nOstatokSklad.ID );
			//			nOstatokSklad.RenderContent( w );
			//			w.Write( "</span></td>" );

			w.Write("<td style='BORDER-LEFT-STYLE: none;width:10px'></td>");
			w.Write("</tr>");
			//------------------------------------------------------------------------------------------
			//			Business.V2.Resources.Unit Unit;
			//			int ScaleUnit;
			bool FreeKol;
			//			Business.V2.Resources.Resource res = new Business.V2.Resources.Resource( Resource.Value );

			DataRow []rows = data.GetOstatkiFilter();
			foreach(DataRow r in rows)
			{
				FreeKol = (bool) r[ "ѕроизвольное оличество" ];

				bool Finished = r[ "“ипѕодписи" ].ToString().Equals( "1" );

				w.Write("<tr dvNabor='{0}'>",r["Guidќказанной”слуги"]);

				//¬ыводим документ
				string docName=data.ostDocs[r[" одƒокумента"]].ToString();

				w.Write( "<td  style='PADDING-LEFT: 20px' {0}>", Finished ? "" : "title='–абота с документом не завершена!'" );

				if( docName.StartsWith("#") )
					w.Write(docName);
				else
				{
					this.RenderLinkDoc( w, r[" одƒокумента"].ToString() );
					w.Write(docName);
					RenderLinkEnd( w );
				}

				//”часток отправки вагона
				if(r[" од”часткаќтправки¬агона"]!=DBNull.Value)
				{
					w.Write(" ");
					w.Write(data.htUchastki[r[" од”часткаќтправки¬агона"]].ToString());
				}

				w.Write( "</td>" );

				//ѕриход
				w.Write( "<td nowrap style='text-align:right;{0}'>", Finished ? "" : "COLOR: DimGray;" );
				w.Write(((decimal)r["ѕриход—умма"]).ToString(formatSum));
				w.Write( "<br>" );
				w.Write(((decimal)r["ѕриход оличество"]).ToString(formatKol));
				//w.Write( Unit.SymbolRus );
				w.Write( "</td>" );

				//‘акт
				w.Write("<td nowrap style='text-align:right;{0}'>", ( (decimal) r[ "‘акт—умма" ] ) < 0 ? "COLOR: Red;" : "" );
				w.Write(((decimal)r["‘акт—умма"]).ToString(formatSum));
				if(!FreeKol)
				{
					w.Write( "<br>" );
					w.Write(((decimal)r["‘акт оличество"]).ToString(formatKol));
					//w.Write( Unit.SymbolRus );
				}
				w.Write("</td>" );

				//–асчет
				w.Write("<td nowrap style='text-align:right;COLOR: DimGray;'>" );
				w.Write(((decimal)r["–асчет—умма"]).ToString(formatSum));
				if( !FreeKol )
				{
					w.Write( "<br>" );
					w.Write(((decimal)r["–асчет оличество"]).ToString(formatKol));
				}
				w.Write( "</td>" );

				//Ќабор
				decimal Ќабор—умма=data.GetNaborVal((Guid)r["Guidќказанной”слуги"],"Guidќказанной”слуги¬ход€щей","—умма");
				decimal Ќабор оличество=data.GetNaborVal((Guid)r["Guidќказанной”слуги"],"Guidќказанной”слуги¬ход€щей"," оличество");

				//if((((decimal)r["–асчет—умма"]==0m && Ќабор—умма==0) || ((decimal)r["–асчет оличество"]==0m && Ќабор оличество==0)) && !(bool)r["ћой"])
				if((((decimal)r["–асчет—умма"]==0m && Ќабор—умма==0) || ((decimal)r["–асчет оличество"]<0m)) && !(bool)r["ћой"])
				{
					w.Write( "<td style='text-align:right;'>");
					w.Write("</td>");
				}
				else
				{
					w.Write( "<td style='text-align:right;BORDER-RIGHT-STYLE: none;'>");
					//w.Write( "<div class='nmb' type='number' {0}) title='сумма'>", FreeKol ? "contenteditable=true" : "title='двойной щелчок - редактировать сумму' ondblclick='changeAccess()'" ))/;
					w.Write( "<div class='nmb' type='number' contenteditable=true title='сумма' ok='SetNaborSum()'>");
					w.Write(Ќабор—умма.ToString(formatSum));
					w.Write( "</div>" );
					w.Write("<div title='количество' class='nmb' type='number' contenteditable=true ok='SetNaborKol()'>");
					if(Ќабор оличество!=0)
						w.Write(Ќабор оличество.ToString(formatKol));
					else
						w.Write("0");

					w.Write("</div>");
					w.Write("</td>");
				}


				//
				w.Write( "<td style='BORDER-LEFT-STYLE: none;width:10px'>" );
				//if((((decimal)r["–асчет—умма"]==0m && Ќабор—умма==0) || ((decimal)r["–асчет оличество"]==0m && Ќабор оличество==0)) && !(bool)r["ћой"])
				if((((decimal)r["–асчет—умма"]==0m && Ќабор—умма==0) || ((decimal)r["–асчет оличество"]<0m)) && !(bool)r["ћой"])
				{
					w.Write("<input type='checkbox'{0} title='¬ыставить оставшиес€ кол-во и суммы' disabled='disabled'/>");
				}
				else
				{
					w.Write("<input type='checkbox'{0} title='¬ыставить оставшиес€ кол-во и суммы' onclick='cn()'>", Ќабор—умма>0?" checked":"");
				}
				w.Write("</td>");
				w.Write("</tr>");
			}
			w.Write("</table>");
			w.Write("<br><b>Ќабранна€ сумма: {0:N2}</b>",data.NaborDoc.Rows.Count>0 ? data.NaborDoc.Rows[0]["—уммаЌабранна€"] : 0);
		}
		private void RefreshWithWait(string commandName)
		{
			RefreshWithWait(commandName,"ѕодождите идет сохранение документа...");
		}
		private void RefreshWithWait(string commandName, string text)
		{
			JS.Write("var g=document.all('divMainTable');");
			StringWriter w = new StringWriter();

			w.Write("<table><tr><td>");
			w.Write("<img id='loadingIcon' src=\"?_rc=icon&src=Loading.gif\" n=\"0\" onload=\"if(n==0){n++;");
			w.Write("doSrvCmdAsync('{0}');",commandName);
			w.Write("}\"></td>");

			w.Write("<td>");
			w.Write(text);
			w.Write("</td></tr></table>");

			//JS.Write("document.all('KescoContent').style.display='none'; g.style.display='block'; g.innerHTML='<div style=\"width:'+g.offsetWidth+'px;height:'+g.offsetHeight+'px;backgroundcolor:block;\">'+{0}+'</div>';",AddJSArg(w.ToString()));
			JS.Write("g.style.display='block'; g.innerHTML='<div style=\"width:'+g.offsetWidth+'px;height:'+g.offsetHeight+'px;backgroundcolor:block;\">'+{0}+'</div>';",AddJSArg(w.ToString()));
		}

		#endregion

		#region Helper method
		private void SaveData()
		{
			El.SetAttribute("data",Kesco.Lib.Web.ConvertExtention.Convert.ConvertToString64(data));
		}
		private void ChangeAccess( string n )
		{
			( (Number) v3Controls[ "nr" + n ] ).ReadOnly = false;
			( (Number) v3Controls[ "nr" + n ] ).RefreshRequired = true;
		}
		private void FillComboBox()
		{
			if(ResGroup.Items.Count==0)
			{
				DataTable tbl = data.GetResourceGroup();
				foreach(DataRow row in tbl.Rows)
				{
					ResGroup.Items.Add(row[" од–есурса"].ToString(),row["–есурс–ус"].ToString());
				}
			}
		}
		#endregion
	}
}