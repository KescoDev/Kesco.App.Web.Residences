using System;
using System.Collections.Specialized;
using System.Reflection;
using Kesco.Lib.Web.Entities;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class Binder
	{
		protected object obj;
		protected string property;
		private Kesco.Lib.Web.DocTypes.Field field = null;

		public virtual string Value
		{
			get
			{
				if( obj == null ) throw new NullReferenceException( "Binder doesn't contain object to store value (property: " + property + ")" );

				if( field != null )
				{
					Business.V2.Docs.Doc doc = obj as Business.V2.Docs.Doc;
					if( doc == null ) throw new InvalidCastException( "Binder can't cast object to V2.Docs.Document type (field: " + field._ID + ")" );

					StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( ( (Business.V2.Docs.Doc) obj )._GetBaseDocs( field._ID ) );
					return col.Count > 0 ? col[ 0 ] : "";
				}
				else
				{
					Type t = obj.GetType();
					PropertyInfo pi = t.GetProperty( property, BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase );
					if( pi == null ) throw new MemberAccessException( "Binder can't find property " + property + "." );

					string x = (string) pi.GetValue( obj, null );
					return x == null ? "" : x;
				}
			}
			set
			{
				try
				{
					if( field != null )
					{
						( (Business.V2.Docs.Doc) obj )._SetBaseDocs( field._ID, value ); // присваеваем пустую строку или единственное значение
					}
					else
					{
						Type t = obj.GetType();
						PropertyInfo pi = t.GetProperty( property, BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase );
						if( pi == null ) throw new Exception( t.ToString() + " doesn't contain property " + property );

						pi.SetValue( obj, value, null );
					}
				}
				catch( Exception ex )
				{
					if( ex.InnerException != null ) throw ex.InnerException;
					else throw new Exception( "BinderError while Set " + property );
				}
			}
		}


		/// <summary>
		/// Задание биндера на свойство объекта через название свойства
		/// </summary>
		/// <param name="obj">объект, свойство которого биндим</param>
		/// <param name="property">название свойства</param>
		public Binder( object obj, string property )
		{
			this.obj = obj;
			this.property = property;
		}


		/// <summary>
		/// Задание биндера на свойство объекта через поле документа.
		/// Использование этого конструктора возможно для свойств, у которых dataMapping сразу идет на имя свойства объекта (без propColMapping)
		/// </summary>
		/// <param name="obj">объект, свойство которого биндим</param>
		/// <param name="field">поле документа, используемое для задания связи контрол-свойство</param>
		public Binder( object obj, Kesco.Lib.Web.DocTypes.Field field )
		{
			this.obj = obj;
            if (field._FieldType.Equals(Kesco.Lib.Web.DocTypes.FieldType._Doc))
				this.field = field;
			else
				this.property = "_" + Business.V2.Docs.Doc.DataMapping[ field.ColumnName ];
		}
	}


	public class V2EntityDirectBinder : Binder
	{
		public override string Value
		{
			get { return ( (Entity) obj ).GetProp( property ); }
			set { ( (Entity) obj ).SetProp( property, value ); }
		}


		public V2EntityDirectBinder( Entity entity, string propKey ) : base( entity, propKey )
		{
		}
	}
}