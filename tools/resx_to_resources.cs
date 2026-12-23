using System;
using System.Collections;
using System.Resources;

// Compiles a WinForms .resx to a .resources file using .NET Framework's
// ResXResourceReader/ResourceWriter (no System.Resources.Extensions needed).
class ResxToResources
{
    static int Main(string[] args)
    {
        if (args.Length != 2)
        {
            Console.Error.WriteLine("usage: ResxToResources.exe in.resx out.resources");
            return 2;
        }
        try
        {
            using (var reader = new ResXResourceReader(args[0]))
            using (var writer = new ResourceWriter(args[1]))
            {
                foreach (DictionaryEntry entry in reader)
                    writer.AddResource((string)entry.Key, entry.Value);
            }
            return 0;
        }
        catch (Exception e)
        {
            Console.Error.WriteLine(e);
            return 1;
        }
    }
}
