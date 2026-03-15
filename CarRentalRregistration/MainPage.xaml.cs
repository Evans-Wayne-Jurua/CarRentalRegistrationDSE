using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.ServiceModel.Channels;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace CarRentalRregistration
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            this.InitializeComponent();
        }



        //private void Button_Click(object sender, RoutedEventArgs e)
        //{
        //    Message.Show("Rental Information Submitted");
        //}
        private async void SubmitRental_Click(object sender, RoutedEventArgs e)
        {
            // Parse numbers safely
            int days = int.TryParse(RentalDaysBox.Text, out int d) ? d : 0;
            double price = double.TryParse(PricePerDayBox.Text, out double p) ? p : 0;
            double totalCost = days * price;

            // Build summary
            string summary = $"Customer Details:\n" +
                             $"Name: {FullNameBox.Text}\nPhone: {PhoneNumberBox.Text}\nEmail: {EmailBox.Text}\n" +
                             $"Address: {AddressBox.Text}\nLicense: {LicenseBox.Text}\n\n" +
                             $"Car Details:\nModel: {CarModelBox.Text}\nPlate: {PlateNumberBox.Text}\n" +
                             $"Days: {days}, Price/Day: {price}, Total: {totalCost}\n\n" +
                             $"Payment Details:\nMethod: {PaymentMethodBox.Text}\nAmount: {AmountBox.Text}\nReceipt: {ReceiptBox.Text}\n\n" +
                             $"Notes:\n{NotesBox.Text}";

            // Show in summary box
            SummaryBox.Text = summary;

            // Show popup dialog
            ContentDialog dialog = new ContentDialog
            {
                Title = "CAR RENTAL INFORMATION",
                Content = "Rental successfully recorded.\n\n" + summary,
                CloseButtonText = "OK"
            };

            await dialog.ShowAsync();
        }





        private void ClearForm_Click(object sender, RoutedEventArgs e)
        {
            // Customer details
            FullNameBox.Text = "";
            PhoneNumberBox.Text = "";
            EmailBox.Text = "";
            AddressBox.Text = "";
            LicenseBox.Text = "";

            // Car details
            CarModelBox.Text = "";
            PlateNumberBox.Text = "";
            RentalDaysBox.Text = "";
            PricePerDayBox.Text = "";

            // Payment details
            PaymentMethodBox.Text = "";
            AmountBox.Text = "";
            ReceiptBox.Text = "";

            // Notes
            NotesBox.Text = "";

            // Summary
            SummaryBox.Text = "";
            SummaryBox.PlaceholderText = "Summary will appear here....";
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
