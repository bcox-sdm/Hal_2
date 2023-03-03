using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using System.Security.Principal;
using System.Drawing;
using System.Reflection;
using System.Globalization;

namespace Common
{
    public interface ISettingsHandler
    {
        void SaveSettings(XElement SettingsRoot = null);
        void RestoreSettings(XElement SettingsRoot = null);
    }

    /// <summary>
    /// SettingsHandler - Class to save/restore user app settings in an xml file.  The specified file name will be in the users's local application data folder under the Stratasys Direct folder.
    /// 
    /// Steps to use:
    /// 1) Declare each module that wishes to save/restore information to descend from the Interface ISettingsSaveRestore.
    /// 2) Implement the two functions defined in the interface to save and restore the appropriate parameters.
    ///		
    ///		a) Save() - Use the static routine SettingsHandler.SetValue() defined in this class to save key/value pairs. Values can be any object with a xml converter defined.
    ///				Example:
    ///						public void Save()
    ///						{
    ///							SettingsHandler.SetValue("IOExpansionDevice", IOExpansionDevice);
    ///						}
    ///		b) Restore() - Use the static routine SettingsHandler.GetValue() to restore values.  All values are returned as strings. 
    ///				You must also perform whatever initialization is required if the key/value pair is not found. (occurs when a parameter is first added in a new revision or when the app is first run)
    ///				Example:
    ///						public void Restore()
    ///						{
    ///						    SettingsHandler.GetValue("IOExpansionDevice", out IOExpansionDevice, "Opto22");
    ///						}
    ///
    ///             Note that to save/restore properties you will have to declare a temporary in the "out" clause and then assign the property.
    ///             See below for examples on this step
    ///             
    ///	3) Optional: Each module can register itself by calling the static Register() function in its constructor, eg. SettingsHandler.Register(this).  
    ///	            This will result in the Save() and Restore() functions being called when SettingsHandler.Save() and SettingsHandler.Restore() are called.  
    ///	            An alternative is for Modules to handle a SaveSettings event or equivalent instead.
    ///	4) If 3) is done, Call SettingsHandler.Restore() after all modules are constructed and SettingsHandler.Save() on exit.
    ///				Example:
    ///					public MainWindow()
    ///					{
    ///						InitializeComponent();							// Initialize all modules here
    ///
    ///						SettingsHandler.Restore("Settings.ini");
    ///
    ///						Application.Current.Exit += OnApplicationExit;
    ///					}
    ///			
    ///					private void OnApplicationExit(object sender, EventArgs e)
    ///					{
    ///						SettingsHandler.Save("Settings.ini");
    ///					}
    /// 
    ///		Notes: 
    ///		 1) There are helper GetVaue() functions provided for common data types:
    ///			boolean
    ///					public static bool GetValue(string key, out bool value, bool DefaultValue = false)
    ///				Usage:
    ///					bool EnableLogging;
    ///					GetValue("EnableLogging", out EnableLogging, false);\
    ///					
    ///			string
    ///					public static bool GetValue(string key, out string value, string DefaultValue = null)
    ///				Usage:
    ///					string LoggingFolder;
    ///					GetValue("LoggingFolder", out LoggingFolder, Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments));
    ///					
    ///			int
    ///					public static bool GetValue(string key, out int value, int DefaultValue)
    ///				Usage:
    ///					int WaitTime_ms;
    ///					GetValue(string key, out WaitTime_ms, 30);	//30 ms default
    ///		For more complex data types, it will be necessary to do an external conversion or typecast
    ///		
    ///		 2) Handling hierarchal data or repeating data like arrays:
    ///		 
    ///		 To write, create an indented level in the xml file
    ///		 		 
    ///            XElement DataCurves = SettingsHandler.ReturnBranch("DataCurves");                // Will create an indented level for all data curves in XElement DataCurves, note DataCurves is already connected to root XElement
    ///            DataCurves.Value = "";
    ///            foreach (DataCurveSpec spec in DataCurveSpecs)
    ///            {
    ///                Count++;
    ///                XElement Curve = SettingsHandler.ReturnBranch("Curve" + Count, DataCurves);     // Create a second indented level for each data curve in XElement DataCurves
    ///                spec.Save(Curve);                                                           // Allow each curve to save its own parameters on XElement Curve
    ///            }
    ///            
    ///     To read an indented level in the xml file, return its branch and read its contents
    ///		 
    ///             XElement DataCurves = SettingsHandler.ReturnBranch("DataCurves");                  // Return DataCurves XElement
    ///             if (DataCurves != null)
    ///             {
    ///                while (true)
    ///                {
    ///                    Count++;
    ///                    XElement Curve = SettingsHandler.ReturnBranch("Curve" + Count, DataCurves); // Look for the next curve
    ///                    if (Curve != null)
    ///                    {   
    ///                        DataCurveSpec spec = new DataCurveSpec();
    ///                        DataCurveSpecs.Add(spec);
    ///                        spec.Restore(Curve);                                                // Get this Curve's settings
    ///                    }
    ///              }
    /// </summary>
    public class SettingsHandler
    {
        public static readonly log4net.ILog log = log4net.LogManager.GetLogger(typeof(SettingsHandler).Name);

