using System;
using System.Xml;
using System.Collections;

namespace Kesco.Lib.Web.DataObjectModel.Business
{
	/// <summary>
	/// Summary description for ValidationLog.
	/// </summary>
	
	
	public enum OperationLogEntryType
	{
		Information,
		Warning,
		Error
	}
	public struct OperationLogEntry
	{
		OperationLogEntryType entryType;
		string name;
		string message;
		string description;

		#region ACCESSORS
		public OperationLogEntryType EntryType
		{
			get
			{
				return entryType;
			}
		}
	
		/// <summary>
		/// системное имя (выводится для javascript)
		/// </summary>
		public string Name
		{
			get
			{
				return name;
			}
		}

		/// <summary>
		/// сообщение для пользователя
		/// </summary>
		public string Message
		{
			get
			{
				return message;
			}
		}
		
		public string Description
		{
			get
			{
				return description;
			}
		}
		#endregion
		
		public OperationLogEntry(OperationLogEntryType entryType, string name, string message, string description)
		{
			this.entryType=entryType;
			this.name=name;
			this.message=message;
			this.description=description;
		}
	}



	public class OperationLog
	{
		ArrayList arr = new ArrayList();
	
		
		public void Add(OperationLogEntry entry)
		{
			arr.Add(entry);
		}
		public void Remove(string name)
		{
			for(int i=arr.Count-1;i>=0;i--)
				if (((OperationLogEntry)arr[i]).Name.Equals(name))
					arr.RemoveAt(i);
		}
		
		public bool HasWarnings
		{
			get
			{
				foreach(OperationLogEntry entry in arr)
					if (entry.EntryType==OperationLogEntryType.Warning) return true;
				return false;
			}
		}
		public bool HasErrors
		{
			get
			{
				foreach(OperationLogEntry entry in arr)
					if (entry.EntryType==OperationLogEntryType.Error) return true;
				return false;
			}
		}

		public void SaveToXmlElement(XmlElement el)
		{
			XmlElement log;
			foreach(OperationLogEntry entry in arr)
			{
				el.AppendChild(log=el.OwnerDocument.CreateElement("Log"));
				log.SetAttribute("entryType",entry.EntryType.ToString());
				log.SetAttribute("name",entry.Name);
				log.SetAttribute("message",entry.Message);
				log.SetAttribute("description",entry.Description);
			}
		}
		
		
		public OperationLog()
		{
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
