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
    /// Gets or sets a value indicating whether the navigation drawer is opened or not.
    /// </summary>
    protected bool NavigationMenuOpened { get; set; } = true;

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
