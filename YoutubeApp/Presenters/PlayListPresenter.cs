using System;
using System.Collections.Generic;
using System.Diagnostics;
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
            Stopwatch sw = Stopwatch.StartNew();
            var result = await context.playList.AddVideoAsync(playListId, videoId);
            Debug.WriteLine($"新增影片 API：{sw.ElapsedMilliseconds} ms");
            // 重新取得最新播放清單資料
            await RefreshMyAccountInfo();
            Debug.WriteLine($"重新取得資料完成：{sw.ElapsedMilliseconds} ms");
            view.AddPlayListResponse();
        }

        public async Task RemoveVideoFromPlayList(string playListVideoId)
        {
            await context.playList.DeleteVideoAsync(playListVideoId);
            await RefreshMyAccountInfo();
            view.RemovePlayListResponse();
        }

        public async Task AddNewPlayList(string playListName, bool isPublic)
        {
            string status = isPublic ? "public" : "private";
            var result = await context.playList.AddPlayListAsync(playListName, status);
            var playLists =
                await context.playList.GetMyPlayListsWithVideosAsync();

            await RefreshMyAccountInfo();
            view.AddNewPlayListResponse(playListName);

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
