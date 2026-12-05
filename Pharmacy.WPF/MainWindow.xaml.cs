using System.Windows;

namespace Pharmacy.WPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            CategoriesGrid.ItemsSource = SampleData.Categories;
        }
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            AddCategoryWindow addWindow = new AddCategoryWindow();
            addWindow.Owner = this;
            addWindow.ShowDialog();
        }
    }
}