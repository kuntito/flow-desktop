using System;
using flow_desktop.Models;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using flow_desktop.ViewModels;
using Microsoft.UI.Xaml;

namespace flow_desktop.UI.Screens;

public sealed partial class ViewPlaylistScreen : Page
{
    public ViewPlaylistScreen()
    {
        InitializeComponent();
    }

    public FlowViewModel? ViewModel { get; set; }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        ViewModel = (FlowViewModel)e.Parameter;

        TopBar.NavBack = () =>
        {
            Frame.GoBack();
        };
    }
    
    private void OnPlayNext(object? sender, EventArgs e)
    {
        var songElement = (FrameworkElement)sender!;
        var song = (SongSearchItem)songElement.DataContext;

        ViewModel?.PlaySongNext(song);
    }

    private void OnInclude(object? sender, EventArgs e)
    {
        var songElement = (FrameworkElement)sender!;
        var song = (SongSearchItem)songElement.DataContext;

        ViewModel?.IncludeSong(song);
    }
}