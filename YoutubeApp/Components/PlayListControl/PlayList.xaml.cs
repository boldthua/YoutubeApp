using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using YoutubeAPI.PlayLists;
using YoutubeApp.Components.SearchFilterControl;
using YoutubeApp.ViewModels;

namespace YoutubeApp.Components.PlayListControl
{
    /// <summary>
    /// PlayList.xaml 的互動邏輯
    /// </summary>
    public partial class PlayList : UserControl
    {
        public PlayList()
        {
            InitializeComponent();
            PlayListContext PlayListContext = new PlayListContext();
            DataContext = PlayListContext;
        }

        public static readonly DependencyProperty AddVideoProperty = DependencyProperty.Register(
            nameof(AddVideoCommand),
            typeof(ICommand),
            typeof(PlayList),
            new PropertyMetadata((d, e) =>
        {
            PlayList pList = d as PlayList;
            PlayListContext context = pList.playListComponent.DataContext as PlayListContext;
            context.AddVideoCommand = e.NewValue as ICommand;
        }));

        public ICommand AddVideoCommand
        {
            get => (ICommand)GetValue(AddVideoProperty);
            set => SetValue(AddVideoProperty, value);
        }

        public static readonly DependencyProperty RemoveVideoProperty = DependencyProperty.Register(
            nameof(RemoveVideoCommand),
            typeof(ICommand),
            typeof(PlayList),
            new PropertyMetadata((d, e) =>
        {
            PlayList pList = d as PlayList;
            PlayListContext context = pList.playListComponent.DataContext as PlayListContext;
            context.RemoveVideoCommand = e.NewValue as ICommand;
        }));

        public ICommand RemoveVideoCommand
        {
            get => (ICommand)GetValue(RemoveVideoProperty);
            set => SetValue(RemoveVideoProperty, value);
        }

        public static readonly DependencyProperty AddNewPlayListProperty = DependencyProperty.Register(
            nameof(AddNewPlayListCommand),
            typeof(ICommand),
            typeof(PlayList),
        new PropertyMetadata((d, e) =>
        {
            PlayList pList = d as PlayList;
            PlayListContext context = pList.playListComponent.DataContext as PlayListContext;
            context.AddNewPlayListCommand = e.NewValue as ICommand;
        }));

        public ICommand AddNewPlayListCommand
        {
            get => (ICommand)GetValue(AddNewPlayListProperty);
            set => SetValue(AddNewPlayListProperty, value);
        }

        public static readonly DependencyProperty VideoIdProperty =
            DependencyProperty.Register(
        nameof(VideoId),
        typeof(string),
        typeof(PlayList),
        new PropertyMetadata(string.Empty, (d, e) =>
        {
            var pList = (PlayList)d;
            var context = (PlayListContext)pList.DataContext;

            context.VideoId = (string)e.NewValue;
        }));

        public string VideoId
        {
            get => (string)GetValue(VideoIdProperty);
            set => SetValue(VideoIdProperty, value);
        }
    }
}
