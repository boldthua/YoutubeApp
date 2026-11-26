using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YoutubeApp.Models;

namespace YoutubeApp.Utilities
{
    internal interface INavigationAware
    {
        void OnNavigated(SearchPagage data);
    }
}
