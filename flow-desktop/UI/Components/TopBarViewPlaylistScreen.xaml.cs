using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;

namespace flow_desktop.UI.Components;

public sealed partial class TopBarViewPlaylistScreen : UserControl
{
    private static readonly DependencyProperty dependencyPropIsAuto =
        DependencyProperty.Register(
            nameof(IsAuto),
            typeof(bool),
            typeof(TopBarViewPlaylistScreen),
            new PropertyMetadata(false)
        );
    
    public bool IsAuto
    {
        get => (bool)GetValue(dependencyPropIsAuto);
        set => SetValue(dependencyPropIsAuto, value);
    }

    private ImageSource IconFor(bool isAuto)
    {
        var iconPath = isAuto
            ? "ms-appx:///Assets/ic_snowflake.png"
            : "ms-appx:///Assets/ic_wavy.png";

        return new BitmapImage(new Uri(iconPath));
    }
    
    private static readonly DependencyProperty dependencyPropNavBack =
        DependencyProperty.Register(
            nameof(NavBack),
            typeof(Action),
            typeof(TopBarViewPlaylistScreen),
            new PropertyMetadata(null)
        );

    public Action NavBack
    {
        get => (Action)GetValue(dependencyPropNavBack);
        set => SetValue(dependencyPropNavBack, value);
    }

    private void OnNavBackClick(object sender, RoutedEventArgs e)
    {
        NavBack?.Invoke();
    }

    private static readonly DependencyProperty dependencyPropPlaylistName =
        DependencyProperty.Register(
            nameof(PlaylistName),
            typeof(string),
            typeof(TopBarViewPlaylistScreen),
            new PropertyMetadata("")
        );

    public string PlaylistName
    {
        get => (string)GetValue(dependencyPropPlaylistName);
        set => SetValue(dependencyPropPlaylistName, value);
    }

    public TopBarViewPlaylistScreen()
    {
        InitializeComponent();
    }
}