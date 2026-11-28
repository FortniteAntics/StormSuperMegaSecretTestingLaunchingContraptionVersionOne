using StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class;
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
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Pages
{
    /// <summary>
    /// Interaction logic for Loading.xaml
    /// </summary>
    public partial class Loading : Page
    {
        private readonly TaskCompletionSource _shown = new();

        public Loading(string header, string description)
        {
            InitializeComponent();

            HeaderTextBlock.Text = header;
            DescriptionTextBlock.Text = description;

            Loaded += async (s, e) =>
            {
                Animations.AnimateOpacityForever(StormIcon, 1.0, 0.5, 0.6, new SineEase { EasingMode = EasingMode.EaseInOut });

                await Task.WhenAll(
                    Animations.AnimateTranslateY(LoadingTranslate, -200, 0, 0.70, easingFunction: new CubicEase { EasingMode = EasingMode.EaseOut }),
                    Animations.FadeIn(LoadingStackPanel, 0.80)
                );

                _shown.TrySetResult(); // allows FinishAsync to continue
            };

            Unloaded += (s, e) =>
            {
                Animations.StopInfiniteAnimation(StormIcon, UIElement.OpacityProperty);
            };
        }

        public async Task SetStatusAsync(string description, int holdMs = 1500) // holdMs to keep the text on screen a bit longer if we're constantly changing it. can be set to 0 if we want it instant.
        {
            await DescriptionTextBlock.FadeToNewText(description); // first time i've ever used this, made it for a concept in like 2025. seems fitting to use here
            await Task.Delay(holdMs);
        }

        // navigate wherever once done from the caller.
        public async Task FinishAsync(Page nextPage)
        {
            await _shown.Task;

            await Task.WhenAll(
                Animations.AnimateTranslateY(LoadingTranslate, 0, -200, 0.60, easingFunction: new CubicEase { EasingMode = EasingMode.EaseIn }),
                Animations.FadeOut(LoadingStackPanel, 0.70)
            );

            NavigationService.Navigate(nextPage);
        }
    }
}
