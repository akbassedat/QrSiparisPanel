using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Admin.CompanyOperation;
using QrSiparisPanel.Pages.Shared;

namespace QrSiparisPanel.Pages.Admin.RoleOperation.Edit
{
    public partial class EditRole : BaseContentPage
    {

        public EditRole(RoleEntity role)
        {
            InitializeComponent();
            // Sayfa içeriðini base alanýna yerleþtir
            SetPageContent(new EditRoleContent(role));
        }


    }
}
