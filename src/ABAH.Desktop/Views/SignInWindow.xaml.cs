using System.IO;
using System.Windows;
using ABAH.Desktop.Data;
using ABAH.Desktop.Models;
using Npgsql;

namespace ABAH.Desktop.Views;

public partial class SignInWindow : Window
{
    public SignInWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => Username.Focus();
    }

    private bool IsSignUp => SignUpTab.IsChecked == true;

    private void Mode_Checked(object sender, RoutedEventArgs e)
    {
        if (!IsLoaded && sender == SignInTab) return;
        var signUp = IsSignUp;
        RolePanel.Visibility = ConfirmPanel.Visibility = UsernameHint.Visibility = signUp ? Visibility.Visible : Visibility.Collapsed;
        FormTitle.Text = signUp ? "Create your account" : "Welcome back";
        FormSubtitle.Text = signUp ? "Your listings and pickups stay linked to this account." : "Sign in with your ABAH account.";
        SubmitButton.Content = signUp ? "Create account" : "Sign in";
        ErrorBox.Visibility = Visibility.Collapsed;
        (signUp ? (UIElement)DisplayName : Username).Focus();
    }

    private void Role_Checked(object sender, RoutedEventArgs e)
    {
        if (RoleHint is null) return;
        bool collector = CollectorRole.IsChecked == true;
        RoleHint.Text = collector
            ? "Find material, propose pickups, weigh and pay."
            : "Publish recyclable material and approve each pickup step.";
        NameLabel.Text = collector ? "Waste bank or collector name" : "Your name";
    }

    private async void Submit_Click(object sender, RoutedEventArgs e)
    {
        ErrorBox.Visibility = Visibility.Collapsed;
        IsEnabled = false;
        try
        {
            var accounts = new AccountService(Db.Source);
            var session = IsSignUp
                ? await accounts.SignUpAsync(Username.Text, DisplayName.Text,
                    CollectorRole.IsChecked == true ? AccountRole.Collector : AccountRole.Producer,
                    Password.Password, Confirm.Password)
                : await accounts.SignInAsync(Username.Text, Password.Password);
            Open(session);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or NpgsqlException or IOException)
        {
            ErrorText.Text = ex switch
            {
                PostgresException { SqlState: "42883" or "42P01" } =>
                    "Accounts are not set up in the database yet. Re-run database/supabase_setup.sql.",
                PostgresException { SqlState: "28P01" or "28000" } =>
                    "The database rejected ABAH's login. The release's database password may have changed.",
                NpgsqlException => "Can't reach the database. Check your internet connection and try again.",
                _ => ex.Message
            };
            ErrorBox.Visibility = Visibility.Visible;
        }
        finally
        {
            IsEnabled = true;
        }
    }

    private void Demo_Click(object sender, RoutedEventArgs e) => Open(Session.Demo());

    private void Open(Session session)
    {
        var main = new MainWindow(session);
        Application.Current.MainWindow = main;
        main.Show();
        Close();
    }
}
