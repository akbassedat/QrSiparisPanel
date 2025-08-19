using QrSiparisApp.API.Models;
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Admin.RoleOperation.Create;
using QrSiparisPanel.Pages.Admin.RoleOperation.Edit;
using QrSiparisPanel.Pages.Admin.TitleOperation.Create;
using QrSiparisPanel.Pages.Admin.TitleOperation.Edit;
using QrSiparisPanel.Pages.Shared;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;

namespace QrSiparisPanel.Pages.Admin.TitleOperation.List;


public partial class ListTitleContent : ContentView, INotifyPropertyChanged
{
    private readonly HttpClient _httpClient;
    private ObservableCollection<TitleEntity> _titleies;

    private ObservableCollection<TitleEntity> _filteredTitleies = new();
    public ObservableCollection<TitleEntity> FilteredTitleies
    {
        get => _filteredTitleies;
        set
        {
            _filteredTitleies = value;
            OnPropertyChanged();
        }
    }
    public ListTitleContent()
    {
        InitializeComponent();
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://78.169.155.206:5256/") // <-- API adresini kendine göre ayarla
        };

        _titleies = new ObservableCollection<TitleEntity>();
        BindingContext = this;
    }

    private async void LoadTitleies()
    {
        try
        {
            var result = await _httpClient.GetFromJsonAsync<List<TitleEntity>>("api/titleies");

            _titleies.Clear();
            if (result is null) return;

            foreach (var item in result)
            {
                _titleies.Add(item);
            }

            FilteredTitleies = new ObservableCollection<TitleEntity>(_titleies);
        }
        catch (Exception ex)
        {
            await GetParentPage()?.DisplayAlert("Hata", $"Roller yüklenemedi: {ex.Message}", "Tamam");
        }
    }

    private async void OnAddTitleClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CreateTitle());
    }

    private async void OnEditTitleClicked(object sender, EventArgs e)
    {
        if (sender is Frame button && button.BindingContext is TitleEntity title)
        {
            await Navigation.PushAsync(new EditTitle(title));
        }
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        var keyword = e.NewTextValue?.ToLower() ?? "";

        var filtered = _titleies
            .Where(c => c.Name?.ToLower().Contains(keyword) ?? false)
            .ToList();

        FilteredTitleies.Clear();
        foreach (var item in filtered)
            FilteredTitleies.Add(item);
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

    private void ContentLoadedTitleies(object sender, EventArgs e)
    {
        LoadTitleies();
    }

    public void RefreshTitleies()
    {
        LoadTitleies();
    }
}