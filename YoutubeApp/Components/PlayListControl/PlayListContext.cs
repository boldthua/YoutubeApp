using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Navigation;
using PropertyChanged;
using YoutubeApp.Models;

namespace YoutubeApp.Components.PlayListControl
{
    [AddINotifyPropertyChangedInterface]
    public class PlayListContext
    {
        public ICommand AddVideoCommand { get; set; }
        public ICommand RemoveVideoCommand { get; set; }
        public ICommand AddNewPlayListCommand { get; set; }
        public string VideoId { get; set; }
        public ObservableCollection<PlayListSelectItem> PlayLists { get; set; }
        public PlayListContext()
        {
            PlayLists = new ObservableCollection<PlayListSelectItem>(
                User.PlayList.items.Select(item => new PlayListSelectItem(item, CheckIfVideoExists(item, VideoId)))
            );
        }

        public void RefreshVideoStatus(string targetVideoId)
        {
            foreach (var entry in PlayLists)
            {
                // 這裡請依你實際存放播放清單內影片的資料結構調整比對條件
                entry.IsVideoInPlayList = CheckIfVideoExists(entry.PlayListItem, targetVideoId);
            }
        }

        private bool CheckIfVideoExists(YoutubeAPI.PlayListItemsList.Item playListItem, string videoId)
        {
            return playListItem.id == videoId ? true : false;
        }
    }

    [AddINotifyPropertyChangedInterface]
    public class PlayListSelectItem
    {
        public YoutubeAPI.PlayListItemsList.Item PlayListItem { get; set; }
        public bool IsVideoInPlayList { get; set; }

        public PlayListSelectItem(YoutubeAPI.PlayListItemsList.Item item, bool isVideoInPlayList = false)
        {
            PlayListItem = item;
            IsVideoInPlayList = isVideoInPlayList;
        }
    }
}
