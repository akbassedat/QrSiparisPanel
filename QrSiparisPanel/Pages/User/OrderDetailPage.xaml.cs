using QrSiparisPanel.Pages.Shared;
using QrSiparisPanel.Pages.User;
using System.ComponentModel.Design;

namespace QrSiparisPanel.Pages;

public partial class OrderDetailPage : BaseContentPage
{
    private int companyId, tableId, tableName;
    public OrderDetailPage(int CompanyId, int TableId, int TableName)
    {
        companyId = CompanyId;
        tableId = TableId;
        tableName = TableName;
        InitializeComponent();
        // Sayfa içeriğini base alanına yerleştir
        SetPageContent(new OrderDetailPageContent(companyId, tableId, tableName));

    }
    protected override void OnAppearing()
    {
        base.OnAppearing();

        SetPageContent(new OrderDetailPageContent(companyId, tableId, tableName));
        // ContentView içindeki LoadRoles metodunu çağır
        if (Content is OrderDetailPageContent content)
        {
            content.UpdateTotalAmount();
            content.RefreshOrders();
        }
    }


}



