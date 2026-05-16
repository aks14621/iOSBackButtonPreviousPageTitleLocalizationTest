namespace iOSBackButtonPreviousPageTitleLocalizationTest
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = LocalizationService.Instance;
        }

        private async void OnOpenDetailsClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(DetailsPage));
        }
    }
}
