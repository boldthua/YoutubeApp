using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YoutubeAPI;
using YoutubeAPI.Models;
using YoutubeApp.Models;
using YoutubeApp.Utilities;
using static YoutubeApp.Contracts.PlayVideoContract;
using static YoutubeApp.Contracts.VideoSearchContract;

namespace YoutubeApp.ViewModels
{
    internal class PlayVideoContext : IPlayVideoView, INavigationAware
    {
        IPlayVideoPresenter presenter;
        public PlayVideoContext()
        {

        }


        public void OnNavigated(object data)
        {
            string VideoID = data as string;

        }

    }
}
