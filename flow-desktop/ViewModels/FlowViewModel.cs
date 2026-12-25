using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using flow_desktop.Models;
using flow_desktop.Services;
using System.Runtime.CompilerServices;
using flow_desktop.Data;
using flow_desktop.Helpers;

namespace flow_desktop.ViewModels
{
    public class FlowViewModel: INotifyPropertyChanged
    {
        private SongSearchManager SongSearchManager { get; }
        
        private readonly SongPlayer _songPlayer;
        
        private readonly RepeatSongManager _repeatSongManager = new();
        public int RepeatCount => _repeatSongManager.RepeatCount;
        
        private readonly NextSongManager _nextSongManager;
        
        private readonly PlayNextQueueManager _playNextQueueManager = new();
        public bool HasNextSong => _playNextQueueManager.HasNextSong;
        public IReadOnlyList<PnqItem> PlayNextQueue => _playNextQueueManager.Queue;
        
        private readonly FlowApiDataSource _flowDS;
        private readonly FlowRepository _flowRepo;

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(
            [CallerMemberName] string? name = null
        )
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(name)
            );
        }


        private PlayerState _playerState = new();

        public Song? LoadedSong => _playerState.LoadedSong;
        public string SongTitle => _playerState.LoadedSong?.Title ?? "...";
        public string ArtistStr => _playerState.LoadedSong?.ArtistStr ?? "...";

        public bool IsPlaying => _playerState.IsPlaying;
        public float PlayProgress => _playerState.PlayProgress;

        private const string PlaceholderArtUrl = "https://sounds-xyz.s3.eu-north-1.amazonaws.com/albumArt/artworkUnknown.png";
        public string AlbumArtUrl => _playerState.LoadedSong?.AlbumArtUrl ?? PlaceholderArtUrl;

        public SongSearchState SongSearchState => SongSearchManager.SongSearchState;
        
        private List<PlaylistItem> _playlists = new();
        public List<PlaylistItem> Playlists => _playlists;
        
        private bool _isLoadingPlaylists = false;
        public bool IsLoadingPlaylists => _isLoadingPlaylists;
        
        // while loading, the list is about to change, so don't claim it's empty yet.
        public bool IsPlaylistsUnavailable => !_isLoadingPlaylists && _playlists.Count == 0;
        
        private static readonly TimeSpan PlaylistDuration = TimeSpan.FromMinutes(90);
        private ActivePlaylist? _activePlaylist = null;
        public bool IsPlaylistActive => _activePlaylist != null;
        public int? ActivePlaylistId => _activePlaylist?.PlaylistId;
        public string ActivePlaylistName => _activePlaylist?.PlaylistName ?? "";
        public bool IsActivePlaylistAuto => _activePlaylist?.IsAuto ?? false;
        
        private PlaylistItem? _playlistInView = null;
        public string PlaylistInViewName => _playlistInView?.Name ?? "";
        public bool IsPlaylistInViewAuto => _playlistInView?.IsAuto ?? false;
        
        private List<SongSearchItem> _playlistInViewSongs = new();
        public List<SongSearchItem> PlaylistInViewSongs => _playlistInViewSongs;
        
        // TODO verify you don't see a previous playlist's songs when you switch playlists quickly.
        private async Task LoadPlaylistInViewSongs(PlaylistItem playlist)
        {
            _playlistInViewSongs = new List<SongSearchItem>();
            OnPropertyChanged(nameof(PlaylistInViewSongs));

            _playlistInViewSongs = await _flowRepo.GetPlaylistSongs(playlist.SongIds);
            OnPropertyChanged(nameof(PlaylistInViewSongs));
        }

        public void ViewPlaylist(PlaylistItem playlist)
        {
            _playlistInView = playlist;
            OnPropertyChanged(nameof(PlaylistInViewName));
            OnPropertyChanged(nameof(IsPlaylistInViewAuto));
            
            _ = LoadPlaylistInViewSongs(playlist);
        }
        
        private Song? _previousSong = null;
        public bool HasPreviousSong => _previousSong != null;
        

        public Action<string> SearchForSong => async (query) =>
        {
            await SongSearchManager.SearchForSong(query);
        };
        
        public Action<SongSearchItem> PlaySearchedSong => async (song) =>
        {
            await HandleNextSongPlay(song.Id);
        };
        
        public Action<SongSearchItem> PlaySongNext => (song) =>
        {
            _playNextQueueManager.AddNext(song);
        };

        public Action<SongSearchItem> IncludeSong => (song) =>
        {
            _playNextQueueManager.Include(song);
        };
        
        public void ClearPlayNextQueue()
        {
            _playNextQueueManager.Clear();
        }
        
        public void RemoveFromPnq(string key)
        {
            _playNextQueueManager.Remove(key);
        }
        
        public void ToggleRepeat()
        {
            _repeatSongManager.ToggleRepeat();
            OnPropertyChanged(nameof(RepeatCount));
        }
        
        public void ResetRepeat()
        {
            _repeatSongManager.Reset();
            OnPropertyChanged(nameof(RepeatCount));
        }
        
        
        public FlowViewModel()
        {
            _flowDS = new FlowApiDataSource();
            _flowRepo = new FlowRepository(
                flowDS: _flowDS,
                localCatalogDao: new LocalCatalogDao(),
                catalogCache: new CatalogCache(
                    catalogCacheDao: new CatalogCacheDao()
                ),
                listenHistoryDao: new ListenHistoryDao()
            );
            
            _nextSongManager = new NextSongManager(
                fetchSpecificSong: _flowRepo.FetchSpecificSong,
                fetchPlaylistSong: _flowRepo.FetchPlaylistSong,
                fetchDefaultSong: _flowRepo.FetchDefaultSong,
                getActivePlaylistId: GetActivePlaylistId,
                hasQueuedSong: () => _playNextQueueManager.HasNextSong,
                popNextInQueue: _playNextQueueManager.GetNextSong,
                updateRecency: _flowRepo.UpdateRecency
            );
            
            SongSearchManager = new SongSearchManager(
                searchSong: _flowRepo.SearchSong
            );
            SongSearchManager.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(SongSearchManager.SongSearchState))
                {
                    OnPropertyChanged(nameof(SongSearchState));
                }
            };
            
 
            _songPlayer = new SongPlayer();
            
            _songPlayer.OnSongListened += (sender, songId) =>
            {
                _ = _flowRepo.LogListen(songId);
            };
            
            _playNextQueueManager.OnQueueChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(HasNextSong));
                OnPropertyChanged(nameof(PlayNextQueue));
            };
            
            _songPlayer.OnPlayerStateChanged += (sender, ps) =>
            {
                if (ps == null) return;
                
                _playerState = ps;
                OnPropertyChanged(nameof(LoadedSong));
                OnPropertyChanged(nameof(SongTitle));
                OnPropertyChanged(nameof(ArtistStr));
                OnPropertyChanged(nameof(AlbumArtUrl));

                OnPropertyChanged(nameof(IsPlaying));
                OnPropertyChanged(nameof(PlayProgress));
            };
            
            _songPlayer.OnPlaybackComplete += async (sender, e) =>
            {
                var shouldRepeatSong = _repeatSongManager.ConsumeRepeatIfActive();
                if (shouldRepeatSong)
                {
                    OnPropertyChanged(nameof(RepeatCount));
                    
                    Song? loadedSong = LoadedSong;
                    if (loadedSong != null)
                    {
                        // `HandleNextSongPlay`, resets repeats
                        //  hence, the direct call of `PlaySong`.
                        await PlaySong(loadedSong);
                    }
                }
                else
                {
                    await HandleNextSongPlay();
                }
                
            };
            
            // underscore keeps IDE quiet, behavior stays the same without it
            _ = LoadPlaylists();
            _ = _flowRepo.SyncLocalCatalog();
            _ = _flowRepo.SyncListenHistory();
        }
        

        private async Task PlaySong(Song song)
        {
            Song songToPlay = song.CachedFilePath == null
                ? await _flowRepo.EnrichWithFilepath(song)
                : song;

            _songPlayer.Play(songToPlay);
        }

        public void PlayLoadedSong()
        {
            _songPlayer.PlayLoadedSong();
        }

        public void PauseSong()
        {
            _songPlayer.Pause();
        }

        public void SeekTo(float progress)
        {
            _songPlayer.SeekTo(progress);
        }
        
        public async Task PlayNextSong()
        {
            await HandleNextSongPlay();
        }
        
        public async Task PlayPreviousSong()
        {
            Song? snapshotPreviousSong = _previousSong;
            if (snapshotPreviousSong == null) return;

            _previousSong = null;
            OnPropertyChanged(nameof(HasPreviousSong));

            await HandleNextSongPlay(
                prioritySongId: snapshotPreviousSong.Id,
                savePreviousSong: false
            );
        }
        
        private FlowPlaybackState _flowState = FlowPlaybackState.Idle;
        public FlowPlaybackState FlowState => _flowState;

        public event EventHandler<FlowPlaybackState>? OnFlowStateChanged;

        public async Task StartFlow()
        {
            await HandleNextSongPlay();
        }
        
        private void NotifyActivePlaylistChanged()
        {
            OnPropertyChanged(nameof(IsPlaylistActive));
            OnPropertyChanged(nameof(ActivePlaylistId));
            OnPropertyChanged(nameof(ActivePlaylistName));
            OnPropertyChanged(nameof(IsActivePlaylistAuto));
        }

        /// <summary>
        /// makes the playlist the source of the next songs,
        /// for the next `PlaylistDuration`.
        ///
        /// doesn't touch playback. the current song finishes,
        /// and the one after comes from the playlist.
        /// </summary>
        public void ActivatePlaylist(PlaylistItem playlist)
        {
            var endsAt = DateTime.Now + PlaylistDuration;

            _activePlaylist = new ActivePlaylist(
                PlaylistId: playlist.PlaylistId,
                PlaylistName: playlist.Name,
                IsAuto: playlist.IsAuto,
                EndsAt: endsAt
            );
            
            NotifyActivePlaylistChanged();
        }
        
        public async Task StartPlaylist(PlaylistItem playlist)
        {
            // so the current song goes quiet while the playlist song loads.
            PauseSong();

            ActivatePlaylist(playlist);

            await StartFlow();
        }
        
        /// <summary>
        /// turns the playlist off.
        /// the next song comes from the normal flow.
        /// </summary>
        public void EndPlaylist()
        {
            _activePlaylist = null;

            NotifyActivePlaylistChanged();
        }
        
        /// <summary>
        /// the active playlist's id, or null if none is running.
        ///
        /// a playlist past its end time is cleared here,
        /// so it also returns null.
        ///
        /// TODO the name says get, but it also clears an ended playlist.
        ///  fine while only `NextSongManager` calls it.
        ///  if anything else needs the active playlist, say the UI,
        ///  split it into a plain read and the clearing.
        /// </summary>
        private int? GetActivePlaylistId()
        {
            if (_activePlaylist == null) return null;

            var hasEnded = DateTime.Now >= _activePlaylist.EndsAt;
            if (hasEnded)
            {
                EndPlaylist();
                return null;
            }

            return _activePlaylist.PlaylistId;
        }
        

        private void UpdateFlowState(FlowPlaybackState newFlowState)
        {
            _flowState = newFlowState;
            OnFlowStateChanged?.Invoke(this, _flowState);
        }
        
        /// <summary>
        /// fetches every playlist the API has.
        /// </summary>
        public async Task LoadPlaylists()
        {
            _isLoadingPlaylists = true;
            OnPropertyChanged(nameof(IsLoadingPlaylists));
            OnPropertyChanged(nameof(IsPlaylistsUnavailable));

            try
            {
                var emptyPlaylists = new List<PlaylistItem>();

                // sync typically replaces api's playlist with the list you send it
                // but if you send an empty list, it returns every playlist it has.
                var response = await _flowDS.SafeSyncPlaylists(emptyPlaylists);

                var playlists = response?.Playlists ?? emptyPlaylists;
                
                // auto playlists first, then regular ones,
                // each group in the order the API sent them.
                var autoPlaylists = playlists.Where(playlist => playlist.IsAuto);
                var regularPlaylists = playlists.Where(playlist => !playlist.IsAuto);

                _playlists = autoPlaylists
                    .Concat(regularPlaylists)
                    .ToList();

            
                OnPropertyChanged(nameof(Playlists));

            }
            finally
            {
                _isLoadingPlaylists = false;
                OnPropertyChanged(nameof(IsLoadingPlaylists));
                OnPropertyChanged(nameof(IsPlaylistsUnavailable));
            }
        }

        private bool _isFetchingNextSong = false;
        /// <summary>
        /// this decides what song gets played next.
        /// it uses `NextSongManager` to decide what song.
        ///
        /// user can specify a song with `prioritySongId`.
        ///
        /// it remembers the previously loaded song by default.
        /// </summary>
        private async Task HandleNextSongPlay(
            int? prioritySongId = null,
            bool savePreviousSong = true
        )
        {
            if (_isFetchingNextSong) return;
            _isFetchingNextSong = true;

            try
            {
                _repeatSongManager.Reset();
                OnPropertyChanged(nameof(RepeatCount));

                var isStartingFlow = _flowState == FlowPlaybackState.Idle
                                     || _flowState == FlowPlaybackState.Error;
                if (isStartingFlow)
                {
                    UpdateFlowState(FlowPlaybackState.Loading);
                }

                PauseSong();

                Song? nextSong = await _nextSongManager.GetNextSong(prioritySongId);

                if (nextSong == null)
                {
                    UpdateFlowState(FlowPlaybackState.Error);
                    return;
                }
                
                if (savePreviousSong)
                {
                    _previousSong = LoadedSong;
                    OnPropertyChanged(nameof(HasPreviousSong));
                }

                await PlaySong(nextSong);

                var isAlreadyPlaying = _flowState == FlowPlaybackState.Playing;
                if (!isAlreadyPlaying)
                {
                    UpdateFlowState(FlowPlaybackState.Playing);
                }
            }
            finally
            {
                _isFetchingNextSong = false;
            }
        }
    }
}


public enum FlowPlaybackState
{
    Idle,
    Loading,
    Playing,
    Error
}