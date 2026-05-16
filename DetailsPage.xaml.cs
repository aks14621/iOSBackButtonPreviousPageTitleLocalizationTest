namespace iOSBackButtonPreviousPageTitleLocalizationTest
{
    public partial class DetailsPage : ContentPage
    {
        public DetailsPage()
        {
            InitializeComponent();
            BindingContext = LocalizationService.Instance;
        }

        private void OnCycleLanguageClicked(object? sender, EventArgs e)
        {
            LocalizationService.Instance.CycleLanguage();
        }
    }
}
