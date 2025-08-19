using QrSiparisPanel.Pages.Admin.RoleOperation.Create;
using QrSiparisPanel.Pages.Shared;

namespace QrSiparisPanel.Pages.Manager.CategoryOperation.Create;

public partial class CreateCategory : BaseContentPage
{
    public CreateCategory()
    {
        InitializeComponent();

        // Sayfa içeriðini base alanýna yerleþtir
        SetPageContent(new CreateCategoryContent());
    }
}