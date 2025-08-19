using QrSiparisApp.API.Models;
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Shared;
using QrSiparisPanel.Services;
using System.Collections.ObjectModel;
using System.Net.Http.Json;
using static QrSiparisPanel.Pages.Admin.CompanyOperation.CreateCompanyContent;

namespace QrSiparisPanel.Pages.Shared.EditProfile
{
    public partial class EditProfileContent : ContentView
    {
        private readonly AuthenticationEntity _authenticationEntity;
        private readonly HttpClient _httpClient;

        public EditProfileContent(AuthenticationEntity authenticationEntity)
        {
            InitializeComponent();
            _authenticationEntity = authenticationEntity;
            _httpClient = new HttpClient { BaseAddress = new Uri("http://78.169.155.206:5256/") };
            LoadUserData();
        }

        private void LoadUserData()
        {
            UserNameEntry.Text = _authenticationEntity.UserName;
            PasswordEntry.Text = Convert.ToString(_authenticationEntity.Password);
        }

        private BaseContentPage? GetParentPage()
        {
            Element? parent = this;
            while (parent != null && parent is not BaseContentPage)
            {
                parent = parent.Parent;
            }
            return parent as BaseContentPage;
        }

        private async void OnUpdateClicked(object sender, EventArgs e)
        {
            _authenticationEntity.UserName = UserNameEntry.Text;
            _authenticationEntity.Password = Convert.ToInt32(PasswordEntry.Text);
            _authenticationEntity.UserId = UserSession.Instance.UserId;
            try
            {
                GetParentPage()?.ShowLoading();
                var response = await _httpClient.PostAsJsonAsync("api/users/update-authentication", _authenticationEntity);
                if (response.IsSuccessStatusCode)
                {
                    GetParentPage()?.HideLoading();
                    await GetParentPage()?.DisplayAlert("Baþarýlý", "Kullanýcý güncellendi.", "Tamam");
                    await Navigation.PopAsync();
                }
                else
                {
                    GetParentPage()?.HideLoading();
                    await GetParentPage()?.DisplayAlert("Hata", "Güncelleme baþarýsýz.", "Tamam");
                }
            }
            catch (Exception ex)
            {
                GetParentPage()?.HideLoading();
                await GetParentPage()?.DisplayAlert("Hata", $"Sunucu hatasý: {ex.Message}", "Tamam");

            }
        }
    }
}
