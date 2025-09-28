namespace MONTE_Profile
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void GetStartedClicked(object? sender, EventArgs e)
        {
            SemanticScreenReader.Announce(GetStartedBtn.Text);
            Navigation.PushAsync(new Profile());
        }
    }
}
