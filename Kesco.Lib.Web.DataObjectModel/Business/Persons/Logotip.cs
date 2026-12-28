using System;
using System.IO;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using Kesco.Lib.Web.Config;


namespace Kesco.Lib.Web.DataObjectModel.Business.Persons
{
	public class Logotip
	{
		Person person;
		int id=0;
		int w;
		int h;


		public int W
		{
			get{return w;}
			set{w=value;}
		}

		public int H
		{
			get{return h;}
			set{h=value;}
		}

		public Image GetLogotip
		{
			get
			{
				Image img=null;
				SqlCommand cm = new SqlCommand("",new SqlConnection(Settings.DS_person));
				try
				{
					if (cm.Connection.State != System.Data.ConnectionState.Open) cm.Connection.Open();
					if (person!=null)
					{
							cm.CommandText = @"SELECT TOP 1 Ћоготип FROM ЋоготипыЋиц
										WHERE  одЋица= @ одЋица
										ORDER BY ƒата—охранени€ DESC";

						cm.Parameters.Add("@ одЋица",person.ID.ToString());
					}
					else if(id!=0)
					{
						cm.CommandText = @"SELECT TOP 1 Ћоготип FROM ЋоготипыЋиц
										WHERE  одЋоготипаЋица= @ одЋоготипаЋица";
						cm.Parameters.Add("@ одЋоготипаЋица",id.ToString());
					}

					SqlDataReader dr = cm.ExecuteReader();
					if (dr.Read())
					{
						MemoryStream ms =new MemoryStream((byte[])dr.GetValue(0));
						if (ms.Length != 0 && !dr.IsDBNull(0))
						{
							img=Image.FromStream(ms);
							Bitmap bmap=null;
							if (H!=0&&W==0)
								bmap = new Bitmap(img,(h*img.Width)/img.Height,h);
							else if (H==0&&W!=0)
								bmap = new Bitmap(img,w,(w*img.Height)/img.Width);
							else
								bmap = new Bitmap(img,img.Width,img.Height);

							bmap.Save(ms,ImageFormat.Gif);
							img=Image.FromStream(ms);
						}
					}
				}
				catch( Exception ex )
				{
					throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
				}

				return img;
			}
		}


		public Logotip(Person prsn)
		{
			this.person=prsn;
		}
		public Logotip(int phID)
		{
			this.id=phID;
		}
	}
}

