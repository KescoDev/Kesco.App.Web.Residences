using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using Kesco;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{
	public class LogotipImage
	{
		public static Image GetLogotipImage(string _personId, string _date, string _type, string _w)
		{
			Image img = null;
			MemoryStream ms = null;
			SqlDataReader dr = null;
			SqlCommand cm = new SqlCommand( "", new SqlConnection( Kesco.Lib.Web.Config.Settings.DS_person ) );
			cm.Parameters.Clear();

			cm.CommandText = @"
SELECT TOP 1 Логотип, ВерхнийКолонтитул, НижнийКолонтитул FROM Справочники.dbo.ЛоготипыЛиц WHERE КодЛица=@КодЛица AND ДатаСохранения <= @Date
ORDER BY ДатаСохранения  DESC";

			cm.Parameters.Add( "@КодЛица", _personId );
			cm.Parameters.Add( "@Date", _date );

			try
			{
				if( cm.Connection.State != ConnectionState.Open ) cm.Connection.Open();
				dr = cm.ExecuteReader();

				if( dr.Read() && ( int.Parse( _type ) == 0 || int.Parse( _type ) == 1 || int.Parse( _type ) == 2 ) )
				{
					ms = new MemoryStream( (byte[]) dr.GetValue( int.Parse( _type ) ) );
					if( ms.Length != 0 && !dr.IsDBNull( int.Parse( _type ) ) )
					{
						img = Image.FromStream( ms );

						int w = img.Width;
						if( _w != null && _w.Length > 0) w = int.Parse( _w );

						img = new Bitmap( img, w, ( w * img.Height ) / img.Width );
					}
					ms.Close();
				}
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				if( dr != null )
					if( !dr.IsClosed )
						dr.Close();
				if( cm.Connection.State == ConnectionState.Open )
					cm.Connection.Close();
			}

			return img;
		}


		public static string GetPageFooterHTML(string _personId, string _date, ref int footerHeight)
		{
			SqlCommand cm = new SqlCommand( "", new SqlConnection( Kesco.Lib.Web.Config.Settings.DS_person ) );
			SqlDataReader dr = null;
			string s = "";

			cm.CommandText = @"
SELECT TOP 1 НижнийКолонтитулHTML, НижнийКолонтитулHeight FROM dbo.ЛоготипыЛиц WHERE КодЛица=@КодЛица AND ДатаСохранения <= @Date
ORDER BY ДатаСохранения DESC";

			cm.Parameters.Add( "@КодЛица", _personId );
			cm.Parameters.Add( "@Date", _date );
			try
			{
				if( cm.Connection.State != ConnectionState.Open ) cm.Connection.Open();
				dr = cm.ExecuteReader();

				if( dr.Read())
				{
					s = dr.GetValue(0).ToString();
					footerHeight = int.Parse(dr.GetValue(1).ToString());
				}
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				if( dr != null )
					if( !dr.IsClosed )
						dr.Close();
				if( cm.Connection.State == ConnectionState.Open )
					cm.Connection.Close();
			}

			return s;
		}
	}


		public class LogotipImageHandler : IHttpHandler
		{
			private SqlCommand cm = new SqlCommand( "", new SqlConnection( Kesco.Lib.Web.Config.Settings.DS_person ) );


			public void ProcessRequest( HttpContext context )
			{

				context.Response.Clear();
				try
				{

					string _personId = context.Request.QueryString[ "personid" ];
					string _date = context.Request.QueryString[ "date" ];
					string _type = context.Request.QueryString[ "type" ];

					if( _personId != null )
					{
						if( !Regex.IsMatch( _personId, "^[0-9]{1,}$" ) )
							_personId = "0";
					}
					else
						_personId = "0";

					if( _type != null )
					{
						if( !Regex.IsMatch( _type, "^[0-9]{1,}$" ) )
							_type = "0";
					}
					else
						_type = "0";

					if( _date != null )
					{
						if( !Regex.IsMatch( _date, "^[0-9]{1,}$" ) )
							_date = DateTime.Today.ToString( "yyyyMMdd" );
					}
					else
						_date = DateTime.Today.ToString( "yyyyMMdd" );

					Image img = LogotipImage.GetLogotipImage(_personId,_date,_type, context.Request.QueryString[ "w" ]);

					if( img !=null )
						img.Save( context.Response.OutputStream, ImageFormat.Jpeg );
					else
					{
						Bitmap bmp = new Bitmap( 1, 1 );
						bmp.SetPixel( 0, 0, Color.White );
						bmp.Save( context.Response.OutputStream, ImageFormat.Jpeg );
					}

					context.Response.CacheControl = "no-cache";
				}
				catch( Exception ex )
				{
					throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
				}
			}


			public bool IsReusable
			{
				get { return false; }
			}
		}
	}