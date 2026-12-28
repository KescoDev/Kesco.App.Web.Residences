#if !CLEAR
using System;

namespace Kesco.Lib.Web.DataObjectModel._1C
{
	/// <summary>
	/// Summary description for I_1CInterop.
	/// </summary>
	public interface IInteropModule
	{
		System.Collections.Specialized.NameValueCollection GetParameters();
		string GetConnectionStringByBuhID(int buhID);
		
#region Для синхронизации Пользователей, ФизЛиц, Логинов
		void SyncUser(int userID);
		void SyncUsers(int buhID);

		void SyncNPersons(int buhID);
		void SyncNPerson(int userID);

		void SyncAllBuhUsers();
		void SyncAllBuhNPersons();
        #endregion

		//Статьи Затрат
		void SyncStatiZatrat(int id);
		void SyncStatiZatrat();

		//Статьи Движения денежных средств
		void SyncStatiDDS(int id);
		void SyncStatiDDS();

		//Синхронизация договора
		void DogovorFillByID(int buhID, Dogovor dogovor, int id);
		void DogovorUpdate(int buhID, Dogovor dogovor);
		
		void PlatezhnoePoruchenieUpdate(int buhID, PlatezhnoePoruchenie docPP);
		void PlatezhnoePoruchenieFillByID(int buhID, PlatezhnoePoruchenie docPP, int id);
		
		//синхронизация ресурса в указанных бухгалтериях
		void SyncCurrecyAll(Kesco.Lib.Web.DataObjectModel.Business.Buh.SyncTask[] tasks);
		void SyncResource(int resourceID, Kesco.Lib.Web.DataObjectModel.Business.Buh.SyncTask[] tasks);
		void SyncOrganization(Kesco.Lib.Web.DataObjectModel.Business.Buh.SyncTask[] tasks);
		void SyncPerson(int personID, Kesco.Lib.Web.DataObjectModel.Business.Buh.SyncTask[] tasks);
		void SyncSklad(int skladID, Kesco.Lib.Web.DataObjectModel.Business.Buh.SyncTask[] tasks);

		//проверка наличия элемента справочника во всех бухгалтериях 1с
		int CheckDirectory(string dir, int id, ref Kesco.Lib.Web.DataObjectModel.Business.Buh.CheckResult[] results);
		int CheckResource(int resourceID, ref Kesco.Lib.Web.DataObjectModel.Business.Buh.CheckResult[] results);
		int CheckKontragent(int personID, ref Kesco.Lib.Web.DataObjectModel.Business.Buh.CheckResult[] results);
		int CheckBank(int personID, ref Kesco.Lib.Web.DataObjectModel.Business.Buh.CheckResult[] results);
		int CheckCurrency(int currencyID, ref Kesco.Lib.Web.DataObjectModel.Business.Buh.CheckResult[] results);

		Kesco._1C.EnumItem[] GetEnumItems(int buhID, string enumName);


	
	}
}
#endif
