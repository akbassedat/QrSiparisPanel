using CommunityToolkit.Maui.Views;
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Admin.UserOperation;
using QrSiparisPanel.Pages.Shared;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;

namespace QrSiparisPanel.Pages.Admin.TitleOperation.List;

public partial class ListTitle : BaseContentPage
{


    public ListTitle()
    {
        InitializeComponent();
        // Sayfa içeriðini base alanýna yerleþtir
        SetPageContent(new ListTitleContent());

    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        SetPageContent(new ListTitleContent());
        // ContentView içindeki LoadRoles metodunu çaðýr
        if (Content is ListTitleContent content)
        {
            content.RefreshTitleies();
        }
    }


}