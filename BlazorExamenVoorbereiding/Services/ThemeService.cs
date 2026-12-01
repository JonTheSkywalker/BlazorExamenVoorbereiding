using Microsoft.JSInterop;

namespace BlazorExamenVoorbereiding.Services
{
    public class ThemeService(IJSRuntime js)
    {
        public const string CookieName = "dorb-theme";

        public bool IsDarkMode { get; private set; }

        public event Action? ThemeChanged;

        //the theme the user picked last time, only readable while the page is rendered on the server
        public static bool IsDarkModeCookie(HttpContext? httpContext)
            => httpContext?.Request.Cookies[CookieName] == "dark";

        //sets the starting theme without saving it again
        public void Initialize(bool isDarkMode)
        {
            if (IsDarkMode == isDarkMode)
                return;

            IsDarkMode = isDarkMode;
            ThemeChanged?.Invoke();
        }

        //switches between light and dark and remembers the choice in the browser
        public async Task ToggleAsync()
        {
            IsDarkMode = !IsDarkMode;
            ThemeChanged?.Invoke();

            await js.InvokeVoidAsync("dorbTheme.set", IsDarkMode ? "dark" : "light");
        }
    }
}
