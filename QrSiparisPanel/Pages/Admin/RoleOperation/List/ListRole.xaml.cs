using CommunityToolkit.Maui.Views;
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Admin.UserOperation;
using QrSiparisPanel.Pages.Shared;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;

namespace QrSiparisPanel.Pages.Admin.RoleOperation.List;

public partial class ListRole : BaseContentPage
{


    public ListRole()
    {
        InitializeComponent();
        // Sayfa içeriðini base alanýna yerleþtir
        SetPageContent(new ListRoleContent());

    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        SetPageContent(new ListRoleContent());
        // ContentView içindeki LoadRoles metodunu çaðýr
        if (Content is ListRoleContent content)
        {
            content.RefreshRoles();
        }
    }


}