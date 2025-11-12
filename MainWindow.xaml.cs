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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ProduktBinding_3TFgr1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Produkt produkt = null;
        public MainWindow()
        {
            InitializeComponent();
            PrzygotujWiazanie();
        }

        private void PrzygotujWiazanie()
        {
            produkt = new Produkt("P10", "Pióro wieczne", 100, "MP"); 

            spProdukt.DataContext = produkt;
        }

        private void Button_Potwierdz_Click(object sender, RoutedEventArgs e)
        {
            var text = String.Format("{0} {1} {2}", "Wprowadzono dane: ", Environment.NewLine, produkt.ToString());
            MessageBox.Show(text);
        }
    }
}
