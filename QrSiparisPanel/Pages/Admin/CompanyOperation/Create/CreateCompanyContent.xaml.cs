using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Shared;
using System.Net.Http.Json;

namespace QrSiparisPanel.Pages.Admin.CompanyOperation;

public partial class CreateCompanyContent : ContentView
{
    private readonly HttpClient _httpClient;
    private string _uploadedLogoPath = ""; // Artýk sadece path

    public CreateCompanyContent()
    {
        InitializeComponent();

        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://78.169.155.206:5256/")
        };
    }
    private async void OnSelectLogoClicked(object sender, EventArgs e)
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
                LogoFileNameLabel.Text = result.FileName;

                using var fileStream = File.OpenRead(result.FullPath);
                using var content = new MultipartFormDataContent();
                content.Add(new StreamContent(fileStream), "file", result.FileName);

                var response = await _httpClient.PostAsync("api/companies/upload-logo", content);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadFromJsonAsync<LogoUploadResponse>();
                    _uploadedLogoPath = json?.logoPath ?? "";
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
    private async void OnSaveCompanyClicked(object sender, EventArgs e)
    {
        var company = new CompanyEntity
        {
            Name = NameEntry.Text,
            PhoneNumber = PhoneEntry.Text,
            Address = AddressEditor.Text,
            Logo = $"http://78.169.155.206:5256{_uploadedLogoPath}"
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
                var result = await _httpClient.GetFromJsonAsync<List<CompanyEntity>>("api/companies");
                foreach (CompanyEntity _company in result)
                {
                    if (_company.Name == NameEntry.Text)
                    {
                        GetParentPage()?.HideLoading();
                        await GetParentPage()?.DisplayAlert("Hata", "Benzer isimde iþletme vardýr.", "Tamam");
                        return;
                    }

                }

                var response = await _httpClient.PostAsJsonAsync("api/companies", company);

                if (response.IsSuccessStatusCode)
                {
                    basePage?.HideLoading();

                    await basePage?.DisplayAlert("Baþarýlý", "Þirket baþarýyla oluþturuldu.", "Tamam");
                    ClearForm();
                    await basePage?.Navigation.PopAsync();
                }
                else
                {
                    GetParentPage()?.HideLoading();
                    var error = await response.Content.ReadAsStringAsync();
                    await basePage?.DisplayAlert("Hata", $"Þirket eklenemedi: {error}", "Tamam");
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
        PhoneEntry.Text = "";
        AddressEditor.Text = "";
        _uploadedLogoPath = "";
        LogoFileNameLabel.Text = "";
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
    public class LogoUploadResponse
    {
        public string logoPath { get; set; }
    }

}
