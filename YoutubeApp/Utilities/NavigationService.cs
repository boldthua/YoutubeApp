using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Markup;
using YoutubeApp.Models;
using YoutubeApp.Pages;

namespace YoutubeApp.Utilities
{
    public class NavigationService : INavigationService
    {

        Frame Frame = new Frame();
        public void Navigate(string pageName, SearchPagage pagage = null)
        {
            Page page = null;
            switch (pageName)
            {
                case "ShowResultPage":
                    page = new ShowResultPage(this); break;
                case "PlayVideoPage":
                    page = new PlayVideoPage(this); break;
            }

            if (page.DataContext is INavigationAware aware)
            {
                aware.OnNavigated(pagage);
            }

            Frame.Navigate(page);

        }

        public void SetFrame(Frame frame)
        {
            Frame = frame;
        }
    }
}
