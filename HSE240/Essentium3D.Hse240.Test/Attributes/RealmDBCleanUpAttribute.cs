using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Xunit.Sdk;

namespace Essentium3D.Hse240.Test.Attributes
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class RealmDBCleanUpAttribute : BeforeAfterTestAttribute
    {
        public override void After(MethodInfo methodUnderTest)
        {
            string Path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var filesToDelete = Directory.GetFiles(Path, "*.lock");
            foreach (var file in filesToDelete)
            {
                try
                { 
                    File.Delete(file); 
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                }

            }
        }
    }
}
