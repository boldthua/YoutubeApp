using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YoutubeAPI;
using static YoutubeApp.Contracts.PlayListContract;

namespace YoutubeApp.Presenters
{
    internal class PlayListPresenter : Contracts.PlayListContract.IPlayListPresenter
    {
        IPlayListView view;
        YoutubeContext context = new YoutubeContext();
        public PlayListPresenter(IPlayListView view)
        {
            this.view = view;
        }
        public async Task AddVideoInPlayList(string playListId, string videoId)
        {
            var result = await context.playList.AddVideoAsync(playListId, videoId);

            // 重新取得最新播放清單資料
            await RefreshMyAccountInfo();
        }

        public async Task RemoveVideoFromPlayList(string playListVideoId)
        {
            //await context.playList.DeleteVideoAsync();
        }

        public async Task AddNewPlayList(string playListName)
        {

        }

        public async Task RefreshMyAccountInfo()
        {
            var result = await context.channels.GetMyChannelInfoAsync();

            var playLists =
                await context.playList.GetMyPlayListsWithVideosAsync();

            view.RefreshMyAccountResponse(result.items[0], playLists);
        }
    }
}
