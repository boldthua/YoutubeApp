using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PropertyChanged;
using YoutubeApp.Models;

namespace YoutubeApp.Components.PlayListControl
{
    [AddINotifyPropertyChangedInterface]
    internal class PlayListContext
    {
        public ObservableCollection<YoutubeAPI.PlayListItemsList.Item> PlayList {  get; set; }    
        public PlayListContext() {
            PlayList = new ObservableCollection<YoutubeAPI.PlayListItemsList.Item>(User.PlayList.items);
        }
    }
}
