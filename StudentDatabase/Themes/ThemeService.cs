using MudBlazor;
using StudentDatabase.Themes;

namespace StudentDatabase.Services
{
    public class ThemeService
    {
        public MudTheme CurrentTheme { get; private set; }

        public bool IsDarkMode { get; private set; } 

        public event Action? ThemeHasChanged;

        public ThemeService()
        {
            // start in light‑mode
            CurrentTheme = CreateTheme(false);
        }

        public void ToggleTheme()
        {
            IsDarkMode = !IsDarkMode;
            CurrentTheme = CreateTheme(IsDarkMode);
            ThemeHasChanged?.Invoke();   
        }

       
        private MudTheme CreateTheme(bool darkMode)
        {
            var theme = new MudTheme();

            if (darkMode)
            {
                // use the dark colour set
                theme.PaletteDark = CustomTheme.MyTheme.PaletteDark;
            }
            else
            {
                // use the light colour set
                theme.PaletteLight = CustomTheme.MyTheme.PaletteLight;
            }

            return theme;
        }
    }
}
