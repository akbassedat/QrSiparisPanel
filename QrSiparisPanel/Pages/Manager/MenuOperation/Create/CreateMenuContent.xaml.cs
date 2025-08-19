using Microsoft.Maui.Storage;
using QrSiparisApp.API.Models;
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Shared;
using QrSiparisPanel.Services;
using System.Collections.ObjectModel;
using System.Net.Http.Json;

namespace QrSiparisPanel.Pages.Manager.MenuOperation.Create;

public partial class CreateMenuContent : ContentView
{
    private readonly HttpClient _httpClient;
    private string _uploadeMenuImagePath = ""; // Artýk sadece path
    private ObservableCollection<CategoryEntity> _categories;
    private int categoryId;
    public CreateMenuContent()
    {
        InitializeComponent();

        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://78.169.155.206:5256/") // Gerekiyorsa IP deðiþtir
        };
        _categories = new ObservableCollection<CategoryEntity>();
        LoadCategories();
    }
    private async void OnSelectMenuImageClicked(object sender, EventArgs e)
    {
        try
        {
            var result = await FilePicker.PickAsync(new PickOptions
            {
                PickerTitle = "Bir görsel dosyasý seçin",
                FileTypes = FilePickerFileType.Images
            });

            if (result != null)
            {
                MenuFileNameLabel.Text = result.FileName;

                using var fileStream = File.OpenRead(result.FullPath);
                using var content = new MultipartFormDataContent();
                content.Add(new StreamContent(fileStream), "file", result.FileName);

                var response = await _httpClient.PostAsync("api/menues/upload-menu-image", content);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadFromJsonAsync<LogoUploadResponse>();
                    _uploadeMenuImagePath = json?.logoPath ?? "";
                }
                else
                {
                    await GetParentPage()?.DisplayAlert("Hata", "Görsel yüklenemedi.", "Tamam");
                }
            }
        }
        catch (Exception ex)
        {
            await GetParentPage()?.DisplayAlert("Hata", $"Dosya seçilirken hata oluþtu: {ex.Message}", "Tamam");
        }
    }
    private async void OnSaveMenuClicked(object sender, EventArgs e)
    {
        var menu = new MenuEntity
        {
            CategoryId = categoryId,
            Name = NameEntry.Text,
            Price = Convert.ToDecimal(PriceEntry.Text),
            ImgUrl = $"http://78.169.155.206:5256{_uploadeMenuImagePath}",
            UpdateByUser = UserSession.Instance.UserName
        };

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
                var result = await _httpClient.GetFromJsonAsync<List<MenuEntity>>($"api/menues/by-category/{categoryId}");
                foreach (MenuEntity _menu in result)
                {
                    if (_menu.Name == NameEntry.Text)
                    {
                        GetParentPage()?.HideLoading();
                        await GetParentPage()?.DisplayAlert("Hata", "Benzer isimde menü vardýr.", "Tamam");
                        return;
                    }

                }
                var response = await _httpClient.PostAsJsonAsync("api/menues", menu);

                if (response.IsSuccessStatusCode)
                {
                    GetParentPage()?.HideLoading();
                    await GetParentPage()?.DisplayAlert("Baþarýlý", "Menü baþarýyla oluþturuldu.", "Tamam");
                    ClearForm();
                    await Navigation.PopAsync();
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    await GetParentPage()?.DisplayAlert("Hata", $"Menü eklenemedi: {error}", "Tamam");
                }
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
        PriceEntry.Text = "";
    }
    private async void LoadCategories()
    {
        try
        {
            int companyId = UserSession.Instance.CompanyId;
            var result = await _httpClient.GetFromJsonAsync<List<CategoryEntity>>($"api/categories/{companyId}");

            _categories.Clear();
            if (result is null) return;

            foreach (var item in result)
            {
                // Logo alanýný istersen URL tamamla
                _categories.Add(item);
            }

            CategoryPicker.ItemsSource = new ObservableCollection<CategoryEntity>(_categories);
        }
        catch (Exception ex)
        {
            await GetParentPage()?.DisplayAlert("Hata", $"Kategoriler yüklenemedi: {ex.Message}", "Tamam");
        }
    }
    private void SelectCategory(object sender, EventArgs e)
    {
        var selectedCompany = CategoryPicker.SelectedItem as CategoryEntity;
        if (selectedCompany != null)
        {
            categoryId = selectedCompany.Id;
        }
    }
    public class LogoUploadResponse
    {
        public string logoPath { get; set; }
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