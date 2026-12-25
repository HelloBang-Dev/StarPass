using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace StarPass
{
    // 向导流程：欢迎 → 许可条款 → 基本信息 → 结尾页，含页面切换与链接打开
    public partial class MainWindow
    {
        private async void BtnStart_Click(object sender, RoutedEventArgs e)
        {
            await SwitchStage(WelcomeStage, LicenseStage);
        }

        private async void BtnLicenseBack_Click(object sender, RoutedEventArgs e)
        {
            await SwitchStage(LicenseStage, WelcomeStage);
        }

        private async void BtnLicenseNext_Click(object sender, RoutedEventArgs e)
        {
            if (ChkLicense.IsChecked != true || ChkPrivacy.IsChecked != true)
            {
                MessageBox.Show("请先勾选并同意《开源许可》与《隐私政策》后再继续。",
                    "StarPass 星汇交接", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            await SwitchStage(LicenseStage, InfoStage);
        }

        private async void BtnInfoBack_Click(object sender, RoutedEventArgs e)
        {
            await SwitchStage(InfoStage, LicenseStage);
        }

        private async void BtnInfoNext_Click(object sender, RoutedEventArgs e)
        {
            await SwitchStage(InfoStage, EndingStage);
        }

        private async Task SwitchStage(UIElement from, UIElement to)
        {
            await Fade(from, 1, 0, 300);
            from.Visibility = Visibility.Collapsed;
            to.Visibility = Visibility.Visible;
            await Fade(to, 0, 1, 300);
        }

        private void LicenseLink_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            OpenLink(e.Uri);
            e.Handled = true;
        }

        private void PrivacyLink_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            OpenLink(e.Uri);
            e.Handled = true;
        }

        private static void OpenLink(Uri uri)
        {
            if (uri == null) return;
            Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true });
        }
    }
}
