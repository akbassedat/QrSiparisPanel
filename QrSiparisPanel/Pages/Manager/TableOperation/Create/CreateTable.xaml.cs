
using QrSiparisPanel.Pages.Admin.RoleOperation.Create;
using QrSiparisPanel.Pages.Shared;

namespace QrSiparisPanel.Pages.Manager.TableOperation.Create;

public partial class CreateTable : BaseContentPage
{
    public CreateTable()
    {
        InitializeComponent();

        // Sayfa içeriðini base alanýna yerleþtir
        SetPageContent(new CreateTableContent());
    }
}