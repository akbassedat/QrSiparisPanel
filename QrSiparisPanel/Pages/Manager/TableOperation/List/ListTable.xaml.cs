using CommunityToolkit.Maui.Views;
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Admin.UserOperation;
using QrSiparisPanel.Pages.Shared;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;

namespace QrSiparisPanel.Pages.Manager.TableOperation.List;

public partial class ListTable : BaseContentPage
{


    public ListTable()
    {
        InitializeComponent();
        // Sayfa içeriðini base alanýna yerleþtir
        SetPageContent(new ListTableContent());

    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        SetPageContent(new ListTableContent());
        // ContentView içindeki LoadRoles metodunu çaðýr
        if (Content is ListTableContent content)
        {
            content.RefreshTables();
        }
    }


}