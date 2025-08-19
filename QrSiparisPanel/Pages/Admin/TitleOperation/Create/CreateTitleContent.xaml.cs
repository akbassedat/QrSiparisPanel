using QrSiparisApp.API.Models;
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Shared;
using System.Net.Http.Json;

namespace QrSiparisPanel.Pages.Admin.RoleOperation.Create;

public partial class CreateTitleContent : ContentView
{
    private readonly HttpClient _httpClient;

    public CreateTitleContent()
    {
        InitializeComponent();

        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://78.169.155.206:5256/")
        };
    }

    private async void OnSaveTitleClicked(object sender, EventArgs e)
    {
        var title = new TitleEntity
        {
            Name = NameEntry.Text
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
            else
            {
                var result = await _httpClient.GetFromJsonAsync<List<TitleEntity>>("api/titleies");
                foreach (TitleEntity _title in result)
                {
                    if (_title.Name == NameEntry.Text)
                    {
                        GetParentPage()?.HideLoading();
                        await GetParentPage()?.DisplayAlert("Hata", "Benzer isimde ünvan vardýr.", "Tamam");
                        return;
                    }

                }

                var response = await _httpClient.PostAsJsonAsync("api/titleies", title);

                if (response.IsSuccessStatusCode)
                {
                    basePage?.HideLoading();

                    await basePage?.DisplayAlert("Baþarýlý", "Ünvan baþarýyla oluþturuldu.", "Tamam");
                    ClearForm();
                    await basePage?.Navigation.PopAsync();
                }
                else
                {
                    GetParentPage()?.HideLoading();
                    var error = await response.Content.ReadAsStringAsync();
                    await basePage?.DisplayAlert("Hata", $"Ünvan eklenemedi: {error}", "Tamam");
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
