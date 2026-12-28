using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Collections;
using Kesco.Lib.Log;


namespace Kesco.Lib.Web.DataObjectModel.Data
{
	/// <summary>
	/// Базовый класс DAL-компонента
	/// </summary>
	public class DALC : LocalObject
	{
		protected const int cmdTimeout = 60; // таймаут в секундах

		protected string connectionString;

		protected string tableName = "БазаДанных.dbo.Таблица";

		protected string idField = "Код";
		protected string nameField = "Имя";
		protected string editorField = "Изменил";
		protected string editedField = "Изменено";
		protected string descriptionField = "Описание";

		protected string countField = "Count";
		protected string identityField = "_Identity";

		public DALC(string connectionString) : base()
		{
			this.connectionString = connectionString;
		}

		#region Accessors

		public string TableName
		{
			get { return tableName; }
		}

		public string IDField
		{
			get { return idField; }
		}

		public string NameField
		{
			get { return nameField; }
		}

		public string DescriptionField
		{
			get { return descriptionField; }
		}
		

		public string EditedField
		{
			get { return editedField; }
		}

		public string EditorField
		{
			get { return editorField; }
		}

		public string CountField
		{
			get { return countField; }
		}

		#endregion

		#region Get Data

		public object GetField(string field, int id)
		{
			SqlCommand cmd = new SqlCommand(
				"SELECT " +
					field +
				" FROM " + tableName +
				" WHERE " + idField + " = @ID",
				new SqlConnection(connectionString));

			AddParam(cmd, "@ID", SqlDbType.Int, id);

			return CMD_GetField(cmd, field);
		}

		public DataRow GetRow(int id)
		{
			SqlDataAdapter cmd = new SqlDataAdapter();
			cmd.SelectCommand = new SqlCommand(
				"SELECT TOP 1 * FROM " + tableName + " WHERE " + idField + " = @ID",
				new SqlConnection(connectionString));

			AddParam(cmd.SelectCommand, "@ID", SqlDbType.Int, id);

			return CMD_GetFirstRow(cmd);
		}

		public string GetEditor(int id, bool fullName)
		{
			object result = GetField(editorField, id);

			if (result != null)
			{
				Corporate.EmployeeDALC empDALC = new Corporate.EmployeeDALC(connectionString);
				return empDALC.GetEmployee((int)result, fullName);
			}
			else
				return null;
		}

		public DataSet GetData(string query)
		{
			SqlDataAdapter cmd = new SqlDataAdapter();
			cmd.SelectCommand = new SqlCommand(
				query,
				new SqlConnection(connectionString));

			DataSet ds = CMD_FillDS(cmd);
			return ds;
		}

		#endregion

		#region Change Data

		public bool SetField(string field, SqlDbType type, int id, object val)
		{
			SqlCommand cmd = new SqlCommand(
				"UPDATE " + tableName +
				" SET " + field + " = @Value" +
				" WHERE " + idField + " = @ID",
				new SqlConnection(connectionString));

			if (type == SqlDbType.Bit)
				val = ((bool)val ? 1 : 0);

			AddParam(cmd, "@Value", type, val);
			AddParam(cmd, "@ID", SqlDbType.Int, id);

			return CMD_Exec(cmd);
		}

		public virtual bool Rename(int id, string name)
		{
			return SetField(nameField, SqlDbType.VarChar, id, name);
		}

		public virtual bool Delete(int id)
		{
			SqlCommand cmd = new SqlCommand(
				"DELETE FROM " + tableName + " WHERE " + idField + " = @ID",
				new SqlConnection(connectionString));

			AddParam(cmd, "@ID", SqlDbType.Int, id);

			return CMD_Exec(cmd);
		}

		#endregion

		#region CMD_Get...

		protected DataRow CMD_GetFirstRow(SqlDataAdapter cmd)
		{
			cmd.SelectCommand.CommandTimeout = cmdTimeout;

			try
			{
				DataSet ds = new DataSet();
				cmd.Fill(ds);

				if (ds != null && ds.Tables.Count > 0)
				{
					DataTable dt = ds.Tables[0];
					if (dt.Rows.Count > 0)
						return dt.Rows[0];
				}
			}
			catch (SqlException sqlEx)
			{
				ProcessSqlEx(sqlEx, cmd.SelectCommand.CommandText);
			}
			catch (Exception ex)
			{
				ErrorMessage(ex, "CMD_GetFirstRow");
			}

			return null;
		}

		protected int CMD_GetCount(SqlCommand cmd)
		{
			object obj = CMD_GetField(cmd, countField);
			if (obj is int)
				return (int)obj;
			else
				return 0;
		}

