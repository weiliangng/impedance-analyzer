using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml;

public static class AppConfigFile
{
	[CompilerGenerated]
	internal static string tkjCpjfPJeoZPbVLdgHTTTXcYzwYb;

	public static string KJjFTeHgRgGaAABNDfblCArdPtSK
	{
		[CompilerGenerated]
		get
		{
			return tkjCpjfPJeoZPbVLdgHTTTXcYzwYb;
		}
		[CompilerGenerated]
		set
		{
			tkjCpjfPJeoZPbVLdgHTTTXcYzwYb = value;
		}
	}

	public static IDictionary<string, string> plKeIHRsTQLFzbYnpAaVRPqJPSUU()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		RefreshSection2("appSettings");
		string[] array = GetAllKeys(GetAppSettings());
		foreach (string text in array)
		{
			dictionary.Add(text, GetNamedValue(GetAppSettings(), text));
		}
		return dictionary;
	}

	public static string GetSetting(string string_0)
	{
		RefreshSection2("appSettings");
		return GetNamedValue(GetAppSettings(), string_0);
	}

	public static void SaveAllSettings(IDictionary<string, string> idictionary_0)
	{
		XmlDocument xmlDocument = LoadXmlDocument();
		XmlNode xmlNode = SelectSingleNode2((XmlNode)xmlDocument, "//appSettings");
		if (xmlNode != null)
		{
			IEnumerator<KeyValuePair<string, string>> enumerator = idictionary_0.GetEnumerator();
			try
			{
				while (MoveNext2((IEnumerator)enumerator))
				{
					KeyValuePair<string, string> current = enumerator.Current;
					XmlElement xmlElement = (XmlElement)SelectSingleNode2(xmlNode, Format2("//add[@key='{0}']", (object)current.Key));
					if (xmlElement == null)
					{
						xmlElement = CreateElement2(xmlDocument, "add");
						SetAttribute2(xmlElement, "key", current.Key);
						SetAttribute2(xmlElement, "value", current.Value);
						AppendChild2(xmlNode, (XmlNode)xmlElement);
					}
					else
					{
						SetAttribute2(xmlElement, "value", current.Value);
					}
				}
			}
			finally
			{
				if (enumerator != null)
				{
					DisposeObject((IDisposable)enumerator);
				}
			}
			Save2(xmlDocument, GetConfigFilePath());
			return;
		}
		throw CreateInvalidOperationException("appSettings section not found in config file.");
	}

	public static void SetSetting(string string_0, string string_1)
	{
		XmlDocument xmlDocument = LoadXmlDocument();
		XmlNode xmlNode = SelectSingleNode2((XmlNode)xmlDocument, "//appSettings");
		if (xmlNode == null)
		{
			throw CreateInvalidOperationException("appSettings section not found in config file.");
		}
		try
		{
			XmlElement xmlElement = (XmlElement)SelectSingleNode2(xmlNode, Format2("//add[@key='{0}']", (object)string_0));
			if (xmlElement != null)
			{
				SetAttribute2(xmlElement, "value", string_1);
			}
			else
			{
				xmlElement = CreateElement2(xmlDocument, "add");
				SetAttribute2(xmlElement, "key", string_0);
				SetAttribute2(xmlElement, "value", string_1);
				AppendChild2(xmlNode, (XmlNode)xmlElement);
			}
			Save2(xmlDocument, GetConfigFilePath());
		}
		catch
		{
			throw;
		}
	}

	public static void RemoveSetting(string string_0)
	{
		XmlDocument xmlDocument = LoadXmlDocument();
		XmlNode xmlNode = SelectSingleNode2((XmlNode)xmlDocument, "//appSettings");
		try
		{
			if (xmlNode == null)
			{
				throw CreateInvalidOperationException("appSettings section not found in config file.");
			}
			RemoveChild2(xmlNode, SelectSingleNode2(xmlNode, Format2("//add[@key='{0}']", (object)string_0)));
			Save2(xmlDocument, GetConfigFilePath());
		}
		catch (NullReferenceException exception_)
		{
			throw CreateException(Format2("The key {0} does not exist.", (object)string_0), (Exception)exception_);
		}
	}

	internal static XmlDocument LoadXmlDocument()
	{
		try
		{
			XmlDocument xmlDocument = CreateXmlDocument();
			Load2(xmlDocument, GetConfigFilePath());
			return xmlDocument;
		}
		catch (FileNotFoundException exception_)
		{
			throw CreateException("No configuration file found.", (Exception)exception_);
		}
	}

	internal static string GetConfigFilePath()
	{
		if (!IsNullOrEmpty2(KJjFTeHgRgGaAABNDfblCArdPtSK))
		{
			return KJjFTeHgRgGaAABNDfblCArdPtSK;
		}
		return ConcatStrings(GetLocation(GetEntryAssembly2()), ".config");
	}

	internal static void RefreshSection2(string string_0)
	{
		ConfigurationManager.RefreshSection(string_0);
	}

	internal static NameValueCollection GetAppSettings()
	{
		return ConfigurationManager.AppSettings;
	}

	internal static string[] GetAllKeys(NameValueCollection nameValueCollection_0)
	{
		return nameValueCollection_0.AllKeys;
	}

	internal static string GetNamedValue(NameValueCollection nameValueCollection_0, string string_0)
	{
		return nameValueCollection_0[string_0];
	}

	internal static XmlNode SelectSingleNode2(XmlNode xmlNode_0, string string_0)
	{
		return xmlNode_0.SelectSingleNode(string_0);
	}

	internal static InvalidOperationException CreateInvalidOperationException(string string_0)
	{
		return new InvalidOperationException(string_0);
	}

	internal static string Format2(string string_0, object object_0)
	{
		return string.Format(string_0, object_0);
	}

	internal static void SetAttribute2(XmlElement xmlElement_0, string string_0, string string_1)
	{
		xmlElement_0.SetAttribute(string_0, string_1);
	}

	internal static XmlElement CreateElement2(XmlDocument xmlDocument_0, string string_0)
	{
		return xmlDocument_0.CreateElement(string_0);
	}

	internal static XmlNode AppendChild2(XmlNode xmlNode_0, XmlNode xmlNode_1)
	{
		return xmlNode_0.AppendChild(xmlNode_1);
	}

	internal static bool MoveNext2(IEnumerator ienumerator_0)
	{
		return ienumerator_0.MoveNext();
	}

	internal static void DisposeObject(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	internal static void Save2(XmlDocument xmlDocument_0, string string_0)
	{
		xmlDocument_0.Save(string_0);
	}

	internal static XmlNode RemoveChild2(XmlNode xmlNode_0, XmlNode xmlNode_1)
	{
		return xmlNode_0.RemoveChild(xmlNode_1);
	}

	internal static Exception CreateException(string string_0, Exception exception_0)
	{
		return new Exception(string_0, exception_0);
	}

	internal static XmlDocument CreateXmlDocument()
	{
		return new XmlDocument();
	}

	internal static void Load2(XmlDocument xmlDocument_0, string string_0)
	{
		xmlDocument_0.Load(string_0);
	}

	internal static bool IsNullOrEmpty2(string string_0)
	{
		return string.IsNullOrEmpty(string_0);
	}

	internal static Assembly GetEntryAssembly2()
	{
		return Assembly.GetEntryAssembly();
	}

	internal static string GetLocation(Assembly assembly_0)
	{
		return assembly_0.Location;
	}

	internal static string ConcatStrings(string string_0, string string_1)
	{
		return string_0 + string_1;
	}
}
