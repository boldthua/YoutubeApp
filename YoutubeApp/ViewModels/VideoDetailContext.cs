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
        IVideoDetailPresenter presenter { get; set; }
        public string VideoId { get; set; }
        public string RatingStatus { get; set; }
        public int VideoLikeCount { get; set; }
        public bool? IsLiked { get; set; }
        public YouTubeVideoViewModel videoViewModel { get; set; }
        public ICommand LikeCommand { get; set; }
        public ICommand DisLikeCommand { get; set; }
        public ICommand CancelRatingCommand { get; set; }
        public VideoDetailContext(INavigationService service)
        {
            presenter = new VideoDetailPresenter(this);
            LikeCommand = new RelayCommand(()=>
            {
                presenter.LikeVideo(VideoId);
            });
            DisLikeCommand = new RelayCommand(() =>
            {
                presenter.HateVideo(VideoId);
            });
            CancelRatingCommand = new RelayCommand(() =>
            {
                presenter.CancelVideoRating(VideoId);
            });
        }


        public async void OnNavigated(object data)
        {
            VideoId = data as string;

            await presenter.GetVideoInfo(VideoId);
        }

        public void VideoInfoResponse(YouTubeVideoViewModel videoViewModel, string status)
        {
            this.videoViewModel = videoViewModel;
            RatingStatus = status;
            SetVideoLikeCount();
        }

        public void VideoRatingResponse(string status)
        {
            RatingStatus = status;
            SetVideoLikeCount();
        }

        public void SetVideoLikeCount()
        {
            switch (RatingStatus)
            {
                case "like":
                    VideoLikeCount = int.Parse(videoViewModel.LikeCount) + 1;
                    IsLiked = true;
                    break;
                case "dislike":
                    VideoLikeCount = int.Parse(videoViewModel.LikeCount);
                    IsLiked = false;
                    break;
                case "none":
                    VideoLikeCount = int.Parse(videoViewModel.LikeCount);
                    IsLiked = null;
                    break;
            }
        }
    }
}
