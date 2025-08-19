using System;
using System.Net.Http.Json;
using Microsoft.Maui.Controls;

namespace QrSiparisPanel.Pages
{
    public partial class ForgotPasswordPage : ContentPage
    {
        private readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://78.169.155.206:5256/")
        };

        public ForgotPasswordPage()
        {
            InitializeComponent();
        }

        private async void OnSendResetLinkClicked(object sender, EventArgs e)
        {
            string email = emailEntry.Text?.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                infoLabel.TextColor = Colors.Red;
                infoLabel.Text = "Lütfen geçerli bir e-posta girin.";
                return;
            }

            try
            {
                resetIndicator.IsVisible = true;
                resetIndicator.IsRunning = true;
                infoLabel.Text = "";

                var request = new { Email = email };
                var response = await _httpClient.PostAsJsonAsync("api/login/forgotPassword", request);

                if (response.IsSuccessStatusCode)
                {
                    infoLabel.TextColor = Colors.Green;
                    infoLabel.Text = "Yeni þifreniz e-posta adresinize gönderilmiþtir.";
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    infoLabel.TextColor = Colors.Red;
                    infoLabel.Text = "Hata: " + error;
                }
            }
            catch (Exception ex)
            {
                infoLabel.TextColor = Colors.Red;
                infoLabel.Text = "Sunucuya baðlanýrken hata oluþtu: " + ex.Message;
            }
            finally
            {
                resetIndicator.IsRunning = false;
                resetIndicator.IsVisible = false;
            }
        }
    }
}
