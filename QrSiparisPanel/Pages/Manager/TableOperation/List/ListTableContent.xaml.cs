using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Manager.TableOperation.Create;
using QrSiparisPanel.Pages.Manager.TableOperation.Edit;
using QrSiparisPanel.Pages.Shared;
using QrSiparisPanel.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;

namespace QrSiparisPanel.Pages.Manager.TableOperation.List;

public partial class ListTableContent : ContentView, INotifyPropertyChanged
{
    private readonly HttpClient _httpClient;
    private ObservableCollection<TableEntity> _tables;
    private ObservableCollection<TableEntity> _filteredTables = new();

    public ObservableCollection<TableEntity> FilteredTables
    {
        get => _filteredTables;
        set { _filteredTables = value; OnPropertyChanged(); }
    }
    public ListTableContent()
    {
        InitializeComponent();
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://78.169.155.206:5256/")
        };

        _tables = new ObservableCollection<TableEntity>();
        BindingContext = this;
    }
    private async void LoadTables()
    {
        try
        {
            int companyId = UserSession.Instance.CompanyId;
            var result = await _httpClient.GetFromJsonAsync<List<TableEntity>>($"api/tables/{companyId}");

            _tables.Clear();
            if (result is null) return;

            foreach (var item in result)
            {
                _tables.Add(item);
            }

            FilteredTables = new ObservableCollection<TableEntity>(_tables);
        }
        catch (Exception ex)
        {
            await GetParentPage()?.DisplayAlert("Hata", $"Masalar yüklenemedi: {ex.Message}", "Tamam");
        }
    }
    private async void OnAddTableClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CreateTable());
    }
    private async void OnQrTapped(object sender, EventArgs e)
    {
        if (sender is not Image img || img.BindingContext is not TableEntity table || string.IsNullOrEmpty(table.QrUrl))
            return;

        try
        {
            using var response = await _httpClient.GetAsync(table.QrUrl);
            response.EnsureSuccessStatusCode();

            var bytes = await response.Content.ReadAsByteArrayAsync();

            // Dosya adýný güvenli hale getir
            var safeName = string.Concat(table.Name.ToString().Split(Path.GetInvalidFileNameChars()));
            var fileName = $"Masa_{safeName}_QR.png";
            var filePath = Path.Combine(FileSystem.CacheDirectory, fileName);

            // Dosyayý yaz
            await File.WriteAllBytesAsync(filePath, bytes);

            if (!File.Exists(filePath))
            {
                await GetParentPage()?.DisplayAlert("Dosya Oluþturma Hatasý", "Dosya oluþturulamadý.", "Tamam");
                return;
            }

            try
            {
                // QR kod dosyasýný paylaþ
                await Share.Default.RequestAsync(new ShareFileRequest
                {
                    Title = "QR Kodu Ýndir",
                    File = new ShareFile(filePath)
                });
            }
            catch (Exception ex)
            {
                await GetParentPage()?.DisplayAlert("Paylaþým Hatasý", ex.Message, "Tamam");
            }
        }
        catch (Exception ex)
        {
            // Ýndirme baþarýsýzsa link paylaþ
            try
            {
                await Share.Default.RequestAsync(new ShareTextRequest
                {
                    Title = "QR Kodu Linki",
                    Text = table.QrUrl
                });
            }
            catch (Exception ex2)
            {
                await GetParentPage()?.DisplayAlert(
                    "Hata",
                    $"QR kod indirilemedi ve link paylaþýlamadý: {ex.Message}\n{ex2.Message}",
                    "Tamam"
                );
            }
        }
    }
    private async void OnEditTableClicked(object sender, EventArgs e)
    {
        if (sender is Frame button && button.BindingContext is TableEntity table)
        {
            await Navigation.PushAsync(new EditTable(table));
        }
    }
    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        var keyword = e.NewTextValue?.ToLower() ?? "";
        var filtered = _tables.Where(c => c.Name.ToString()?.ToLower().Contains(keyword) ?? false).ToList();

        FilteredTables.Clear();
        foreach (var item in filtered)
            FilteredTables.Add(item);
    }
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

    private void ContentLoadedTables(object sender, EventArgs e)
    {
        LoadTables();
    }

    public void RefreshTables() => LoadTables();
}
