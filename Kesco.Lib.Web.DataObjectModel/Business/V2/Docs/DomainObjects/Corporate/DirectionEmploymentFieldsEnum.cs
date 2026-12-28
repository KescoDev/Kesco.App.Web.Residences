using System;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs
{
	public enum DirectionEmploymentFieldsEnum
	{
		/// <summary>
		/// Фамилия
		/// </summary>
		FieldLastName = 10046, 
		/// <summary>
		/// Имя
		/// </summary>
		FieldFirstName,
		/// <summary>
		/// Отчество
		/// </summary>
		FieldMiddleName,
		/// <summary>
		/// Сотрудник
		/// </summary>
		FieldEmployee,
		/// <summary>
		/// Тип бонуса/премии
		/// </summary>
		FieldBonusType,
		/// <summary>
		/// Тип периода(возможно бонуса)
		/// </summary>
		FieldPeriodType,
		/// <summary>
		/// Компания работодатель
		/// </summary>
		FieldCompany,
		/// <summary>
		/// Подразделение
		/// </summary>
		FieldStructuralDivision,
		/// <summary>
		/// Должность
		/// </summary>
		FieldEmployeePost,
		/// <summary>
		/// Руководитель подразделения
		/// </summary>
		FieldSupervisorStructuralDivision,
		/// <summary>
		/// Подчиненность
		/// </summary>
		FieldSubordination,
		/// <summary>
		/// Дата начала работы
		/// </summary>
		FieldWorkStartDate,
		/// <summary>
		/// Испытательный срок
		/// </summary>
		FieldTrialPeriod,
		/// <summary>
		/// Какая-то регистрация
		/// </summary>
		FieldVMIRegistration,
		/// <summary>
		/// Трудовой договор
		/// </summary>
		FieldLabourContract,
		/// <summary>
		/// Тип работы
		/// </summary>
		FieldWorkType,
		/// <summary>
		/// Характер работы
		/// </summary>
		FieldWorkCharacter,
		/// <summary>
		/// ???Какой-то временный контракт
		/// </summary>
		FieldContractTermTemp,
		/// <summary>
		/// ???GPH контракт
		/// </summary>
		FieldGPHContract,
		/// <summary>
		/// ???Какой-то контракт
		/// </summary>
		FieldContractTerm,
		/// <summary>
		/// Рабочее место
		/// </summary>
		FieldWorkplace,
		/// <summary>
		/// Компания, отвечающая за фин. регулирование
		/// </summary>
		FieldCompFinancialRegulation,
		/// <summary>
		/// Зарплата
		/// </summary>
		FieldPureSalary,
		/// <summary>
		/// Зарплата после испытательного строка
		/// </summary>
		FieldPureSalaryAfterTrial,
		/// <summary>
		/// Премия
		/// </summary>
		FieldPureBonus,
		/// <summary>
		/// Премия после испытательного срока
		/// </summary>
		FieldPureBonusAfterTrial,
		/// <summary>
		/// Дополнительные надбавки
		/// </summary>
		FieldExtraCharges,

		/// <summary>
		/// Уральский коэффициент надбавки
		/// </summary>
		FieldUralFactor,
		/// <summary>
		/// Надбавка за выслугу
		/// </summary>
		FieldLongServiceBonus,
		/// <summary>
		/// Надбавка за разъездной характер работы
		/// </summary>
		FieldMobileBonus,
		/// <summary>
		/// Надбака за ненармированнный рабочий день
		/// </summary>
		FieldWatchBonus,

		/// <summary>
		/// Дата рождения
		/// </summary>
		FieldBirthday,
		/// <summary>
		/// Место рождения
		/// </summary>
		FieldBirthplace,
		/// <summary>
		/// Семейное положение
		/// </summary>
		FieldMaritalStatus,
		/// <summary>
		/// ИНН
		/// </summary>
		FieldINN,
		/// <summary>
		/// Свидетельство ПФР
		/// </summary>
		FieldPFR,
		/// <summary>
		/// Примечание
		/// </summary>
		FieldNote,
		FieldAgrPeriodType,
		FieldAgrPeriodTypeTemp,
		FieldTrialUralFactor,
		FieldTrialLongServiceBonus,
		FieldTrialMobileBonus,
		FieldTrialWatchBonus,
		/// <summary>
		/// Валюта зарплаты
		/// </summary>
		FieldCurrencyType,
		/// <summary>
		/// Пол
		/// </summary>
		FieldSex
	}

	public enum PeriodType
	{
		Day = 0,
		Month,
		Year
	}

	public enum BonusValueType
	{
		Rubbles = 0,
		Percents
	}

	public enum WorkType
	{
		Main = 0,
		Additional
	}

	public enum WorkCharacter
	{
		Permanent = 0,
		Temporary
	}
}