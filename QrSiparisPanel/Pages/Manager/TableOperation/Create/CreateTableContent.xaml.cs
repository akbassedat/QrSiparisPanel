using QrSiparisApp.API.Models;
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Shared;
using QrSiparisPanel.Services;
using System.Net.Http.Json;

namespace QrSiparisPanel.Pages.Manager.TableOperation.Create;

public partial class CreateTableContent : ContentView
{
    private readonly HttpClient _httpClient;
    public CreateTableContent()
    {
        InitializeComponent();

        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://78.169.155.206:5256/")
        };
    }
    private async void OnSaveTitleClicked(object sender, EventArgs e)
    {
        int companyId = UserSession.Instance.CompanyId;
        var table = new TableEntity
        {
            Name = Convert.ToInt32(NameEntry.Text),
            UpdateByUser = UserSession.Instance.UserName,
            CompanyId = companyId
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
                var list = await _httpClient.GetFromJsonAsync<List<TableEntity>>($"api/tables/{companyId}");
                if (list is null) return;

                foreach (var item in list)
                {
                    if (item.Name == Convert.ToInt32(NameEntry.Text))
                    {
                        GetParentPage()?.HideLoading();
                        await GetParentPage()?.DisplayAlert("Hata", "Benzer isimde  masa vardýr.", "Tamam");
                        return;
                    }

                }
                var result = await _httpClient.GetFromJsonAsync<List<TableEntity>>($"api/tables/{companyId}");
                if (result is null) return;

                foreach (var item in result)
                {
                    if (item.Name == Convert.ToInt32(NameEntry.Text))
                    {
                        GetParentPage()?.HideLoading();
                        await GetParentPage()?.DisplayAlert("Hata", "Benzer isimde  masa vardýr.", "Tamam");
                        return;
                    }
                }
                var response = await _httpClient.PostAsJsonAsync("api/tables", table);

                if (response.IsSuccessStatusCode)
                {
                    GetParentPage()?.HideLoading();

                    await GetParentPage()?.DisplayAlert("Baþarýlý", "Masa baþarýyla oluþturuldu.", "Tamam");
                    ClearForm();
                    await GetParentPage()?.Navigation.PopAsync();
                }
                else
                {
                    GetParentPage()?.HideLoading();
                    var error = await response.Content.ReadAsStringAsync();
                    await GetParentPage()?.DisplayAlert("Hata", $"Masa eklenemedi: {error}", "Tamam");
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
    private void OnIncreaseClicked(object sender, EventArgs e)
    {
        if (int.TryParse(NameEntry.Text, out int currentValue))
            NameEntry.Text = (currentValue + 1).ToString();
        else
            NameEntry.Text = "1";
    }
    private void OnDecreaseClicked(object sender, EventArgs e)
    {
        if (int.TryParse(NameEntry.Text, out int currentValue) && currentValue > 1)
            NameEntry.Text = (currentValue - 1).ToString();
        else
            NameEntry.Text = "1";
    }
  

}