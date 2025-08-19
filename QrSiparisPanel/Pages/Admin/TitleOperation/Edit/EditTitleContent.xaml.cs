using QrSiparisApp.API.Models;
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Shared;
using System.Net.Http.Json;

namespace QrSiparisPanel.Pages.Admin.TitleOperation.Edit;

public partial class EditTitleContent : ContentView
{
    private readonly TitleEntity _title;
    private readonly HttpClient _httpClient;
    public EditTitleContent(TitleEntity role)
    {

        InitializeComponent();
        _title = role;
        _httpClient = new HttpClient { BaseAddress = new Uri("http://78.169.155.206:5256/") };

        LoadTitleData();
    }

    private void LoadTitleData()
    {

        NameEntry.Text = _title.Name;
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
        _title.Name = NameEntry.Text;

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
                var response = await _httpClient.PostAsJsonAsync("api/titleies/update-title", _title);
                if (response.IsSuccessStatusCode)
                {
                    GetParentPage()?.HideLoading();
                    await GetParentPage()?.DisplayAlert("Baþarýlý", "Ünvan güncellendi.", "Tamam");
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
    private async void OnDeleteTitleClicked(object sender, EventArgs e)
    {
        var confirm = await GetParentPage()?.DisplayAlert("Onay", $"'{_title.Name}' iþletmesini silmek istediðinize emin misiniz?", "Evet", "Hayýr");
        if (confirm)
        {
            try
            {
                int titleId = _title.Id;
                GetParentPage()?.ShowLoading();
                var response = await _httpClient.PostAsync($"api/titleies/change-title-status/{titleId}", null); // body yoksa null gönder
                if (response.IsSuccessStatusCode)
                {
                    GetParentPage()?.HideLoading();
                    await GetParentPage()?.DisplayAlert("Baþarýlý", "Ünvan silindi.", "Tamam");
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
