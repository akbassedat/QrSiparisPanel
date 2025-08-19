using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Admin.UserOperation;
using QrSiparisPanel.Pages.Shared;

namespace QrSiparisPanel.Pages.Admin
{
    public partial class EditUser : BaseContentPage
    {
        public EditUser(UserEntity user)
        {
            InitializeComponent();
            SetPageContent(new EditUserContent(user));
        }
    }
}

