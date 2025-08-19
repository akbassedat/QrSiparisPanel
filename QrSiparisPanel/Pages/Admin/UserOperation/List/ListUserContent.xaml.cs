using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Admin.Users;
using QrSiparisPanel.Pages.Shared;
using System.Collections.ObjectModel;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;

namespace QrSiparisPanel.Pages.Admin.UserOperation;

public partial class ListUserContent : ContentView
{
    private readonly HttpClient _httpClient;
    private ObservableCollection<UserEntity> _users;

    private ObservableCollection<UserEntity> _filteredUsers = new();
    public ObservableCollection<UserEntity> FilteredUsers
    {
        get => _filteredUsers;
        set
        {
            _filteredUsers = value;
            OnPropertyChanged();
        }
    }
    public ListUserContent()
	{
        InitializeComponent();
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://78.169.155.206:5256/") // <-- API adresini kendine göre ayarla
        };

        _users = new ObservableCollection<UserEntity>();
        BindingContext = this;
    }
    private async void OnAddUserClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CreateUser());
    }

    private async void OnEditUserClicked(object sender, EventArgs e)
    {
        if (sender is Frame button && button.BindingContext is UserEntity user)
        {
            await Navigation.PushAsync(new EditUser(user));
        }
    }
    private async void LoadUsers()
    {
        try
        {
            var result = await _httpClient.GetFromJsonAsync<List<UserEntity>>("api/users");

            _users.Clear();
            if (result is null) return;

            foreach (var item in result)
            {
                item.ProfileImage = item.ProfileImage;
                _users.Add(item);
            }

            FilteredUsers = new ObservableCollection<UserEntity>(_users);
        }
        catch (Exception ex)
        {
            await GetParentPage()?.DisplayAlert("Hata", $"Kullanýcýlar yüklenemedi: {ex.Message}", "Tamam");
        }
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
    public void RefreshUsers()
    {
        LoadUsers();
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        var keyword = e.NewTextValue?.ToLower() ?? "";

        var filtered = _users
            .Where(u => u.Name?.ToLower().Contains(keyword) ?? false)
            .ToList();

        FilteredUsers.Clear();
        foreach (var item in filtered)
            FilteredUsers.Add(item);
    }

    // PropertyChanged desteði
    protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
    => base.OnPropertyChanged(propertyName);

    private void ContentLoadedUser(object sender, EventArgs e)
    {
        LoadUsers();
    }
}