using Microsoft.SqlServer.Server;
using NLog.Fluent;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Essentium3D.Hse240.TestHMI.UserControls
{
    /// <summary>
    /// Interaction logic for ScrollSelection.xaml
    /// </summary>
    public partial class ScrollSelection : UserControl , INotifyPropertyChanged
    {
        public ScrollSelection()
        {
            InitializeComponent();
        }

        public new event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Raises this object's PropertyChanged event.
        /// </summary>
        /// <param name="propertyName">The property that has a new value.</param>
        protected virtual void NotifyPropertyChanged([CallerMemberName] string propertyName = null)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
           "Value", typeof(Double), typeof(ScrollSelection),
           new UIPropertyMetadata((Double)0, OnPropertyChangedCallBack));

        public static readonly DependencyProperty MaxValueProperty = DependencyProperty.Register(
            "MaxValue", typeof(Double?), typeof(ScrollSelection),
            new PropertyMetadata(null, OnPropertyChangedCallBack));

        public static readonly DependencyProperty MinValueProperty = DependencyProperty.Register(
            "MinValue", typeof(Double?), typeof(ScrollSelection),
            new PropertyMetadata(null, OnPropertyChangedCallBack));

        public static readonly DependencyProperty IncrementsProperty = DependencyProperty.Register(
            "Increments", typeof(Double), typeof(ScrollSelection),
            new PropertyMetadata((Double)1, OnPropertyChangedCallBack));

        public static DependencyProperty CommandProperty = DependencyProperty.Register("CommandEvent", typeof(ICommand), typeof(ScrollSelection), new PropertyMetadata(null));
        public ICommand CommandEvent
        {
            get
            {
                return (ICommand)GetValue(CommandProperty);
            }
            set
            {
                SetValue(CommandProperty, value);
            }
        }

        private Double _Value;
        public Double Value
        {
            get
            {
                if (GetValue(ValueProperty) == null)
                {
                    return 0;
                }
                return (Double)GetValue(ValueProperty);
            }
            set
            {
                if (MinValue != null)
                {
                    if (value < MinValue)
                    {
                        value = MinValue.Value;
                    }
                }
                if (MaxValue != null)
                {
                    if (value > MaxValue)
                    {
                        value = MaxValue.Value;
                    }
                }
                NotifyPropertyChanged("Value");
                SetValue(ValueProperty, value);
                bool isDistinc = _Value != value;
                _Value = value;
                if (CommandEvent is not null && isDistinc)
                {
                    if (CommandEvent.CanExecute(Value))
                    {
                        CommandEvent.Execute(Value);
                    }
                }
            }
        }

        public Double Increments
        {
            get
            {
                if (GetValue(IncrementsProperty) == null)
                {
                    return 0;
                }
                return (Double)GetValue(IncrementsProperty);
            }
            set
            {
                SetValue(IncrementsProperty, value);
            }
        }

        public Double? MinValue
        {
            get
            {
                if (GetValue(MinValueProperty) == null)
                {
                    return null;
                }
                return (Double)GetValue(MinValueProperty);
            }
            set
            {
                SetValue(ValueProperty, value);
            }
        }
        public Double? MaxValue
        {
            get
            {
                if (GetValue(MaxValueProperty) == null)
                {
                    return null;
                }
                return (Double)GetValue(MaxValueProperty);
            }
            set
            {
                SetValue(MaxValueProperty, value);
            }
        }

        /// <summary>
        /// Used to do something AFTER the property has changed
        /// </summary>
        /// <param name="sender">Who calls the method</param>
        /// <param name="e">Parameters of the call</param>
        private static void OnPropertyChangedCallBack(
            DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            ScrollSelection aux = sender as ScrollSelection;
            switch (e.Property.Name)
            {
                case "Value":
                    aux.onValueChange(e);
                    break;
                case "MaxValue":
                    aux.MaxValue = (double)e.NewValue;
                    break;
                case "MinValue":
                    aux.MinValue = (double)e.NewValue;
                    break;
                case "Increments":
                    aux.Increments = (double)e.NewValue;
                    break;
            }
        }

        private void onValueChange(DependencyPropertyChangedEventArgs e)
        {
            try
            {
                Value = (double)e.NewValue;
            }
            catch (Exception ex)
            {
            
            }
        }

    }
}
