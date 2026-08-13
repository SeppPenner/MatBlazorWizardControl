// --------------------------------------------------------------------------------------------------------------------
// <copyright file="App.razor.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   The code behind class for the <see cref="App" /> component.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MatBlazor.Demo.ClientApp;

/// <summary>
/// The code behind class for the <see cref="App" /> component.
/// </summary>
public class AppBase : ComponentBase
{
    /// <summary>
    /// Gets the theme that is handed to the MatThemeProvider and cascaded to the components below.
    /// </summary>
    protected MatTheme Theme { get; } = new MatTheme();
}
