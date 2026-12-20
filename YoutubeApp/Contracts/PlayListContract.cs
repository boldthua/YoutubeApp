using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using YoutubeAPI.Models;

namespace YoutubeApp.Contracts
{
    internal class PlayListContract
    {
        public interface IPlayListView
        {
            void RefreshMyAccountResponse(ChannelsModel.Item myAccount, List<MyPlayLists> lists);

            void AddPlayListResponse();

            void RemovePlayListResponse();

            void AddNewPlayListResponse(string newPlayListName);
        }

        public interface IPlayListPresenter
        {
            Task AddVideoInPlayList(string playListId, string videoId);
            Task RemoveVideoFromPlayList(string palyListVideoId);
            Task AddNewPlayList(string playListName, bool isPublic);
            Task RefreshMyAccountInfo();

        }
    }
}
