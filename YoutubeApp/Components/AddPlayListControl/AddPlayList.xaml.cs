using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace YoutubeApp.Components.AddPlayListControl
{
    /// <summary>
    /// AddPlayList.xaml 的互動邏輯
    /// </summary>
    public partial class AddPlayList : UserControl
    {
        public AddPlayList()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty PlaylistNameProperty =
            DependencyProperty.Register(
                nameof(PlaylistName),
                typeof(string),
                typeof(AddPlayList),
                  new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public string PlaylistName
        {
            get => (string)GetValue(PlaylistNameProperty);
            set => SetValue(PlaylistNameProperty, value);
        }

        public static readonly DependencyProperty IsPublicProperty =
            DependencyProperty.Register(
                nameof(IsPublic),
                typeof(bool),
                typeof(AddPlayList),
                 new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public bool IsPublic
        {
            get => (bool)GetValue(IsPublicProperty);
            set => SetValue(IsPublicProperty, value);
        }

        public static readonly DependencyProperty AddNewPlayListProperty =
            DependencyProperty.Register(
                nameof(AddNewPlayListCommand),
                typeof(ICommand),
                typeof(AddPlayList),
                new PropertyMetadata(null));

        public ICommand AddNewPlayListCommand
        {
            get => (ICommand)GetValue(AddNewPlayListProperty);
            set => SetValue(AddNewPlayListProperty, value);
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            if (Parent is Popup popup)
            {
                popup.IsOpen = false;
            }
        }
    }
}
