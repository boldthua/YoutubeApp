using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YoutubeAPI;
using YoutubeAPI.Models;
using YoutubeAPI.Videos;
using YoutubeApp.Models;
using static YoutubeApp.Contracts.VideoDetailContract;
using static YoutubeApp.Contracts.VideoSearchContract;

namespace YoutubeApp.Presenters
{
    internal class VideoDetailPresenter : IVideoDetailPresenter
    {
        IVideoDetailView view;
        YoutubeContext context = new YoutubeContext();

        public VideoDetailPresenter(IVideoDetailView view)
        {
            this.view = view;
        }

        public Task GetChannelInfo(string channelIds)
        {
            throw new NotImplementedException();
        }

        public Task GetPlayListInfo(string playListIds)
        {
            throw new NotImplementedException();
        }

        public async Task GetVideoInfo(string videoId)
        {
            var results = await context.video.GetVideoDescription(videoId);
            var videoItem = results.items[0];

            string channelId = videoItem.snippet.channelId;

            ChannelsModel channels =
                await context.channels.GetChannelInfoByChannelIDAsync(channelId);
            var channel = channels.items[0];

            YouTubeVideoViewModel videoViewModel = new YouTubeVideoViewModel
            {
                VideoId = videoItem.id,
                Title = videoItem.snippet.title,
                Description = videoItem.snippet.description,
                Duration = videoItem.contentDetails.duration,
                ViewCount = videoItem.statistics.viewCount,
                LikeCount = videoItem.statistics.likeCount,
                PublishedAt = videoItem.snippet.publishedAt,
                VideoThumbnailUrl = videoItem.snippet.thumbnails.high.url,
                ChannelTitle = videoItem.snippet.channelTitle,
                ChannelID = videoItem.snippet.channelId,
                ChannelThumbnailUrl = channel.snippet.thumbnails.medium.url,
                SubscriberCountText = channel?.statistics?.subscriberCount ?? "0"
            };

            string status = await context.video.GetVideoRating(videoId);

            view.VideoInfoResponse(videoViewModel, status);
        }

        public async Task HateVideo(string videoId)
        {
            await context.video.VideoRatingAsync(videoId, "dislike");

            await GetVideoInfo(videoId);
        }

        public async Task LikeVideo(string videoId)
        {
            await context.video.VideoRatingAsync(videoId, "like");


            string status = await context.video.GetVideoRating(videoId);

            view.VideoRatingResponse(status);
        }

        public async Task CancelVideoRating(string videoId)
        {
            await context.video.VideoRatingAsync(videoId, "none");

            await GetVideoInfo(videoId);
        }
    }
}
