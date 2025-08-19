using QrSiparisApp.API.Models;
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Shared;
using System.Collections.ObjectModel;
using System.Net.Http.Json;
using static QrSiparisPanel.Pages.Admin.CompanyOperation.CreateCompanyContent;

namespace QrSiparisPanel.Pages.Admin.UserOperation
{
    public partial class EditUserContent : ContentView
    {
        private readonly UserEntity _user;
        private readonly HttpClient _httpClient;
        private string _uploadedProfileImagePath = "";
        private ObservableCollection<TitleEntity> _titleies;
        private ObservableCollection<RoleEntity> _roles;
        private int titleId, roleId;

        public EditUserContent(UserEntity user)
        {
            InitializeComponent();
            _user = user;
            _httpClient = new HttpClient { BaseAddress = new Uri("http://78.169.155.206:5256/") };

            _titleies = new ObservableCollection<TitleEntity>();
            _roles = new ObservableCollection<RoleEntity>();

            LoadTitleies();
            LoadRoles();
            LoadUserData();
        }

        private void LoadUserData()
        {
            NameEntry.Text = _user.Name;
            SurNameEntry.Text = _user.SurName;
            TelephoneEntry.Text = _user.PhoneNumber;
            EmailAddressEntry.Text = _user.EmailAddress;
            UserNameEntry.Text = _user.UserName;
            PasswordEntry.Text = Convert.ToString(_user.Password);
            ProfileImagePreview.Source = _user.ProfileImage;

            // Varsayýlan olarak kullanýcýya ait Title ve Role ID'leri set edelim
            titleId = _user.TitleId;
            roleId = _user.RoleId;
        }

        private async void LoadTitleies()
        {
            try
            {
                var result = await _httpClient.GetFromJsonAsync<List<TitleEntity>>("api/titleies");
                if (result is null) return;

                _titleies = new ObservableCollection<TitleEntity>(result);
                TitlePicker.ItemsSource = _titleies;

                // Kullanýcýya ait title seçili gelsin
                var selectedTitle = _titleies.FirstOrDefault(t => t.Id == _user.TitleId);
                if (selectedTitle != null)
                {
                    TitlePicker.SelectedItem = selectedTitle;
                    titleId = selectedTitle.Id;
                }
            }
            catch (Exception ex)
            {
                await GetParentPage()?.DisplayAlert("Hata", $"Ünvanlar yüklenemedi: {ex.Message}", "Tamam");
            }
        }

        private async void LoadRoles()
        {
            try
            {
                var result = await _httpClient.GetFromJsonAsync<List<RoleEntity>>("api/roles");
                if (result is null) return;

                _roles = new ObservableCollection<RoleEntity>(result);
                RolePicker.ItemsSource = _roles;

                // Kullanýcýya ait role seçili gelsin
                var selectedRole = _roles.FirstOrDefault(r => r.Id == _user.RoleId);
                if (selectedRole != null)
                {
                    RolePicker.SelectedItem = selectedRole;
                    roleId = selectedRole.Id;
                }
            }
            catch (Exception ex)
            {
                await GetParentPage()?.DisplayAlert("Hata", $"Roller yüklenemedi: {ex.Message}", "Tamam");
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

        private async void OnSelectProfileImageClicked(object sender, EventArgs e)
        {
            try
            {
                var result = await FilePicker.PickAsync(new PickOptions
                {
                    PickerTitle = "Bir profil dosyasý seçin",
                    FileTypes = FilePickerFileType.Images
                });

                if (result != null)
                {
                    using var fileStream = File.OpenRead(result.FullPath);
                    using var content = new MultipartFormDataContent();
                    content.Add(new StreamContent(fileStream), "file", result.FileName);

                    var response = await _httpClient.PostAsync("api/users/upload-profile-image", content);

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadFromJsonAsync<LogoUploadResponse>();
                        var path = $"http://78.169.155.206:5256{json?.logoPath ?? ""}";
                        _uploadedProfileImagePath = path;
                        ProfileImagePreview.Source = path;
                    }
                    else
                    {
                        await GetParentPage()?.DisplayAlert("Hata", "Logo yüklenemedi.", "Tamam");
                    }
                }
            }
            catch (Exception ex)
            {
                await GetParentPage()?.DisplayAlert("Hata", $"Dosya seçilirken hata oluþtu: {ex.Message}", "Tamam");
            }
        }

        private async void OnUpdateClicked(object sender, EventArgs e)
        {
            _user.Name = NameEntry.Text;
            _user.SurName = SurNameEntry.Text;
            _user.PhoneNumber = TelephoneEntry.Text;
            _user.EmailAddress = EmailAddressEntry.Text;
            _user.UserName = UserNameEntry.Text;
            _user.Password = Convert.ToInt32(PasswordEntry.Text);
            _user.ProfileImage = string.IsNullOrEmpty(_uploadedProfileImagePath) ? _user.ProfileImage : _uploadedProfileImagePath;
            _user.TitleId = titleId;
            _user.RoleId = roleId;

            try
            {
                GetParentPage()?.ShowLoading();
                var response = await _httpClient.PostAsJsonAsync("api/users/update-user", _user);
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

        private async void OnDeleteUserClicked(object sender, EventArgs e)
        {
            var confirm = await GetParentPage()?.DisplayAlert("Onay", $"'{_user.Name}' kullanýcýsýný silmek istediðinize emin misiniz?", "Evet", "Hayýr");
            if (confirm)
            {
                try
                {
                    int userId = _user.Id;
                    GetParentPage()?.ShowLoading();
                    var response = await _httpClient.PostAsync($"api/users/change-user-status/{userId}", null);
                    if (response.IsSuccessStatusCode)
                    {
                        GetParentPage()?.HideLoading();
                        await GetParentPage()?.DisplayAlert("Baþarýlý", "Kullanýcý silindi.", "Tamam");
                        await Navigation.PopAsync();
                    }
                    else
                    {
                        GetParentPage()?.HideLoading();
                        await GetParentPage()?.DisplayAlert("Hata", "Silme iþlemi baþarýsýz.", "Tamam");
                    }
                }
                catch (Exception ex)
                {
                    GetParentPage()?.HideLoading();
                    await GetParentPage()?.DisplayAlert("Hata", $"Silme sýrasýnda hata oluþtu: {ex.Message}", "Tamam");
                }
            }
        }

        private void SelectTitle(object sender, EventArgs e)
        {
            if (TitlePicker.SelectedItem is TitleEntity selectedTitle)
            {
                titleId = selectedTitle.Id;
            }
        }

        private void SelectRole(object sender, EventArgs e)
        {
            if (RolePicker.SelectedItem is RoleEntity selectedRole)
            {
                roleId = selectedRole.Id;
            }
        }
    }
}
