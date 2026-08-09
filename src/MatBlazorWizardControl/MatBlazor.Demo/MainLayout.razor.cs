// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MainLayout.razor.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   The code behind class for the <see cref="MainLayout" /> layout.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MatBlazor.Demo;

/// <summary>
/// The code behind class for the <see cref="MainLayout" /> layout.
/// </summary>
public class MainLayoutBase : LayoutComponentBase
{
    /// <summary>
    /// Gets the primary colours that can be picked in the theme menu.
    /// </summary>
    protected static IReadOnlyDictionary<string, string> ThemeColors { get; } = new Dictionary<string, string>
    {
        ["Indigo"] = "#3f51b5",
        ["Teal"] = "#009688",
        ["Deep orange"] = "#ff5722",
        ["Blue grey"] = "#607d8b"
    };

    /// <summary>
    /// Gets or sets the theme of the application, provided by the MatThemeProvider of the host.
    /// </summary>
    [CascadingParameter]
    protected MatTheme? Theme { get; set; }

    /// <summary>
    /// Gets or sets the button that opens the theme menu.
    /// </summary>
    [NotNull]
    protected BaseMatIconButton? ThemeButton { get; set; }

    /// <summary>
    /// Gets or sets the menu that holds the available theme colours.
    /// </summary>
    [NotNull]
    protected BaseMatMenu? ThemeMenu { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the navigation drawer is opened or not.
    /// </summary>
    protected bool NavigationMenuOpened { get; set; } = true;

    /// <summary>
    /// The method that is called when the theme button is clicked.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing any asynchronous operation.</returns>
    protected async Task OnThemeButtonClicked()
    {
        await this.ThemeMenu.OpenAsync(this.ThemeButton.Ref);
    }

    /// <summary>
    /// The method that is called when a colour is picked in the theme menu.
    /// </summary>
    /// <param name="color">The picked colour.</param>
    protected void OnThemeColorPicked(string color)
    {
        if (this.Theme is null)
        {
            return;
        }

        this.Theme.Primary = color;
        this.Theme.ThemeHasChanged();
    }

    /// <summary>
    /// The method that is called when the visibility of the navigation drawer changed.
    /// </summary>
    /// <param name="hidden">A value indicating whether the drawer is hidden or not.</param>
    protected void OnDrawerHiddenChanged(bool hidden)
    {
        if (!hidden)
        {
            this.NavigationMenuOpened = false;
        }
    }

    /// <summary>
    /// The method that is called when the menu button is clicked.
    /// </summary>
    protected void OnMenuButtonClicked()
    {
        this.NavigationMenuOpened = !this.NavigationMenuOpened;
        this.StateHasChanged();
    }
}
