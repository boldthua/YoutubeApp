using PropertyChanged;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using YoutubeAPI;
using YoutubeAPI.Models;
using YoutubeAPI.PlayLists;
using YoutubeApp.Models;
using YoutubeApp.Presenters;
using YoutubeApp.Utilities;
using static YoutubeApp.Contracts.VideoDetailContract;
using static YoutubeApp.Contracts.VideoSearchContract;

namespace YoutubeApp.ViewModels
{
    [AddINotifyPropertyChangedInterface]
    public class VideoDetailContext : IVideoDetailView, INavigationAware
    {
        public ICommand AddVideoCommand { get; set; }
        public ICommand RemoveVideoCommand { get; set; }
        public ICommand AddNewPlayListCommand { get; set; }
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
