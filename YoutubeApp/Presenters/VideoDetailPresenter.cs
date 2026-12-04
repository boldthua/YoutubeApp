using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YoutubeAPI;
using YoutubeAPI.Models;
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

            string channelId = results.items[0].snippet.channelId;

            ChannelsModel channel =
                await context.channels.GetChannelInfoByChannelIDAsync(channelId);

            var channelDict = channel.items
                .ToDictionary(c => c.id, c => c)
                ?? new Dictionary<string, ChannelsModel.Item>();

            List<YouTubeVideoMapSource> mapSources = new List<YouTubeVideoMapSource>();

            foreach (var video in results.items)
            {
                ChannelsModel.Item channel = null;

                if (!string.IsNullOrEmpty(video.snippet?.channelId))
                {
                    channelDict.TryGetValue(video.snippet.channelId, out channel);
                }

                YouTubeVideoMapSource source = new YouTubeVideoMapSource
                {
                    Video = video,
                    ChannelThumbnailUrl = channel.snippet.thumbnails.medium.url
                };

                mapSources.Add(source);
            }

            List<YouTubeVideoViewModel> videoViewModels = new List<YouTubeVideoViewModel>();

            foreach (var videoChannelSet in mapSources)
            {
                AutoMapper.Mapper mapper = new Mapper();

                YouTubeVideoViewModel vm =
                    mapper.Map<YouTubeVideoViewModel, YouTubeVideoMapSource>(
                        videoChannelSet,
                        exp =>
                        {
                            exp.ForMember(dest => dest.VideoId, src => src.Video.id);
                            exp.ForMember(dest => dest.Title, src => src.Video.snippet.title);
                            exp.ForMember(dest => dest.Duration, src => src.Video.contentDetails.duration);
                            exp.ForMember(dest => dest.ViewCount, src => src.Video.statistics.viewCount);
                            exp.ForMember(dest => dest.PublishedAt, src => src.Video.snippet.publishedAt);
                            exp.ForMember(dest => dest.VideoThumbnailUrl, src => src.Video.snippet.thumbnails.high.url);
                            exp.ForMember(dest => dest.ChannelTitle, src => src.Video.snippet.channelTitle);
                            exp.ForMember(dest => dest.ChannelID, src => src.Video.snippet.channelId);
                            exp.ForMember(dest => dest.ChannelThumbnailUrl, src => src.ChannelThumbnailUrl);
                        });

                videoViewModels.Add(vm);
            }
            view.videoInfoResponse(videoViewModels);
        }
    }
}
