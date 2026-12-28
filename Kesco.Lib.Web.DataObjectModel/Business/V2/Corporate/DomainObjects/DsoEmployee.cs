using System;
using Kesco.Lib.Web.DBManager;
using System.Data;
using System.Text.RegularExpressions;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
	public enum СотоянияСотрудника : int
	{
		Неважно = -1,
		Работающие = 3,
		РаботающиеИУволенные = 4,
	}


	public enum НаличиеЛогина :int
	{
		Неважно = 0,
		ЕстьЛогин = 1,
		НетЛогина = 2,
	}

	public enum RoleID :int
	{
		Responsible = 103 // ид роли "Исполнитель заявок службы поддержки пользователей"
	}


	public class DsoEmployee : Kesco.Lib.Web.DBManager.DSO
	{
		#region SpecificOptionClasses

		public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодСотрудника" );
			}

			
			public IDsOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код сотрудника";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
			}
		}

        public class EmployeeIsCommonOption : Kesco.Lib.Web.DBManager.FOpt
        {
            public override void RenderSqlWhereClause()
            {
                if (Inverse)
                    ds.w.Write("T0.КодЛица IS NOT NULL");
                else
                    ds.w.Write("T0.КодЛица IS NULL");
                
            }


            public EmployeeIsCommonOption(Kesco.Lib.Web.DBManager.DSO filter, string id)
                : base(filter, id)
            {
                description = "код общего сотрудника";

                flags = FOptFlags.MatchAnyItem;
                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
                
            }
        }

		public class SearchTextOption : FOptText
		{
			private int checkID = 0;
			private int wordsCount;
			private const int maxWordsCount = 3;

			public override bool RenderSqlPrepClause()
			{
				Regex namePattern = new Regex("((?<=\")[^\"]+(?=\"))|[-'0-9А-ЯA-Z_ЁSZOAOUEAEUAEIOUCEIY?????Nn]+", RegexOptions.IgnoreCase);
				MatchCollection m = namePattern.Matches( Text );

				if(m.Count > 0 && m.Count <= maxWordsCount)
				{
					ds.w.WriteLine( @"DECLARE @S1 varchar(50), @S2 varchar(50), @S3 varchar(50)" );
					

					for( wordsCount = 0; wordsCount < m.Count; wordsCount++ )
						ds.w.WriteLine( @"SET @S{0} = {1}", wordsCount+1, ReplaceRusLat(m[ wordsCount ].Value + "%"));

					if(wordsCount == 1 && Regex.IsMatch( m[ 0 ].Value, "^\\d{1,6}$" ))
					{
						checkID = Int32.Parse(m[ 0 ].Value);
						
						ds.w.WriteLine(@" DECLARE @TblTel TABLE(id int, ПолныйНомер varchar(10), Абонент nvarchar(100), icon nvarchar(50), КодСотрудника int, Фамилия nvarchar(50), Имя nvarchar(50), Отчество nvarchar(50), Дополнение nvarchar(50))");
                        ds.w.WriteLine(@" INSERT @TblTel EXEC sp_Абоненты_Поиск @Search = " + checkID);
                        
					}

					return true;
				}
				else
					return false;
			}


			public override void RenderSqlWhereClause()
			{
				/* в зависимости от количества слов в поиске определяем поля для поиска.
				 * 1 слово - фамилия | имя
				 * 2 слова - фамилия + имя | имя + фамилия | имя + отчество
				 * 3 слова - фамилия + имя + отчество | имя + отчество + фамилия
				 * 4+ слов - не накладываем ограничений
				 * к указанным полям добавляются соответствующие английские поля ("Иван" + " " + "Ivan") - в полученной строке ищем */
				switch(wordsCount)
				{
					case 1:
						ds.w.Write( "(" );
						if( checkID > 0 ) 
						{
							ds.w.Write( "(T0.КодСотрудника = {0} OR T0.КодСотрудника IN (SELECT КодСотрудника FROM @TblTel X)) OR ", checkID );
						}
						ds.w.Write("' ' + T0.ФамилияRL LIKE '% '+@S1 OR T0.ФамилияRL LIKE @S1 OR T0.LastName LIKE @S1 OR T0.ИмяRL LIKE @S1 OR T0.FirstName LIKE @S1");
                        ds.w.Write( ")" );
						break;
					case 2:
						ds.w.Write(@"(
( ' ' + T0.ФамилияRL LIKE '% '+@S1 AND ' ' + T0.ФамилияRL LIKE '% '+@S2 ) OR
( (T0.ФамилияRL LIKE @S1 OR T0.LastName LIKE @S1) AND (T0.ИмяRL LIKE @S2 OR T0.FirstName LIKE @S2) ) OR
( (T0.ИмяRL LIKE @S1 OR T0.FirstName LIKE @S1) AND (T0.ФамилияRL LIKE @S2 OR T0.LastName LIKE @S2) ) OR
( (T0.ИмяRL LIKE @S1 OR T0.FirstName LIKE @S1) AND (T0.ОтчествоRL LIKE @S2 OR T0.MiddleName LIKE @S2) ) )");
						break;
					case 3:
						ds.w.Write(@"(
( ' ' + T0.ФамилияRL LIKE '% '+@S1 AND ' ' + T0.ФамилияRL LIKE '% '+@S2  AND ' ' + T0.ФамилияRL LIKE '% '+@S3 ) OR
( (T0.ФамилияRL LIKE @S1 OR T0.LastName LIKE @S1) AND (T0.ИмяRL LIKE @S2 OR T0.FirstName LIKE @S2) AND (T0.ОтчествоRL LIKE @S3 OR T0.MiddleName LIKE @S3) ) OR
( (T0.ИмяRL LIKE @S1 OR T0.FirstName LIKE @S1) AND (T0.ОтчествоRL LIKE @S2 OR T0.MiddleName LIKE @S2) AND (T0.ФамилияRL LIKE @S3 OR T0.LastName LIKE @S3) ) )");
						break;
				}
			}


			public SearchTextOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Сотрудник";

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}

		public class StatusOption : FOpt
		{
			private СотоянияСотрудника status;

			public СотоянияСотрудника Status
			{
				get { return status; }
				set { status = value; }
			}

			#region SQL

            //public override bool RenderSqlPrepClause()
            //{
            //    if (!base.RenderSqlPrepClause()) return false;

            //    if (status == СотоянияСотрудника.Неважно) return false;

            //    return true;
            //}


            public override void RenderSqlWhereClause()
            {
                if (status != СотоянияСотрудника.Неважно)
                    ds.w.Write("Состояние<{0}", (int)status);
                else
                    ds.w.Write("Состояние>{0}", (int)status);
                    
                
            }

		    #endregion

			public StatusOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				this.status = СотоянияСотрудника.Неважно;

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}

		public class HasAccountOption : FOpt
		{
			#region SQL

			public override bool RenderSqlPrepClause()
			{
				if( !base.RenderSqlPrepClause() ) return false;

				return true;
			}


			public override void RenderSqlWhereClause()
			{
				ds.w.Write( "AccountDisabled IS NOT NULL" );
			}

			#endregion

			public HasAccountOption( Kesco.Lib.Web.DBManager.DSO filter, String id ) : base( filter, id )
			{
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}

		public class HasLoginOption : FOpt
		{
			#region SQL

			public override bool RenderSqlPrepClause()
			{
				if( !base.RenderSqlPrepClause() ) return false;

				return true;
			}


			public override void RenderSqlWhereClause()
			{
                if (Inverse)
                    ds.w.Write(" Login = ''");
                else
				    ds.w.Write( "Login <> ''" );
			}

			#endregion

			public HasLoginOption( Kesco.Lib.Web.DBManager.DSO filter, String id ) : base( filter, id )
			{
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
			}
		}

		public class HasResponsibleRoleOption : FOpt
		{
			#region SQL

			public override bool RenderSqlPrepClause()
			{
				if( !base.RenderSqlPrepClause() ) return false;

				return true;
			}


			public override void RenderSqlWhereClause()
			{
				ds.w.Write( String.Format("EXISTS (SELECT * from [РолиСотрудников] T1 where T0.[КодСотрудника] = T1.[КодСотрудника] and T1.[КодРоли]=103)", RoleID.Responsible.ToString() ) );
			}

			#endregion

			public HasResponsibleRoleOption( Kesco.Lib.Web.DBManager.DSO filter, String id ) : base( filter, id )
			{
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}

        public class HasDutyEngineerRoleOption : FOpt
        {
            #region SQL

            public override bool RenderSqlPrepClause()
            {
                if (!base.RenderSqlPrepClause()) return false;

                return true;
            }


            public override void RenderSqlWhereClause()
            {
                ds.w.Write(String.Format("EXISTS (SELECT * from [РолиСотрудников] T1 where T0.[КодСотрудника] = T1.[КодСотрудника] and T1.[КодРоли]=102)"));
            }

            #endregion

            public HasDutyEngineerRoleOption(Kesco.Lib.Web.DBManager.DSO filter, String id)
                : base(filter, id)
            {
                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
            }
        }

	

		public class PersonZakazchikOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодЛицаЗаказчика" );
			}


			public PersonZakazchikOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код лица заказчика";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
			}
		}

        public class HasPersonOption : FOpt
        {
            #region SQL

            public override bool RenderSqlPrepClause()
            {
                if (!base.RenderSqlPrepClause()) return false;

                return true;
            }


            public override void RenderSqlWhereClause()
            {
                if (Inverse)
                    ds.w.Write("T0.КодЛица IS NULL");
                else
                    ds.w.Write("T0.КодЛица IS NOT NULL");
            }

            #endregion

            public HasPersonOption(Kesco.Lib.Web.DBManager.DSO filter, String id)
                : base(filter, id)
            {
                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
            }
        }

        public class HasCommonOption : FOpt
        {
            #region SQL

            public override bool RenderSqlPrepClause()
            {
                if (!base.RenderSqlPrepClause()) return false;

                return true;
            }


            public override void RenderSqlWhereClause()
            {
                if (Inverse)
                    ds.w.Write("T0.КодОбщегоСотрудника IS NULL");
                else
                    ds.w.Write("T0.КодОбщегоСотрудника IS NOT NULL");
            }

            #endregion

            public HasCommonOption(Kesco.Lib.Web.DBManager.DSO filter, String id)
                : base(filter, id)
            {
                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
            }
        }

		#endregion

		private IDsOption ids;
		private SearchTextOption searchText;
		private StatusOption status;
		private HasAccountOption hasAccount;
		private HasLoginOption hasLogin;
		private PersonZakazchikOption personZakazchik;
		private HasResponsibleRoleOption hasResponsibleRole;
	    private HasDutyEngineerRoleOption hasDutyEngineerRole;
		
        private EmployeeIsCommonOption employeeIsCommon;
        private HasPersonOption hasPerson;
        private HasCommonOption hasCommon;
        


		public IDsOption IDs
		{
			get { return ids; }
		}

		public SearchTextOption SearchText
		{
			get { return searchText; }
		}

		public StatusOption Status
		{
			get { return status; }
		}

		public HasAccountOption HasAccount
		{
			get { return hasAccount; }
		}

		public HasLoginOption HasLogin
		{
			get { return hasLogin; }
		}

		public HasResponsibleRoleOption HasResponsibleRole
		{
			get { return hasResponsibleRole; }
		}

        public HasDutyEngineerRoleOption HasDutyEngineerRole
        {
            get { return hasDutyEngineerRole; }
        }

		

		public HasAccountOption AccountDisabled
		{
			get { return hasAccount; }
		}

		public PersonZakazchikOption PersonZakazchik
		{
			get { return personZakazchik; }
		}

        public EmployeeIsCommonOption EmployeeIsCommon
		{
            get { return employeeIsCommon; }
		}

        public HasPersonOption HasPerson
        {
            get { return hasPerson; }
        }

        public HasCommonOption HasCommon
        {
            get { return hasCommon; }
        }

        

		protected override void RenderSqlSelectClause()
		{
			w.Write( "SELECT" );
			if( maxRecords > 0 ) w.Write( " TOP {0}", startRecord + maxRecords );
			w.WriteLine( " * FROM Сотрудники T0" );
		}


		public override string GetID( System.Data.DataRow row )
		{
			return row[ "КодСотрудника" ].ToString();
		}

		public bool IsRusLocal
		{
			get
			{
				Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
				if( p._CurrentEmployee.Length == 0 || p.CurrentEmployee.Unavailable ) return false;
				return p.CurrentEmployee._Language.Equals( "ru" );
			}
		}

		public override string GetName( System.Data.DataRow row )
		{
		    string fio = "";

		    if (IsRusLocal)
		    {
		        if (!row.IsNull("Сотрудник"))
                    fio = (string)row["Сотрудник"] + (((string)row["Дополнение"]).Length > 0 ? " (" + row["Дополнение"] + ")" : ""); 
		    }
		    else
		    {
		        if (!row.IsNull("Employee"))
                    fio = (string)row["Employee"] + (((string)row["Addition"]).Length > 0 ? " (" + row["Addition"] + ")" : ""); 
		    }


		   // string fio = ( IsRusLocal ) ? ( row.IsNull( "Сотрудник" ) ? "" : (string) row[ "Сотрудник" ] ) : ( row.IsNull( "Employee" ) ? "" : (string) row[ "Employee" ] );
			return fio;
		}


		public DataTable GetData()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find( GetSqlCommand().CommandText, dt );
			return dt;
		}


		public DsoEmployee() : base( Kesco.Lib.Web.DataObjectModel.Env.Corporate )
		{
			ids = new IDsOption( this, "id" );

			searchText = new SearchTextOption( this, "name" );
			status = new StatusOption( this, "status" );
			hasAccount = new HasAccountOption( this, "AccountDisabled" );
			hasLogin = new HasLoginOption( this, "HasLogin" );
			hasResponsibleRole = new HasResponsibleRoleOption( this, "HasResponsibleRole" );
            hasDutyEngineerRole = new HasDutyEngineerRoleOption(this, "HasDutyEngineerRole");
			personZakazchik = new PersonZakazchikOption( this, "PersonZakazchik" );
			
            employeeIsCommon = new EmployeeIsCommonOption(this, "employeeIsCommon");
            hasPerson = new HasPersonOption(this, "hasPerson");
            hasCommon = new HasCommonOption(this, "hasCommon");
		}
	}
}