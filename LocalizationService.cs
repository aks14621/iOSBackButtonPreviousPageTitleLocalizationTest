using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace iOSBackButtonPreviousPageTitleLocalizationTest
{
    public sealed class LocalizationService : INotifyPropertyChanged
    {
        private static readonly CultureInfo English = new("en-US");
        private static readonly CultureInfo Spanish = new("es-ES");
        private static readonly CultureInfo French = new("fr-FR");

        private readonly CultureInfo[] cultures = [English, Spanish, French];
        private int currentCultureIndex;

        public static LocalizationService Instance { get; } = new();

        public event PropertyChangedEventHandler? PropertyChanged;

        public string HomeTitle => GetValue("Home", "Inicio", "Accueil");
        public string DetailsTitle => GetValue("Details", "Detalles", "Détails");
        public string AppDescription => GetValue(
            "Shell iOS back-button title localization demo",
            "Demostración de localización del título del botón Atrás de Shell en iOS",
            "Démonstration de localisation du titre du bouton Retour de Shell sur iOS");
        public string CurrentLanguageText => GetValue(
            $"Current language: {CurrentCulture.Name}",
            $"Idioma actual: {CurrentCulture.Name}",
            $"Langue actuelle : {CurrentCulture.Name}");
        public string OpenDetailsText => GetValue("Open details", "Abrir detalles", "Ouvrir les détails");
        public string ReproHint => GetValue(
            "On iOS, switch language on the details page and then long-press Back.",
            "En iOS, cambia el idioma en la página de detalles y mantén pulsado Atrás.",
            "Sur iOS, changez la langue sur la page de détails puis appuyez longuement sur Retour.");
        public string DetailsDescription => GetValue(
            "Switch language here without navigating back first.",
            "Cambia el idioma aquí sin volver primero.",
            "Changez la langue ici sans revenir d’abord.");
        public string CycleLanguageText => GetValue("Switch language", "Cambiar idioma", "Changer de langue");

        public CultureInfo CurrentCulture => cultures[currentCultureIndex];

        public void CycleLanguage()
        {
            currentCultureIndex = (currentCultureIndex + 1) % cultures.Length;
            ApplyCulture();
        }

        private void ApplyCulture()
        {
            var culture = CurrentCulture;
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;
            NotifyAllProperties();
        }

        private string GetValue(string english, string spanish, string french)
        {
            return CurrentCulture.TwoLetterISOLanguageName switch
            {
                "es" => spanish,
                "fr" => french,
                _ => english
            };
        }

        private void NotifyAllProperties()
        {
            OnPropertyChanged(string.Empty);
            OnPropertyChanged(nameof(HomeTitle));
            OnPropertyChanged(nameof(DetailsTitle));
            OnPropertyChanged(nameof(AppDescription));
            OnPropertyChanged(nameof(CurrentLanguageText));
            OnPropertyChanged(nameof(OpenDetailsText));
            OnPropertyChanged(nameof(ReproHint));
            OnPropertyChanged(nameof(DetailsDescription));
            OnPropertyChanged(nameof(CycleLanguageText));
        }

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
