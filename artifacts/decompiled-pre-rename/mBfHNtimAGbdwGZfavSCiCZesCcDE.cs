using System.Collections.Generic;
using System.Reflection;

public abstract class mBfHNtimAGbdwGZfavSCiCZesCcDE<T> : List<T> where T : ngKAXFDkgLCsauqeBsLkCLyedZRg, new()
{
	public void GULSUzLCURneXuntpDZpuIhEVuZd(IDictionary<string, string> idictionary_0)
	{
		string text = FXnkKhcgvmCsqWSxhRtkFFMwZXYk();
		string key = mBfHNtimAGbdwGZfavSCiCZesCcDE<T>._200B_206D_206B_206D_202A_200E_206C_206F_202D_202C_206E_202D_206E_206D_206A_206F_200D_202E_200E_200F_200C_200C_200B_202E_206C_202D_206F_200B_200E_206C_202E_206D_200F_206B_206C_200E_200C_206E_202D_206C_202E(text, "/count");
		if (idictionary_0.ContainsKey(key) && int.TryParse(idictionary_0[key], out var result))
		{
			for (int i = 1; i <= result; i++)
			{
				T val = new T();
				val.GULSUzLCURneXuntpDZpuIhEVuZd(idictionary_0, i, text);
				Add(val);
			}
		}
	}

	public void qVHxjkIlSEHqanUIIxSEJvsaWPTl(IDictionary<string, string> idictionary_0)
	{
		int num = 1;
		string text = FXnkKhcgvmCsqWSxhRtkFFMwZXYk();
		string key = mBfHNtimAGbdwGZfavSCiCZesCcDE<T>._200B_206D_206B_206D_202A_200E_206C_206F_202D_202C_206E_202D_206E_206D_206A_206F_200D_202E_200E_200F_200C_200C_200B_202E_206C_202D_206F_200B_200E_206C_202E_206D_200F_206B_206C_200E_200C_206E_202D_206C_202E(text, "/count");
		if (!idictionary_0.ContainsKey(key))
		{
			idictionary_0.Add(key, base.Count.ToString());
		}
		else
		{
			idictionary_0[key] = base.Count.ToString();
		}
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.qVHxjkIlSEHqanUIIxSEJvsaWPTl(idictionary_0, num++, text);
		}
	}

	private string FXnkKhcgvmCsqWSxhRtkFFMwZXYk()
	{
		return ((yQZJyRBBJHRYhftgYEeeofpKChkK)mBfHNtimAGbdwGZfavSCiCZesCcDE<T>._202B_200F_200E_206A_202C_200D_200B_200F_202E_206D_206C_200E_206D_206F_200D_206A_206D_202B_206D_200C_200C_200B_206A_206D_200D_206A_206E_206A_206D_206D_206D_200F_206D_200D_202A_200E_200D_202E_206F_200D_202E((MemberInfo)mBfHNtimAGbdwGZfavSCiCZesCcDE<T>._202B_200C_200F_202C_202B_200B_206B_200D_200D_200D_200C_202E_202B_206F_200F_202E_206E_202A_200D_202A_206D_202E_200D_200F_206A_200B_200C_202D_202B_200B_200F_200F_206B_206A_202B_200E_206F_206A_206D_202C_202E((object)this), mBfHNtimAGbdwGZfavSCiCZesCcDE<T>._202A_206F_206B_200B_202C_202E_202E_200F_202C_206E_202D_206A_202C_206A_206B_206B_200F_202B_206C_200D_202E_202C_202D_206F_200E_200E_200C_206B_202C_206F_202E_202C_206B_206F_200E_202A_206C_202D_202D_200E_202E(typeof(yQZJyRBBJHRYhftgYEeeofpKChkK).TypeHandle))).WlkrIynYqseivanDFZcTzlzDLsSd;
	}
}
