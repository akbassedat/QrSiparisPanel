using System;
using System.Net.Http.Json;
using Microsoft.Maui.Controls;
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Services;
using QrSiparisPanel.Pages;
using QrSiparisPanel.Pages.Shared;

namespace QrSiparisPanel.Pages
{
    public partial class LoginPage : ContentPage
    {
        private bool _isPasswordVisible = false;
        private readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://78.169.155.206:5256/")
        };

        public LoginPage()
        {
            InitializeComponent();
        }
        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string username = usernameEntry.Text?.Trim();
            string password = passwordEntry.Text;

            messageLabel.Text = "";

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                messageLabel.TextColor = Colors.Red;
                messageLabel.Text = "Lütfen kullanýcý adý ve þifre girin.";
                return;
            }

            try
            {
                loadingIndicator.IsVisible = true;
                loadingIndicator.IsRunning = true;
                loadingLabel.IsVisible = true;

                var loginRequest = new
                {
                    Id = 0,
                    UserId = 0,
                    UserName = username,
                    Password = password
                };

                var response = await _httpClient.PostAsJsonAsync("api/login", loginRequest);

                if (response.IsSuccessStatusCode)
                {
                    var users = await response.Content.ReadFromJsonAsync<List<UserEntity>>();
                    var user = users?.FirstOrDefault();

                    if (user != null)
                    {
                        //Abonelik kontrolü.
                        if (((DateTime.Now - user.CompanyCreateDate).Days >= 7) && user.IsSubscribe == "N")
                        {
                            DisplayAlert("Uyarý", "Deneme süreniz dolmuþtur. Lütfen coremindsapps@gmail.com mail adresine abonelik talebinizi iletiniz.", "Tamam");
                            return;
                        }
                        else
                        {
                            // Kullanýcýyý oturuma kaydet
                            var session = UserSession.Instance;
                            session.UserId = user.Id;
                            session.UserName = user.UserName;
                            session.RoleName = user.RoleName;
                            session.RoleId = user.RoleId;
                            session.CompanyId = user.CompanyId;
                            session.ProfilImg = user.ProfileImage;
                            session.Name = user.Name;
                            session.SurName = user.SurName;
                            session.PhoneNumber = user.PhoneNumber;
                            session.EmailAddress = user.EmailAddress;
                            session.Password = user.Password;
                            session.TitleId = user.TitleId;

                            messageLabel.TextColor = Colors.Green;

                            await Navigation.PushAsync(new ManagementPage());
                            // veya eski sayfalarý temizleyip tek sayfa açmak:
                            Application.Current.MainPage = new NavigationPage(new ManagementPage());

                            await Navigation.PushAsync(new ManagementPage());
                        }
                    }
                    else
                    {
                        messageLabel.TextColor = Colors.Red;
                        messageLabel.Text = "Kullanýcý bulunamadý veya þifre yanlýþ.";
                    }
                }
                else
                {
                    messageLabel.TextColor = Colors.Red;
                    messageLabel.Text = "Giriþ sýrasýnda hata oluþtu.";
                }
            }
            catch (Exception ex)
            {
                messageLabel.TextColor = Colors.Red;
                messageLabel.Text = $"Sunucuya baðlanýrken hata oluþtu: {ex.Message}";
            }
            finally
            {
                loadingIndicator.IsVisible = false;
                loadingIndicator.IsRunning = false;
                loadingLabel.IsVisible = false;
            }
        }
        private void OnTogglePasswordVisibilityClicked(object sender, EventArgs e)
        {
            _isPasswordVisible = !_isPasswordVisible;

            passwordEntry.IsPassword = !_isPasswordVisible;
            PasswordToggleButton.Source = _isPasswordVisible ? "open_eye.png" : "close_eye.png";
        }
        private async void OnForgotPasswordClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ForgotPasswordPage());
        }
        private async void OnSignUpClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SignUpPage());
        }

    }
}
