using QrSiparisApp.API.Models;
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Admin.CompanyOperation;
using QrSiparisPanel.Pages.Shared;

namespace QrSiparisPanel.Pages.Manager.TableOperation.Edit
{
    public partial class EditTable : BaseContentPage
    {

        public EditTable(TableEntity table)
        {
            InitializeComponent();
            // Sayfa içeriðini base alanýna yerleþtir
            SetPageContent(new EditTableContent(table));
        }


    }
}
