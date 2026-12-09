using System;
using PropertyChanged;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YoutubeAPI;
using YoutubeAPI.Models;
using YoutubeApp.Models;
using YoutubeApp.Utilities;
using static YoutubeApp.Contracts.VideoDetailContract;
using static YoutubeApp.Contracts.VideoSearchContract;
using System.Collections.ObjectModel;
using YoutubeAPI.PlayLists;
using YoutubeApp.Presenters;

namespace YoutubeApp.ViewModels
{
    [AddINotifyPropertyChangedInterface]
    public class VideoDetailContext : IVideoDetailView, INavigationAware
    {
        IVideoDetailPresenter presenter { get; set; }
        public string VideoId { get; set; }
        public YouTubeVideoViewModel videoViewModel { get; set; }
        public VideoDetailContext(INavigationService service)
        {
            presenter = new VideoDetailPresenter(this);
        }


        public async void OnNavigated(object data)
        {
            VideoId = data as string;

            await presenter.GetVideoInfo(VideoId);

        }

        public void VideoInfoResponse(YouTubeVideoViewModel videoViewModel)
        {
            this.videoViewModel = videoViewModel;
        }
    }
}
