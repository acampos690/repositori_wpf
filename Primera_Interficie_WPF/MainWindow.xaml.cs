using System;
using System.CodeDom;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Primera_Interficie_WPF
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            Grid grid = new Grid();
            this.Content = grid;

            Button btn = new Button();
            btn.Height = 85;
            btn.Width = 130;

            WrapPanel wrapPanel = new WrapPanel();

            btn.Click += Btn_Click;


            TextBlock txt1 = new TextBlock();
            txt1.Text = "hola ";
            txt1.Background = Brushes.Red;
            wrapPanel.Children.Add(txt1);

            TextBlock txt2 = new TextBlock();
            txt2.Text = "adeu ";
            txt2.Background = Brushes.Blue;
            wrapPanel.Children.Add(txt2);

            TextBlock txt3 = new TextBlock();
            txt3.Text = "buenas ";
            txt3.Background = Brushes.Purple;
            wrapPanel.Children.Add(txt3);

            btn.Content = wrapPanel;

            grid.Children.Add(btn);


        }

        private int colorIndex = 0;
        private void Btn_Click(object sender, RoutedEventArgs e)
        {
            Brush[] colores = { Brushes.Cyan, Brushes.Yellow, Brushes.Green, Brushes.Orange, Brushes.Pink };

            this.Background = colores[colorIndex];

            colorIndex = (colorIndex + 1) % colores.Length;

        }
    }
}
