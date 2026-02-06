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

namespace CSharpTwoActivity2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void submitButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(vehicleIDInput.Text) && !vehicleTypeSelector.SelectedItem.Equals(null) && !fuelTypeSelector.SelectedItem.Equals(null)) {
                string listItem = $"{vehicleIDInput.Text} {vehicleTypeSelector.SelectionBoxItem} {fuelTypeSelector.SelectionBoxItem}";
                listBoxVehicles.Items.Add(listItem);
                vehicleIDInput.Clear();
            }
        }
    }
}