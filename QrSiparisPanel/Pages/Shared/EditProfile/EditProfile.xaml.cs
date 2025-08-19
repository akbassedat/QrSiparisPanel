using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Admin.UserOperation;
using QrSiparisPanel.Pages.Shared;

namespace QrSiparisPanel.Pages.Shared.EditProfile
{
    public partial class EditProfile : BaseContentPage
    {
        public EditProfile(AuthenticationEntity authenticationEntity)
        {
            InitializeComponent();
            SetPageContent(new EditProfileContent(authenticationEntity));
        }
    }
}

