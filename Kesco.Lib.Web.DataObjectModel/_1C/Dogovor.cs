#if !CLEAR
using System;

namespace Kesco.Lib.Web.DataObjectModel._1C
{
	[Serializable]
	public class Dogovor
	{
		public bool IsExists;
		public string  од;
		public int –ар_ од—правочникаќ”;
		public string Ќаименование;
		public bool –асчеты¬”словных≈диницах;
		public int ¬ладелец;
		public int ¬алюта¬заиморасчетов;
		public int ќрганизаци€;
		
		EnumItem ведение¬заиморасчетов;
		EnumItem видƒоговора;

		

		public EnumItem ¬едение¬заиморасчетов
		{
			get{return ведение¬заиморасчетов;}
		}
		public EnumItem ¬идƒоговора
		{
			get{return видƒоговора;}
		}

		public Dogovor()
		{
			ведение¬заиморасчетов = new EnumItem();
			видƒоговора = new EnumItem();
			¬алюта¬заиморасчетов = 183;
			–асчеты¬”словных≈диницах = false;
			IsExists=false;
		}
	}
}
#endif