		protected int CMD_GetCountField(SqlCommand cmd, string field)
		{
			object obj = CMD_GetField(cmd, field);
			if (obj is int)
				return (int)obj;
			else
				return 0;
		}

		protected object CMD_GetField(SqlCommand cmd, string field)
		{
			cmd.CommandTimeout = cmdTimeout;

			try
			{
				cmd.Connection.Open();
				return cmd.ExecuteScalar();
			}
			catch (SqlException sqlEx)
			{
				ProcessSqlEx(sqlEx, cmd.CommandText);
			}
			catch (Exception ex)
			{
				ErrorMessage(ex, "CMD_GetField");
			}
			finally
			{
				cmd.Connection.Close();
			}

			return null;
		}

		#endregion

		#region CMD_FillDS

		protected DataSet CMD_FillDS(SqlDataAdapter cmd)
		{
			return CMD_FillDS(cmd, tableName);
		}

		protected DataSet CMD_FillDS(SqlDataAdapter cmd, string table)
		{
			cmd.SelectCommand.CommandTimeout = cmdTimeout;

			try
			{
				/*			SqlCommand scd = new SqlCommand(
								//"SET CONCAT_NULL_YIELDS_NULL OFF " +
								"Set arithabort ON ",
								cmd.SelectCommand.Connection);
							scd.Connection.Open();
							scd.ExecuteNonQuery();*/

				DataSet ds = new DataSet();
				cmd.Fill(ds, table);
				return ds;
				/*				if(scd.Connection.State == ConnectionState.Open)
									scd.Connection.Close();
								scd.Dispose();
				*/			}
			catch (SqlException sqlEx)
			{
				string parametersString = "";
				for(int i = 0; i< cmd.SelectCommand.Parameters.Count; i++)
				{
					parametersString += cmd.SelectCommand.Parameters[i].ParameterName + " = " + cmd.SelectCommand.Parameters[i].Value.ToString() + "\n";
				}
				ProcessSqlEx(sqlEx, cmd.SelectCommand.CommandText + "\nParameters:\n" + parametersString);
			}
			catch (InvalidOperationException ioEx)
			{
				ErrorMessage( ioEx, "CMD_FillDS", false);
			}
			catch (Exception ex)
			{
				ErrorMessage( ex, "CMD_FillDS");
			}
			return null;
		}

		#endregion

		#region CMD_Exec

		protected bool CMD_Exec(SqlCommand cmd)
		{
			return CMD_Exec( cmd, false, cmdTimeout);
		}

		protected bool CMD_ExecNoError(SqlCommand cmd)
		{
			cmd.CommandTimeout = cmdTimeout;

			try
			{
				cmd.Connection.Open();
				cmd.ExecuteNonQuery();
				return true;
			}
			catch
			{
			}
			finally
			{
				cmd.Connection.Close();
				cmd.Dispose();
			}

			return true;
		}


		protected bool CMD_Exec(SqlCommand cmd, bool throwError)
		{
			return CMD_Exec( cmd, false, cmdTimeout);
		}

		protected bool CMD_Exec(SqlCommand cmd, bool throwError, int timeOut)
		{
			cmd.CommandTimeout = timeOut;

			try
			{
				cmd.Connection.Open();
				cmd.ExecuteNonQuery();
				return true;
			}
			catch (SqlException sqlEx)
			{
				string paramStr = "";
				if(cmd.Parameters.Count > 0)
				{
					paramStr = "\nParameters: ";
					for(int i = 0; i < cmd.Parameters.Count; i++)
					{
						paramStr += "\n" + cmd.Parameters[i].ParameterName + ": " + cmd.Parameters[i].Value.ToString();
					}
				}
				ProcessSqlEx(sqlEx, cmd.CommandText + paramStr, throwError);
			}
			catch (InvalidOperationException ioEx)
			{
				ErrorMessage( throwError, ioEx, "CMD_Exec", false);
			}
			catch (Exception ex)
			{
				ErrorMessage( throwError, ex, "CMD_Exec");
			}
			finally
			{
				cmd.Connection.Close();
				cmd.Dispose();
			}

			return false;
		}

		protected int CMD_ExecID(SqlCommand cmd, int id)
		{
			if (id != 0)
				CMD_Exec(cmd, false);
			else
			{
				object obj = CMD_GetField(cmd, identityField);
				if (obj is int)
					id = (int)obj;
			}

			return id;
		}

