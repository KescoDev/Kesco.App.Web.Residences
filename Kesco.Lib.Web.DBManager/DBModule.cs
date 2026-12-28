using System;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using Kesco.Lib.Log;


namespace Kesco.Lib.Web.DBManager
{
	public delegate void SqlCommandInitializer(SqlCommand command, object context);

	public delegate void FillByIDDelegate(DataTable dt, int id);

	public delegate void FindDelegate(DSO filter, int[] ids, ref int startRecord, ref int maxRecords, DataTable dt);


	public interface IReaderListener
	{
		void OnRead(IDataReader reader);
	}


	public class ReaderListener : IReaderListener
	{
		protected int index;

		public int Index
		{
			get { return index; }
		}


		public virtual void OnRead(IDataReader r)
		{
			Process(r);
			index++;
		}


		public virtual void Process(IDataReader r)
		{
			//Dosomething
		}


		public ReaderListener()
		{
			index = 0;
		}
	}


	public class PagedReaderListener : ReaderListener
	{
		private int pageSize;
		private int pageIndex;


		public override void OnRead(IDataReader r)
		{
			if (index >= pageIndex*pageSize && index < (pageIndex + 1)*pageSize) Process(r);
			index++;
		}


		public PagedReaderListener(int pageSize, int pageIndex) : base()
		{
			this.pageSize = pageSize;
			this.pageIndex = pageIndex;
		}
	}


	public class ReaderHelper : IDisposable
	{
		private IDataReader reader;

		public IDataReader Reader
		{
			get { return reader; }
		}


		public DateTime GetDateTime(string name)
		{
			// TODO: эта операция затратна, надо как-то изменить
			int index = reader.GetOrdinal(name);
			return reader.IsDBNull(index) ? DateTime.MaxValue : reader.GetDateTime(index);
		}


		public int GetInt32(string name)
		{
			int index = reader.GetOrdinal(name);
			return reader.IsDBNull(index) ? int.MaxValue : reader.GetInt32(index);
		}


		public string GetString(string name)
		{
			int index = reader.GetOrdinal(name);
			return reader.IsDBNull(index) ? string.Empty : reader.GetString(index);
		}


		public decimal GetDecimal(string name)
		{
			int index = reader.GetOrdinal(name);
			return reader.IsDBNull(index) ? decimal.MaxValue : reader.GetDecimal(index);
		}


		public ReaderHelper(IDataReader reader)
		{
			this.reader = reader;
		}

		#region IDisposable Members

		public void Dispose()
		{
			reader.Dispose();
		}

		#endregion
	}


	public class DBModule : MarshalByRefObject
	{
		private DateTime creationTime;
		private string connectionString;
		protected NameValueCollection parameters;

		public static string GetConnectionString(string server, string database)
		{
			return string.Format("data source={0};initial catalog={1};integrated security=SSPI;Current Language=Russian;", server, database);
		}

		public static Priority GetSqlExceptionPriority(Exception ex)
		{
			Priority p = Priority.Error;
			if(ex is SqlException)
				switch ((ex as SqlException).Number)
				{
					case -2:	// TimeoutExpired
					case 2:		// NotRunningServer
					case 17:	// ServerDBNotExistOrAccessDenied
					case 53:	// ConnectionFailure
					case 229:	// AccessDenied
					case 230:
					case 1205:	// DeadLockDetected
					case 4060:	// RequestedDataBaseNotAvaliable
					case 10054:	// RemoteHostUnreachable
					case 18456:
						p = Priority.ExternalError;
						break;
				}
			return p;
		}

		public string ConnectionString
		{
			get { return connectionString; }
		}

		public DBModule()
		{
			// Конструктор для удаленной активации
			creationTime = DateTime.Now;
		}

		public NameValueCollection GetParameters()
		{
			return parameters;
		}

		public void Find( string query, DataTable dt )
		{
			if( query.Length == 0 ) return;

			SqlCommand cmd = new SqlCommand( query );
			Find( cmd, dt );
		}


		public void Find( SqlCommand cmd, DataTable dt )
		{
			if( cmd == null ) return;

			cmd.Connection = new SqlConnection( connectionString );

			try
			{
				SqlDataAdapter da = new SqlDataAdapter( cmd );
				da.Fill( dt );
			}
			catch( Exception ex )
			{
				throw new DetailedException( ex.Message, ex, cmd, GetSqlExceptionPriority(ex) );
			}
		}


		public SqlDataReader GetReader( string query )
		{
			return GetReader( new SqlCommand(query) );
		}


		public SqlDataReader GetReader( SqlCommand cmd )
		{
			if (cmd == null) return null;

			SqlDataReader dr = null;
			cmd.Connection = new SqlConnection(ConnectionString);

			try
			{
				cmd.Connection.Open();
				dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);
			}
			catch (Exception ex)
			{
				if( dr != null && !dr.IsClosed ) dr.Close();
				throw new DetailedException(ex.Message, ex, cmd, GetSqlExceptionPriority(ex));
			}

