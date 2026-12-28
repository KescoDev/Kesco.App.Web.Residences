using System;
using System.Xml;
using System.Text.RegularExpressions;
using System.Data;
using System.Data.SqlClient;
#if !CLEAR
namespace Kesco.Business
{
	public class ParametersFactory
	{
		SqlParameterCollection parameters;
		bool checkChanges;
		bool nullIfEmptyString;
		bool nullIfMinByte;
		bool nullIfMinInt16;
		bool nullIfMinInt32;
		bool nullIfMinInt64;
		string parameterName;
		string sourceColumn;
		object currentValue;
		object originalValue;
		SqlDbType type;
		
		public bool CheckChanges
		{
			get{return checkChanges;}
		}
		public object CurrentValue
		{
			set{currentValue=value;}
		}
		public object OriginalValue
		{
			set{originalValue=value;}
		}
		public string SourceColumn
		{
			set{sourceColumn=value;}
		}
		public string ParameterName
		{
			set{parameterName=value;}
		}
		
		public SqlDbType Type
		{
			set{type=value;}
		}
		public bool NullIfEmptyString
		{
			set{nullIfEmptyString=value;}
		}

	
		public void Add()
		{
			SqlParameter p = new SqlParameter();
			p.ParameterName=parameterName;
			p.SourceColumn=sourceColumn;
			p.SqlDbType = type;
			
			
			if (currentValue==null||currentValue.GetType().IsSubclassOf(typeof(Base)))
			{
				if (checkChanges&&
					 ((Base)currentValue==(Base)originalValue)) return;
				p.SqlDbType = System.Data.SqlDbType.Int;
				p.Value =currentValue==null?
					(object)DBNull.Value:
					new System.Data.SqlTypes.SqlInt32(((Base)currentValue).ID);
			}
			else if (currentValue==null||currentValue.GetType().IsSubclassOf(typeof(V2.Base)))
			{
				if (checkChanges&&
					((V2.Base)currentValue==(V2.Base)originalValue)) return;
				p.SqlDbType = System.Data.SqlDbType.Int;
				p.Value =currentValue==null?
					(object)DBNull.Value:
					new System.Data.SqlTypes.SqlInt32(((V2.Base)currentValue).ID);
			}
			else
			{


				if (checkChanges&&currentValue.Equals(originalValue)) return;
				switch(type)
				{
					case SqlDbType.VarChar:		AddVarChar(p);	break;
				

					case SqlDbType.TinyInt:		AddTinyInt(p);	break;
					case SqlDbType.SmallInt:	AddSmallInt(p);	break;
					case SqlDbType.Int:			AddInt(p);		break;
					case SqlDbType.BigInt:		AddBigInt(p);	break;

					case SqlDbType.DateTime:	AddDateTime(p); break;
				
					case SqlDbType.Decimal:		AddDecimal(p);	break;
					case SqlDbType.Float:		AddFloat(p);	break;

					case SqlDbType.Bit:			AddBit(p);		break;
				}
			}
			parameters.Add(p);

		}
		
		void AddVarChar(SqlParameter p)
		{
			if (nullIfEmptyString&&currentValue.Equals(string.Empty))
				p.Value=DBNull.Value;//p.Value = System.Data.SqlTypes.SqlString.Null;
			else
				p.Value = new System.Data.SqlTypes.SqlString((String)currentValue);
		}
	

		void AddTinyInt(SqlParameter p)
		{
			if (nullIfMinByte&&(Byte)currentValue==Byte.MinValue)
				p.Value=DBNull.Value;//p.Value = System.Data.SqlTypes.SqlByte.Null;
			else
				p.Value = new System.Data.SqlTypes.SqlByte((Byte)currentValue);
		}
		void AddSmallInt(SqlParameter p)
		{
			if (nullIfMinInt16&&(Int16)currentValue==Int16.MinValue)
				p.Value=DBNull.Value;//p.Value = System.Data.SqlTypes.SqlInt16.Null;
			else
				p.Value = new System.Data.SqlTypes.SqlInt16((Int16)currentValue);
		}
		void AddInt(SqlParameter p)
		{
			if (nullIfMinInt32&&(Int32)currentValue==Int32.MinValue)
				p.Value=DBNull.Value;//p.Value = System.Data.SqlTypes.SqlInt32.Null;
			else
				p.Value = new System.Data.SqlTypes.SqlInt32((Int32)currentValue);
		}
		void AddBigInt(SqlParameter p)
		{
			if (nullIfMinInt64&&(Int64)currentValue==Int64.MinValue)
				p.Value=DBNull.Value;//p.Value = System.Data.SqlTypes.SqlInt64.Null;
			else
				p.Value = new System.Data.SqlTypes.SqlInt64((Int64)currentValue);
		}
		
		void AddDateTime(SqlParameter p)
		{
			if ((DateTime)currentValue==DateTime.MinValue)
				p.Value=DBNull.Value;//p.Value = System.Data.SqlTypes.SqlDateTime.Null;
			else
				p.Value = new System.Data.SqlTypes.SqlDateTime((DateTime)currentValue);
		}

		void AddDecimal(SqlParameter p)
		{
			if ((Decimal)currentValue==Decimal.MinValue)
				p.Value=DBNull.Value;//p.Value = System.Data.SqlTypes.SqlDecimal.Null;
			else
				p.Value = new System.Data.SqlTypes.SqlDecimal((Decimal)currentValue);
		}

		void AddFloat(SqlParameter p)
		{
			if ((Double)currentValue==Double.MinValue)
				p.Value=DBNull.Value;//p.Value = System.Data.SqlTypes.SqlDouble.Null;
			else
				p.Value = new System.Data.SqlTypes.SqlDouble((Double)currentValue);
		}
		
		void AddBit(SqlParameter p)
		{
			p.Value = new System.Data.SqlTypes.SqlBoolean((bool)currentValue);
		}


		




		public ParametersFactory(SqlParameterCollection parameters, bool checkChanges)
		{
			this.parameters=parameters;
			this.checkChanges=checkChanges;
			this.nullIfEmptyString=false;
			this.nullIfMinByte=false;
			this.nullIfMinInt16=false;
			this.nullIfMinInt32=true;
			this.nullIfMinInt64=true;
		}
	}
	
}

#endif