

using CommunityToolkit.Maui.Views;
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Admin.UserOperation;
using QrSiparisPanel.Pages.Manager.TableOperation.List;
using QrSiparisPanel.Pages.Shared;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;

namespace QrSiparisPanel.Pages.Manager.CategoryOperation.List;

public partial class ListCategory : BaseContentPage
{


    public ListCategory()
    {
        InitializeComponent();
        // Sayfa içeriðini base alanýna yerleþtir
        SetPageContent(new ListCategoryContent());

    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        SetPageContent(new ListCategoryContent());
        // ContentView içindeki LoadRoles metodunu çaðýr
        if (Content is ListCategoryContent content)
        {
            content.RefreshCategories();
        }
    }


}