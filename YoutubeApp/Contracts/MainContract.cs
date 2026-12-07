using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YoutubeAPI;
using YoutubeAPI.Models;

namespace YoutubeApp.Contracts
{
    public class MainContract
    {
        public interface IMainView
        {
            void MyAccountResponse(ChannelsModel.Item myAccount, PlayListItemsList lists);
        }
        public interface IMainPresenter
        {
            Task GetMyAccountInfo();
        }
    }
}
