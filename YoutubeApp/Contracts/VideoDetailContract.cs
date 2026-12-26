using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YoutubeApp.Models;

namespace YoutubeApp.Contracts
{
    internal class VideoDetailContract
    {
        public interface IVideoDetailView
        {
            void VideoInfoResponse(YouTubeVideoViewModel videoViewModel, string status);
            void VideoRatingResponse(string status);

        }

        public interface IVideoDetailPresenter
        {
            Task GetVideoInfo(string videoId);
            Task GetChannelInfo(string channelIds);
            Task GetPlayListInfo(string playListIds);
            Task LikeVideo(string videoId);
            Task HateVideo(string videoId);
            Task CancelVideoRating(string videoId);
        }
    }
}
