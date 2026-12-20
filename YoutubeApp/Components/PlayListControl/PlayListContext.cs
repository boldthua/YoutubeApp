using PropertyChanged;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Navigation;
using YoutubeAPI.Models;
using YoutubeAPI.Videos;
using YoutubeApp.Models;
using YoutubeApp.Presenters;
using YoutubeApp.Utilities;
using Microsoft.VisualBasic;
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
        public string PlaylistName { get; set; }
        public bool IsPublic { get; set; } = true;
        private string videoId;
        public string VideoId
        {
            get => videoId;
            set
            {
                videoId = value;
                RefreshVideoStatus();
            }
        }
        public ObservableCollection<PlayListSelectItem> PlayLists { get; set; }
            = new ObservableCollection<PlayListSelectItem>();


        public PlayListContext()
        {
            presenter = new PlayListPresenter(this);

            AddVideoCommand = new RelayCommand<string>(async (playListId) =>
            {
                if (!string.IsNullOrEmpty(playListId) && !string.IsNullOrEmpty(VideoId))
                {
                    await presenter.AddVideoInPlayList(playListId, VideoId);
                }
            });

            RemoveVideoCommand = new RelayCommand(async () =>
            {
                string removeVideoId = PlayLists.FirstOrDefault(p => p.IsVideoInPlayList)?.PlayListItem?.videos?.FirstOrDefault(v => v.videoId == VideoId)?.playlistItemId;
                if (!string.IsNullOrEmpty(removeVideoId))
                {
                    await presenter.RemoveVideoFromPlayList(removeVideoId);
                }
            });

            AddNewPlayListCommand = new RelayCommand(async () =>
            {
                if (!string.IsNullOrWhiteSpace(PlaylistName))
                {
                    await presenter.AddNewPlayList(PlaylistName.Trim(), IsPublic);
                }
            });
            ViewModel.UserChanged += OnUserChanged;

            // 如果 User 已經存在，直接載入
            if (ViewModel.User != null)
            {
                RefreshPlayLists();
            }
        }

        public void RefreshPlayLists()
        {
            PlayLists.Clear();

            if (ViewModel.User?.PlayList == null)
                return;

            foreach (var item in ViewModel.User.PlayList)
            {
                PlayLists.Add(new PlayListSelectItem(
                    item,
                    item.videos?.Any(video => video.videoId == VideoId) == true
                ));
            }
        }

        public void RefreshVideoStatus()
        {
            foreach (var entry in PlayLists)
            {
                entry.IsVideoInPlayList =
                    entry.PlayListItem.videos?.Any(video => video.videoId == VideoId) == true;
            }
        }

        public void RefreshMyAccountResponse(ChannelsModel.Item myAccount, List<MyPlayLists> lists)
        {
            ViewModel.UpdateUser(new User(myAccount, lists));
        }

        private void OnUserChanged(User user)
        {
            RefreshPlayLists();
        }

        public void AddPlayListResponse()
        {
            //MessageBox.Show("已成功加入播放清單！");
        }

        public void RemovePlayListResponse()
        {
            //MessageBox.Show("已成功移除影片！");
        }

        public void AddNewPlayListResponse(string newPlayListName)
        {
            MessageBox.Show($"已成功新增播放清單 「{newPlayListName}」。");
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
