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
	internal static string configFilePath;

	public static string ConfigFilePath
	{
		[CompilerGenerated]
		get
		{
			return configFilePath;
		}
		[CompilerGenerated]
		set
		{
			configFilePath = value;
		}
	}

	public static IDictionary<string, string> GetAllSettings()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		ConfigurationManager.RefreshSection("appSettings");
		string[] keys = ConfigurationManager.AppSettings.AllKeys;
		foreach (string key in keys)
		{
			dictionary.Add(key, ConfigurationManager.AppSettings[key]);
		}
		return dictionary;
	}

	public static string GetSetting(string key)
	{
		ConfigurationManager.RefreshSection("appSettings");
		return ConfigurationManager.AppSettings[key];
	}

	public static void SaveAllSettings(IDictionary<string, string> settings)
	{
		XmlDocument xmlDocument = LoadXmlDocument();
		XmlNode appSettingsNode = ((XmlNode)xmlDocument).SelectSingleNode("//appSettings");
		if (appSettingsNode != null)
		{
			IEnumerator<KeyValuePair<string, string>> enumerator = settings.GetEnumerator();
			try
			{
				while (((IEnumerator)enumerator).MoveNext())
				{
					KeyValuePair<string, string> setting = enumerator.Current;
					XmlElement element = (XmlElement)appSettingsNode.SelectSingleNode(string.Format("//add[@key='{0}']", ((object)setting.Key)));
					if (element == null)
					{
						element = xmlDocument.CreateElement("add");
						element.SetAttribute("key", setting.Key);
						element.SetAttribute("value", setting.Value);
						appSettingsNode.AppendChild(((XmlNode)element));
					}
					else
					{
						element.SetAttribute("value", setting.Value);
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

	public static void SetSetting(string key, string value)
	{
		XmlDocument xmlDocument = LoadXmlDocument();
		XmlNode appSettingsNode = ((XmlNode)xmlDocument).SelectSingleNode("//appSettings");
		if (appSettingsNode == null)
		{
			throw new InvalidOperationException("appSettings section not found in config file.");
		}
		try
		{
			XmlElement element = (XmlElement)appSettingsNode.SelectSingleNode(string.Format("//add[@key='{0}']", ((object)key)));
			if (element != null)
			{
				element.SetAttribute("value", value);
			}
			else
			{
				element = xmlDocument.CreateElement("add");
				element.SetAttribute("key", key);
				element.SetAttribute("value", value);
				appSettingsNode.AppendChild(((XmlNode)element));
			}
			xmlDocument.Save(GetConfigFilePath());
		}
		catch
		{
			throw;
		}
	}

	public static void RemoveSetting(string key)
	{
		XmlDocument xmlDocument = LoadXmlDocument();
		XmlNode appSettingsNode = ((XmlNode)xmlDocument).SelectSingleNode("//appSettings");
		try
		{
			if (appSettingsNode == null)
			{
				throw new InvalidOperationException("appSettings section not found in config file.");
			}
			appSettingsNode.RemoveChild(appSettingsNode.SelectSingleNode(string.Format("//add[@key='{0}']", ((object)key))));
			xmlDocument.Save(GetConfigFilePath());
		}
		catch (NullReferenceException exception)
		{
			throw new Exception(string.Format("The key {0} does not exist.", ((object)key)), ((Exception)exception));
		}
	}

	internal static XmlDocument LoadXmlDocument()
	{
		try
		{
			XmlDocument document = new XmlDocument();
			document.Load(GetConfigFilePath());
			return document;
		}
		catch (FileNotFoundException exception)
		{
			throw new Exception("No configuration file found.", ((Exception)exception));
		}
	}

	internal static string GetConfigFilePath()
	{
		if (!string.IsNullOrEmpty(ConfigFilePath))
		{
			return ConfigFilePath;
		}
		return (Assembly.GetEntryAssembly().Location + ".config");
	}
}
