using QrSiparisPanel.Services;
using Microsoft.Maui.Controls;
using QrSiparisApp.SharedModels.Entities;
using QrSiparisPanel.Pages.Admin;
using QrSiparisPanel.Pages.Shared.EditProfile;

namespace QrSiparisPanel.Pages.Shared;

public partial class BaseContentPage : ContentPage
{
    public BaseContentPage()
    {
        InitializeComponent();
        NavigationPage.SetHasBackButton(this, false);
        LoadUserInfo();
    }

    private void LoadUserInfo()
    {
        var session = UserSession.Instance;
        NameLabel.Text = session.Name+" "+session.SurName;

        if (!string.IsNullOrEmpty(session.ProfilImg))
            ProfileImage.Source = ImageSource.FromUri(new Uri(session.ProfilImg));
        else
            ProfileImage.Source = "default_profile.png"; // Varsayýlan resim
    }

    // Profil resmi týklandýðýnda ActionSheet göster
    private async void ProfileImage_Tapped(object sender, EventArgs e)
    {
        string action = await DisplayActionSheet("Profil Menüsü", "Ýptal", null, "Profilim", "Çýkýþ Yap");

        switch (action)
        {
            case "Profilim":
                await OnSecurityMenuClicked(sender, e);
                break;
            case "Çýkýþ Yap":
                await OnLogoutMenuClicked(sender, e);
                break;
        }
    }

    // Menü Eventleri
    private async Task OnSecurityMenuClicked(object sender, EventArgs e)
    {
        AuthenticationEntity authenticationEntity = new AuthenticationEntity();

        authenticationEntity.UserName = UserSession.Instance.UserName;
        authenticationEntity.Password = UserSession.Instance.Password;

        await Navigation.PushAsync(new EditProfile.EditProfile(authenticationEntity));

    }

    private async Task OnLogoutMenuClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Onay", "Çýkýþ yapmak istiyor musunuz?", "Evet", "Hayýr");
        if (confirm)
            await OnLogoutClicked(sender, e);
    }

    private async Task OnLogoutClicked(object sender, EventArgs e)
    {
        try
        {
            UserSession.Instance.Clear();

            if (Navigation == null)
                return;

            var firstPage = Navigation.NavigationStack.FirstOrDefault();

            if (firstPage == null)
            {
                await Navigation.PushAsync(new LoginPage());
                return;
            }

            if (firstPage is not LoginPage)
                Navigation.InsertPageBefore(new LoginPage(), firstPage);

            await Navigation.PopToRootAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", ex.Message, "Tamam");
        }
    }

    public void ShowLoading() => LoadingOverlay.IsVisible = true;

    public void HideLoading() => LoadingOverlay.IsVisible = false;

    public void SetPageContent(View content) => BaseContentArea.Content = content;

    public bool ValidateForm(View contentView)
    {
        bool isValid = true;

        var allEntries = FindVisualChildren<Entry>(contentView);
        var allEditors = FindVisualChildren<Editor>(contentView);
        var allPickers = FindVisualChildren<Picker>(contentView);

        foreach (var entry in allEntries)
        {
            entry.BackgroundColor = string.IsNullOrWhiteSpace(entry.Text) ? Colors.LightPink : Colors.Transparent;
            if (string.IsNullOrWhiteSpace(entry.Text)) isValid = false;
        }

        foreach (var editor in allEditors)
        {
            editor.BackgroundColor = string.IsNullOrWhiteSpace(editor.Text) ? Colors.LightPink : Colors.Transparent;
            if (string.IsNullOrWhiteSpace(editor.Text)) isValid = false;
        }

        foreach (var picker in allPickers)
        {
            picker.BackgroundColor = picker.SelectedIndex < 0 ? Colors.LightPink : Colors.Transparent;
            if (picker.SelectedIndex < 0) isValid = false;
        }

        return isValid;
    }

    private IEnumerable<T> FindVisualChildren<T>(Element element) where T : Element
    {
        if (element is T correctlyTyped)
            yield return correctlyTyped;

        if (element is IVisualTreeElement visualTree)
        {
            foreach (var childElement in visualTree.GetVisualChildren())
            {
                if (childElement is Element child)
                {
                    foreach (var childOfChild in FindVisualChildren<T>(child))
                        yield return childOfChild;
                }
            }
        }
    }
}
