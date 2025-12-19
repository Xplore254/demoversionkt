using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace demoversionkt
{
    public partial class MainWindow : Window
    {
        private bool isInitialized = false;
        private int FinalPercent;
        public MainWindow()
        {
            try
            {
                InitializeComponent();
                
                BillAmountTextBox.Text = "0";
                PeopleCountTextBox.Text = "1";
                Tip15Percent.IsChecked = true;
                
                isInitialized = true;
                
                CalculateTip();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации: {ex.Message}", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnInputChanged(object sender, RoutedEventArgs e)
        {
            if (isInitialized)
            {
                CalculateTip();
            }
        }

        private void CalculateTip()
        {
            try
            {
                decimal billAmount = 0;
                if (!string.IsNullOrWhiteSpace(BillAmountTextBox.Text))
                {
                    string billText = BillAmountTextBox.Text.Replace(',', '.');
                    if (decimal.TryParse(billText, out decimal parsedBill))
                    {
                        billAmount = Math.Max(0, parsedBill);
                    }
                }
                
                decimal tipPercent = 15; 
                if (Tip10Percent?.IsChecked == true)
                {
                    tipPercent = 10;
                }
                else if (Tip15Percent?.IsChecked == true)
                {
                    tipPercent = 15;
                }
                else if (Tip20Percent?.IsChecked == true)
                {
                    tipPercent = 20;
                }
                else if (!string.IsNullOrWhiteSpace(CustomTipTextBox?.Text))
                {
                    FinalPercent = Convert.ToInt32(CustomTipTextBox.Text);
                    tipPercent = FinalPercent;
                }
                
                int peopleCount = 1;
                if (!string.IsNullOrWhiteSpace(PeopleCountTextBox?.Text))
                {
                    if (int.TryParse(PeopleCountTextBox.Text, out int parsedPeople))
                    {
                        peopleCount = Math.Max(1, parsedPeople);
                    }
                }
                
                decimal tipAmount = billAmount * (tipPercent / 100);
                decimal totalAmount = billAmount + tipAmount;
                decimal amountPerPerson = totalAmount / peopleCount;
                
                if (TipAmountText != null)
                    TipAmountText.Text = tipAmount.ToString("N2", CultureInfo.CurrentCulture);
                
                if (TotalAmountText != null)
                    TotalAmountText.Text = totalAmount.ToString("N2", CultureInfo.CurrentCulture);
                
                if (AmountPerPersonText != null)
                    AmountPerPersonText.Text = amountPerPerson.ToString("N2", CultureInfo.CurrentCulture);
            }
            catch (Exception ex)
            {
                if (TipAmountText != null)
                    TipAmountText.Text = "0.00";
                
                if (TotalAmountText != null)
                    TotalAmountText.Text = "0.00";
                
                if (AmountPerPersonText != null)
                    AmountPerPersonText.Text = "0.00";
                
                Console.WriteLine($"Ошибка расчета: {ex.Message}");
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                BillAmountTextBox.Text = "0";
                CustomTipTextBox.Text = "";
                PeopleCountTextBox.Text = "1";
                
                Tip10Percent.IsChecked = false;
                Tip15Percent.IsChecked = true;
                Tip20Percent.IsChecked = false;
                
                if (isInitialized)
                {
                    CalculateTip();
                }
                
                BillAmountTextBox.Focus();
                BillAmountTextBox.SelectAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при очистке: {ex.Message}", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}