using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Лабораторная_работа_18
{
    /// <summary>
    /// Логика взаимодействия для Task15Window.xaml
    /// </summary>
    public partial class Task15Window : Window
    {
        public Task15Window()
        {
            InitializeComponent();
        }

        private void ColorPicker_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DynamicBtn == null)
            {
                return;
            }

            if (ColorPicker.SelectedItem is ComboBoxItem item)
            {
                Color startColor = (Color)ColorConverter.ConvertFromString(item.Content.ToString());
                var brush = new LinearGradientBrush();
                brush.StartPoint = new System.Windows.Point(0, 0);
                brush.EndPoint = new System.Windows.Point(1, 0);
                brush.GradientStops.Add(new GradientStop(startColor, 0));
                brush.GradientStops.Add(new GradientStop(Colors.Gold, 0.5));
                brush.GradientStops.Add(new GradientStop(Colors.LimeGreen, 1));
                DynamicBtn.Background = brush;
            }
        }
    }
}