namespace NavigationAssignment;

public partial class SignupPage : ContentPage
{
    public SignupPage()
    {
        InitializeComponent();
    }

    private async void OnSignUpClicked(object sender, EventArgs e)
    {
        string username = UsernameEntry.Text;
        string email = EmailEntry.Text;
        string password = PasswordEntry.Text;
        string confirmPassword = ConfirmPasswordEntry.Text;

        // Validation: Check for missing fields
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(confirmPassword))
        {
            ShowError("All fields are required.");
            return;
        }

        // Validation: Check if passwords match
        if (password != confirmPassword)
        {
            ShowError("Passwords do not match.");
            return;
        }

        // Clear errors if validation passes
        ErrorLabel.IsVisible = false;

        // Navigate and pass data via URI query parameters
        await Shell.Current.GoToAsync($"{nameof(ProfilePage)}?Username={username}&Email={email}");
    }

    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }
}