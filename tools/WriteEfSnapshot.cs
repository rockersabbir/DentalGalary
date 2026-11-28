using System;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using DG.Repo;

internal static class Program
{
    private static int Main(string[] args)
    {
        Database.SetInitializer<SCHMDbContext>(null);
        var outputResx = args.Length > 0 ? args[0] : "snapshot.resx";
        using (var context = new SCHMDbContext("Data Source=.;Initial Catalog=master;Integrated Security=True;Connect Timeout=1"))
        {
            var edmx = new StringBuilder();
            var settings = new XmlWriterSettings { Encoding = Encoding.UTF8, Indent = true };
            using (var writer = XmlWriter.Create(edmx, settings))
            {
                EdmxWriter.WriteEdmx(context, writer);
            }

            var xml = XDocument.Parse(edmx.ToString());
            var compressed = Compress(xml);
            var escaped = compressed.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
            File.WriteAllText(outputResx, @"<?xml version=""1.0"" encoding=""utf-8""?>
<root>
  <resheader name=""resmimetype""><value>text/microsoft-resx</value></resheader>
  <resheader name=""version""><value>2.0</value></resheader>
  <resheader name=""reader""><value>System.Resources.ResXResourceReader, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089</value></resheader>
  <resheader name=""writer""><value>System.Resources.ResXResourceWriter, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089</value></resheader>
  <data name=""Target"" xml:space=""preserve"">
    <value>" + escaped + @"</value>
  </data>
  <data name=""DefaultSchema"" xml:space=""preserve"">
    <value>dbo</value>
  </data>
</root>
");
            Console.WriteLine("Wrote " + outputResx + " length=" + compressed.Length);
        }
        return 0;
    }

    private static string Compress(XDocument document)
    {
        var compressorType = typeof(DbContext).Assembly.GetType("System.Data.Entity.Migrations.Edm.ModelCompressor", false);
        if (compressorType != null)
        {
            var compressor = Activator.CreateInstance(compressorType);
            var compress = compressorType.GetMethod("Compress", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (compress != null)
            {
                var bytes = (byte[])compress.Invoke(compressor, new object[] { document });
                return Convert.ToBase64String(bytes);
            }
        }
        throw new InvalidOperationException("ModelCompressor not found");
    }
}
