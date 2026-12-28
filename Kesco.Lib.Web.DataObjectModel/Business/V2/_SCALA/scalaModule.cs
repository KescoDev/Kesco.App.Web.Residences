using System;
using System.Xml;
using System.Text.RegularExpressions;
using System.Data.SqlClient;
using System.Data;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Buh;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Payments;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
using System.IO;
using System.Collections.Specialized;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2._SCALA
{
	public class scalaParameters
	{
		private V2.Buh.DirOU dir = null;
		private Kesco.Lib.Web.DocTypes.DocType dType = null;
		private string _dirElementID;
		private string _scalaType;

		private XmlDocument _xParameters = null;
		private string _buhID;

		private bool isDocument
		{
			get
			{
				bool _ret = false;
				SqlConnection cn=new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_Buh);
				SqlCommand cm =cn.CreateCommand();

				try
				{
					cm.CommandText = @"SELECT 1 FROM ТипыSCALA WHERE Тип='Документ' AND КодТипаScala=" + _scalaType;
					cn.Open();
					SqlDataReader dr = cm.ExecuteReader();
					_ret= dr.HasRows;

					dr.Close();
				}
				finally
				{
					if (cn!=null && cn.State==ConnectionState.Open) cn.Close();
				}

				return _ret;
			}
		}


		public SqlParameterCollection fillParameters(SqlParameterCollection col)
		{
			return fillParameters(col, false);
		}


		public SqlParameterCollection fillParameters(SqlParameterCollection col, bool documentPositions)
		{
			DataSet ds = new DataSet();

			SqlConnection cn=new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document);
			SqlCommand cm =cn.CreateCommand();

			try
			{
				if (!documentPositions)
				{
					if (!isDocument)
					{
						cm.CommandText = @"SELECT TOP 1 * FROM " + dir._Table ;
						cn.Open();
						SqlDataReader dr = cm.ExecuteReader();
						cm.CommandText += " WHERE " + dr.GetName(0)  + " = " + _dirElementID + " \n";


						scalaTypes st = new scalaTypes();
						string extendedQuery = st.getQuery(_scalaType);
						if (extendedQuery.Length>0)
							cm.CommandText += extendedQuery;

						cm.Parameters.Add("@"+dr.GetName(0),_dirElementID);
						dr.Close();
					}
					else
					{
						cm.CommandText = @"SELECT TOP 1 * FROM vwДокументы (nolock) WHERE КодДокумента=" + _dirElementID;
						cm.CommandText += @" SELECT TOP 1 * FROM vwДокументыДанные (nolock) WHERE КодДокумента=" + _dirElementID;

						if (dType!=null && !dType.Unavailable && dType._ViewName.Length>0)
							cm.CommandText += @" SELECT TOP 1 * FROM vw_Д_"+dType._ViewName+" WHERE КодДокумента=" + _dirElementID;
					}
				}
				else
				{
					cm.CommandText = @"SELECT TOP 1 * FROM Документы.dbo.vwДокументы (nolock) WHERE КодТипаДокумента="+dType._ID;
					if (_dirElementID.Substring(0,1).Equals("Р"))
					{
						cm.CommandText += " AND КодДокумента = (SELECT КодДокумента FROM Документы.dbo.vwДвиженияНаСкладах (nolock) WHERE 'Р'+CONVERT(VARCHAR,КодДвиженияНаСкладе)='" + _dirElementID +"')";
						cm.CommandText += @"SELECT 'Р'+CONVERT(VARCHAR,КодДвиженияНаСкладе) Код,*, ЦенаБезНДС*(1+Величина) ЦенаСНДС FROM Документы.dbo.vwДвиженияНаСкладах ДНС (nolock) INNER JOIN Справочники.dbo.СтавкиНДС СНДС ON ДНС.КодСтавкиНДС= СНДС.КодСтавкиНДС
												INNER JOIN Справочники.dbo.Ресурсы Р (nolock) ON ДНС.КодРесурса=Р.КодРесурса WHERE 'Р'+CONVERT(VARCHAR,КодДвиженияНаСкладе)='" + _dirElementID +"'"+
							" AND КодДокумента IN(SELECT КодДокумента FROM vwДокументы (nolock) WHERE КодТипаДокумента = "+dType._ID+")";
					}
					else if (_dirElementID.Substring(0,1).Equals("У"))
					{
						cm.CommandText += " AND КодДокумента = (SELECT КодДокумента FROM Документы.dbo.vwОказанныеУслуги (nolock) WHERE 'У'+CONVERT(VARCHAR,КодОказаннойУслуги='" + _dirElementID+"')";
						cm.CommandText +=@"SELECT 'У'+CONVERT(VARCHAR,КодОказаннойУслуги) Код,*, ЦенаБезНДС*(1+Величина) ЦенаСНДС FROM Документы.dbo.vwОказанныеУслуги ДНС (nolock) INNER JOIN Справочники.dbo.СтавкиНДС СНДС ON ДНС.КодСтавкиНДС= СНДС.КодСтавкиНДС INNER JOIN Справочники.dbo.Ресурсы Р ON ДНС.КодРесурса=Р.КодРесурса WHERE 'У'+CONVERT(VARCHAR,КодОказаннойУслуги='" + _dirElementID+"'"+
							" AND КодДокумента IN(SELECT КодДокумента FROM vwДокументы (nolock) WHERE КодТипаДокумента = "+dType._ID+")";
					}
				}

				SqlDataAdapter da = new SqlDataAdapter(cm);
				da.Fill(ds);

				foreach(DataTable dt in ds.Tables)
					for(int i=0;i< dt.Columns.Count;i++)
					{
						if (dt.Columns[i].Caption.Equals("КодДокумента")) _dirElementID = dt.Rows[0][i].ToString();
						if (col.Contains("@"+dt.Columns[i].Caption) && dt.Rows.Count>0)
						{
							XmlNode xn = null;
							if (_xParameters !=null) xn= _xParameters.SelectSingleNode(string.Format("PARAMETERS//{0}[@id='{1}']",dt.Columns[i].Caption, dt.Rows[0][0].ToString()));
							if (xn==null)
								col["@"+dt.Columns[i].Caption].Value = dt.Rows[0][i];
							else if (col["@"+dt.Columns[i].Caption].Value==null || col["@"+dt.Columns[i].Caption].Value.Equals(DBNull.Value))
								col["@"+dt.Columns[i].Caption].Value = xn.Attributes["value"].Value;
						}
					}
				V2.Docs.Doc d = new Doc(_dirElementID);
				if (col.Contains("@КодКонтрагента"))
					col["@КодКонтрагента"].Value = _buhID.Equals(d._Person1)?d._Person2:d._Person1;
				if (isDocument && !documentPositions)
				{
					switch(d._Type)
					{
						case Kesco.Lib.Web.DocTypes.DocType._TTN:
							V2.Docs.SCH.Nakladnaya ttn = new Nakladnaya(_dirElementID);
							if (col["@Сумма"].Value==null || col["@Сумма"].Value.Equals(DBNull.Value))
								col["@Сумма"].Value  = ttn.SummaNDSAll + ttn.SummaOutNDSAll;
							if (col.Contains("@СуммаРуб"))
								col["@СуммаРуб"].Value = col["@Сумма"].Value;
							if (col.Contains("@СуммаНДСРуб"))
								col["@СуммаНДСРуб"].Value = ttn.SummaNDSAll;
							if (col.Contains("@СуммаНДС") && (col["@СуммаНДС"].Value==null || col["@СуммаНДС"].Value.Equals(DBNull.Value)))
								col["@СуммаНДС"].Value = ttn.SummaNDSAll;

							break;
						case Kesco.Lib.Web.DocTypes.DocType._PlatezhnoePoruchenie:
							V2.Docs.Payments.PP p = new PP(_dirElementID);
							col["@КодВалюты"].Value  = "183";
							col["@СуммаРуб"].Value  = p.Summa;
							if (col.Contains("@СуммаНДСРуб"))
								col["@СуммаНДСРуб"].Value = p.SummaNDS;
							break;
					}

					string _parList = "";
					foreach(SqlParameter sp in col)
					{
						if (sp.Value==null || sp.Value.Equals(DBNull.Value))
							_parList+= "\n" + sp.ParameterName;
					}
					if (_parList.Length>0) throw new Log.DetailedException("Назаполнены параметры", new Exception(_parList),_parList);
				}
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				if (cn!=null && cn.State==ConnectionState.Open) cn.Close();
			}

			return col;
		}


		public scalaParameters(string scalaTypeID, string ouTypeID, string dirElementID, XmlDocument xParameters)
		{
			dir = 	new DirOU(ouTypeID);
			if (scalaTypeID.Equals("11") || scalaTypeID.Equals("12"))
				dType = new Kesco.Lib.Web.DocTypes.DocType("2145");
			else if (scalaTypeID.Equals("13") || scalaTypeID.Equals("14"))
				dType = new Kesco.Lib.Web.DocTypes.DocType("2066");

			_dirElementID = dirElementID;
			_scalaType = scalaTypeID;

			_buhID = System.Web.HttpContext.Current.Request.QueryString["buhid"];
			_xParameters = xParameters;
		}


		public scalaParameters(string scalaTypeID, string ouTypeID, string dirElementID)
		{
			dir = 	new DirOU(ouTypeID);
			if (scalaTypeID.Equals("11") || scalaTypeID.Equals("12"))
				dType = new Kesco.Lib.Web.DocTypes.DocType("2145");
			else if (scalaTypeID.Equals("13") || scalaTypeID.Equals("14"))
				dType = new Kesco.Lib.Web.DocTypes.DocType("2066");

			_dirElementID = dirElementID;
			_scalaType = scalaTypeID;

			_buhID = System.Web.HttpContext.Current.Request.QueryString["buhid"];
		}

	}


	public class scalaTypes
	{
		private DataTable _scalaTypes = null;
		public NameValueCollection scalaProcedures
		{
			get
			{
				return null;
			}
		}

		public string getQuery(string typeID)
		{
			fillTypes();
			string _ret = "";
			if (_scalaTypes==null || _scalaTypes.Rows.Count==0) return _ret;
			DataRow[] r = _scalaTypes.Select("КодТипаSCALA="+typeID);
			if (r.Length==1 && !r[0].IsNull("Запрос"))
				_ret = r[0]["Запрос"].ToString();
			return _ret;
		}

		public void getFillParameterCollection(string typeID, SqlParameterCollection col, string elementID)
		{
			getFillParameterCollection(typeID, col, elementID, false);
		}
		public void getFillParameterCollection(string typeID, SqlParameterCollection col, string elementID, bool documentPositions)
		{
			getFillParameterCollection(typeID, col, elementID, documentPositions, null);
		}


		public void getFillParameterCollection(string typeID, SqlParameterCollection col, string elementID, bool documentPositions, XmlDocument xParameters)
		{
			fillTypes();
			if (_scalaTypes==null || _scalaTypes.Rows.Count==0) return;
			DataRow[] r = _scalaTypes.Select("КодТипаSCALA="+typeID);
			if (r.Length==1 )
				col = new scalaParameters(r[0]["КодТипаSCALA"].ToString(), r[0]["КодСправочникаОУ"].ToString(), elementID, xParameters).fillParameters(col, documentPositions);

		}

		public string scalaProcedure(string typeID)
		{
			fillTypes();
			string _ret = null;
			if (_scalaTypes==null || _scalaTypes.Rows.Count==0) return _ret;
			DataRow[] r = _scalaTypes.Select("КодТипаSCALA="+typeID);
			if (r.Length==1 && !r[0].IsNull("Процедура"))
				_ret = r[0]["Процедура"].ToString();
			return _ret;
		}


		public void getProcedureParameters(string procedureName, SqlParameterCollection col, string scalaConnectionString)
		{
			SqlConnection cnSCALA=new SqlConnection(scalaConnectionString);
			if (cnSCALA !=null && cnSCALA.State != ConnectionState.Open) cnSCALA.Open();
			SqlCommand cm = cnSCALA.CreateCommand();
			cm.CommandText = "SELECT name FROM syscolumns WHERE id= (SELECT id FROM sysobjects WHERE name='"+procedureName+"' AND xtype='P')";
			SqlDataReader dr = null;
			try
			{
				dr = cm.ExecuteReader();
				while(dr.Read())
					col.Add(dr[0].ToString(),null);
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				if(dr!=null) dr.Close();
				if (cnSCALA!=null && cnSCALA.State==ConnectionState.Open) cnSCALA.Close();
			}

		}


		private void fillTypes()
		{
			_scalaTypes = new DataTable();
			SqlConnection cn=new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_Buh);
			SqlCommand cm =cn.CreateCommand();
			try
			{
				cm.CommandText = @"SELECT * FROM Бухгалтерия.dbo.ТипыSCALA";
				SqlDataAdapter da = new SqlDataAdapter(cm);
				da.Fill(_scalaTypes);
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				if (cn!=null && cn.State==ConnectionState.Open) cn.Close();
			}
		}

		public scalaTypes()
		{
			_scalaTypes = new DataTable();
		}

	}

	public class scalaModule :MarshalByRefObject
	{

		private V2.Docs.Doc d;
		private V2.PersonBuh b;
		private string hOp;
		private scalaTypes st = new scalaTypes();
		private XmlDocument xParameters = null;

		private bool thisBuhSaler
		{
			get{
				if (d != null && b!=null)
					return  d._Person1.Equals(b._ID);
				return false;
			}
		}


		public string getCurrentHozOp(string docID)
		{
			string _ret = "";
			if (b==null)
				if (System.Web.HttpContext.Current!=null && System.Web.HttpContext.Current.Request.QueryString["buhid"]!=null)
					b = new PersonBuh(System.Web.HttpContext.Current.Request.QueryString["buhid"], PersonBuh.TypeConfiguration.Бухгалтерия);
			if (b==null) return "";
			cnSCALA=null;
			if (cnSCALA !=null && cnSCALA.State != ConnectionState.Open) cnSCALA.Open();
			SqlCommand cm = cnSCALA.CreateCommand();
			cm.CommandText = @"SELECT Параметр FROM Документы WHERE КодЭлементаОУ=@КодДокумента";
			cm.Parameters.Add("@КодДокумента", docID);

			try
			{
				object o =  cm.ExecuteScalar();
				if (o!=null) _ret = o.ToString();
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				if (cnSCALA!=null && cnSCALA.State==ConnectionState.Open) cnSCALA.Close();
			}
			return _ret;
		}

		public bool documentIsExported
		{
			get
			{
				bool _ret = false;
				string id = "";
				if (d !=null) id = d._ID;
				else id=System.Web.HttpContext.Current.Request.QueryString["docid"];
					//d = new Kesco.Business.V2.Docs.Doc(System.Web.HttpContext.Current.Request.QueryString["docid"])
				cnSCALA=null;
				if (cnSCALA !=null && cnSCALA.State != ConnectionState.Open) cnSCALA.Open();
				SqlCommand cm = cnSCALA.CreateCommand();
				cm.CommandText = @"SELECT 1 FROM Документы WHERE КодЭлементаОУ=@КодДокумента";
				cm.Parameters.Add("@КодДокумента", id);

				SqlDataReader dr = null;
				try
				{
					dr = cm.ExecuteReader();
					_ret = dr.HasRows;
				}
				catch( Exception ex )
				{
					throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
				}
				finally
				{
					if (dr !=null) dr.Close();
					if (cnSCALA!=null && cnSCALA.State==ConnectionState.Open) cnSCALA.Close();
				}
				return _ret;
			}
		}

		public string RenderDocumentState(string docID)
		{
			TextWriter w = new StringWriter();
			if (b==null)
				if (System.Web.HttpContext.Current!=null && System.Web.HttpContext.Current.Request.QueryString["buhid"]!=null)
					b = new PersonBuh(System.Web.HttpContext.Current.Request.QueryString["buhid"], PersonBuh.TypeConfiguration.Бухгалтерия);
			if (b==null) return "";
			cnSCALA=null;
			if (cnSCALA !=null && cnSCALA.State != ConnectionState.Open) cnSCALA.Open();
			SqlCommand cm = cnSCALA.CreateCommand();
			cm.CommandText = @"SELECT * FROM Документы WHERE КодЭлементаОУ=@КодДокумента";
			cm.Parameters.Add("@КодДокумента", docID);

			SqlDataReader dr  = null;
			try
			{
				dr  = cm.ExecuteReader();
				if (dr.HasRows)
				{
					w.Write("<TABLE>");
					while(dr.Read())
					{
						w.Write("<TR><TD>Код:</TD><TD>{0}</TD></TR>",dr[0].ToString());
						w.Write("<TR><TD>Дата переноса/обновления:</TD><TD>{0}</TD></TR>", ((DateTime)dr[7]).ToLocalTime().ToString());
					}
					w.Write("</TABLE>");
				}
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				if (dr !=null) dr.Close();
				if (cnSCALA!=null && cnSCALA.State==ConnectionState.Open) cnSCALA.Close();
			}
			return w.ToString();
		}

		
		private SqlConnection cnSCALA=null;
		private SqlConnection cnDocument=null;

		public void syncDocument(string docID, string buhID, string h)
		{
			syncDocument(docID,buhID,h, null);
		}

		public void syncDocument(string docID, string buhID, string h, XmlDocument x)
		{
			xParameters = x;
			d=new Doc(docID);
			b=new PersonBuh(buhID, PersonBuh.TypeConfiguration.Бухгалтерия);
			cnSCALA=null;
			hOp = h;
			ScaHozOp ho = new ScaHozOp(hOp);

			if (thisBuhSaler)
				syncPersonSL(d._Person1.Equals(b._ID)?d._Person2:d._Person1);
			else
				syncPersonPL(d._Person1.Equals(b._ID)?d._Person2:d._Person1);

			try
			{
				if (ho._Role.Equals("2"))
				{
					switch (d._Type)
					{
						case "2066": //Платёжное поручение
							syncPayment_IN(docID);
							break;

						case "2145": //ТТН
							syncAcc_Transactions(docID, x);
							syncVAT_Transactions(docID, x);
							syncTTN_IN(docID);

							break;
						default:
							break;
					}
				}
				else
				{
					foreach(string s in getResourceCollection(docID))
						syncResource(s);

					switch (d._Type)
					{
						case "2066": //Платёжное поручение
							syncPayment_OUT(docID);
							break;

						case "2145": //ТТН

							syncTTN_OUT(docID);

							break;
						default:
							break;
					}
				}


			}
			finally
			{
				if (cnSCALA!=null && cnSCALA.State==ConnectionState.Open) cnSCALA.Close();
			}

		}

		private void syncAcc_Transactions(string docID, XmlDocument x)
		{
			XmlNodeList xnl= x.SelectNodes("PARAMETERS//СчетУчета");
			System.Collections.Hashtable ht = new System.Collections.Hashtable();
			foreach(XmlNode xn in xnl)
				if (!ht.ContainsKey(xn.Attributes["id"].Value))
					ht.Add(xn.Attributes["id"].Value,  Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(xn.Attributes["summa"].Value));
			else
					ht[xn.Attributes["id"].Value] = (decimal)ht[xn.Attributes["id"].Value]+  Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(xn.Attributes["summa"].Value);

			foreach(string s in ht.Keys)
			{
				System.Collections.Hashtable ht1 = new System.Collections.Hashtable();
				ht1.Add("СчетУчета", s);
				ht1.Add("Тип", "0");
				ht1.Add("Сумма", ht[s]);
				syncElement("11", docID, "sp_СФВходящаяPL04", ht);
			}

		}

		private void syncVAT_Transactions(string docID, XmlDocument x)
		{
			DataTable dt = new DataTable();
			SqlConnection cnn = null;
			SqlCommand cm1 = null;
			try
			{
				cnn = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document);
				cnn.Open();

				cm1 = cnn.CreateCommand();

				cm1.CommandText = @"SELECT 'Р'+CONVERT(VARCHAR,КодДвиженияНаСкладе) Код, СуммаНДС, Всего
									FROM Документы.dbo.vwДвиженияНаСкладах (nolock) WHERE КодДокумента=@docID
										UNION
										SELECT 'У'+CONVERT(VARCHAR,КодОказаннойУслуги) Код, СуммаНДС, Всего
									FROM Документы.dbo.vwОказанныеУслуги (nolock) WHERE КодДокумента=@docID";
				cm1.Parameters.Add("@docID", docID);
				SqlDataAdapter da = new SqlDataAdapter(cm1);
				da.Fill(dt);
				//xn= _xParameters.SelectSingleNode(string.Format("PARAMETERS//{0}[@id='{1}']",dt.Columns[i].Caption, dt.Rows[0][0].ToString()));
				dt.Columns.Add(new DataColumn("КодСтавкиНДС"));

				foreach(DataRow dr in dt.Rows)
				{
					XmlNode xn= x.SelectSingleNode(string.Format("PARAMETERS//КодСтавкиНДС[@id='{0}']",dr[0].ToString()));
					dr["КодСтавкиНДС"] = xn.Attributes["value"].Value;
				}

				dt.DefaultView.Sort ="КодСтавкиНДС";

				string _vat = "";
				int i = 0;
				foreach(DataRow dr in dt.Rows)
				{

					if  (!dr["КодСтавкиНДС"].Equals(_vat))
					{
						System.Collections.Hashtable ht = new System.Collections.Hashtable();
						double СуммаНДС = double.Parse(dt.Compute("Sum(СуммаНДС)", "КодСтавкиНДС="+dr["КодСтавкиНДС"].ToString()).ToString());
						double Всего = double.Parse(dt.Compute("Sum(Всего)", "КодСтавкиНДС="+dr["КодСтавкиНДС"].ToString()).ToString());
						ht.Add("Сумма", Всего);
						ht.Add("СуммаНДС", СуммаНДС);
						ht.Add("СтавкаНДС", dr["КодСтавкиНДС"].ToString());
						ht.Add("Порядок", i);
						syncElement("11", docID, "sp_СФВходящаяPL17_VAT", ht);
						i++;
					}

					_vat = dr["КодСтавкиНДС"].ToString();
				}
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm1 );
			}
			finally
			{
				cnn.Close();
			}
		}

		private void syncPayment_IN(string id)
		{

			documentMain("13", id);
		}

		private void syncPayment_OUT(string id)
		{

			documentMain("14", id);
		}

		private void syncTTN_IN(string id)
		{
			documentMain("11", id);
		}

		private void syncTTN_OUT(string id)
		{
			documentPositions("12", id);
			documentMain("12", id);

		}

		private void documentPositions(string typeID, string id)
		{
			string mainProcedure = st.scalaProcedure(typeID);

			cnSCALA=null;
			if (cnSCALA !=null && cnSCALA.State != ConnectionState.Open) cnSCALA.Open();

			SqlCommand cm = cnSCALA.CreateCommand();
			SqlDataReader dr = null;
			SqlConnection cnn = null;
			try
			{
				cm.CommandText = "SELECT name FROM dbo.sysobjects WHERE xtype ='P' AND  name like '"+mainProcedure+"%_POS' ORDER BY LEN(name)";
				dr = cm.ExecuteReader();
				cnn = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document);
				cnn.Open();
				while(dr.Read())
				{

					SqlCommand cm1 = cnn.CreateCommand();
					SqlDataReader dr1 = null;
					try
					{
						cm1.CommandText = @"SELECT 'Р'+CONVERT(VARCHAR,КодДвиженияНаСкладе) Код FROM Документы.dbo.vwДвиженияНаСкладах  (nolock)
								WHERE КодДокумента=@КодДокумента
								UNION
								SELECT 'У'+CONVERT(VARCHAR,КодОказаннойУслуги) Код FROM Документы.dbo.vwОказанныеУслуги (nolock)
								WHERE КодДокумента=@КодДокумента";
						cm1.Parameters.Add("@КодДокумента", id);
						dr1 = cm1.ExecuteReader();
						while(dr1.Read()) syncElement(typeID, dr1[0].ToString(),dr[0].ToString());
					}
					catch( Exception ex )
					{
						throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
					}
					finally
					{
						dr1.Close();
					}
				}
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				dr.Close();
				cnSCALA.Close();
				cnn.Close();
			}
		}


		private void documentMain(string typeID, string id)
		{
			string mainProcedure = st.scalaProcedure(typeID);

			cnSCALA=null;
			if (cnSCALA !=null && cnSCALA.State != ConnectionState.Open) cnSCALA.Open();
			SqlCommand cm = cnSCALA.CreateCommand();
			cm.CommandText = "SELECT name FROM dbo.sysobjects WHERE xtype ='P' AND  (name = '"+mainProcedure+"' OR name like '"+mainProcedure+"-%') ORDER BY LEN(name)";
			SqlDataReader dr = cm.ExecuteReader();
			while(dr.Read())
				syncElement(typeID, id,dr[0].ToString());
			dr.Close();
			cnSCALA.Close();
		}


		private StringCollection getResourceCollection(string docid)
		{
			StringCollection col = new StringCollection(); //=  Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_value);
			cnDocument=new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document);
			SqlCommand cm =null;
			SqlDataReader dr = null;
			try
			{
				if (cnDocument !=null && cnDocument.State != ConnectionState.Open)	cnDocument.Open();
				cm = cnDocument.CreateCommand();
				cm.CommandText = @"SELECT КодДвиженияНаСкладе Код, РесурсРус, 0 Услуги, КодРесурса FROM vwДвиженияНаСкладах (nolock)
									WHERE КодДокумента=@docID
									UNION
									SELECT КодОказаннойУслуги Код, РесурсРус, 1 Услуги, КодРесурса FROM vwОказанныеУслуги (nolock)
									WHERE КодДокумента=@docID";
				cm.Parameters.Add("@docID",docid);
				dr = cm.ExecuteReader();
				while(dr.Read())
					col.Add(dr["КодРесурса"].ToString());
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				if (dr!=null) dr.Close();
				if (cnDocument!=null && cnDocument.State==ConnectionState.Open) cnDocument.Close();
			}
			return col;
		}

		public void syncWareHouse(string id, string buhID)
		{
			b = new PersonBuh(buhID, PersonBuh.TypeConfiguration.Бухгалтерия);
			syncWareHouse(id);
		}

		public void syncWareHouse(string id)
		{
			syncElement("7", id);
		}

		public void syncResource(string id, string buhID)
		{
			b = new PersonBuh(buhID, PersonBuh.TypeConfiguration.Бухгалтерия);
			syncResource(id);
		}

		public void syncResource(string id)
		{
			syncElement("10", id);
		}

		public void syncPersonPL(string id, string buhID)
		{
			b = new PersonBuh(buhID, PersonBuh.TypeConfiguration.Бухгалтерия);
			syncPersonPL(id);
		}

		public void syncPersonPL(string id)
		{
			syncElement("8", id);
		}

		public void syncPersonSL(string id, string buhID)
		{
			b = new PersonBuh(buhID, PersonBuh.TypeConfiguration.Бухгалтерия);
			syncPersonSL(id);
		}

		public void syncPersonSL(string id)
		{
			syncElement("9", id);
		}

		public void syncCurrency(string id)
		{
			syncElement("15", id);
		}
		public void syncBank(string id)
		{
			syncElement(V2.Buh.СправочникиSca.Банки, id);
		}
		public void syncBank(string id, string buhID)
		{
			b = new PersonBuh(buhID, PersonBuh.TypeConfiguration.Бухгалтерия);
			syncBank(id);
		}

		private void syncElement(V2.Buh.СправочникиSca typeID, string id)
		{
			syncElement(((int)typeID).ToString(), id);
		}

		private void syncElement(string typeID, string id)
		{
			syncElement(typeID, id, null);
		}

		private void syncElement(string typeID, string id, string procedureName)
		{
			syncElement(typeID, id, procedureName, null);

		}

		private void syncElement(string typeID, string id, string procedureName, System.Collections.Hashtable ht)
		{
			if (b==null) throw new Exception("Бухгалтерия неуказана или параметры SCALA бухгалтерии не настроены");
			cnSCALA=null;
			if (cnSCALA !=null && cnSCALA.State != ConnectionState.Open) cnSCALA.Open();
			SqlCommand cm = cnSCALA.CreateCommand();
			cm.CommandType = CommandType.StoredProcedure;
			cm.CommandText = st.scalaProcedure(typeID);
			if (procedureName != null)	cm.CommandText = procedureName;

			st.getProcedureParameters(cm.CommandText, cm.Parameters, "");
			cm.Parameters["@КодКомпании"].Value = 0;
			if (cm.Parameters.Contains("@КодХозоперации") && hOp.Length>0)
				cm.Parameters["@КодХозоперации"].Value = hOp;

			if (ht!=null)
				foreach(string key in ht.Keys)
					cm.Parameters["@"+key].Value = ht[key];

			if (Regex.IsMatch(cm.CommandText,"_POS$"))
				st.getFillParameterCollection(typeID,cm.Parameters, id, true, xParameters);
			else
				st.getFillParameterCollection(typeID,cm.Parameters, id);

			try
			{
				cm.ExecuteScalar();
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( "Ошибка при вызове процедуры синхронизации", ex, cm );
			}
			finally
			{
				if (cnSCALA!=null && cnSCALA.State==ConnectionState.Open) cnSCALA.Close();
			}
		}


		public scalaModule(string buhID)
		{
			b = new PersonBuh(buhID, PersonBuh.TypeConfiguration.Бухгалтерия);
		}

		public scalaModule()
		{
		}

	}
}
