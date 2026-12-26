using MudBlazor;

namespace Fatora;

/// <summary>
/// The admin panel's MudBlazor theme, in the colours of the public site (see the tokens at the top of
/// site.css). admin.css adds the rest of the look; fonts are set there too.
/// </summary>
public static class ThemeProvider
{
    public static MudTheme GetFatoraTheme()
    {
        var theme = new MudTheme();

        // Light palette
        theme.PaletteLight.Primary = "#14418b";
        theme.PaletteLight.PrimaryContrastText = "#ffffff";
        theme.PaletteLight.Secondary = "#2f6bd0";
        theme.PaletteLight.Tertiary = "#12b89a";
        theme.PaletteLight.Success = "#12b89a";
        theme.PaletteLight.Info = "#2f9bff";
        theme.PaletteLight.Warning = "#f59f00";
        theme.PaletteLight.Error = "#f0568b";
        theme.PaletteLight.Background = "#f8fafe";
        theme.PaletteLight.Surface = "#ffffff";
        theme.PaletteLight.BackgroundGray = "#ecf2fb";
        theme.PaletteLight.AppbarBackground = "rgba(255,255,255,0.78)";
        theme.PaletteLight.AppbarText = "#0a1c3d";
        theme.PaletteLight.DrawerBackground = "#ffffff";
        theme.PaletteLight.DrawerText = "#3f4f6e";
        theme.PaletteLight.DrawerIcon = "#66769a";
        theme.PaletteLight.TextPrimary = "#0a1c3d";
        theme.PaletteLight.TextSecondary = "#3f4f6e";
        theme.PaletteLight.TextDisabled = "rgba(10,28,61,0.38)";
        theme.PaletteLight.ActionDefault = "#66769a";
        theme.PaletteLight.LinesDefault = "rgba(10,28,61,0.11)";
        theme.PaletteLight.LinesInputs = "rgba(10,28,61,0.22)";
        theme.PaletteLight.TableLines = "rgba(10,28,61,0.08)";
        theme.PaletteLight.TableStriped = "rgba(20,65,139,0.03)";
        theme.PaletteLight.TableHover = "rgba(20,65,139,0.06)";
        theme.PaletteLight.Divider = "rgba(10,28,61,0.11)";
        theme.PaletteLight.DividerLight = "rgba(10,28,61,0.06)";

        // Dark palette
        theme.PaletteDark.Primary = "#3f7be0";
        theme.PaletteDark.PrimaryContrastText = "#ffffff";
        theme.PaletteDark.Secondary = "#7fa9f5";
        theme.PaletteDark.Tertiary = "#2dd4b4";
        theme.PaletteDark.Success = "#2dd4b4";
        theme.PaletteDark.Info = "#5eb2ff";
        theme.PaletteDark.Warning = "#fbbf24";
        theme.PaletteDark.Error = "#ff7aa8";
        theme.PaletteDark.Background = "#060f22";
        theme.PaletteDark.Surface = "#0f1e3d";
        theme.PaletteDark.BackgroundGray = "#0a162e";
        theme.PaletteDark.AppbarBackground = "rgba(6,15,34,0.72)";
        theme.PaletteDark.AppbarText = "#eff5ff";
        theme.PaletteDark.DrawerBackground = "#0a162e";
        theme.PaletteDark.DrawerText = "#b6c5e2";
        theme.PaletteDark.DrawerIcon = "#8296bd";
        theme.PaletteDark.TextPrimary = "#eff5ff";
        theme.PaletteDark.TextSecondary = "#b6c5e2";
        theme.PaletteDark.TextDisabled = "rgba(239,245,255,0.34)";
        theme.PaletteDark.ActionDefault = "#8296bd";
        theme.PaletteDark.LinesDefault = "rgba(255,255,255,0.11)";
        theme.PaletteDark.LinesInputs = "rgba(255,255,255,0.24)";
        theme.PaletteDark.TableLines = "rgba(255,255,255,0.08)";
        theme.PaletteDark.TableStriped = "rgba(63,123,224,0.05)";
        theme.PaletteDark.TableHover = "rgba(63,123,224,0.1)";
        theme.PaletteDark.Divider = "rgba(255,255,255,0.11)";
        theme.PaletteDark.DividerLight = "rgba(255,255,255,0.06)";

        theme.LayoutProperties.DefaultBorderRadius = "14px";
        theme.LayoutProperties.DrawerWidthLeft = "272px";
        theme.LayoutProperties.DrawerWidthRight = "272px";
        theme.LayoutProperties.AppbarHeight = "68px";

        return theme;
    }
}
