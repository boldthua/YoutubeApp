using PropertyChanged;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Navigation;
using YoutubeAPI.Models;
using YoutubeApp.Models;
using YoutubeApp.Presenters;
using YoutubeApp.Utilities;
using static YoutubeApp.Contracts.PlayListContract;

namespace YoutubeApp.Components.PlayListControl
{
    [AddINotifyPropertyChangedInterface]
    public class PlayListContext : YoutubeApp.Contracts.PlayListContract.IPlayListView
    {
        IPlayListPresenter presenter;
        public ICommand AddVideoCommand { get; set; }
        public ICommand RemoveVideoCommand { get; set; }
        public ICommand AddNewPlayListCommand { get; set; }
        public string VideoId { get; set; }
        public ObservableCollection<PlayListSelectItem> PlayLists { get; set; }
        public PlayListContext()
        {
            presenter = new PlayListPresenter(this);
            PlayLists = new ObservableCollection<PlayListSelectItem>(
                User.PlayList.Select(item =>
                    new PlayListSelectItem(
                        item,
                        item.videos?.Any(video => video.videoId == VideoId) == true
                    )
                )
            );
            AddVideoCommand = new RelayCommand<string>(async (playListId) =>
            {
                if (playListId != null)
                {
                    await presenter.AddVideoInPlayList(playListId, VideoId);
                }
            });
        }

        public void RefreshVideoStatus()
        {
            foreach (var entry in PlayLists)
            {
                entry.IsVideoInPlayList =
                    entry.PlayListItem.videos?.Any(
                        video => video.videoId == VideoId
                    ) == true;
            }
        }

        public void AddPlayListResponse()
        {
            RefreshVideoStatus();
        }
    }

    [AddINotifyPropertyChangedInterface]
    public class PlayListSelectItem
    {
        public MyPlayLists PlayListItem { get; set; }
        public bool IsVideoInPlayList { get; set; }

        public PlayListSelectItem(
            MyPlayLists item,
            bool isVideoInPlayList = false)
        {
            PlayListItem = item;
            IsVideoInPlayList = isVideoInPlayList;
        }
    }
}
