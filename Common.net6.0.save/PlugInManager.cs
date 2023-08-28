using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Reflection;

namespace Common
{
    public class PluginManager<I>
    {
        #region Members
        private string _filter;
        private string _path;
        #endregion

       #region Constructor
       public PluginManager(string filter, string path="")
       {
           _filter = filter;
           if ((path == "") || (path == null))
           {
               path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location).ToLower();
           }
           _path = new Uri(path).LocalPath;
       }
       #endregion

       #region Get 'Template' Method
       public I Get()
	   {
	      Type targetType = typeof(I);
	      I interfacePlugin = default(I);
	      string pluginFilter = _filter;

	      List<Assembly> availablePlugins = new List<Assembly>();
	      string[] pluginFileNames = Directory.GetFiles(_path, _filter);
	      Assembly pluginAssembly = null;
	      foreach (string fileName in pluginFileNames)
	      {
             //if (IsNETAssembly(fileName))
             //{
	            pluginAssembly = Assembly.LoadFrom(fileName);
	            if (pluginAssembly != null)
	               availablePlugins.Add(pluginAssembly);
             //}
	      }

	      object interfaceObject = null;

	      Type[] pluginTypes = null;
	      Type interfaceType = null;

	      for (int i = 0; i < availablePlugins.Count; i++)
	      {
	         pluginTypes = availablePlugins[i].GetTypes();
	         foreach (Type pluginType in pluginTypes)
	         {
	            interfaceType = pluginType.GetInterface(targetType.FullName);
	            if (interfaceType != null)
	            {
					try
					{
						interfaceObject = availablePlugins[i].CreateInstance(pluginType.FullName);
					}
					catch (Exception)
					{
						interfaceObject = null;
					}
	               if (interfaceObject != null)
	               {
	                  interfacePlugin = (I) interfaceObject;
	                  if (interfacePlugin != null)
	                  {
						foreach (PropertyInfo pi in pluginType.GetProperties())
						{
							if (pi.Name == "IsPlugInClass")
							{
                                bool IsPlugInClass = Convert.ToBoolean(pluginType.InvokeMember("IsPlugInClass", BindingFlags.GetProperty, null, interfacePlugin, null));
                                if (IsPlugInClass == true)
									return interfacePlugin;
							}
						}
	                  }
	               }
	            }
	         }
	      }
          return default(I);
		}
       #endregion

        #region IsNETAssembly Method
        internal static bool IsNETAssembly(string filename)
        {
            // This is a good find, below are the credits:
            // From:
            // http://geekswithblogs.net/rupreet/archive/2005/11/02/58873.aspx
             //


            if (string.IsNullOrEmpty(filename)
                || File.Exists(filename) == false)
            {
                return false;
            }

            bool result = false;

            using (Stream fs = new FileStream(filename, FileMode.Open, FileAccess.Read))
            {
                BinaryReader reader = new BinaryReader(fs);

                //PE Header starts @ 0x3C (60). Its a 4 byte header.
                fs.Position = 0x3C;
                uint peHeader = reader.ReadUInt32();

                //Moving to PE Header start location...
                fs.Position = peHeader;
                uint peHeaderSignature = reader.ReadUInt32();

                //We can also show all these value, but we will be
                //limiting to the CLI header test.

                ushort machine = reader.ReadUInt16();
                ushort sections = reader.ReadUInt16();
                uint timestamp = reader.ReadUInt32();
                uint pSymbolTable = reader.ReadUInt32();
                uint noOfSymbol = reader.ReadUInt32();
                ushort optionalHeaderSize = reader.ReadUInt16();
                ushort characteristics = reader.ReadUInt16();

                /*
                 * Now we are at the end of the PE Header and from here, the 
                 * PE Optional Headers starts...
                 * To go directly to the datadictionary, we'll increase the
                 * stream’s current position to with 96 (0x60). 96 because,
                 * 28 for Standard fields
                 * 68 for NT-specific fields
                 * From here DataDictionary starts...and its of total 128 bytes. DataDictionay has 16 directories in total,
                 * doing simple maths 128/16 = 8.
                 * So each directory is of 8 bytes.
                 * In this 8 bytes, 4 bytes is of RVA and 4 bytes of Size.
                 * btw, the 15th directory consist of CLR header! if its 0, its not a CLR file :)
                 * */

                ushort dataDictionaryStart = Convert.ToUInt16(Convert.ToUInt16(fs.Position) + 0x60);
                fs.Position = dataDictionaryStart;

                uint[] dataDictionaryRVA = new uint[16];
                uint[] dataDictionarySize = new uint[16];

                for (int i = 0; i < 15; i++)
                {
                    dataDictionaryRVA[i] = reader.ReadUInt32();
                    dataDictionarySize[i] = reader.ReadUInt32();
                }

                result = (dataDictionaryRVA[14] != 0);
            }

            return result;
        }
        #endregion

    }
}
