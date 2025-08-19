using QrSiparisPanel.Pages.Admin.RoleOperation.Create;
using QrSiparisPanel.Pages.Shared;

namespace QrSiparisPanel.Pages.Manager.MenuOperation.Create;

public partial class CreateMenu : BaseContentPage
{
    public CreateMenu()
    {
        InitializeComponent();

        // Sayfa içeriðini base alanýna yerleþtir
        SetPageContent(new CreateMenuContent());
    }
}