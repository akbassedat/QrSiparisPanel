using System;
using System.ComponentModel.Design;
using System.Net.Http.Json;
using System.Net.Mail;
using Microsoft.Maui.Controls;
using QrSiparisApp.SharedModels.Entities;
using static QrSiparisPanel.Pages.Admin.CompanyOperation.CreateCompanyContent;

namespace QrSiparisPanel.Pages.Shared
{
    public partial class SignUpPage : ContentPage
    {
        private string _uploadeProfileImagePath = ""; // Artýk sadece path
        private readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://78.169.155.206:5256/")
        };
        public SignUpPage()
        {
            InitializeComponent();
        }
        private async void OnSelectProfileImageClicked(object sender, EventArgs e)
        {
            try
            {
                var result = await FilePicker.PickAsync(new PickOptions
                {
                    PickerTitle = "Bir fotoðraf dosyasý seçin",
                    FileTypes = FilePickerFileType.Images
                });

                if (result != null)
                {
                    ProfileFileNameLabel.Text = result.FileName;

                    using var fileStream = File.OpenRead(result.FullPath);
                    using var content = new MultipartFormDataContent();
                    content.Add(new StreamContent(fileStream), "file", result.FileName);

                    var response = await _httpClient.PostAsync("api/users/upload-profile-image", content);

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadFromJsonAsync<LogoUploadResponse>();
                        _uploadeProfileImagePath = json?.logoPath ?? "";
                    }
                    else
                    {
                        await DisplayAlert("Hata", "Fotoðraf yüklenemedi.", "Tamam");
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", $"Dosya seçilirken hata oluþtu: {ex.Message}", "Tamam");
            }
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
        private async void OnSaveClicked(object sender, EventArgs e)
        {
            var basePage = GetParentPage();
            basePage?.ShowLoading();

            var isValid = ValidateForm();
            if (!isValid)
                return;

            var result = await _httpClient.GetFromJsonAsync<List<CompanyEntity>>("api/companies");
            foreach (CompanyEntity _company in result)
            {
                if (_company.Name == companyNameEntry.Text)
                {
                    basePage?.HideLoading();
                    await basePage?.DisplayAlert("Hata", "Benzer isimde iþletme vardýr.", "Tamam");
                    return;
                }

            }

            var user = new UserEntity
            {
                CompanyName = companyNameEntry.Text,
                Name = nameEntry.Text,
                SurName = surNameEntry.Text,
                EmailAddress = EmailAddressEntry.Text,
                UserName = UserNameEntry.Text,
                Password = Convert.ToInt32(PasswordEntry.Text),
                Gender = GenderPicker.SelectedItem?.ToString(),
                BirthDate = BirthDatePicker.Date,
                ProfileImage = $"http://78.169.155.206:5256{_uploadeProfileImagePath}"
            };

            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/signup", user);

                if (response.IsSuccessStatusCode)
                {
                    basePage?.HideLoading();
                    DisplayAlert("Baþarýlý", "Kullanýcý baþarýyla oluþturuldu.", "Tamam");
                    ClearForm();
                    await Navigation.PopAsync();
                }
                else
                {
                    basePage?.HideLoading();
                    var error = await response.Content.ReadAsStringAsync();
                    await DisplayAlert("Hata", $"Kullanýcý eklenemedi: {error}", "Tamam");
                }
            }
            catch (Exception ex)
            {
                basePage?.HideLoading();
                await DisplayAlert("Hata", $"Bir hata oluþtu: {ex.Message}", "Tamam");
            }
        }
        private void ClearForm()
        {

            companyNameEntry.Text = null;
            nameEntry.Text = null;
            surNameEntry.Text = null;
            EmailAddressEntry.Text = null;
            UserNameEntry.Text = null;
            PasswordEntry.Text = null;
            GenderPicker.SelectedItem = null;
            ProfileFileNameLabel.Text = null;
        }
        public bool ValidateForm()
        {
            bool isValid = true;

            companyNameEntry.BackgroundColor = string.IsNullOrWhiteSpace(companyNameEntry.Text) ? Colors.LightPink : Colors.Transparent;
            if (string.IsNullOrWhiteSpace(companyNameEntry.Text)) isValid = false;

            nameEntry.BackgroundColor = string.IsNullOrWhiteSpace(nameEntry.Text) ? Colors.LightPink : Colors.Transparent;
            if (string.IsNullOrWhiteSpace(nameEntry.Text)) isValid = false;

            surNameEntry.BackgroundColor = string.IsNullOrWhiteSpace(surNameEntry.Text) ? Colors.LightPink : Colors.Transparent;
            if (string.IsNullOrWhiteSpace(surNameEntry.Text)) isValid = false;

            EmailAddressEntry.BackgroundColor = string.IsNullOrWhiteSpace(EmailAddressEntry.Text) ? Colors.LightPink : Colors.Transparent;
            if (string.IsNullOrWhiteSpace(EmailAddressEntry.Text)) isValid = false;

            UserNameEntry.BackgroundColor = string.IsNullOrWhiteSpace(UserNameEntry.Text) ? Colors.LightPink : Colors.Transparent;
            if (string.IsNullOrWhiteSpace(UserNameEntry.Text)) isValid = false;

            PasswordEntry.BackgroundColor = string.IsNullOrWhiteSpace(PasswordEntry.Text) ? Colors.LightPink : Colors.Transparent;
            if (string.IsNullOrWhiteSpace(PasswordEntry.Text)) isValid = false;


            ProfileFileNameLabel.BackgroundColor = string.IsNullOrWhiteSpace(ProfileFileNameLabel.Text) ? Colors.LightPink : Colors.Transparent;
            if (string.IsNullOrWhiteSpace(ProfileFileNameLabel.Text)) isValid = false;
            
            GenderPicker.BackgroundColor = GenderPicker.SelectedIndex < 0 ? Colors.LightPink : Colors.Transparent;
            if (GenderPicker.SelectedIndex < 0) isValid = false;


            return isValid;
        }
    }
}
