using System;

internal static class StringHash
{
	internal static uint ComputeFnv1aHash(string text)
	{
		uint hash = default(uint);
		if (text != null)
		{
			hash = 2166136261u;
			for (int i = 0; i < text.Length; i++)
			{
				hash = (text[i] ^ hash) * 16777619;
			}
		}
		return hash;
	}
}
