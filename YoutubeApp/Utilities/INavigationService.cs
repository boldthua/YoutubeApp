using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using YoutubeApp.Models;

namespace YoutubeApp.Utilities
{
    public interface INavigationService
    {
        void Navigate(string pageName, object pagage = null);

        void SetFrame(Frame frame);
    }
}
