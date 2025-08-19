using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Services;
using System.Collections.ObjectModel;
using System.Net.Http.Json;
using Microsoft.AspNetCore.SignalR.Client;
using System.Text.Json;
using System.Windows.Input;
using QrSiparisPanel.Pages.Shared;
#if ANDROID
using Android.Media;
using Android.Content.Res;
#endif

namespace QrSiparisPanel.Pages.User
{
    public partial class OrderPageContent : ContentView
    {
        private readonly HttpClient _httpClient;
        private HubConnection _hubConnection;
        private bool _isFirstOpen;
        private int cureentCount = 0;

        public ObservableCollection<TableEntity> TableList { get; set; } = new();
        private Dictionary<int, bool> _flashingTables = new();
        private Dictionary<int, CancellationTokenSource> _flashTokens = new();

        public OrderPageContent()
        {
            InitializeComponent();
            BindingContext = this;

            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("http://78.169.155.206:5256/")
            };

            LoadTables();
            LoadOrders();
            ConnectToSignalR();
            _isFirstOpen = true;
        }
        public ICommand OnTableTappedCommand => new Command<TableEntity>(async (table) =>
        {
            StopFlashing(table.Id);
            await Navigation.PushAsync(new OrderDetailPage(UserSession.Instance.CompanyId, table.Id, table.Name));
            _isFirstOpen = false;
        });
        private async void LoadTables()
        {
            try
            {
                int companyId = UserSession.Instance.CompanyId;
                var tables = await _httpClient.GetFromJsonAsync<List<TableEntity>>($"api/tables/{companyId}");

                TableList.Clear();
                foreach (var table in tables)
                {
                    table.CornerRadius = 12;
                    TableList.Add(table);
                    _flashingTables[table.Id] = false;

                }
            }
            catch (Exception ex)
            {
                await GetParentPage()?.DisplayAlert("Hata", "Masa listesi alýnamadý: " + ex.Message, "Tamam");
            }
        }
        private async void LoadOrders()
        {
            try
            {
                int companyId = UserSession.Instance.CompanyId;
                var orders = await _httpClient.GetFromJsonAsync<List<OrderEntitiy>>($"api/order/{companyId}");
               
            }
            catch (Exception ex)
            {
                await GetParentPage()?.DisplayAlert("Sipariþ Hatasý", ex.Message, "Tamam");
            }
        }
        private void UseFlashTable(int tableId)
        {
            var table = TableList.FirstOrDefault(t => t.Id == tableId);
            FlashTable(table);
            PlayNotificationSound();

        }
        private async void ConnectToSignalR()
        {
            _hubConnection = new HubConnectionBuilder()
                .WithUrl("http://78.169.155.206:5256/orderhub")
                .WithAutomaticReconnect()
                .Build();

            _hubConnection.On<int>("GetTableId", (tableId) =>
            {
                MainThread.BeginInvokeOnMainThread(() => UseFlashTable(tableId));
            });

            try
            {
                await _hubConnection.StartAsync();
            }
            catch (Exception ex)
            {
                await GetParentPage()?.DisplayAlert("SignalR Hatasý", ex.Message, "Tamam");
            }
        }
        private void FlashTable(TableEntity tableEntity)
        {
            if (_flashingTables.TryGetValue(tableEntity.Id, out bool alreadyFlashing) && alreadyFlashing)
                return;

            _flashingTables[tableEntity.Id] = true;

            var tokenSource = new CancellationTokenSource();
            _flashTokens[tableEntity.Id] = tokenSource;

            _ = Task.Run(async () =>
            {
                while (!tokenSource.IsCancellationRequested)
                {
                    if (tableEntity != null)
                    {
                        tableEntity.Status = tableEntity.Status == "D" ? "B" : "D";
                        tableEntity.CornerRadius = 12;

                    }
                    await Task.Delay(500);
                }
            }, tokenSource.Token);
        }
        private void StopFlashing(int tableId)
        {
            if (_flashTokens.TryGetValue(tableId, out var token))
            {
                token.Cancel();
                _flashingTables[tableId] = false;

                var table = TableList.FirstOrDefault(t => t.Id == tableId);
                if (table != null)
                {
                    table.CornerRadius = 12;

                }
            }
        }
        private void PlayNotificationSound()
        {
#if ANDROID
            try
            {
                var player = new MediaPlayer();
                var afd = Android.App.Application.Context.Assets.OpenFd("ding.mp3");
                player.SetDataSource(afd.FileDescriptor, afd.StartOffset, afd.Length);
                player.Prepare();
                player.Start();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ses çalma hatasý: " + ex.Message);
            }
#endif
        }
        public void RefreshTables()
        {
            if (!_isFirstOpen)
                LoadTables();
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
