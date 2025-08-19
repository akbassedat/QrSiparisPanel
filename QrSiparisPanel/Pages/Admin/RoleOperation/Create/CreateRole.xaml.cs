using QrSiparisPanel.Pages.Shared;

namespace QrSiparisPanel.Pages.Admin.RoleOperation.Create;

public partial class CreateRole : BaseContentPage
{
    public CreateRole()
    {
        InitializeComponent();

        // Sayfa içeriðini base alanýna yerleþtir
        SetPageContent(new CreateRoleContent());
    }
}
