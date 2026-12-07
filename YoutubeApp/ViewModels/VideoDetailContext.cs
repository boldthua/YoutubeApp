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

namespace YoutubeApp.ViewModels
{
    [AddINotifyPropertyChangedInterface]
    internal class VideoDetailContext : IVideoDetailView, INavigationAware
    {
        IVideoDetailPresenter presenter;
        public string VideoId { get; set; }
        public 
        public VideoDetailContext(INavigationService service)
        {

        }


        public void OnNavigated(object data)
        {
            VideoId = data as string;

            presenter.GetVideoInfo(VideoId);

        }

        public void VideoInfoResponse()
        {
            throw new NotImplementedException();
        }
    }
}
