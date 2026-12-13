using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YoutubeAPI;
using YoutubeAPI.Models;

namespace YoutubeApp.Models
{
    public class User
    {
        public static string Id { get; set; } = string.Empty;
        public static string Name { get; set; } = string.Empty;
        public static string ImageUrl { get; set; } = string.Empty;
        public static List<MyPlayLists> PlayList { get; set; } = new List<MyPlayLists>();

        public User(ChannelsModel.Item myAccount, List<MyPlayLists> lists)
        {
            if (myAccount == null) return;

            Id = myAccount.id ?? string.Empty;
            Name = myAccount.snippet?.title ?? string.Empty;
            ImageUrl = myAccount.snippet?.thumbnails?.medium?.url
                       ?? myAccount.snippet?.thumbnails?._default?.url
                       ?? string.Empty;

            PlayList = lists;
        }
    }
}
