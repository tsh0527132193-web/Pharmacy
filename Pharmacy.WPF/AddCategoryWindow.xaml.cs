using System.Linq;
using System.Windows;
using Pharmacy.DTO;

namespace Pharmacy.WPF
{
    public partial class AddCategoryWindow : Window
    {
        public AddCategoryWindow()
        {
            InitializeComponent();
            NameTextBox.Focus();
        }
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();

            if (name == "")
            {
                MessageBox.Show("יש להזין שם קטגוריה", "שגיאה",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SampleData.Categories.Any(c => c.Name == name))
            {
                MessageBox.Show("קטגוריה בשם הזה כבר קיימת", "שגיאה",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int newId = SampleData.Categories.Count == 0
                        ? 1
                        : SampleData.Categories.Max(c => c.Id) + 1;

            SampleData.Categories.Add(new CategoryDTO
            {
                Id = newId,
                Name = name,
                MedicinesCount = 0
            });

            MessageBox.Show($"הקטגוריה \"{name}\" נוספה בהצלחה", "הצלחה",
                            MessageBoxButton.OK, MessageBoxImage.Information);

            NameTextBox.Clear();
            NameTextBox.Focus();
        }
        private void ShowListButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}