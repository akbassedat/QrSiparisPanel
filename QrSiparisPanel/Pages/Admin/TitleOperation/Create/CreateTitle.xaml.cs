using QrSiparisPanel.Pages.Admin.RoleOperation.Create;
using QrSiparisPanel.Pages.Shared;

namespace QrSiparisPanel.Pages.Admin.TitleOperation.Create;

public partial class CreateTitle : BaseContentPage
{
	public CreateTitle()
	{
		InitializeComponent();

        // Sayfa içeriðini base alanýna yerleþtir
        SetPageContent(new CreateTitleContent());
    }
}