using QrSiparisPanel.Pages.Admin.CompanyOperation;
using QrSiparisPanel.Pages.Shared;

namespace QrSiparisPanel.Pages.Admin;

public partial class CreateCompany : BaseContentPage
{
    public CreateCompany()
    {
        InitializeComponent();

        // Sayfa içeriðini base alanýna yerleþtir
        SetPageContent(new CreateCompanyContent());
    }
}
