using System;
using System.Collections.Generic;
using System.Linq;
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

namespace StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Pages
{
    /// <summary>
    /// Interaction logic for LauncherSunset.xaml
    /// </summary>
    public partial class LauncherSunset : Page
    {
        public LauncherSunset()
        {
            InitializeComponent();
        }

        private void ShutdownApp(object sender, RoutedEventArgs e)
        {
            if (Application.Current.MainWindow is MainWindow mw)
            {
                mw.Close_Click(sender, e);
            }
        }
    }
}
