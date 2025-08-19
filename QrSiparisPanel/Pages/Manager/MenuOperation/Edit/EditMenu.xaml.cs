using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Admin.UserOperation;
using QrSiparisPanel.Pages.Shared;

namespace QrSiparisPanel.Pages.Manager.MenuOperation.Edit
{
    public partial class EditMenu : BaseContentPage
    {
        public EditMenu(MenuEntity menu)
        {
            InitializeComponent();
            SetPageContent(new EditMenuContent(menu));
        }
    }
}

