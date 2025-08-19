using CommunityToolkit.Maui.Views;
using Microsoft.Maui.Controls;
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Manager.CategoryOperation.List;
using QrSiparisPanel.Pages.Manager.MenuOperation.List;
using QrSiparisPanel.Pages.Manager.TableOperation.List;
using QrSiparisPanel.Pages.Shared;
using QrSiparisPanel.Services;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows.Input;

namespace QrSiparisPanel.Pages.Manager
{
    public partial class ManagementPageContent : ContentView
    {
        public string WelcomeMessage { get; set; }
        private readonly HttpClient _httpClient;
        public ObservableCollection<PageCategoryEntity> PageCategoryList { get; set; } = new();
        public ICommand CategoryTappedCommand { get; }
        public ManagementPageContent()
        {
            InitializeComponent();
            var session = UserSession.Instance;
            WelcomeMessage = $"Hoþ geldiniz, {session.UserName}";
            BindingContext = this;

            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("http://78.169.155.206:5256/")
            };

            CategoryTappedCommand = new Command<int>(OnCategoryTapped);
            LoadPageCategory();
        }
        private async void LoadPageCategory()
        {
            try
            {
                int roleId = UserSession.Instance.RoleId;
                var pageCategories = await _httpClient.GetFromJsonAsync<List<PageCategoryEntity>>($"api/pageCategory/{roleId}");

                PageCategoryList.Clear();
                foreach (var categories in pageCategories)
                {
                    PageCategoryList.Add(categories);
                }
            }
            catch (Exception)
            {
                await GetParentPage()?.DisplayAlert("Hata", "Kategori listesi alýnamadý.", "Tamam");
            }
        }

        private async void OnCategoryTapped(int id)
        {
            switch (id)
            {
                case 1:
                    await Navigation.PushAsync(new AdminPage());
                    break;
                case 2:
                    await Navigation.PushAsync(new ListCategory());
                    break;
                case 3:
                    await Navigation.PushAsync(new ListTable());
                    break;
                case 4:
                    await Navigation.PushAsync(new OrderPage());
                    break;
                case 5:
                    await Navigation.PushAsync(new ListMenu());
                    break;
                default:
                    await GetParentPage()?.DisplayAlert("Uyarý", "Tanýmsýz iþlem!", "Tamam");
                    break;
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

    }
}
