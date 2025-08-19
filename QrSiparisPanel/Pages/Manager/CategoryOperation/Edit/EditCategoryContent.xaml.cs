
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Shared;
using QrSiparisPanel.Services;
using System.Net.Http.Json;

namespace QrSiparisPanel.Pages.Manager.CategoryOperation.Edit;

public partial class EditCategoryContent : ContentView
{
    private readonly CategoryEntity _category;
    private readonly HttpClient _httpClient;
    public EditCategoryContent(CategoryEntity role)
    {

        InitializeComponent();
        _category = role;
        _httpClient = new HttpClient { BaseAddress = new Uri("http://78.169.155.206:5256/") };

        LoadCategoryData();
    }
    private void LoadCategoryData()
    {

        NameEntry.Text = _category.Name.ToString();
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
        _category.Name = NameEntry.Text;
        _category.UpdateByUser = UserSession.Instance.UserName;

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
                var response = await _httpClient.PostAsJsonAsync("api/categories/update-category", _category);
                if (response.IsSuccessStatusCode)
                {
                    GetParentPage()?.HideLoading();
                    await GetParentPage()?.DisplayAlert("Baþarýlý", "Kategori güncellendi.", "Tamam");
                    await Navigation.PopAsync();
                }
                else
                {
                    await GetParentPage()?.DisplayAlert("Hata", "Güncelleme baþarýsýz.", "Tamam");
                }
            }
           
        }
        catch (Exception ex)
        {
            await GetParentPage()?.DisplayAlert("Hata", $"Sunucu hatasý: {ex.Message}", "Tamam");
        }
    }
    private async void OnDeleteCategoryClicked(object sender, EventArgs e)
    {
        string updateUser = UserSession.Instance.UserName;
        var confirm = await GetParentPage()?.DisplayAlert("Onay", $"'{_category.Name}' masasýný silmek istediðinize emin misiniz?", "Evet", "Hayýr");
        if (confirm)
        {
            try
            {
                int categoryId = _category.Id;
                GetParentPage()?.ShowLoading();
                var response = await _httpClient.PostAsync($"api/categories/change-categories-status/{categoryId}/{updateUser}", null); // body yoksa null gönder
                if (response.IsSuccessStatusCode)
                {
                    GetParentPage()?.HideLoading();
                    await GetParentPage()?.DisplayAlert("Baþarýlý", "Kategori silindi.", "Tamam");
                    await Navigation.PopAsync();
                }
                else
                {
                    await GetParentPage()?.DisplayAlert("Hata", "Silme iþlemi baþarýsýz.", "Tamam");
                }
            }
            catch (Exception ex)
            {
                await GetParentPage()?.DisplayAlert("Hata", $"Silme sýrasýnda hata oluþtu: {ex.Message}", "Tamam");
            }
        }

    }
  
}
