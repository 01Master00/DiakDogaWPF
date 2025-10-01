using System.Security.Cryptography.Xml;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DiakDogaWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        public int margo = 420; 
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string nev = Name.Text;
            string mennyiseg = Amount.Text;

            if (string.IsNullOrWhiteSpace(nev))
            {
                MessageBox.Show("Nincs kiválasztva alap!");
            }
            else if (string.IsNullOrWhiteSpace(mennyiseg))
            {
                MessageBox.Show("Nincs megadva szám!");
            }
            else
            {
                Lista.Items.Add(nev + ":" + mennyiseg);
                Name.Text = "";
                Amount.Text = "";
                Sum.Text = int.Parse(Sum.Text) + int.Parse(mennyiseg) + "";
                margo -= 20;
                Sum.Margin = new Thickness(40, 0, 0, margo);

            }
        }

        private void C_Click(object sender, RoutedEventArgs e)
        {
            margo = 420;
            Sum.Margin = new Thickness(40, 0, 0, margo);
            Sum.Text = "0";
            Lista.Items.Clear();
            Lista.Items.Add("Name:Amount");
            

        }

        private void CE_Click(object sender, RoutedEventArgs e)
        {
            if (Lista.SelectedIndex == 0)
            {
                MessageBox.Show("Nem törölhető a fejléc!");
            }
            else
            {
                string item = Lista.SelectedItem.ToString();
                string[] parts = item.Split(':');

                Sum.Text = int.Parse(Sum.Text) - int.Parse(parts[1]) + "";
                Lista.Items.RemoveAt(Lista.SelectedIndex);
                margo += 20;
                Sum.Margin = new Thickness(40, 0, 0, margo);
            }
        }
    }
}