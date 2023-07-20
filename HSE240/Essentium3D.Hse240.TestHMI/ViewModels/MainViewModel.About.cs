using Essentium3D.DesktopApps.Domain;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.TestHMI.Models;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MahApps.Metro.Converters;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using static NetMQ.NetMQSelector;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    /// <summary>
    /// About information
    /// </summary>
    public partial class MainViewModel
    {
        #region Commands

        #endregion Commands

        #region Methods

        #region Private

        public void UpdateVersions()
        {

            var versions = new ProductVersion();
            if (_channel.State == ConnectivityState.Ready)
            {
                versions = _generalServiceClient.GetVersion(new Google.Protobuf.WellKnownTypes.Empty());
            }

            Versions = $"HMI 2 Version: {VersionHMI}\n" + JsonSerializer.Serialize(versions, new JsonSerializerOptions() { WriteIndented = true });
        }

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
                fileItem.MouseDoubleClick += treeViewConfig_MouseDoubleClick;
                var extension = System.IO.Path.GetExtension(file);
                if (extension == ".bak")
                    continue;
                parentItems.Add(fileItem);
            }
        }

        private void treeViewConfig_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var item = (TreeViewItem)sender;
            if (item.Tag != null)
            {
                Process.Start("notepad", item.Tag.ToString());
            }
        }

            #endregion Private

            #endregion Methods

        }
}
