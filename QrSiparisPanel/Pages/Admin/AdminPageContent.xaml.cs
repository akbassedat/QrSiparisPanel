using QrSiparisPanel.Pages.Admin.RoleOperation.List;
using QrSiparisPanel.Pages.Admin.TitleOperation.List;
using QrSiparisPanel.Pages.Admin.Users;

namespace QrSiparisPanel.Pages.Admin;

public partial class AdminPageContent : ContentView
{
	public AdminPageContent()
	{
		InitializeComponent();
	}

    private async void OnNewCompanyPageClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ListCompany());
    }

    private async void OnUsersPageClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ListUser());
    }
    private async void OnRolesPageClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ListRole());
    }
    private async void OnTitleiesPageClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ListTitle());
    }
}