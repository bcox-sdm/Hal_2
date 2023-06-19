using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Essentium3D.Hse240.TestHMI.Encapsulate
{
    public class DialogResolver
    {
        
        private readonly ResourceDictionary _dictionary;
        private readonly object _context;

        public DialogResolver(ResourceDictionary dictionary, object context) {
            _dictionary = dictionary;
            _context= context;
        }
        public UserControl Resolve(string dialog) {
            return Resolve(dialog, _dictionary, _context);
        }
        public static UserControl Resolve(string dialog,ResourceDictionary dictionary ,object context ) {
            var resource = dictionary[dialog]; 
            if ( resource == null ) {
                return new UserControl();
            }
            var control = (UserControl)resource;
            control.DataContext= context;
            return (UserControl)resource;
        }

    }
}
