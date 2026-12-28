using System;
using System.Data;

using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;

#if !CLEAR
namespace Kesco.Business.V2.Persons
{
	/// <summary>
	/// Summary description for CardN.
	/// </summary>
	public class CardN:Card
	{
		protected override void AttachRowInContext(ref DataRow row)
		{
			row=context.Persons. арточки‘изЋиц.FindBy од арточки‘изЋица(ID);
			if (row==null) Kesco.Lib.Web.DataObjectModel.Env.Persons.Fill арточки‘изЋицByID(context.Persons. арточки‘изЋиц,ID);
			row=context.Persons. арточки‘изЋиц.FindBy од арточки‘изЋица(ID);
			if (row==null) throw new Exception(" арточка физ. лица с кодом "+ID+" не найдена");
		}
		
		public override string ShortNameLat
		{
			get
			{
				string s=Row["‘амили€Ћат"].ToString()+" "+Row["»м€Ћат"].ToString()+" "+Row["ќтчествоЋат"].ToString();
				return s;
			}
		}
		public override string ShortNameRus
		{
			get
			{
				string s=Row["‘амили€–ус"].ToString()+" "+Row["»м€–ус"].ToString()+" "+Row["ќтчество–ус"].ToString();
				return s;
			}
		}
		
		public string Sex
		{
			get
			{				
				return Row["ѕол"].ToString();
			}
		}

		public string NameFirstRus
		{
			get
			{				
				return Row["»м€–ус"].ToString();
			}
		}

		public string NameMiddleRus
		{
			get
			{				
				return Row["ќтчество–ус"].ToString();
			}
		}

		public string NameLastRus
		{
			get
			{				
				return Row["‘амили€–ус"].ToString();
			}
		}

	
		public string NameFirstLat
		{
			get
			{				
				return Row["»м€Ћат"].ToString();
			}
		}

		public string NameMiddleLat
		{
			get
			{				
				return Row["ќтчествоЋат"].ToString();
			}
		}

		public string NameLastLat
		{
			get
			{				
				return Row["‘амили€Ћат"].ToString();
			}
		}

	
		
		public CardN(V2.Context context, int id):base(context,id)
		{
		}
	}
}
#endif
