using System;
using System.Data;

using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;

#if !CLEAR
namespace Kesco.Business.V2.Persons
{
	/// <summary>
	/// Summary description for CardJ.
	/// </summary>
	public class CardJ:Card
	{
		
		protected override void AttachRowInContext(ref DataRow row)
		{
			row=context.Persons. арточкиёрЋиц.FindBy од арточкиёрЋица(ID);
			if (row==null) Kesco.Lib.Web.DataObjectModel.Env.Persons.Fill арточкиёрЋицByID(context.Persons. арточкиёрЋиц,ID);
			row=context.Persons. арточкиёрЋиц.FindBy од арточкиёрЋица(ID);
			if (row==null) throw new Exception(" арточка юр. лица с кодом "+ID+" не найдена");
		}
		
		
		public override string ShortNameLat
		{
			get
			{
				return Row[" раткоеЌазваниеЋат"].ToString();
			}
		}
		public override string ShortNameRus
		{
			get
			{
				return Row[" раткоеЌазвание–ус"].ToString();
			}
		}



		
		
		public CardJ(V2.Context context, int id):base(context,id)
		{
		}
	}
}
#endif
