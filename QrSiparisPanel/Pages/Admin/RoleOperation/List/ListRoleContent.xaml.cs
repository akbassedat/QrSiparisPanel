using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Admin.RoleOperation.Create;
using QrSiparisPanel.Pages.Admin.RoleOperation.Edit;
using QrSiparisPanel.Pages.Shared;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;

namespace QrSiparisPanel.Pages.Admin.RoleOperation.List;

public partial class ListRoleContent : ContentView, INotifyPropertyChanged
{
    private readonly HttpClient _httpClient;
    private ObservableCollection<RoleEntity> _roles;

    private ObservableCollection<RoleEntity> _filteredRoles = new();
    public ObservableCollection<RoleEntity> FilteredRoles
    {
        get => _filteredRoles;
        set
        {
            _filteredRoles = value;
            OnPropertyChanged();
        }
    }
    public ListRoleContent()
    {
        InitializeComponent();
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://78.169.155.206:5256/") // <-- API adresini kendine göre ayarla
        };

        _roles = new ObservableCollection<RoleEntity>();
        BindingContext = this;
    }

    private async void LoadRoles()
    {
        try
        {
            var result = await _httpClient.GetFromJsonAsync<List<RoleEntity>>("api/roles");

            _roles.Clear();
            if (result is null) return;

            foreach (var item in result)
            {
                _roles.Add(item);
            }

            FilteredRoles = new ObservableCollection<RoleEntity>(_roles);
        }
        catch (Exception ex)
        {
            await GetParentPage()?.DisplayAlert("Hata", $"Roller yüklenemedi: {ex.Message}", "Tamam");
        }
    }

    private async void OnAddRoleClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CreateRole());
    }

    private async void OnEditRoleClicked(object sender, EventArgs e)
    {
        if (sender is Frame button && button.BindingContext is RoleEntity role)
        {
            await Navigation.PushAsync(new EditRole(role));
        }
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        var keyword = e.NewTextValue?.ToLower() ?? "";

        var filtered = _roles
            .Where(c => c.Name?.ToLower().Contains(keyword) ?? false)
            .ToList();

        FilteredRoles.Clear();
        foreach (var item in filtered)
            FilteredRoles.Add(item);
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

    private void ContentLoadedRoles(object sender, EventArgs e)
    {
        LoadRoles();
    }

    public void RefreshRoles()
    {
        LoadRoles();
    }
}