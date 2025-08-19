using CommunityToolkit.Maui.Views;
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Admin.UserOperation;
using QrSiparisPanel.Pages.Manager;
using QrSiparisPanel.Pages.Manager.TableOperation.List;
using QrSiparisPanel.Pages.Shared;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;

namespace QrSiparisPanel.Pages;

public partial class ManagementPage : BaseContentPage
{


    public ManagementPage()
    {
        InitializeComponent();
        // Sayfa içeriðini base alanýna yerleþtir
        SetPageContent(new ManagementPageContent());

    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        SetPageContent(new ManagementPageContent());
        // ContentView içindeki LoadRoles metodunu çaðýr
        //if (Content is ManagementPageContent content)
        //{
        //    content.RefreshCategories();
        //}
    }


}
