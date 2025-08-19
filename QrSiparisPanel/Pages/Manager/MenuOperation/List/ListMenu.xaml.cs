using QrSiparisPanel.Pages.Shared;

namespace QrSiparisPanel.Pages.Manager.MenuOperation.List;

public partial class ListMenu : BaseContentPage
{


    public ListMenu()
    {
        InitializeComponent();
        // Sayfa içeriðini base alanýna yerleþtir
        SetPageContent(new ListMenuContent());

    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        SetPageContent(new ListMenuContent());
        // ContentView içindeki LoadRoles metodunu çaðýr
        if (Content is ListMenuContent content)
        {
            //content.RefreshMenues();
        }
    }


}