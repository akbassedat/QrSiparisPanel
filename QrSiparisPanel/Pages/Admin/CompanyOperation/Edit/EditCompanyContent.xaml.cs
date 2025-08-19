using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Shared;
using System.Net.Http.Json;
using static QrSiparisPanel.Pages.Admin.CompanyOperation.CreateCompanyContent;

namespace QrSiparisPanel.Pages.Admin.CompanyOperation;

public partial class EditCompanyContent : ContentView
{
    private readonly CompanyEntity _company;
    private readonly HttpClient _httpClient;
    private string _uploadedLogoPath = ""; // Artýk sadece path
    private string _logoPath = "";
    public EditCompanyContent(CompanyEntity company)
	{

        InitializeComponent();
        _company = company;
        _httpClient = new HttpClient { BaseAddress = new Uri("http://78.169.155.206:5256/") };

        LoadCompanyData();
    }
    private void LoadCompanyData()
    {

        NameEntry.Text = _company.Name;
        AddressEntry.Text = _company.Address;
        PhoneNumberEntry.Text = _company.PhoneNumber;
        LogoPreview.Source = _company.Logo;
        _uploadedLogoPath = _company.Logo;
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
    private async void OnPickLogoClicked(object sender, EventArgs e)
    {
        try
        {
            var result = await FilePicker.PickAsync(new PickOptions
            {
                PickerTitle = "Bir logo dosyasý seçin",
                FileTypes = FilePickerFileType.Images
            });

            if (result != null)
            {
                //LogoFileNameLabel.Text = result.FileName;
                using var fileStream = File.OpenRead(result.FullPath);
                using var content = new MultipartFormDataContent();
                content.Add(new StreamContent(fileStream), "file", result.FileName);

                var response = await _httpClient.PostAsync("api/companies/upload-logo", content);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadFromJsonAsync<LogoUploadResponse>();
                    var path = $"http://78.169.155.206:5256{json?.logoPath ?? ""}";
                    _uploadedLogoPath = path;
                    LogoPreview.Source = path;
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
        _company.Name = NameEntry.Text;
        _company.Address = AddressEntry.Text;
        _company.PhoneNumber = PhoneNumberEntry.Text;
        _company.Logo = _uploadedLogoPath;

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
                var response = await _httpClient.PostAsJsonAsync("api/companies/update-company", _company);
                if (response.IsSuccessStatusCode)
                {
                    GetParentPage()?.HideLoading();
                    await GetParentPage()?.DisplayAlert("Baþarýlý", "Ýþletme güncellendi.", "Tamam");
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
    private async void OnDeleteCompanyClicked(object sender, EventArgs e)
    {
        var confirm = await GetParentPage()?.DisplayAlert("Onay", $"'{_company.Name}' iþletmesini silmek istediðinize emin misiniz?", "Evet", "Hayýr");
        if (confirm)
        {
            try
            {
                int companyId = _company.Id;
                GetParentPage()?.ShowLoading();
                var response = await _httpClient.PostAsync($"api/companies/change-company-status/{companyId}", null); // body yoksa null gönder
                if (response.IsSuccessStatusCode)
                {
                    GetParentPage()?.HideLoading();
                    await GetParentPage()?.DisplayAlert("Baþarýlý", "Ýþletme silindi.", "Tamam");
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