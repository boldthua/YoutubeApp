using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoutubeApp.Contracts
{
    internal class VideoDetailContract
    {
        public interface IVideoDetailView
        {
            void VideoInfoResponse();

        }

        public interface IVideoDetailPresenter
        {
            Task GetVideoInfo(string videoId);
            Task GetChannelInfo(string channelIds);
            Task GetPlayListInfo(string playListIds);

        }
    }
}
