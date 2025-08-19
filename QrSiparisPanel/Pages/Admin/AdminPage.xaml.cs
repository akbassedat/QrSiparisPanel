using QrSiparisPanel.Pages.Admin;
using QrSiparisPanel.Pages.Admin.RoleOperation.List;
using QrSiparisPanel.Pages.Admin.TitleOperation.List;
using QrSiparisPanel.Pages.Admin.Users;
using QrSiparisPanel.Pages.Shared;

namespace QrSiparisPanel.Pages;

public partial class AdminPage : BaseContentPage
{
	public AdminPage()
	{
        InitializeComponent();
        // Sayfa içeriðini base alanýna yerleþtir
        SetPageContent(new AdminPageContent());
    }

  
}