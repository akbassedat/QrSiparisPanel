using QrSiparisApp.API.Models;
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Shared;
using QrSiparisPanel.Services;
using System.Collections.ObjectModel;
using System.Net.Http.Json;
using static QrSiparisPanel.Pages.Admin.CompanyOperation.CreateCompanyContent;

namespace QrSiparisPanel.Pages.Manager.MenuOperation.Edit
{
    public partial class EditMenuContent : ContentView
    {
        private readonly MenuEntity _menu;
        private readonly HttpClient _httpClient;
        private string _uploadedMenuImagePath = "";
        private int categoryId = 0;
        public EditMenuContent(MenuEntity menu)
        {
            InitializeComponent();
            _menu = menu;
            _httpClient = new HttpClient { BaseAddress = new Uri("http://78.169.155.206:5256/") };
            LoadmenuData();
        }
        private void LoadmenuData()
        {
            NameEntry.Text = _menu.Name;
            PriceEntry.Text = _menu.Price.ToString();
            MenuImagePreview.Source = _menu.ImgUrl;
            categoryId = _menu.CategoryId;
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
        private async void OnSelectMenuImageClicked(object sender, EventArgs e)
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

                    var response = await _httpClient.PostAsync("api/menues/upload-menu-image", content);

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadFromJsonAsync<LogoUploadResponse>();
                        var path = $"http://78.169.155.206:5256{json?.logoPath ?? ""}";
                        _uploadedMenuImagePath = path;
                        MenuImagePreview.Source = path;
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
            _menu.Name = NameEntry.Text;
            _menu.Price = Convert.ToDecimal(PriceEntry.Text);
            _menu.ImgUrl = string.IsNullOrEmpty(_uploadedMenuImagePath) ? _menu.ImgUrl : _uploadedMenuImagePath;
            _menu.UpdateByUser = UserSession.Instance.UserName;
            try
            {
                GetParentPage()?.ShowLoading();
                if (GetParentPage() != null && !GetParentPage().ValidateForm(this))
                {
                    GetParentPage()?.HideLoading();
                    return; // Eksik alan varsa durdur

                }
                else
                {
                    var response = await _httpClient.PostAsJsonAsync("api/menues/update-menu", _menu);
                    if (response.IsSuccessStatusCode)
                    {
                        GetParentPage()?.HideLoading();
                        await GetParentPage()?.DisplayAlert("Baþarýlý", "Menü güncellendi.", "Tamam");
                        await Navigation.PopAsync();
                    }
                    else
                    {
                        GetParentPage()?.HideLoading();
                        await GetParentPage()?.DisplayAlert("Hata", "Güncelleme baþarýsýz.", "Tamam");
                    }
                }
                
            }
            catch (Exception ex)
            {
                GetParentPage()?.HideLoading();
                await GetParentPage()?.DisplayAlert("Hata", $"Sunucu hatasý: {ex.Message}", "Tamam");

            }
        }
        private async void OnDeleteMenuClicked(object sender, EventArgs e)
        {
            var confirm = await GetParentPage()?.DisplayAlert("Onay", $"'{_menu.Name}' menüsünü silmek istediðinize emin misiniz?", "Evet", "Hayýr");
            if (confirm)
            {
                try
                {
                    int menuId = _menu.Id;
                    string updateByUser = UserSession.Instance.UserName;
                    GetParentPage()?.ShowLoading();
                    var response = await _httpClient.PostAsync($"api/menues/change-menu-status/{menuId}/{updateByUser}", null);
                    if (response.IsSuccessStatusCode)
                    {
                        GetParentPage()?.HideLoading();
                        await GetParentPage()?.DisplayAlert("Baþarýlý", "Menü silindi.", "Tamam");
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


    }
}
