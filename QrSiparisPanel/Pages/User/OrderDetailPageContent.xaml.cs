using QrSiparisApp.SharedModels.Entities;
using System.Collections.ObjectModel;
using System.Net.Http.Json;
using System.Linq;
using CommunityToolkit.Maui.Views;
using QrSiparisPanel.Pages.Shared;

namespace QrSiparisPanel.Pages.User
{
    public partial class OrderDetailPageContent : ContentView
    {
        public ObservableCollection<OrderEntitiy> Orders { get; set; } = new();

        private readonly int _companyId;
        private readonly int _tableId;
        private readonly int _tableName;
        private readonly HttpClient _client;

        public Command<OrderEntitiy> ApproveCommand { get; }
        public Command<OrderEntitiy> RejectCommand { get; }

        public OrderDetailPageContent(int companyId, int tableId, int tableName)
        {
            InitializeComponent();
            BindingContext = this;

            _companyId = companyId;
            _tableId = tableId;
            _tableName = tableName;
            _client = new HttpClient { BaseAddress = new Uri("http://78.169.155.206:5256/") };

            ApproveCommand = new Command<OrderEntitiy>(ApproveOrder);
            RejectCommand = new Command<OrderEntitiy>(RejectOrder);

            // Root kontrolünün gerçekten yüklendiğinden emin ol
            if (Root == null)
            {
                throw new NullReferenceException("XAML içinde 'x:Name=\"Root\"' tanımlı değil veya yüklenemedi.");
            }

            LoadOrders();
        }

        public void RefreshOrders() => LoadOrders();

        private async void LoadOrders()
        {
            try
            {
                var response = await _client.GetFromJsonAsync<List<OrderEntitiy>>(
                    $"api/order/{_companyId}/{_tableId}");

                Orders.Clear();
                if (response != null)
                {
                    foreach (var item in response)
                        Orders.Add(item);
                }

                OrderCollectionView.ItemsSource = Orders;
                UpdateTotalAmount();
            }
            catch (Exception ex)
            {
                await GetParentPage()?.DisplayAlert("Hata", "Siparişler alınamadı: " + ex.Message, "Tamam");
            }
        }

        public void UpdateTotalAmount()
        {
            decimal total = Orders
                .Where(o => o.Statu == "E")
                .Sum(o => o.Price);
            TotalAmountLabel.Text = $"₺{total:N2}";
        }

        private void ApproveOrder(OrderEntitiy order)
        {
            ApproveOrCancel(order.Id, "E");
            UpdateTotalAmount();
        }

        private void RejectOrder(OrderEntitiy order)
        {
            ApproveOrCancel(order.Id, "H");
            UpdateTotalAmount();
           
        }

        private async void CloseTable(object sender, EventArgs e)
        {
            if (Orders.Count == 0)
            {
                await GetParentPage()?.DisplayAlert("Hata", "Masa zaten kapalı.", "Tamam");
                return;
            }

            if (Orders.Any(o => o.Statu == "Y"))
            {
                await GetParentPage()?.DisplayAlert("Hata", "Açık siparişler var. Ödeme tamamlanamadı.", "Tamam");
                return;
            }

            try
            {
                var response = await _client.PostAsync(
                    $"api/tables/close-table/{_tableId}", null);

                if (response.IsSuccessStatusCode)
                {
                    await GetParentPage()?.DisplayAlert("Başarılı", "Masa kapatıldı.", "Tamam");
                    LoadOrders();
                    await Navigation.PopAsync();
                }
                else
                {
                    await GetParentPage()?.DisplayAlert("Hata", $"Sunucu hatası: {response.StatusCode}", "Tamam");
                }
            }
            catch (Exception ex)
            {
                await GetParentPage()?.DisplayAlert("Hata", "İstek gönderilemedi: " + ex.Message, "Tamam");
            }
        }

        private async void ApproveOrCancel(int orderId, string status)
        {
            try
            {
                var response = await _client.PostAsync(
                    $"api/order/approve-cancel/{orderId}/{status}", null);

                if (response.IsSuccessStatusCode)
                {
                    LoadOrders();
                }
                else
                {
                    await GetParentPage()?.DisplayAlert("Hata", $"Sunucu hatası: {response.StatusCode}", "Tamam");
                }
            }
            catch (Exception ex)
            {
                await GetParentPage()?.DisplayAlert("Hata", "İstek gönderilemedi: " + ex.Message, "Tamam");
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
