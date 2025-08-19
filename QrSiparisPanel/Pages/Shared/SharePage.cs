public partial class SharePage : ContentPage
{
    private readonly string _filePath;

    public SharePage(string filePath)
    {
        _filePath = filePath;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            await Share.Default.RequestAsync(new ShareFileRequest
            {
                Title = "QR Kodu İndir",
                File = new ShareFile(_filePath)
            });
        }
        catch (Exception ex)
        {
            await DisplayAlert("Paylaşım Hatası", ex.Message, "Tamam");
        }

        // Paylaşım penceresi kapandıktan sonra modal sayfayı kapat
        await Navigation.PopModalAsync();
    }
}
