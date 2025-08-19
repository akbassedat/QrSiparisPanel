using QrSiparisApp.API.Models;
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Admin.CompanyOperation;
using QrSiparisPanel.Pages.Shared;

namespace QrSiparisPanel.Pages.Admin.TitleOperation.Edit
{
    public partial class EditTitle : BaseContentPage
    {

        public EditTitle(TitleEntity title)
        {
            InitializeComponent();
            // Sayfa içeriðini base alanýna yerleþtir
            SetPageContent(new EditTitleContent(title));
        }


    }
}
