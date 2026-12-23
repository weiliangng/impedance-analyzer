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
		ConfigurationManager.RefreshSection("appSettings");
		string[] array = ConfigurationManager.AppSettings.AllKeys;
		foreach (string text in array)
		{
			dictionary.Add(text, ConfigurationManager.AppSettings[text]);
		}
		return dictionary;
	}

	public static string GetSetting(string string_0)
	{
		ConfigurationManager.RefreshSection("appSettings");
		return ConfigurationManager.AppSettings[string_0];
	}

	public static void SaveAllSettings(IDictionary<string, string> idictionary_0)
	{
		XmlDocument xmlDocument = LoadXmlDocument();
		XmlNode xmlNode = ((XmlNode)xmlDocument).SelectSingleNode("//appSettings");
		if (xmlNode != null)
		{
			IEnumerator<KeyValuePair<string, string>> enumerator = idictionary_0.GetEnumerator();
			try
			{
				while (((IEnumerator)enumerator).MoveNext())
				{
					KeyValuePair<string, string> current = enumerator.Current;
					XmlElement xmlElement = (XmlElement)xmlNode.SelectSingleNode(string.Format("//add[@key='{0}']", ((object)current.Key)));
					if (xmlElement == null)
					{
						xmlElement = xmlDocument.CreateElement("add");
						xmlElement.SetAttribute("key", current.Key);
						xmlElement.SetAttribute("value", current.Value);
						xmlNode.AppendChild(((XmlNode)xmlElement));
					}
					else
					{
						xmlElement.SetAttribute("value", current.Value);
					}
				}
			}
			finally
			{
				if (enumerator != null)
				{
					((IDisposable)enumerator).Dispose();
				}
			}
			xmlDocument.Save(GetConfigFilePath());
			return;
		}
		throw new InvalidOperationException("appSettings section not found in config file.");
	}

	public static void SetSetting(string string_0, string string_1)
	{
		XmlDocument xmlDocument = LoadXmlDocument();
		XmlNode xmlNode = ((XmlNode)xmlDocument).SelectSingleNode("//appSettings");
		if (xmlNode == null)
		{
			throw new InvalidOperationException("appSettings section not found in config file.");
		}
		try
		{
			XmlElement xmlElement = (XmlElement)xmlNode.SelectSingleNode(string.Format("//add[@key='{0}']", ((object)string_0)));
			if (xmlElement != null)
			{
				xmlElement.SetAttribute("value", string_1);
			}
			else
			{
				xmlElement = xmlDocument.CreateElement("add");
				xmlElement.SetAttribute("key", string_0);
				xmlElement.SetAttribute("value", string_1);
				xmlNode.AppendChild(((XmlNode)xmlElement));
			}
			xmlDocument.Save(GetConfigFilePath());
		}
		catch
		{
			throw;
		}
	}

	public static void RemoveSetting(string string_0)
	{
		XmlDocument xmlDocument = LoadXmlDocument();
		XmlNode xmlNode = ((XmlNode)xmlDocument).SelectSingleNode("//appSettings");
		try
		{
			if (xmlNode == null)
			{
				throw new InvalidOperationException("appSettings section not found in config file.");
			}
			xmlNode.RemoveChild(xmlNode.SelectSingleNode(string.Format("//add[@key='{0}']", ((object)string_0))));
			xmlDocument.Save(GetConfigFilePath());
		}
		catch (NullReferenceException exception_)
		{
			throw new Exception(string.Format("The key {0} does not exist.", ((object)string_0)), ((Exception)exception_));
		}
	}

	internal static XmlDocument LoadXmlDocument()
	{
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(GetConfigFilePath());
			return xmlDocument;
		}
		catch (FileNotFoundException exception_)
		{
			throw new Exception("No configuration file found.", ((Exception)exception_));
		}
	}

	internal static string GetConfigFilePath()
	{
		if (!string.IsNullOrEmpty(KJjFTeHgRgGaAABNDfblCArdPtSK))
		{
			return KJjFTeHgRgGaAABNDfblCArdPtSK;
		}
		return (Assembly.GetEntryAssembly().Location + ".config");
	}
}
