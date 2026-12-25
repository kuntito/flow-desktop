using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace flow_desktop.UI.Components;

public sealed partial class PrevPlayPauseNextButtons : UserControl
{

    public PrevPlayPauseNextButtons()
    {
        InitializeComponent();
    }

    public static readonly DependencyProperty IsPlayingProperty =
        DependencyProperty.Register(
            nameof(IsPlaying),
            typeof(bool),
            typeof(PrevPlayPauseNextButtons),
            new PropertyMetadata(false)
        );

    public bool IsPlaying
    {
        get => (bool)GetValue(IsPlayingProperty);
        set => SetValue(IsPlayingProperty, value);
    }
    public static readonly DependencyProperty HasPreviousSongProperty =
        DependencyProperty.Register(
            nameof(HasPreviousSong),
            typeof(bool),
            typeof(PrevPlayPauseNextButtons),
            new PropertyMetadata(false)
        );

    public bool HasPreviousSong
    {
        get => (bool)GetValue(HasPreviousSongProperty);
        set => SetValue(HasPreviousSongProperty, value);
    }

    public event EventHandler? OnPrev;
    public event EventHandler? OnPlayLoadedSong;
    public event EventHandler? OnPause;
    public event EventHandler? OnNext;
    
    private void HandlePrev(object sender, EventArgs e)
    {
        OnPrev?.Invoke(this, EventArgs.Empty);
    }

    private void HandlePlayLoadedSong(object sender, EventArgs e)
    {
        OnPlayLoadedSong?.Invoke(this, EventArgs.Empty);
    }

    private void HandlePause(object sender, EventArgs e)
    {
        OnPause?.Invoke(this, EventArgs.Empty);
    }
    
    private void HandleNext(object sender, EventArgs e)
    {
        OnNext?.Invoke(this, EventArgs.Empty);
    }
}
