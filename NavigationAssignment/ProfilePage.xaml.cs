namespace NavigationAssignment;

// Catch the query parameters passed from the Signup Page
[QueryProperty(nameof(PassedUsername), "Username")]
[QueryProperty(nameof(PassedEmail), "Email")]
public partial class ProfilePage : ContentPage
{
    private string _passedUsername;
    public string PassedUsername
    {
        get => _passedUsername;
        set
        {
            _passedUsername = value;
            // Decode the URI component to handle special characters in emails/names safely
            UsernameLabel.Text = Uri.UnescapeDataString(value ?? string.Empty);
        }
    }

    private string _passedEmail;
    public string PassedEmail
    {
        get => _passedEmail;
        set
        {
            _passedEmail = value;
            EmailLabel.Text = Uri.UnescapeDataString(value ?? string.Empty);
        }
    }

    public ProfilePage()
    {
        InitializeComponent();
    }

    private async void OnSignOutClicked(object sender, EventArgs e)
    {
        // Navigate backwards to the Signup Page using relative routing
        await Shell.Current.GoToAsync("..");
    }
}