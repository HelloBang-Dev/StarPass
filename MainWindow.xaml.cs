using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Animation;

namespace StarPass
{
    public partial class MainWindow : Window
    {
        private Point _center;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            await Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.Background);
            _center = new Point(ActualWidth / 2, ActualHeight / 2);
            await RunAnimationSequence();
        }

        // 通用淡入淡出（动画、向导切换共用）
        private async Task Fade(UIElement element, double from, double to, int ms)
        {
            var anim = new DoubleAnimation(from, to, TimeSpan.FromMilliseconds(ms));
            element.BeginAnimation(OpacityProperty, anim);
            await Task.Delay(ms);
            element.BeginAnimation(OpacityProperty, null);
            element.Opacity = to;
        }
    }
}
