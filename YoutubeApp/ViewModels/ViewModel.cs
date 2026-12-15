using AutoMapper;
using PropertyChanged;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using YoutubeAPI;
using YoutubeApp.Contracts;
using YoutubeAPI.Models;
using YoutubeAPI.PlayLists;
using YoutubeAPI.Videos;
using YoutubeApp.Models;
using YoutubeApp.Utilities;
using static YoutubeApp.Contracts.VideoSearchContract;
using static YoutubeApp.Contracts.MainContract;

namespace YoutubeApp
{
    [AddINotifyPropertyChangedInterface]
    public class ViewModel : IMainView, INavigationAware
    {
        public IMainPresenter presenter { get; set; }
        public SearchPackage searchPagage = new SearchPackage("");
        public ICommand searchCommand { get; set; }
        private INavigationService navigation;

        public ChannelsModel.Item myAccount { get; set; }
        public static User User { get; set; }

        public static event Action<User> UserChanged;

        public static void UpdateUser(User user)
        {
            User = user;
            UserChanged?.Invoke(user);
        }

        public ViewModel(INavigationService navigation)
        {
            this.navigation = navigation;
            Init();
        }

        private async Task Init()
        {
            try
            {
                presenter = new MainPresenter(this);
                searchCommand = new RelayCommand(async () =>
                {
                    navigation.Navigate("ShowResultPage", searchPagage);
                });
                await presenter.GetMyAccountInfo();
                navigation.Navigate("ShowResultPage", searchPagage);
            }
            catch (Exception ex)
            {

            }
        }
        public string SearchKeyWord
        {
            get => searchPagage.keyWord;
            set
            {
                searchPagage.keyWord = value;
            }
        }

        public void MyAccountResponse(ChannelsModel.Item myAccount, List<MyPlayLists> lists)
        {
            this.myAccount = myAccount;
            UpdateUser(new User(myAccount, lists));
        }

        void INavigationAware.OnNavigated(object data)
        {

        }
    }
}
