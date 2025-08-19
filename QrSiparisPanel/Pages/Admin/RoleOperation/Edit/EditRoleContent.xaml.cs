using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Shared;
using System.Net.Http.Json;

namespace QrSiparisPanel.Pages.Admin.RoleOperation.Edit;

public partial class EditRoleContent : ContentView
{
    private readonly RoleEntity _role;
    private readonly HttpClient _httpClient;
    public EditRoleContent(RoleEntity role)
	{

        InitializeComponent();
        _role = role;
        _httpClient = new HttpClient { BaseAddress = new Uri("http://78.169.155.206:5256/") };

        LoadRoleData();
    }

    private void LoadRoleData()
    {

        NameEntry.Text = _role.Name;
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
        _role.Name = NameEntry.Text;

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

                var response = await _httpClient.PostAsJsonAsync("api/roles/update-role", _role);
                if (response.IsSuccessStatusCode)
                {
                    GetParentPage()?.HideLoading();
                    await GetParentPage()?.DisplayAlert("Baþarýlý", "Rol güncellendi.", "Tamam");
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
    private async void OnDeleteRoleClicked(object sender, EventArgs e)
    {
        var confirm = await GetParentPage()?.DisplayAlert("Onay", $"'{_role.Name}' iþletmesini silmek istediðinize emin misiniz?", "Evet", "Hayýr");
        if (confirm)
        {
            try
            {
                int roleId = _role.Id;
                GetParentPage()?.ShowLoading();
                var response = await _httpClient.PostAsync($"api/roles/change-roles-status/{roleId}", null); // body yoksa null gönder
                if (response.IsSuccessStatusCode)
                {
                    GetParentPage()?.HideLoading();
                    await GetParentPage()?.DisplayAlert("Baþarýlý", "Rol silindi.", "Tamam");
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
