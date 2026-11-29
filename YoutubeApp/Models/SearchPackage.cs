using System;
using PropertyChanged;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoutubeApp.Models
{
    [AddINotifyPropertyChangedInterface]
    public class SearchPackage
    {
        public string keyWord { get; set; }

        public SearchPackage(string keyWord)
        {
            this.keyWord = keyWord;
        }
    }
}
