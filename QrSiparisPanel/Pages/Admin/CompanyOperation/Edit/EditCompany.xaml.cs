using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Admin.CompanyOperation;
using QrSiparisPanel.Pages.Shared;

namespace QrSiparisPanel.Pages.Admin
{
    public partial class EditCompany : BaseContentPage
    {

        public EditCompany(CompanyEntity company)
        {
            InitializeComponent();
            // Sayfa içeriðini base alanýna yerleþtir
            SetPageContent(new EditCompanyContent(company));
        }

       
    }
}
