using CommunityToolkit.Maui.Views;
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Admin.UserOperation;
using QrSiparisPanel.Pages.Shared;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;

namespace QrSiparisPanel.Pages.Admin.Users;

public partial class ListUser : BaseContentPage
{


    public ListUser()
    {
        InitializeComponent();
        // Sayfa içeriðini base alanýna yerleþtir
        SetPageContent(new ListUserContent());

    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        SetPageContent(new ListUserContent());
        // ContentView içindeki LoadCompanies metodunu çaðýr
        if (Content is ListUserContent content)
        {
            content.RefreshUsers();
        }
    }


}