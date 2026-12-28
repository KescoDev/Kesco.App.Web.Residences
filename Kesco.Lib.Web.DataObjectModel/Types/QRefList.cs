using System;
using System.Collections;
using System.Text.RegularExpressions;

namespace Kesco.Lib.Web.DataObjectModel.Types
{
	
	public class QRef
	{
		int	id;		//
		bool p;		//включая родителей
		bool p0;	//все родители (не только первого уровня)
		bool c;		//включая подчиненных
		bool c0;	//все подчиненные (не только первого уровня)
		bool s;		//включая похожие
		bool d;

		#region ACCESSORS
		/// <summary>
		/// Код указанного объекта (int.MinValue, если объект не указан).
		/// </summary>
		public int ID
		{
			get{return id;}
		}
			
		/// <summary>
		/// Если true, то должны применяться все родители (Parents), указанного объекта (ID).
		/// </summary>
		public bool P
		{
			get{return p;}
			set
			{
				if (p==value) return;
				if (value) p0=false; //сбрасываем p0
				p=value;	
			}
		}

		/// <summary>
		/// Если true, то должны применяться родители (Parents) первого уровня, указанного объекта (ID).
		/// </summary>
		public bool P0
		{
			get{return p0;}
			set
			{
				if (p0==value) return;
				if (value) p=false; //сбрасываем p
				p0=value;	
			}
		}
			
		/// <summary>
		/// Если true, то должны применяться все потомки (Children), указанного объекта (ID).
		/// </summary>
		public bool C
		{
			get{return c;}
			set
			{
				if (c==value) return;
				if (value) c0=false; //сбрасываем c0
				c=value;	
			}
		}
			
		/// <summary>
		/// Если true, то должны применяться потомки (Children) первого уровня, указанного объекта.
		/// </summary>
		public bool C0
		{
			get{return c0;}
			set
			{
				if (c0==value) return;
				if (value) c=false; //сбрасываем c
				c0=value;	
			}
		}
			
		/// <summary>
		/// Если true, то должны применяться объекты похожие (Similiar) на указанный.
		/// </summary>
		public bool S
		{
			get{return s;}
			set{s=value;}
		}
			
		/// <summary>
		/// Если true, то должна применяться сортировка по убыванию (DESC). Только для колонок по которым идет сортировка.
		/// </summary>
		public bool D
		{
			get{return d;}
			set{d=value;}
		}
		#endregion

		public string GetText()
		{
			return (id.Equals(int.MinValue)?"":id.ToString())+
					(p?"P":"")+(p0?"P0":"")+
					(c?"C":"")+(c0?"C0":"")+
					(s?"S":"")+
					(d?"D":"");
		}
		

		public QRef(int id)
		{
			this.id=id;
		}
		
		public QRef():this(int.MinValue)
		{
		}
		
	}
	
	
	public enum QRefListModes
	{
		OR,
		AND
	}
	
	
	/// <summary>
	/// Параметр - список объектов
	/// </summary>
	public class QRefList:CollectionBase
	{
		QRefListModes mode; 
		bool negation;
		bool @fixed;

		

		#region Typing collection
		public QRef this[int index]
		{
			get  
			{
				return( (QRef) List[index] );
			}
			set  
			{
				List[index] = value;
			}
		}

		public int Add(QRef value)
		{
			if (value==null) return Count;
			if (Contains(value)) return Count;
			return List.Add(value);
		}

		public int IndexOf(QRef value)
		{
			return List.IndexOf(value);
		}

		public void Insert(int index, QRef value)
		{
			List.Insert(index, value);
		}

		public void Remove(QRef value)
		{
			List.Remove(value);
		}

		public bool Contains(QRef value)
		{
			for(int i=0;i<Count;i++)
			
				if (value!=null&&this[i]!=null&&value.ID==this[i].ID) return true;
			return false;
		}
		
		
		System.Type type=typeof(QRef);
		protected override void OnInsert(int index, Object value)  
		{
			if ( value.GetType() != type)
				throw new ArgumentException( "value must inherit from type "+type.FullName, "value" );
		}

		protected override void OnRemove( int index, Object value )  
		{
			if ( value.GetType() != type)
				throw new ArgumentException( "value must inherit from type "+type.FullName, "value" );
		}

		protected override void OnSet( int index, Object oldValue, Object newValue )  
		{
			if ( newValue.GetType() != type)
				throw new ArgumentException("newValue must inherit from type "+type.FullName, "newValue");
		}

		protected override void OnValidate( Object value )
		{
			if ( value.GetType() != type)
				throw new ArgumentException("value must inherit from type "+type.FullName);
		}
		#endregion
	
		#region ACCESSORS
		/// <summary>
		/// Режим использования списка OR или AND
		/// </summary>
		public QRefListModes Mode 
		{
			get{return mode;}
			set{mode=value;}
		}
		/// <summary>
		/// Отрицание, при использовании содержимое списка должно быть инвертировано
		/// </summary>
		public bool Negation
		{
			get{return negation;}
			set{negation=value;}
		}
		/// <summary>
		/// параметр без подчеркивания (обязательный)
		/// </summary>
		public bool Fixed
		{
			get{return @fixed;}
			set{@fixed=value;}
		}
		#endregion
		
		public static QRefList Parse(string s)
		{
			try
			{
				QRefList list = new QRefList();
				Match m=Regex.Match(s,"^([0-9,PCSD]*)(A|)(N|)$",RegexOptions.IgnoreCase);
				if (!m.Success) throw new Exception("Parser error: "+s);
				list.mode = (m.Groups[2].Length==0?QRefListModes.OR:QRefListModes.AND);
				list.negation = (m.Groups[3].Length>0);
				QRef item;
				string[] arr = m.Groups[1].Value.Split(',');
				for(int i=0;i<arr.Length;i++)
				{
					m=Regex.Match(arr[i],"^(\\d*)(P|P0|)(C|C0|)(S|)(D|)$",RegexOptions.IgnoreCase);
					if (!m.Success) throw new Exception("Parser error: "+s);
					
					item=new QRef(m.Groups[1].Length>0?int.Parse(m.Groups[1].Value):int.MinValue);
					item.P=(m.Groups[2].Length==1);
					item.P0=(m.Groups[2].Length==2);
					item.C=(m.Groups[3].Length==1);
					item.C0=(m.Groups[3].Length==2);
					item.S=(m.Groups[4].Length>0);
					item.D=(m.Groups[5].Length>0);
					list.Add(item);
				}
				return list;
			}
			catch
			{
				throw new Exception("QRefList parser error: "+s);
			}
		}
		
		public static QRefList GetByKey(string key)
		{
			Match m = Regex.Match(System.Web.HttpContext.Current.Request.RawUrl,"(?|&)(_|)"+Regex.Escape(key)+" =([^&=])(&|$)");
			if (!m.Success) return null;
			QRefList list= Parse(m.Groups[3].Value);
			list.@fixed=(m.Groups[2].Length==0);
			return list;
		}

		public string GetText()
		{
			string s="";
			for(int i=0;i<Count;i++)
				s+=(i>0?",":"")+this[i].GetText();
			if (mode==QRefListModes.AND) s+="A";
			if (negation) s+="N";
			return s;
		}

		public QRefList()
		{
			mode=QRefListModes.OR;
			
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
