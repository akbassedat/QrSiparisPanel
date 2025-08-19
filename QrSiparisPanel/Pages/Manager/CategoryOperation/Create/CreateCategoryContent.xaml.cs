using QrSiparisApp.API.Models;
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Shared;
using QrSiparisPanel.Services;
using System.Net.Http.Json;

namespace QrSiparisPanel.Pages.Manager.CategoryOperation.Create;

public partial class CreateCategoryContent : ContentView
{
    private readonly HttpClient _httpClient;
    public CreateCategoryContent()
    {
        InitializeComponent();

        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://78.169.155.206:5256/")
        };
    }
    private async void OnSaveCategoryClicked(object sender, EventArgs e)
    {
        var table = new CategoryEntity
        {
            Name = NameEntry.Text,
            UpdateByUser = UserSession.Instance.UserName,
            CompanyId = UserSession.Instance.CompanyId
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

                int companyId = UserSession.Instance.CompanyId;
                var result = await _httpClient.GetFromJsonAsync<List<CategoryEntity>>($"api/categories/{companyId}");
                foreach (CategoryEntity category in result)
                {
                    if (category.Name == NameEntry.Text)
                    {
                        GetParentPage()?.HideLoading();

                        await GetParentPage()?.DisplayAlert("Hata", "Benzer isimde kategori vardýr.", "Tamam");
                        return;
                    }
                }

                var response = await _httpClient.PostAsJsonAsync("api/categories", table);

                if (response.IsSuccessStatusCode)
                {
                    GetParentPage()?.HideLoading();

                    await GetParentPage()?.DisplayAlert("Baþarýlý", "Katagori baþarýyla oluþturuldu.", "Tamam");
                    ClearForm();
                    await GetParentPage()?.Navigation.PopAsync();
                }
                else
                {
                    GetParentPage()?.HideLoading();
                    var error = await response.Content.ReadAsStringAsync();
                    await GetParentPage()?.DisplayAlert("Hata", $"Kategori eklenemedi: {error}", "Tamam");
                }
            }
           
        }
        catch (Exception ex)
        {
            GetParentPage()?.HideLoading();
            await GetParentPage()?.DisplayAlert("Hata", $"Bir hata oluþtu: {ex.Message}", "Tamam");
        }
    }
    private void ClearForm()
    {
        NameEntry.Text = "";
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