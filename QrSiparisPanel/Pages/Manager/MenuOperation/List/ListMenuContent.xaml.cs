using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Manager.MenuOperation.Create;
using QrSiparisPanel.Pages.Manager.MenuOperation.Edit;
using QrSiparisPanel.Pages.Shared;
using QrSiparisPanel.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;

namespace QrSiparisPanel.Pages.Manager.MenuOperation.List
{
    public partial class ListMenuContent : ContentView, INotifyPropertyChanged
    {
        private readonly HttpClient _httpClient;

        public ObservableCollection<CategoryEntity> Categories { get; set; } = new();
        public ObservableCollection<MenuEntity> Menues { get; set; } = new();

        private ObservableCollection<MenuEntity> _filteredMenues = new();
        public ObservableCollection<MenuEntity> FilteredMenues
        {
            get => _filteredMenues;
            set { _filteredMenues = value; OnPropertyChanged(); }
        }

        private int _selectedCategoryId;

        public ListMenuContent()
        {
            InitializeComponent();
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("http://78.169.155.206:5256/")
            };

            BindingContext = this;
            LoadCategories();
        }

        private async void LoadCategories()
        {
            try
            {
                int companyId = UserSession.Instance.CompanyId;
                var result = await _httpClient.GetFromJsonAsync<List<CategoryEntity>>($"api/categories/{companyId}");

                Categories.Clear();
                if (result == null) return;

                foreach (var cat in result)
                    Categories.Add(cat);
            }
            catch (Exception ex)
            {
                await GetParentPage()?.DisplayAlert("Hata", $"Kategoriler yüklenemedi: {ex.Message}", "Tamam");
            }
        }

        private async void LoadMenues(int categoryId)
        {
            try
            {
                var result = await _httpClient.GetFromJsonAsync<List<MenuEntity>>($"api/menues/by-category/{categoryId}");
                
                Menues.Clear();
                if (result == null) return;

                foreach (var menu in result)
                {
                    menu.ImgUrl = menu.ImgUrl;
                    Menues.Add(menu);
                }
                   

                FilteredMenues = new ObservableCollection<MenuEntity>(Menues);
            }
            catch (Exception ex)
            {
                await GetParentPage()?.DisplayAlert("Hata", $"Menüler yüklenemedi: {ex.Message}", "Tamam");
            }
        }

        private void OnCategorySelected(object sender, EventArgs e)
        {
            if (sender is Picker picker && picker.SelectedItem is CategoryEntity selectedCategory)
            {
                _selectedCategoryId = selectedCategory.Id;
                LoadMenues(_selectedCategoryId);
            }
        }

        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            var keyword = e.NewTextValue?.ToLower() ?? "";
            var filtered = Menues
                .Where(m => m.Name?.ToLower().Contains(keyword) ?? false)
                .ToList();

            FilteredMenues = new ObservableCollection<MenuEntity>(filtered);
        }

        private async void OnEditMenuClicked(object sender, EventArgs e)
        {
            if (sender is Frame button && button.BindingContext is MenuEntity menu)
            {
                await Navigation.PushAsync(new EditMenu(menu));
            }
        }
        private async void OnAddMenuClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CreateMenu());
        }

        private BaseContentPage? GetParentPage()
        {
            Element? parent = this;
            while (parent != null && parent is not BaseContentPage)
                parent = parent.Parent;
            return parent as BaseContentPage;
        }

        public new event PropertyChangedEventHandler PropertyChanged;
        protected new void OnPropertyChanged([CallerMemberName] string propertyName = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
