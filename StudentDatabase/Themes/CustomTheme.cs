using MudBlazor;

namespace StudentDatabase.Themes
{
    public static class CustomTheme
    {
        public static MudTheme MyTheme = new MudTheme()
        {

            //PaletteLight = new PaletteLight()
            //{
            //    Primary = "#020C15",         // Very dark blue
            //    Secondary = "#04242B",       // Deep blue green
            //    Tertiary = "#426D6F",        // Slate teal
            //    Info = "#a2bdb5",            // Sea green
            //    Background = "#a2bdb5",      // Soft gray background
            //    Surface = "#FFFFFF",         // White cards, forms
            //    Success = "#7fa1ad",
            //    AppbarBackground = "#020C15",
            //    AppbarText = "#FFFFFF",
            //    DrawerBackground = "#020C15",
            //    DrawerText = "#FFFFFF",
            //    TextPrimary = "#020C15",
            //    TextSecondary = "#426D6F",
            //    ActionDefault = "#04242B",
            //    ActionDisabled = "#AAB0B3",
            //    ActionDisabledBackground = "#E5E5E5"
            //}
            PaletteLight = new PaletteLight()
            {
                Primary = "#002C3E",              // Deepest navy blue from card shadows
                Secondary = "#0A1931",            // Dark blue from card main body
                Tertiary = "#B3CFE5",             // Medium dark blue from card surface
                Info = "#B0E0E6",                 // Medium blue from card highlights
                Background = "#B3CFE5",           // Ultra light blue-white background
                Surface = "#F6FAFD",              // Pure white for cards, forms
                Success = "#5a7f9a",             // Strong blue accent
                AppbarBackground = "#0f1e2b",     // Deepest navy for appbar
                AppbarText = "#ffffff",           // White text on dark appbar
                DrawerBackground = "#0f1e2b",     // Deepest navy for drawer
                DrawerText = "#ffffff",           // White text on dark drawer
                TextPrimary = "#0f1e2b",         // Main deep blue text
                TextSecondary = "#2d4b5e",        // Secondary blue text
                ActionDefault = "#1c3544",        // Default action dark blue
                ActionDisabled = "#9bb5cc",       // Light blue disabled state
                ActionDisabledBackground = "#e8f0f7" // Very light blue disabled background
            }



        };
    }
}
