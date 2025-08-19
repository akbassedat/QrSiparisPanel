
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Shared;

namespace QrSiparisPanel.Pages.Manager.CategoryOperation.Edit
{
    public partial class EditCategory : BaseContentPage
    {

        public EditCategory(CategoryEntity category)
        {
            InitializeComponent();
            // Sayfa içeriðini base alanýna yerleþtir
            SetPageContent(new EditCategoryContent(category));
        }


    }
}
