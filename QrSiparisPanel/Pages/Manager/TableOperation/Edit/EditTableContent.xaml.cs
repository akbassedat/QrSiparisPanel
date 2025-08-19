using QrSiparisApp.API.Models;
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Shared;
using QrSiparisPanel.Services;
using System.ComponentModel.Design;
using System.Net.Http.Json;

namespace QrSiparisPanel.Pages.Manager.TableOperation.Edit;

public partial class EditTableContent : ContentView
{
    private readonly TableEntity _table;
    private readonly HttpClient _httpClient;
    public EditTableContent(TableEntity role)
    {

        InitializeComponent();
        _table = role;
        _httpClient = new HttpClient { BaseAddress = new Uri("http://78.169.155.206:5256/") };

        LoadTableData();
    }
    private void LoadTableData()
    {

        NameEntry.Text = _table.Name.ToString();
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
        _table.Name = Convert.ToInt32(NameEntry.Text);
        _table.UpdateByUser  = UserSession.Instance.UserName;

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
                var response = await _httpClient.PostAsJsonAsync("api/tables/update-table", _table);
                if (response.IsSuccessStatusCode)
                {
                    GetParentPage()?.HideLoading();
                    await GetParentPage()?.DisplayAlert("Baþarýlý", "Masa güncellendi.", "Tamam");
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
    private async void OnDeleteTableClicked(object sender, EventArgs e)
    {
        string updateUser = UserSession.Instance.UserName;
        var confirm = await GetParentPage()?.DisplayAlert("Onay", $"'{_table.Name}' masasýný silmek istediðinize emin misiniz?", "Evet", "Hayýr");
        if (confirm)
        {
            try
            {
                int tableId = _table.Id;
                GetParentPage()?.ShowLoading();
                var response = await _httpClient.PostAsync($"api/tables/change-table-status/{tableId}/{updateUser}", null); // body yoksa null gönder
                if (response.IsSuccessStatusCode)
                {
                    GetParentPage()?.HideLoading();
                    await GetParentPage()?.DisplayAlert("Baþarýlý", "Masa silindi.", "Tamam");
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
