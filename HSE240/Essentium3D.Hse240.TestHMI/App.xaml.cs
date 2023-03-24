using Essentium3D.Hse240.TestHMI.ViewModels;
using MahApps.Metro.Controls.Dialogs;
using MaterialDesignColors;
using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using MaterialDesignThemes.Wpf;
using System.Windows.Media;
using MaterialDesignColors.ColorManipulation;

namespace Essentium3D.Hse240.TestHMI
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private readonly PaletteHelper _paletteHelper = new();
        public App()
        {
            Color colorPrimary = Color.FromRgb(34,28,53);
            Color colorSecondary = Color.FromRgb(43,109,182);
            var theme = Theme.Create(new MaterialDesignLightTheme(), colorPrimary, colorSecondary);
            theme.PrimaryLight = new ColorPair(colorPrimary.Lighten());
            theme.PrimaryMid = new ColorPair(colorPrimary);
            theme.PrimaryDark = new ColorPair(colorPrimary.Darken());
            theme.SecondaryLight = new ColorPair(colorSecondary.Lighten());
            theme.SecondaryMid = new ColorPair(colorSecondary);
            theme.SecondaryDark = new ColorPair(colorSecondary.Darken());
            Resources.SetTheme(theme);
        }
    }
}
