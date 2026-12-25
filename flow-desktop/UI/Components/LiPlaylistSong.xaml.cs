using System;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace flow_desktop.UI.Components;

public sealed partial class LiPlaylistSong : UserControl
{
    public static readonly DependencyProperty SongTitleProperty =
        DependencyProperty.Register(
            nameof(SongTitle),
            typeof(string),
            typeof(LiPlaylistSong),
            new PropertyMetadata(string.Empty)
        );

    public string SongTitle
    {
        get => (string)GetValue(SongTitleProperty);
        set => SetValue(SongTitleProperty, value);
    }

    public static readonly DependencyProperty ArtistStrProperty =
        DependencyProperty.Register(
            nameof(ArtistStr),
            typeof(string),
            typeof(LiPlaylistSong),
            new PropertyMetadata(string.Empty)
        );

    public string ArtistStr
    {
        get => (string)GetValue(ArtistStrProperty);
        set => SetValue(ArtistStrProperty, value);
    }

    public event EventHandler? OnPlayNext;
    public event EventHandler? OnInclude;

    private void PlayNext(object sender, RoutedEventArgs e)
    {
        OnPlayNext?.Invoke(this, EventArgs.Empty);
    }

    private DispatcherTimer? _revertIconTimer;

    private void ShowQueuedText()
    {
        IncludeIcon.Visibility = Visibility.Collapsed;
        QueuedText.Visibility = Visibility.Visible;

        _revertIconTimer?.Stop();
        _revertIconTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _revertIconTimer.Tick += (s, args) =>
        {
            _revertIconTimer.Stop();
            QueuedText.Visibility = Visibility.Collapsed;
            IncludeIcon.Visibility = Visibility.Visible;
        };
        _revertIconTimer.Start();
    }

    private void Include(object sender, RoutedEventArgs e)
    {
        OnInclude?.Invoke(this, EventArgs.Empty);
        ShowQueuedText();
    }


    public LiPlaylistSong()
    {
        InitializeComponent();

        PointerEntered += (s, e) =>
        {
            ProtectedCursor = InputSystemCursor.Create(
                InputSystemCursorShape.Hand
            );
        };

        PointerExited += (s, e) =>
        {
            ProtectedCursor = InputSystemCursor.Create(
                InputSystemCursorShape.Arrow
            );
        };
    }
}