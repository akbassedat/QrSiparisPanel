using CommunityToolkit.Maui.Views;
using QrSiparisApp.API.Models;
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Admin.UserOperation;
using QrSiparisPanel.Pages.Shared;
using System.Collections.ObjectModel;
using System.ComponentModel.Design;
using System.Net.Http.Json;
using System.Net.Mail;

namespace QrSiparisPanel.Pages.Admin.Users;

public partial class CreateUser : BaseContentPage
{
    public CreateUser()
    {
        InitializeComponent();

        // Sayfa içeriðini base alanýna yerleþtir
        SetPageContent(new CreateUserContent());
    }

}