			return dr;
		}


		public ReaderHelper GetReaderHelper(string query)
		{
			return new ReaderHelper(GetReader(query));
		}


		public void Find(DSO filter, DataTable dt)
		{
			SqlDataAdapter da = new SqlDataAdapter();
			da.SelectCommand = filter.GetSqlCommand();
			da.SelectCommand.Connection = new SqlConnection(connectionString);
			try
			{
				da.Fill(dt);
			}
			catch (Exception ex)
			{
				throw new DetailedException(ex.Message, ex, da.SelectCommand, GetSqlExceptionPriority(ex));
			}
		}


		public void Find(DSO filter, int[] ids, ref int startRecord, ref int maxRecords, DataTable dt)
		{
			Find(filter.GetSqlCommand(), ids, ref startRecord, ref maxRecords, dt);
		}


		protected void Find(SqlCommand cm, int[] ids, ref int startRecord, ref int maxRecords, DataTable dt)
		{
			cm.Connection = new SqlConnection(ConnectionString);

			SqlDataReader r = null;
			object[] values = null;
			int i = 0;
			int n = 0;
			try
			{
				cm.Connection.Open();
				r = cm.ExecuteReader();

				if (dt != null)
				{
					dt.BeginLoadData();
					if (dt.Columns.Count == 0)
					{
						foreach (DataRow row in r.GetSchemaTable().Rows)
						{
							dt.Columns.Add((string) row["ColumnName"], (Type) row["DataType"]);
						}
					}

					values = new object[r.FieldCount];
				}
				while (r.Read())
				{
					if (startRecord <= i && n < maxRecords)
					{
						ids[n] = (int) r[0];

						if (dt != null)
						{
							r.GetValues(values);
							dt.LoadDataRow(values, true);
						}
						n++;
					}
					i++;
				}
				if (dt != null) dt.EndLoadData();
			}
			catch (Exception ex)
			{
				throw new DetailedException(ex.Message, ex, cm, GetSqlExceptionPriority(ex));
			}
			finally
			{
				if (r != null) r.Close();
				cm.Connection.Close();
			}

			startRecord = i;
			maxRecords = n;
		}


		public void ExecuteReader(string cmdText, IReaderListener listener)
		{
			SqlDataReader r = null;
			SqlCommand cm = new SqlCommand(cmdText);
			cm.Connection = new SqlConnection(ConnectionString);
			try
			{
				cm.Connection.Open();
				r = cm.ExecuteReader();
				while (r.Read()) listener.OnRead(r);
			}
			catch (Exception ex)
			{
				throw new DetailedException(ex.Message, ex, cm, GetSqlExceptionPriority(ex));
			}
			finally
			{
				if (r != null) r.Close();
				cm.Connection.Close();
			}
		}


		public string ExecuteScalar(string cmdText)
		{
			return ExecuteScalar(cmdText, null, null);
		}

		public string ExecuteScalar(string cmdText, SqlCommandInitializer commandInitializer, object context)
		{
			SqlCommand cm = new SqlCommand(cmdText);
			cm.Connection = new SqlConnection(ConnectionString);
			
			if (commandInitializer != null) 
				commandInitializer(cm, context);

			try
			{
				cm.Connection.Open();
				object obj = cm.ExecuteScalar();
				if (obj == null) return null;
				else if (obj == DBNull.Value) return "";
                else return Kesco.Lib.Web.ConvertExtention.Convert.Object2Str(obj);
			}
			catch (Exception ex)
			{
				throw new DetailedException(ex.Message, ex, cm, GetSqlExceptionPriority(ex));
			}
			finally
			{
				cm.Connection.Close();
			}
		}

		public void ExecuteNonQuery(string cmdText, SqlCommandInitializer commandInitializer, object context)
		{
			SqlCommand cm = new SqlCommand(cmdText);
			cm.Connection = new SqlConnection(ConnectionString);
			
			if (commandInitializer != null) 
				commandInitializer(cm, context);

			try
			{	
				cm.Connection.Open();
				cm.ExecuteNonQuery();
			}
			catch (Exception ex)
			{
				throw new DetailedException(ex.Message, ex, cm, GetSqlExceptionPriority(ex));
			}
			finally
			{
				cm.Connection.Close();
			}
		}

		protected virtual void Init()
		{
			parameters.Add("creationTime", creationTime.ToString());
			parameters.Add("appDomain", AppDomain.CurrentDomain.FriendlyName);
			parameters.Add("host", Dns.GetHostName());
			parameters.Add("connectionString", connectionString);
		}


		public DBModule(string connectionString)
		{
			this.connectionString = connectionString;
			this.creationTime = DateTime.Now;
			parameters = new NameValueCollection();
			Init();
		}
	}
}