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
		smethod_0("appSettings");
		string[] array = smethod_2(smethod_1());
		foreach (string text in array)
		{
			dictionary.Add(text, smethod_3(smethod_1(), text));
		}
		return dictionary;
	}

	public static string rJhfCnJDxcjpunGyRVxJhbCYcmyqA(string string_0)
	{
		smethod_0("appSettings");
		return smethod_3(smethod_1(), string_0);
	}

	public static void DQHCKIFaqfgEfSdwppjvIjbfKUGZA(IDictionary<string, string> idictionary_0)
	{
		XmlDocument xmlDocument = EjTYbrwrrvwsVodMjKNioJeMFudU();
		XmlNode xmlNode = smethod_4((XmlNode)xmlDocument, "//appSettings");
		if (xmlNode != null)
		{
			IEnumerator<KeyValuePair<string, string>> enumerator = idictionary_0.GetEnumerator();
			try
			{
				while (smethod_10((IEnumerator)enumerator))
				{
					KeyValuePair<string, string> current = enumerator.Current;
					XmlElement xmlElement = (XmlElement)smethod_4(xmlNode, smethod_6("//add[@key='{0}']", (object)current.Key));
					if (xmlElement == null)
					{
						xmlElement = smethod_8(xmlDocument, "add");
						smethod_7(xmlElement, "key", current.Key);
						smethod_7(xmlElement, "value", current.Value);
						smethod_9(xmlNode, (XmlNode)xmlElement);
					}
					else
					{
						smethod_7(xmlElement, "value", current.Value);
					}
				}
			}
			finally
			{
				if (enumerator != null)
				{
					smethod_11((IDisposable)enumerator);
				}
			}
			smethod_12(xmlDocument, lrqmyvQrticcWJkhgmVWLNRzeduc());
			return;
		}
		throw smethod_5("appSettings section not found in config file.");
	}

	public static void ruEijXNdrDuWmKWfjiLrQfEvHpOf(string string_0, string string_1)
	{
		XmlDocument xmlDocument = EjTYbrwrrvwsVodMjKNioJeMFudU();
		XmlNode xmlNode = smethod_4((XmlNode)xmlDocument, "//appSettings");
		if (xmlNode == null)
		{
			throw smethod_5("appSettings section not found in config file.");
		}
		try
		{
			XmlElement xmlElement = (XmlElement)smethod_4(xmlNode, smethod_6("//add[@key='{0}']", (object)string_0));
			if (xmlElement != null)
			{
				smethod_7(xmlElement, "value", string_1);
			}
			else
			{
				xmlElement = smethod_8(xmlDocument, "add");
				smethod_7(xmlElement, "key", string_0);
				smethod_7(xmlElement, "value", string_1);
				smethod_9(xmlNode, (XmlNode)xmlElement);
			}
			smethod_12(xmlDocument, lrqmyvQrticcWJkhgmVWLNRzeduc());
		}
		catch
		{
			throw;
		}
	}

	public static void zOUKLTrDHIkAKfTDvElJbtwbFxek(string string_0)
	{
		XmlDocument xmlDocument = EjTYbrwrrvwsVodMjKNioJeMFudU();
		XmlNode xmlNode = smethod_4((XmlNode)xmlDocument, "//appSettings");
		try
		{
			if (xmlNode == null)
			{
				throw smethod_5("appSettings section not found in config file.");
			}
			smethod_13(xmlNode, smethod_4(xmlNode, smethod_6("//add[@key='{0}']", (object)string_0)));
			smethod_12(xmlDocument, lrqmyvQrticcWJkhgmVWLNRzeduc());
		}
		catch (NullReferenceException exception_)
		{
			throw smethod_14(smethod_6("The key {0} does not exist.", (object)string_0), (Exception)exception_);
		}
	}

	internal static XmlDocument EjTYbrwrrvwsVodMjKNioJeMFudU()
	{
		try
		{
			XmlDocument xmlDocument = smethod_15();
			smethod_16(xmlDocument, lrqmyvQrticcWJkhgmVWLNRzeduc());
			return xmlDocument;
		}
		catch (FileNotFoundException exception_)
		{
			throw smethod_14("No configuration file found.", (Exception)exception_);
		}
	}

	internal static string lrqmyvQrticcWJkhgmVWLNRzeduc()
	{
		if (!smethod_17(KJjFTeHgRgGaAABNDfblCArdPtSK))
		{
			return KJjFTeHgRgGaAABNDfblCArdPtSK;
		}
		return smethod_20(smethod_19(smethod_18()), ".config");
	}

	internal static void smethod_0(string string_0)
	{
		ConfigurationManager.RefreshSection(string_0);
	}

	internal static NameValueCollection smethod_1()
	{
		return ConfigurationManager.AppSettings;
	}

	internal static string[] smethod_2(NameValueCollection nameValueCollection_0)
	{
		return nameValueCollection_0.AllKeys;
	}

	internal static string smethod_3(NameValueCollection nameValueCollection_0, string string_0)
	{
		return nameValueCollection_0[string_0];
	}

	internal static XmlNode smethod_4(XmlNode xmlNode_0, string string_0)
	{
		return xmlNode_0.SelectSingleNode(string_0);
	}

	internal static InvalidOperationException smethod_5(string string_0)
	{
		return new InvalidOperationException(string_0);
	}

	internal static string smethod_6(string string_0, object object_0)
	{
		return string.Format(string_0, object_0);
	}

	internal static void smethod_7(XmlElement xmlElement_0, string string_0, string string_1)
	{
		xmlElement_0.SetAttribute(string_0, string_1);
	}

	internal static XmlElement smethod_8(XmlDocument xmlDocument_0, string string_0)
	{
		return xmlDocument_0.CreateElement(string_0);
	}

	internal static XmlNode smethod_9(XmlNode xmlNode_0, XmlNode xmlNode_1)
	{
		return xmlNode_0.AppendChild(xmlNode_1);
	}

	internal static bool smethod_10(IEnumerator ienumerator_0)
	{
		return ienumerator_0.MoveNext();
	}

	internal static void smethod_11(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	internal static void smethod_12(XmlDocument xmlDocument_0, string string_0)
	{
		xmlDocument_0.Save(string_0);
	}

	internal static XmlNode smethod_13(XmlNode xmlNode_0, XmlNode xmlNode_1)
	{
		return xmlNode_0.RemoveChild(xmlNode_1);
	}

	internal static Exception smethod_14(string string_0, Exception exception_0)
	{
		return new Exception(string_0, exception_0);
	}

	internal static XmlDocument smethod_15()
	{
		return new XmlDocument();
	}

	internal static void smethod_16(XmlDocument xmlDocument_0, string string_0)
	{
		xmlDocument_0.Load(string_0);
	}

	internal static bool smethod_17(string string_0)
	{
		return string.IsNullOrEmpty(string_0);
	}

	internal static Assembly smethod_18()
	{
		return Assembly.GetEntryAssembly();
	}

	internal static string smethod_19(Assembly assembly_0)
	{
		return assembly_0.Location;
	}

	internal static string smethod_20(string string_0, string string_1)
	{
		return string_0 + string_1;
	}
}