        private static string _SettingsPath = "";
        public static string SettingsPath
        {
            get
            {
                if (_SettingsPath == "")
                {
                    //todo this code will have to change once there is an installer
                    string appPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().CodeBase).ToLower();
                    appPath = Path.Combine(appPath, "..\\..\\devices");
                    _SettingsPath = new Uri(appPath).LocalPath;
                }
                return _SettingsPath;
            }
            set { _SettingsPath = value; }
        }

        private static List<ISettingsHandler> clients = new List<ISettingsHandler>();
        private static XElement _SettingsRoot = null;
        public static XElement SettingsRoot
        {
            get
            {
                if (_SettingsRoot == null)
                {
                    _SettingsRoot = new XElement("Settings");
                    SetValue("ini_version", "1.0");
                }
                return _SettingsRoot;
            }
            set { _SettingsRoot = value; }
        }

        public static void SaveSettings(string filename)
        {
            foreach (ISettingsHandler client in clients)
                client.SaveSettings();
            string path = Path.Combine(FileUtility.GetAppDataFolder(), filename);
            SettingsRoot.Save(path);
        }

        /// <summary>
        /// Restore settings from values saved in a file
        /// 
        /// An optional second file provides values for new parameters for updates.
        /// Primary file is located in user's application data; secondary file is located in executables folder.
        /// </summary>
        /// <param name="filename"></param>
        public static void OpenSettings(string filename)
        {
            string path = Path.Combine(FileUtility.GetAppDataFolder(), filename);
            SettingsRoot = GetRoot(path);

            string appPath = Path.Combine(SettingsPath, filename);
            XElement DefaultsRoot = GetRoot(appPath);

            if (DefaultsRoot != null)
            {
                ProcessDefaultSettings(SettingsRoot, DefaultsRoot); // Look for new defaults in the supplied .ini file to set parameters that are new to this installation
            }
        }

        public static void RestoreSettings()
        {
            for (int i = 0; i < clients.Count; i++)
                clients[i].RestoreSettings();
                    // Still go through each client, each should init for first time starting up
        }

        private static XElement GetRoot(string path)
        {
            XElement DefaultsRoot = null;

            try
            {
                DefaultsRoot = XElement.Load(path);
            }
            catch (DirectoryNotFoundException)
            {
            }
            catch (FileNotFoundException)
            {
            }
            catch (Exception ex)
            {
                log.Error("Error opening settings file: " + path + ", Exception:" + ex);
                throw ex;
            }

            return DefaultsRoot;
        }

        /// <summary>
        /// ProcessDefaultSettings - Process default settings tree, add elements missing in local settings
        /// </summary>
        /// <param name="root">Local Settings XElement root</param>
        /// <param name="DefaultRoot">Default Settings XElement root</param>
        /// <returns></returns>
        public static void ProcessDefaultSettings(XElement root, XElement DefaultRoot)
        {
            if ((DefaultRoot == null) || (root == null))
                return;

            bool NodeMissing;
            List<XElement> DefaultList = DefaultRoot.Elements().ToList();
            foreach (XElement node in DefaultList)
            {
                bool OverwriteNode = false;
                XElement CurrentNode = root.Element(node.Name);
                NodeMissing = (CurrentNode == null);

                XElement OverwriteXElement = node.Element("Overwrite");
                if (OverwriteXElement != null)
                {
                    OverwriteNode = (OverwriteXElement.Value.ToLower() == "true");
                }

                if (NodeMissing)
                {
                    CurrentNode = new XElement(node.Name);
                    root.Add(CurrentNode);
                }

                if (OverwriteNode)
                {
                    XElement NewValue = node.Element("Value");
                    if (NewValue.HasElements)
                        CurrentNode.ReplaceNodes(NewValue.Descendants());
                    else
                        CurrentNode.SetValue(NewValue.Value);
                }
                else if (node.HasElements)
                {
                    ProcessDefaultSettings(CurrentNode, node);
                }
                else if (NodeMissing)
                {
                    CurrentNode.SetValue(node.Value);
                }
            }
        }

