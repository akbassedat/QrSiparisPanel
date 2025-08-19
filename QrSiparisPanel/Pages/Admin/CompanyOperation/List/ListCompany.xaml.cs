using QrSiparisApp.SharedModels.Entities;
using System.Collections.ObjectModel;
using System.Net.Http.Json;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using CommunityToolkit.Maui.Views;
using QrSiparisPanel.Pages.Shared;
using QrSiparisPanel.Pages.Admin.CompanyOperation;


namespace QrSiparisPanel.Pages.Admin;

public partial class ListCompany : BaseContentPage
{
    public ListCompany()
    {
        InitializeComponent();
        // Sayfa içeriðini base alanýna yerleþtir
        SetPageContent(new ListCompanyContent());

    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        SetPageContent(new ListCompanyContent());
        // ContentView içindeki LoadCompanies metodunu çaðýr
        if (Content is ListCompanyContent content)
        {
            content.RefreshCompanies();
        }
    }
}
