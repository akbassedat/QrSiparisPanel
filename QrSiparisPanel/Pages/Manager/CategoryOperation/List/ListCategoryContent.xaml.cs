using QrSiparisApp.API.Models;
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Manager.CategoryOperation.Create;
using QrSiparisPanel.Pages.Manager.CategoryOperation.Edit;
using QrSiparisPanel.Pages.Shared;
using QrSiparisPanel.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;

namespace QrSiparisPanel.Pages.Manager.CategoryOperation.List;

public partial class ListCategoryContent : ContentView, INotifyPropertyChanged
{
    private readonly HttpClient _httpClient;
    private ObservableCollection<CategoryEntity> _categories;

    private ObservableCollection<CategoryEntity> _filteredCategories = new();
    public ObservableCollection<CategoryEntity> FilteredCategories
    {
        get => _filteredCategories;
        set
        {
            _filteredCategories = value;
            OnPropertyChanged();
        }
    }
    public ListCategoryContent()
    {
        InitializeComponent();
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://78.169.155.206:5256/") // <-- API adresini kendine göre ayarla
        };

        _categories = new ObservableCollection<CategoryEntity>();
        BindingContext = this;
    }

    private async void LoadCategories()
    {
        try
        {
            int companyId = UserSession.Instance.CompanyId;
            var result = await _httpClient.GetFromJsonAsync<List<CategoryEntity>>($"api/categories/{companyId}");

            _categories.Clear();
            if (result is null) return;

            foreach (var item in result)
            {
                _categories.Add(item);
            }

            FilteredCategories = new ObservableCollection<CategoryEntity>(_categories);
        }
        catch (Exception ex)
        {
            await GetParentPage()?.DisplayAlert("Hata", $"Kategoriler yüklenemedi: {ex.Message}", "Tamam");
        }
    }

    private async void OnAddCategoryClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CreateCategory());
    }

    private async void OnEditCategoryClicked(object sender, EventArgs e)
    {
        if (sender is Frame button && button.BindingContext is CategoryEntity category)
        {
            await Navigation.PushAsync(new EditCategory(category));
        }
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        var keyword = e.NewTextValue?.ToLower() ?? "";

        var filtered = _categories
            .Where(c => c.Name.ToString()?.ToLower().Contains(keyword) ?? false)
            .ToList();

        FilteredCategories.Clear();
        foreach (var item in filtered)
            FilteredCategories.Add(item);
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

    private void ContentLoadedCategories(object sender, EventArgs e)
    {
        LoadCategories();
    }

    public void RefreshCategories()
    {
        LoadCategories();
    }
}