        public static void Register(ISettingsHandler client)
        {
            if (client == null)
                throw new Exception("Must specify client to register");

            clients.Add(client);
        }

        public static void Unregister(ISettingsHandler client)
        {
            if (client != null)
            {
                clients.Remove(client);
            }
        }

        /// <summary>
        /// GetValue - Functions to look up a setting by its XML tag
        /// </summary>
        /// <param name="key">XML tag to look up</param>
        /// <param name="value">Returned value</param>
        /// <param name="DefaultValue">Default value to return if tag not present</param>
        /// <param name="settings">XElement node to look up value on.  If not specified, the Root XElement will be used</param>
        /// <returns></returns>
        public static bool GetValue(string key, out string value, string DefaultValue = "", XElement settings = null)
        {
            if (settings == null) settings = SettingsRoot;
            try
            {
                value = (string)settings.Element(key);
                if (value != null)
                    return true;
            }
            catch (ArgumentNullException) 
            { 
                log.Debug("GetValue, key not found: " + key);
            }
            catch (Exception except)
            {
                log.Debug("GetValue, key=" + key + ", Exception:" + except);
                throw except;
            }
            value = DefaultValue;
            return false;
        }

        public static bool GetValue(string key, out int value, int DefaultValue, XElement settings = null)
        {
            if (settings == null) settings = SettingsRoot;
            try
            {
                value = (int)settings.Element(key);
                return true;
            }
            catch (ArgumentNullException)
            {
                log.Debug("GetValue, key not found: " + key);
            }
            catch (Exception except)
            {
                log.Debug("GetValue, key=" + key + ", Exception:" + except);
                throw except;
            }
            value = DefaultValue;
            return false;
        }

        public static bool GetValue(string key, out uint value, uint DefaultValue, XElement settings = null)
        {
            if (settings == null) settings = SettingsRoot;
            try
            {
                value = (uint)settings.Element(key);
                return true;
            }
            catch (ArgumentNullException)
            {
                log.Debug("GetValue, key not found: " + key);
            }
            catch (Exception except)
            {
                log.Debug("GetValue, key=" + key + ", Exception:" + except);
                throw except;
            }
            value = DefaultValue;
            return false;
        }

        public static bool GetValue(string key, out bool value, bool DefaultValue = false, XElement settings = null)
        {
            if (settings == null) settings = SettingsRoot;
            try
            {
                value = (bool)settings.Element(key);
                return true;
            }
            catch (ArgumentNullException)
            {
                log.Debug("GetValue, key not found: " + key);
            }
            catch (Exception except)
            {
                log.Debug("GetValue, key=" + key + ", Exception:" + except);
                throw except;
            }
            value = DefaultValue;
            return false;
        }

        public static bool GetValue(string key, out double value, double DefaultValue = 0.0, XElement settings = null)
        {
            if (settings == null) settings = SettingsRoot;
            try
            {
                value = (double)settings.Element(key);
                return true;
            }
            catch (ArgumentNullException)
            {
                log.Debug("GetValue, key not found: " + key);
            }
            catch (Exception except)
            {
                log.Debug("GetValue, key=" + key + ", Exception:" + except);
                throw except;
            }
            value = DefaultValue;
            return false;
        }

        public static bool GetValue(string key, out float value, float DefaultValue = 0.0F, XElement settings = null)
        {
            if (settings == null) settings = SettingsRoot;
            try
            {
                value = (float)settings.Element(key);
                return true;
            }
            catch (ArgumentNullException)
            {
                log.Debug("GetValue, key not found: " + key);
            }
            catch (Exception except)
            {
                log.Debug("GetValue, key=" + key + ", Exception:" + except);
                throw except;
            }
            value = DefaultValue;
            return false;
        }

