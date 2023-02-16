using Essentium3D.DesktopApps.Domain;
using Essentium3D.Hse240.TestHMI.Models;
using Google.Protobuf.WellKnownTypes;
using MahApps.Metro.Converters;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    /// <summary>
    /// About information
    /// </summary>
    public partial class MainViewModel
    {
        #region Commands
        private readonly DelegateCommand _selectConfigFile;
        public ICommand SelectConfigFileEvent => _selectConfigFile;

        private void OnSelectConfigFile(object obj)
        {
            FileModel model = (FileModel)obj;
            Process.Start("notepad", model.Name);
        }
        #endregion Commands

        #region Methods

        #region Private

        private void AddDirectoryItems(string path, ItemCollection parentItems)
        {
           
            foreach (string directory in System.IO.Directory.GetDirectories(path))
            {
                TreeViewItem directoryItem = new TreeViewItem();
                directoryItem.Header = System.IO.Path.GetFileName(directory);
                if (directoryItem.Header.ToString() == "Backup")
                    continue;
                parentItems.Add(directoryItem);
                AddDirectoryItems(directory, directoryItem.Items);
            }

            foreach (string file in System.IO.Directory.GetFiles(path))
            {
                TreeViewItem fileItem = new TreeViewItem();
                fileItem.Header = System.IO.Path.GetFileName(file);
                fileItem.ToolTip = file;
                fileItem.Tag = file;
                var extension = System.IO.Path.GetExtension(file);
                if (extension == ".bak")
                    continue;
                parentItems.Add(fileItem);
            }
        }

        #endregion Private

        #endregion Methods

    }
}