		protected decimal CMD_ExecID(SqlCommand cmd, decimal id)
		{
			if (id != 0)
				CMD_Exec(cmd, false);
			else
			{
				object obj = CMD_GetField(cmd, identityField);
				if (obj is decimal)
					id = (decimal)obj;
			}

			return id;
		}

		protected decimal CMD_ExecID(SqlCommand cmd)
		{
			return CMD_ExecID(cmd, (decimal)0);
		}

		#endregion

		#region Add Param

		protected void AddParam(SqlCommand cmd, string name, SqlDbType type, object val)
		{
			if (!cmd.Parameters.Contains(name))
			{
				SqlParameter param = new SqlParameter(name, type);
				param.Value = val;
				cmd.Parameters.Add(param);
			}
			else
			{
				SqlParameter param = cmd.Parameters[cmd.Parameters.IndexOf(name)];
				param.SqlDbType = type;
				param.Value = val;
			}
		}

		#endregion

		#region Errors & Exceptions

		protected void ProcessSqlEx(SqlException sqlEx, string sql)
		{
			ProcessSqlEx( sqlEx, sql, false);
		}

		protected void ProcessSqlEx(SqlException sqlEx, string sql, bool throwError)
		{
			if(sqlEx.Number != 50000 && sqlEx.Number != 229 && sqlEx.Number != 6005 && sqlEx.Number != 11)
			{
				Kesco.Lib.Log.Logger.WriteEx( new DetailedException( sqlEx.Message, sqlEx, sql ) );
			}
			try
			{
				if (sqlEx.Number == 229)
					MessageBox.Show("У вас недостаточно прав для выполнения этой операции." + System.Environment.NewLine + System.Environment.NewLine + sqlEx.Message, "Ошибка: Отказано в доступе");
				else if(sqlEx.Number == 6005)
				{
					MessageBox.Show("Сервер перезапускается.\nС Архивом можно будет работать через одну-две минуты", "Ошибка: Отказано в доступе");
				}
				else if(sqlEx.Number == 11)
					MessageBox.Show("Сервер не доступен.","Ошибка: нет доступа");
				else
					if(throwError)
				{
					throw sqlEx;
				}
				else
				{
					MessageBox.Show( sqlEx.Message, "Ошибка выполнения" );
				}
			}
			catch( SqlException ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex );
			}
		}

		protected void ErrorMessage(bool throwError, Exception ex, string source)
		{
			ErrorMessage( throwError, ex, source, true);
		}

		protected void ErrorMessage( Exception ex, string source)
		{
			ErrorMessage( false, ex, source, true);
		}

		protected void ErrorMessage( Exception ex, string source, bool write)
		{
			ErrorMessage( false, ex, source, write);
		}
		protected void ErrorMessage( bool throwError, Exception ex, string source, bool write)
		{
			if(ex is SqlException)
				ProcessSqlEx(( SqlException)ex, source, throwError);

			if(write)
				Kesco.Lib.Log.Logger.WriteEx( new DetailedException( ex.Message, ex, source ) );

			if(throwError)
				throw ex;
			else
				try
				{
					MessageBox.Show(ex.Message, "Ошибка (" + source + ")");
				}
				catch{}
		}

		protected void ErrorMessage(string message, string title)
		{
			Kesco.Lib.Log.Logger.WriteEx( new LogicalException( title, message, System.Reflection.Assembly.GetExecutingAssembly().GetName() ) );

			MessageBox.Show(message, title);
		}

		#endregion

		#region Replace Like

		public static string ReplaceLike(string s)
		{
			s = s.Replace("'", "''");
			s = s.Replace("[", "[[]");
			s = s.Replace("_", "[_]");
			s = s.Replace("%", "[%]");
			s = s.Replace((char)9, ' ');
			s = s.Replace((char)13, ' ');
			s = s.Replace((char)10, ' ');
			s = s.Trim();

			while (s.IndexOf("  ") != -1)
				s = s.Replace("  ", " ");

			return s;
		}

		#endregion

		#region Test Connection

		public bool TestConnection()
		{
			SqlConnection c = new SqlConnection(connectionString);
			try
			{
				c.Open();
				if (c.State == ConnectionState.Open)
					c.Close();
				return true;
			}
			catch {}

			return false;
		}

		public static bool TestConnection(string cString)
		{
			DALC d = new DALC(cString);
			return d.TestConnection();
		}

		#endregion

		protected string BuildIDString(ArrayList ids)
		{
			string idString = "";
			for (int i = 0; i < ids.Count; i++)
			{
				int id = (int)ids[i];
				if (idString.Length > 0)
					idString += ", ";
				idString += id.ToString();
			}

			return idString;
		}
	}
}