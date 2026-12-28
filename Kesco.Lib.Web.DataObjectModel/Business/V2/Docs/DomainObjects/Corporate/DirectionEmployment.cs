using System;
using System.Data;
using System.Collections.Specialized;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs
{

	public class DirectionEmployment: Doc
	{
		private string maritalStatusName = String.Empty;

		public string MaritalStatusName
		{
			get
			{
				if (maritalStatusName.Equals(String.Empty) && !_MaritalStatus.Equals(String.Empty))
				{
					DataTable statuses = new DataTable();
					Env.Corporate.FillMaritalStatus(statuses);
					DataRow[] rows = statuses.Select(String.Format("КодСостоянияБрака = {0}", _MaritalStatus));
					if (rows.Length > 0)
					{
						maritalStatusName = IsMale ? rows[0]["СостояниеБракаМ"].ToString() : rows[0]["СостояниеБракаЖ"].ToString();
					}
				}
				return maritalStatusName;
			}
		}

		public Kesco.Lib.Web.DocTypes.Field   FieldLastName { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldLastName).ToString()); } }
		public string _LastName {get{return GetPropData(FieldLastName);}		set{SetProp(FieldLastName,value);}}
		
		public Kesco.Lib.Web.DocTypes.Field   FieldFirstName { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldFirstName).ToString()); } }
		public string _FirstName {get{return GetPropData(FieldFirstName);}		set{SetProp(FieldFirstName,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldMiddleName { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldMiddleName).ToString()); } }
		public string _MiddleName {get{return GetPropData(FieldMiddleName);}		set{SetProp(FieldMiddleName,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldEmployee { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldEmployee).ToString()); } }
		public string _Employee {get{return GetPropData(FieldEmployee);}		set{SetProp(FieldEmployee,value);}}
		public Kesco.Lib.Web.Corporate.Employee CurEmployee { get { return _Employee.Length == 0 ? null : new Kesco.Lib.Web.Corporate.Employee(_Employee); } }

		public Kesco.Lib.Web.DocTypes.Field   FieldBonusType { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldBonusType).ToString()); } }
		public string _BonusType {get{return GetPropData(FieldBonusType);}		set{SetProp(FieldBonusType,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldTrialPeriodType { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldPeriodType).ToString()); } }
		public string _TrialPeriodType {get{return GetPropData(FieldTrialPeriodType);}		set{SetProp(FieldTrialPeriodType,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldCompany { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldCompany).ToString()); } }
		public string _Company {get{return GetPropData(FieldCompany);}		set{SetProp(FieldCompany,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldStructuralDivision { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldStructuralDivision).ToString()); } }
		public string _StructuralDivision {get{return GetPropData(FieldStructuralDivision);}		set{SetProp(FieldStructuralDivision,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldEmployeePost { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldEmployeePost).ToString()); } }
		public string _EmployeePost {get{return GetPropData(FieldEmployeePost);}		set{SetProp(FieldEmployeePost,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldSupervisorStructuralDivision { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldSupervisorStructuralDivision).ToString()); } }
		public string _SupervisorStructuralDivision {get{return GetPropData(FieldSupervisorStructuralDivision);}		set{SetProp(FieldSupervisorStructuralDivision,value);}}
		public Kesco.Lib.Web.Corporate.Employee SupervisorStructuralDivision { get { return _SupervisorStructuralDivision.Length == 0 ? null : new Kesco.Lib.Web.Corporate.Employee(_SupervisorStructuralDivision); } }

		public Kesco.Lib.Web.DocTypes.Field   FieldSubordination { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldSubordination).ToString()); } }
		public string _Subordination {get{return GetPropData(FieldSubordination);}		set{SetProp(FieldSubordination,value);}}
		public Kesco.Lib.Web.Corporate.Employee Subordination { get { return _Subordination.Length == 0 ? null : new Kesco.Lib.Web.Corporate.Employee(_Subordination); } }

		public Kesco.Lib.Web.DocTypes.Field   FieldWorkStartDate { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldWorkStartDate).ToString()); } }
		public string _WorkStartDate {get{return GetPropData(FieldWorkStartDate);}		set{SetProp(FieldWorkStartDate,value);}}
		public DateTime WorkStartDate { get { return Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_WorkStartDate,DateTime.MinValue); } }

		public Kesco.Lib.Web.DocTypes.Field   FieldTrialPeriod { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldTrialPeriod).ToString()); } }
		public string _TrialPeriod {get{return GetPropData(FieldTrialPeriod);}		set{SetProp(FieldTrialPeriod,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldVMIRegistration { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldVMIRegistration).ToString()); } }
		public string _VMIRegistration {get{return GetPropData(FieldVMIRegistration);}		set{SetProp(FieldVMIRegistration,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldLabourContract { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldLabourContract).ToString()); } }
		public string _LabourContract {get{return GetPropData(FieldLabourContract);}		set{SetProp(FieldLabourContract,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldWorkType { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldWorkType).ToString()); } }
		public string _WorkType {get{return GetPropData(FieldWorkType);}		set{SetProp(FieldWorkType,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldWorkCharacter { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldWorkCharacter).ToString()); } }
		public string _WorkCharacter {get{return GetPropData(FieldWorkCharacter);}		set{SetProp(FieldWorkCharacter,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldContractTermTemp { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldContractTermTemp).ToString()); } }
		public string _ContractTermTemp {get{return GetPropData(FieldContractTermTemp);}		set{SetProp(FieldContractTermTemp,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldGPHContract { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldGPHContract).ToString()); } }
		public string _GPHContract {get{return GetPropData(FieldGPHContract);}		set{SetProp(FieldGPHContract,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldContractTerm { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldContractTerm).ToString()); } }
		public string _ContractTerm {get{return GetPropData(FieldContractTerm);}		set{SetProp(FieldContractTerm,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldWorkplace { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldWorkplace).ToString()); } }
		public string _Workplace {get{return GetPropData(FieldWorkplace);}		set{SetProp(FieldWorkplace,value);}}
		public V2.Corporate.Location Workplace	{get{ return _Workplace.Length==0?null:new V2.Corporate.Location(_Workplace);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldCompFinancialRegulation { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldCompFinancialRegulation).ToString()); } }
		public string _CompFinancialRegulation {get{return GetPropData(FieldCompFinancialRegulation);}		set{SetProp(FieldCompFinancialRegulation,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldPureSalary { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldPureSalary).ToString()); } }
		public string _PureSalary {get{return GetPropData(FieldPureSalary);}		set{SetProp(FieldPureSalary,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldPureSalaryAfterTrial { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldPureSalaryAfterTrial).ToString()); } }
		public string _PureSalaryAfterTrial {get{return GetPropData(FieldPureSalaryAfterTrial);}		set{SetProp(FieldPureSalaryAfterTrial,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldPureBonus { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldPureBonus).ToString()); } }
		public string _PureBonus {get{return GetPropData(FieldPureBonus);}		set{SetProp(FieldPureBonus,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldPureBonusAfterTrial { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldPureBonusAfterTrial).ToString()); } }
		public string _PureBonusAfterTrial {get{return GetPropData(FieldPureBonusAfterTrial);}		set{SetProp(FieldPureBonusAfterTrial,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldExtraCharges { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldExtraCharges).ToString()); } }
		public string _ExtraCharges {get{return GetPropData(FieldExtraCharges);}		set{SetProp(FieldExtraCharges,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldUralFactor { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldUralFactor).ToString()); } }
		public string _UralFactor {get{return GetPropData(FieldUralFactor);}		set{SetProp(FieldUralFactor,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldLongServiceBonus { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldLongServiceBonus).ToString()); } }
		public string _LongServiceBonus {get{return GetPropData(FieldLongServiceBonus);}		set{SetProp(FieldLongServiceBonus,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldMobileBonus { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldMobileBonus).ToString()); } }
		public string _MobileBonus {get{return GetPropData(FieldMobileBonus);}		set{SetProp(FieldMobileBonus,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldWatchBonus { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldWatchBonus).ToString()); } }
		public string _WatchBonus {get{return GetPropData(FieldWatchBonus);}		set{SetProp(FieldWatchBonus,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldTrialUralFactor { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldTrialUralFactor).ToString()); } }
		public string _TrialUralFactor {get{return GetPropData(FieldTrialUralFactor);}		set{SetProp(FieldTrialUralFactor,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldTrialLongServiceBonus { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldTrialLongServiceBonus).ToString()); } }
		public string _TrialLongServiceBonus {get{return GetPropData(FieldTrialLongServiceBonus);}		set{SetProp(FieldTrialLongServiceBonus,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldTrialMobileBonus { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldTrialMobileBonus).ToString()); } }
		public string _TrialMobileBonus {get{return GetPropData(FieldTrialMobileBonus);}		set{SetProp(FieldTrialMobileBonus,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldTrialWatchBonus { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldTrialWatchBonus).ToString()); } }
		public string _TrialWatchBonus {get{return GetPropData(FieldTrialWatchBonus);}		set{SetProp(FieldTrialWatchBonus,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldBirthday { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldBirthday).ToString()); } }
		public string _Birthday {get{return GetPropData(FieldBirthday);}		set{SetProp(FieldBirthday,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldBirthplace { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldBirthplace).ToString()); } }
		public string _Birthplace {get{return GetPropData(FieldBirthplace);}		set{SetProp(FieldBirthplace,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldMaritalStatus { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldMaritalStatus).ToString()); } }
		public string _MaritalStatus {get{return GetPropData(FieldMaritalStatus);}		set{ maritalStatusName=String.Empty; SetProp(FieldMaritalStatus,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldINN { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldINN).ToString()); } }
		public string _INN {get{return GetPropData(FieldINN);}		set{SetProp(FieldINN,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldPFR { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldPFR).ToString()); } }
		public string _PFR {get{return GetPropData(FieldPFR);}		set{SetProp(FieldPFR,value);}}
		
		public Kesco.Lib.Web.DocTypes.Field   FieldNote { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldNote).ToString()); } }
		public string _Note {get{return GetPropData(FieldNote);}		set{SetProp(FieldNote,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldAgrPeriodType { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldAgrPeriodType).ToString()); } }
		public string _AgrPeriodType {get{return GetPropData(FieldAgrPeriodType);}		set{SetProp(FieldAgrPeriodType,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldAgrPeriodTypeTemp { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldAgrPeriodTypeTemp).ToString()); } }
		public string _AgrPeriodTypeTemp {get{return GetPropData(FieldAgrPeriodTypeTemp);}		set{SetProp(FieldAgrPeriodTypeTemp,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldCurrencyType { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldCurrencyType).ToString()); } }
		public string _CurrencyType {get{return GetPropData(FieldCurrencyType);}		set{SetProp(FieldCurrencyType,value);}}

		public Kesco.Lib.Web.DocTypes.Field   FieldSex { get { return new Kesco.Lib.Web.DocTypes.Field(((int)DirectionEmploymentFieldsEnum.FieldSex).ToString()); } }
		public string _Sex {get{return GetPropData(FieldSex);}		set{SetProp(FieldSex,value);}}
		public bool IsMale {get{ return _Sex.Equals("1"); } set { _Sex = value ? "1" : "0"; }}

		public DirectionEmployment(string id):base(id)
		{
			_Type = Kesco.Lib.Web.DocTypes.DocType._DirectionWork;
		}

		public static void FillMaritalStatus(NameValueCollection coll, bool isRusLocal, bool isMale)
		{
			DataTable statuses = new DataTable();
			coll.Clear();
			Env.Corporate.FillMaritalStatus(statuses);
			foreach (DataRow row in statuses.Rows)
			{
				// MTODO: После ввода англоязычного варианта названия добавить соответствующую обработку
				if (isMale)
				{
					coll.Add(row["КодСостоянияБрака"].ToString(), row["СостояниеБракаМ"].ToString());
				}
				else
				{
					coll.Add(row["КодСостоянияБрака"].ToString(), row["СостояниеБракаЖ"].ToString());
				}
			}
		}

		public static void FillSex(NameValueCollection coll, bool isRusLocal)
		{
			coll.Clear();
			if (isRusLocal)
			{
				coll.Add("Ж", "Женский");
				coll.Add("М", "Мужской");
			}
			else
			{
				coll.Add("Ж", "Female");
				coll.Add("М", "Male");
			}
		}

		#region Переехало из V2.Employee

		public String GetEmployeeSubdivisionByCompany( string emplId, string compId )
		{
			DataTable dt = new DataTable();
			String result = String.Empty;
			String query = String.Format("SELECT Подразделение, Совместитель FROM vwДолжности Должности WHERE (КодСотрудника = {0}) AND (КодЛица = {1})", emplId, compId);
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find(query, dt);
			if (dt.Rows.Count > 1)
			{
				result = dt.Rows[0]["Подразделение"].ToString();
				for (int i=1; i<dt.Rows.Count; i++)
				{
					if (dt.Rows[i]["Совместитель"].Equals("0"))
					{
						result = dt.Rows[i]["Подразделение"].ToString();
					}
				}
			}
			else if (dt.Rows.Count > 0)
			{
				result = dt.Rows[0]["Подразделение"].ToString();
			}

			return result;
		}


		public String GetEmployeePostByCompany( string emplId, string compId )
		{
			DataTable dt = new DataTable();
			String result = String.Empty;
			String query = String.Format("SELECT Должность, Совместитель FROM vwДолжности WHERE (КодСотрудника = {0}) AND (КодЛица = {1})", emplId, compId);
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find(query, dt);
			if (dt.Rows.Count > 1)
			{
				result = dt.Rows[0]["Должность"].ToString();
				for (int i=1; i<dt.Rows.Count; i++)
				{
					if (dt.Rows[i]["Совместитель"].Equals("0"))
					{
						result = dt.Rows[i]["Должность"].ToString();
					}
				}
			}
			else if (dt.Rows.Count > 0)
			{
				result = dt.Rows[0]["Должность"].ToString();
			}

			return result;
		}


		/// <summary>
		/// Возвращает список записей таблицы должности для заданного сотрудника
		/// </summary>
		/// <param name="emplId">ID сотрудника</param>
		/// <returns>Результирующий список</returns>
		public DataRowCollection GetEmployeePosts( string emplId )
		{
			DataTable dt = new DataTable();
			String query = String.Format("SELECT Должность, Подразделение, КодЛица, Совместитель FROM vwДолжности WHERE КодСотрудника = {0}", emplId );
			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find(query, dt);
			return dt.Rows;
		}


		public bool IsStaffDepartmentEmployee( string emplId, string companyIds )
		{
			DataTable dt = new DataTable();

			if (!companyIds.Equals(String.Empty))
			{
				String query = String.Format("SELECT КодРоли FROM РолиСотрудников WHERE " +
					"(КодСотрудника={0}) AND (КодЛица IN (0, {1})) AND " +
					"КодРоли={2}", emplId, companyIds, V2.Corporate.Role._Кадровик);

				Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find(query, dt);
			}

			return (dt.Rows.Count > 0);
		}

		#endregion

	}
}