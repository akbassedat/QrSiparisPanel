using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Shared;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;

namespace QrSiparisPanel.Pages.Admin.CompanyOperation;

public partial class ListCompanyContent : ContentView, INotifyPropertyChanged

{
    private readonly HttpClient _httpClient;
    private ObservableCollection<CompanyEntity> _companies;

    private ObservableCollection<CompanyEntity> _filteredCompanies = new();
    public ObservableCollection<CompanyEntity> FilteredCompanies
    {
        get => _filteredCompanies;
        set
        {
            _filteredCompanies = value;
            OnPropertyChanged();
        }
    }
    public ListCompanyContent()
	{
        InitializeComponent();
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://78.169.155.206:5256/") // <-- API adresini kendine göre ayarla
        };

        _companies = new ObservableCollection<CompanyEntity>();
        BindingContext = this;
    }
    private async void LoadCompanies()
    {
        try
        {
            var result = await _httpClient.GetFromJsonAsync<List<CompanyEntity>>("api/companies");

            _companies.Clear();
            if (result is null) return;

            foreach (var item in result)
            {
                // Logo alanýný istersen URL tamamla
                item.Logo = item.Logo;
                _companies.Add(item);
            }

            FilteredCompanies = new ObservableCollection<CompanyEntity>(_companies);
        }
        catch (Exception ex)
        {
            await GetParentPage()?.DisplayAlert("Hata", $"Ýþletmeler yüklenemedi: {ex.Message}", "Tamam");
        }
    }

    private async void OnAddCompanyClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CreateCompany());
    }

    private async void OnEditCompanyClicked(object sender, EventArgs e)
    {
        if (sender is Frame button && button.BindingContext is CompanyEntity company)
        {
            await Navigation.PushAsync(new EditCompany(company));
        }
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        var keyword = e.NewTextValue?.ToLower() ?? "";

        var filtered = _companies
            .Where(c => c.Name?.ToLower().Contains(keyword) ?? false)
            .ToList();

        FilteredCompanies.Clear();
        foreach (var item in filtered)
            FilteredCompanies.Add(item);
    }

    // PropertyChanged desteði
    public new event PropertyChangedEventHandler PropertyChanged;
    protected new void OnPropertyChanged([CallerMemberName] string propertyName = "")
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    private BaseContentPage? GetParentPage()
    {
        Element? parent = this;

        while (parent != null && parent is not BaseContentPage)
        {
            parent = parent.Parent;
        }

        return parent as BaseContentPage;
    }

    private void ContentLoadedCompany(object sender, EventArgs e)
    {
        LoadCompanies();
    }

    public void RefreshCompanies()
    {
        LoadCompanies();
    }


}