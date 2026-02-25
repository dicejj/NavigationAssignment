namespace NavigationAssignment
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Register the ProfilePage route for URI navigation
            Routing.RegisterRoute(nameof(ProfilePage), typeof(ProfilePage));
        }
    }
}