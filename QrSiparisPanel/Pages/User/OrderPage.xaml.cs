using QrSiparisPanel.Pages.Shared;
using QrSiparisPanel.Pages.User;

namespace QrSiparisPanel.Pages;

public partial class OrderPage : BaseContentPage
{


    public OrderPage()
    {
        InitializeComponent();
        // Sayfa içeriğini base alanına yerleştir
        SetPageContent(new OrderPageContent());

    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        SetPageContent(new OrderPageContent());
        // ContentView içindeki LoadRoles metodunu çağır
        if (Content is OrderPageContent content)
        {
            content.RefreshTables();
        }
    }


}
