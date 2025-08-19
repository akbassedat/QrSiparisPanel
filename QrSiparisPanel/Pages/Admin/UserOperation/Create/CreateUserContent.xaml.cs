using Microsoft.Maui.Storage;
using QrSiparisApp.API.Models;
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Shared;
using System.Collections.ObjectModel;
using System.Net.Http.Json;

namespace QrSiparisPanel.Pages.Admin.UserOperation;

public partial class CreateUserContent : ContentView
{
    private readonly HttpClient _httpClient;
    private string _uploadeProfileImagePath = ""; // Artýk sadece path
    private ObservableCollection<CompanyEntity> _companies;
    private ObservableCollection<TitleEntity> _titleies;
    private ObservableCollection<RoleEntity> _roles;
    private int companyId, titleId, roleId;
    public CreateUserContent()
	{
        InitializeComponent();

        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://78.169.155.206:5256/") // Gerekiyorsa IP deðiþtir
        };
        _companies = new ObservableCollection<CompanyEntity>();
        _titleies = new ObservableCollection<TitleEntity>();
        _roles = new ObservableCollection<RoleEntity>();
        LoadCompanies();
        LoadTitleies();
        LoadRoles();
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
                    await GetParentPage()?.DisplayAlert("Hata", "Fotoðraf yüklenemedi.", "Tamam");
                }
            }
        }
        catch (Exception ex)
        {
            await GetParentPage()?.DisplayAlert("Hata", $"Dosya seçilirken hata oluþtu: {ex.Message}", "Tamam");
        }
    }

    private async void OnSaveUserClicked(object sender, EventArgs e)
    {
        var user = new UserEntity
        {
            CompanyId = companyId,
            TitleId = titleId,
            RoleId = roleId,
            IdentificationNumber = IdentificationNumberEntry.Text,
            Name = NameEntry.Text,
            SurName = SurNameEntry.Text,
            PhoneNumber = TelephoneEntry.Text,
            EmailAddress = EmailAddressEntry.Text,
            UserName = UserNameEntry.Text,
            Password = Convert.ToInt32(PasswordEntry.Text),
            Gender = GenderPicker.SelectedItem?.ToString(),
            BirthDate = BirthDatePicker.Date,
            ProfileImage = $"http://78.169.155.206:5256{_uploadeProfileImagePath}"
        };

        try
        {
            var basePage = GetParentPage();
            basePage?.ShowLoading();
            if (GetParentPage() != null && !GetParentPage().ValidateForm(this))
            {
                GetParentPage()?.HideLoading();
                return; // Eksik alan varsa durdur

            }
            var response = await _httpClient.PostAsJsonAsync("api/users", user);

            if (response.IsSuccessStatusCode)
            {
                basePage?.HideLoading();
                await GetParentPage()?.DisplayAlert("Baþarýlý", "Kullanýcý baþarýyla oluþturuldu.", "Tamam");
                ClearForm();
                await Navigation.PopAsync();
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                await GetParentPage()?.DisplayAlert("Hata", $"Kullanýcý eklenemedi: {error}", "Tamam");
            }
        }
        catch (Exception ex)
        {
            await GetParentPage()?.DisplayAlert("Hata", $"Bir hata oluþtu: {ex.Message}", "Tamam");
        }
    }

    private void ClearForm()
    {

        NameEntry.Text = "";
        SurNameEntry.Text = "";
        TelephoneEntry.Text = "";
        EmailAddressEntry.Text = "";
        UserNameEntry.Text = "";
        PasswordEntry.Text = "";
        ProfileFileNameLabel.Text = "";
    }
    private async void LoadCompanies()
    {
        try
        {
            var result = await _httpClient.GetFromJsonAsync<List<CompanyEntity>>("api/companies");

            _companies.Clear();
            if (result is null) return;

            foreach (var item in result)
            {
                // Logo alanýný istersen URL tamamla
                item.Logo = item.Logo;
                _companies.Add(item);
            }

            CompanyPicker.ItemsSource = new ObservableCollection<CompanyEntity>(_companies);
        }
        catch (Exception ex)
        {
            await GetParentPage()?.DisplayAlert("Hata", $"Ýþletmeler yüklenemedi: {ex.Message}", "Tamam");
        }
    }
    private async void LoadTitleies()
    {
        try
        {
            var result = await _httpClient.GetFromJsonAsync<List<TitleEntity>>("api/titleies");

            _titleies.Clear();
            if (result is null) return;

            foreach (var item in result)
            {
                _titleies.Add(item);
            }

            TitlePicker.ItemsSource = new ObservableCollection<TitleEntity>(_titleies);
        }
        catch (Exception ex)
        {
            await GetParentPage()?.DisplayAlert("Hata", $"Ýþletmeler yüklenemedi: {ex.Message}", "Tamam");
        }
    }
    private async void LoadRoles()
    {
        try
        {
            var result = await _httpClient.GetFromJsonAsync<List<RoleEntity>>("api/roles");

            _roles.Clear();
            if (result is null) return;

            foreach (var item in result)
            {
                _roles.Add(item);
            }

            RolePicker.ItemsSource = new ObservableCollection<RoleEntity>(_roles);
        }
        catch (Exception ex)
        {
            await GetParentPage()?.DisplayAlert("Hata", $"Roller yüklenemedi: {ex.Message}", "Tamam");
        }
    }
    private void SelectCompany(object sender, EventArgs e)
    {
        var selectedCompany = CompanyPicker.SelectedItem as CompanyEntity;
        if (selectedCompany != null)
        {
            companyId = selectedCompany.Id;
        }
    }
    private void SelectTitle(object sender, EventArgs e)
    {
        var selectedTitle = TitlePicker.SelectedItem as TitleEntity;
        if (selectedTitle != null)
        {
            titleId = selectedTitle.Id;
        }
    }
    private void SelectRole(object sender, EventArgs e)
    {
        var selectedRole = RolePicker.SelectedItem as RoleEntity;
        if (selectedRole != null)
        {
            roleId = selectedRole.Id;
        }
    }
    public class LogoUploadResponse
    {
        public string logoPath { get; set; }
    }
    private void TcEntry_TextChanged(object sender, TextChangedEventArgs e)
    {
        var entry = (Entry)sender;

        // Sadece rakamlardan oluþmayan karakterleri temizle
        if (!string.IsNullOrEmpty(entry.Text))
        {
            string onlyDigits = new string(entry.Text.Where(char.IsDigit).ToArray());

            // Eðer bir deðiþiklik olduysa tekrar ayarla
            if (entry.Text != onlyDigits)
                entry.Text = onlyDigits;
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
}