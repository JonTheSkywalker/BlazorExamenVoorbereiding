using MudBlazor;

namespace BlazorExamenVoorbereiding.Components.Layout
{
    /// <summary>
    /// Central MudBlazor theme: the default MudBlazor colors (light + dark).
    /// </summary>
    public static class AppTheme
    {
        public static readonly MudTheme Theme = new()
        {
            LayoutProperties = new LayoutProperties
            {
                DrawerWidthLeft = "250px",
            },
        };
    }
}