        public static bool GetValue(string key, out Enum obj, Enum DefaultValue, XElement settings = null)
        {
            if (settings == null) settings = SettingsRoot;
            Array values = Enum.GetValues(DefaultValue.GetType());
            try
            {
                string value = (string)settings.Element(key);
                if ((value != null) && (value != ""))
                {
                    foreach (Enum e in values)
                    {
                        if (e.ToString() == value)
                        {
                            obj = e;
                            return true;
                        }
                    }
                }
            }
            catch (ArgumentNullException)
            {
                log.Debug("GetValue, key not found: " + key);
            }
            catch (Exception except)
            {
                log.Debug("GetValue, key=" + key + ", Exception:" + except);
                throw except;
            }
            obj = DefaultValue;
            return false;
        }

        public static bool GetValue(string key, out List<List<float>> value, List<List<float>> DefaultValue, XElement settings = null)
        {
            if (settings == null) settings = SettingsRoot;
            try
            {
                if (settings.Elements(key).Any())  // check for presence of key
                { 
                    value = new List<List<float>>();
                    var xLists = settings.Element(key).Elements();
                    foreach (XElement xList in xLists)
                    {
                        var tempList = new List<float>();
                        foreach (XElement item in xList.Elements())
                        {
                            tempList.Add(float.Parse(item.Value));
                        }
                        value.Add(tempList);
                    }
                    return true;
                }
                value = DefaultValue;
                return false;
            }
            catch (ArgumentNullException)
            {
                log.Debug("GetValue, key not found: " + key);
            }
            catch (Exception except)
            {
                log.Debug("GetValue, key=" + key + ", Exception:" + except);
                throw except;
            }
            value = DefaultValue;
            return false;
        }

        /// <summary>
        /// Generic SetValue for scalar objects which are serializable
        /// </summary>
        /// <param name="key">Name of the object key</param>
        /// <param name="value">Value of the object</param>
        /// <param name="settings">Name of the root key</param>
        public static void SetValue(string key, object value, XElement settings = null)
        {
            string s;

            if (settings == null) settings = SettingsRoot;
            if (value != null)
            {
                if (GetValue(key, out s, "", settings))
                    settings.Element(key).SetValue(value);
                else
                    settings.Add(new XElement(key, value));
            }
        }

        public static void SetValue(string key, List<List<float>> value, XElement settings = null)
        {
            if (settings == null) settings = SettingsRoot;
            if (value != null)
            {
                if (settings.Elements(key).Any())                                   // search for previous setting and remove
                {
                    var element = settings.Element(key);
                    element.Remove();
                }
                settings.Add(new XElement(key));                                    // add empty element
                var rootOfLists = settings.Element(key);                            // get reference to new key
                int i, j;
                for (i=0; i<value.Count; i++)
                {
                    rootOfLists.Add(new XElement("G" + i.ToString()));              // add list container
                    var ListElement = rootOfLists.Element("G" + i.ToString());      // get reference to new container
                    for(j=0; j<value[i].Count; j++)
                    {
                        ListElement.Add(j.ToString(), value[i][j].ToString());      // add element for each item
                    }
                }
            }
        }

        /// <summary>
        /// Return branch representing an xml indention level, create if it doesn't exist
        /// </summary>
        /// <param name="key">xml tag for branch</param>
        /// <param name="settings">XElement representing root or branch requested branch should be on</param>
        /// <returns>XElement of requested branch or null if not found</returns>
        public static XElement ReturnBranch(string key, XElement settings = null)
        {
            XElement branch = null;
            key = key.Replace(" ", "_");
            if (settings == null) settings = SettingsRoot;
            try
            {
                branch = settings.Element(key);
            }
            catch
            {
            }
            if (branch == null)
            {
                branch = new XElement(key);
                settings.Add(branch);
            }
            return branch;
        }

        /// <summary>
        /// CompareXElementTrees - Not used for save/restore, but can be useful for unit test functions
        /// </summary>
        /// <param name="root1"></param>
        /// <param name="root2"></param>
        /// <returns></returns>
        public static bool CompareXElementTrees(XElement root1, XElement root2)
        {
            int indexer = 0;

            if ((root2 == null) || (root1 == null))
                return false;
            try
            {
                List<XElement> tree1 = root1.Elements().ToList();
                List<XElement> tree2 = root2.Elements().ToList();
                foreach (XElement node in tree1)
                {
                    XElement CurrentNode = tree2[indexer++];
                    if (node.HasElements)
                    {
                        if (!CompareXElementTrees(node, CurrentNode))
                            return false;
                    }
                    else if (node.Value != CurrentNode.Value)
                        return false;
                }
                if (indexer == tree2.Count)
                    return true;
                else
                    return false;
            }
            catch
            {
                return false;
            }
        }

    }
}
