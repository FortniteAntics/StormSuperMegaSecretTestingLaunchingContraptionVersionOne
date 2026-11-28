using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;

// i find it funny how this class i made nearly 2 years ago is still used to this day
namespace StormSuperMegaSecretTestingLaunchingContraptionVersionOne.Class
{
    public static class TextBlockExtensions
    {
        public static async Task FadeToNewText(this TextBlock textBlock, string newText, int fadeOutMs = 200, int fadeInMs = 200)
        {
            await Animations.FadeOut(textBlock, fadeOutMs / 1000.0);
            textBlock.Text = newText;
            await Animations.FadeIn(textBlock, fadeInMs / 1000.0);
        }
    }

    class Animations
    {
        public static Task FadeOut(UIElement element, double durationSeconds = 0.5)
        {
            var tcs = new TaskCompletionSource<bool>();

            var animation = new DoubleAnimation
            {
                From = 1,
                To = 0,
                Duration = TimeSpan.FromSeconds(durationSeconds),
                FillBehavior = FillBehavior.HoldEnd
            };
            animation.Completed += (s, e) =>
            {
                element.BeginAnimation(UIElement.OpacityProperty, null);
                element.Opacity = 0;
                tcs.SetResult(true);
            };
            element.BeginAnimation(UIElement.OpacityProperty, animation);

            return tcs.Task;
        }

        public static Task FadeIn(UIElement element, double durationSeconds = 0.5)
        {
            var tcs = new TaskCompletionSource<bool>();

            var animation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromSeconds(durationSeconds),
                FillBehavior = FillBehavior.HoldEnd
            };
            animation.Completed += (s, e) =>
            {
                element.BeginAnimation(UIElement.OpacityProperty, null);
                element.Opacity = 1;
                tcs.SetResult(true);
            };
            element.BeginAnimation(UIElement.OpacityProperty, animation);

            return tcs.Task;
        }

        public static Task AnimateMargin(FrameworkElement element, Thickness from, Thickness to, double duration, double acceleration = 0.0, double deceleration = 0.0, EasingFunctionBase? easingFunction = null)
        {
            var tcs = new TaskCompletionSource<bool>();
            var animation = new ThicknessAnimation
            {
                From = from,
                To = to,
                Duration = TimeSpan.FromSeconds(duration),
                AccelerationRatio = acceleration,
                DecelerationRatio = deceleration,
                EasingFunction = easingFunction,
                FillBehavior = FillBehavior.HoldEnd
            };
            animation.Completed += (s, e) =>
            {
                element.BeginAnimation(FrameworkElement.MarginProperty, null);
                element.Margin = to;
                tcs.SetResult(true);
            };
            element.BeginAnimation(FrameworkElement.MarginProperty, animation);
            return tcs.Task;
        }

        public static Task AnimateHeight(Border element, double from, double to, double duration, double acceleration = 0.0, double deceleration = 0.0, EasingFunctionBase? easingFunction = null)
        {
            var tcs = new TaskCompletionSource<bool>();
            var animation = new DoubleAnimation
            {
                From = from,
                To = to,
                Duration = TimeSpan.FromSeconds(duration),
                AccelerationRatio = acceleration,
                DecelerationRatio = deceleration,
                EasingFunction = easingFunction,
                FillBehavior = FillBehavior.HoldEnd
            };
            animation.Completed += (s, e) =>
            {
                element.BeginAnimation(Border.HeightProperty, null);
                element.Height = to;
                tcs.SetResult(true);
            };
            element.BeginAnimation(Border.HeightProperty, animation);
            return tcs.Task;
        }

        public static Task AnimateTranslateX(TranslateTransform transform, double from, double to, double duration, double acceleration = 0.0, double deceleration = 0.0, EasingFunctionBase? easingFunction = null)
        {
            var tcs = new TaskCompletionSource<bool>();
            var animation = new DoubleAnimation
            {
                From = from,
                To = to,
                Duration = TimeSpan.FromSeconds(duration),
                AccelerationRatio = acceleration,
                DecelerationRatio = deceleration,
                EasingFunction = easingFunction,
                FillBehavior = FillBehavior.HoldEnd
            };
            animation.Completed += (s, e) =>
            {
                transform.BeginAnimation(TranslateTransform.XProperty, null);
                transform.X = to;
                tcs.SetResult(true);
            };
            transform.BeginAnimation(TranslateTransform.XProperty, animation);
            return tcs.Task;
        }

        public static Task AnimateTranslateY(TranslateTransform transform, double from, double to, double duration, double acceleration = 0.0, double deceleration = 0.0, EasingFunctionBase? easingFunction = null)
        {
            var tcs = new TaskCompletionSource<bool>();
            var animation = new DoubleAnimation
            {
                From = from,
                To = to,
                Duration = TimeSpan.FromSeconds(duration),
                AccelerationRatio = acceleration,
                DecelerationRatio = deceleration,
                EasingFunction = easingFunction,
                FillBehavior = FillBehavior.HoldEnd
            };
            animation.Completed += (s, e) =>
            {
                transform.BeginAnimation(TranslateTransform.YProperty, null);
                transform.Y = to;
                tcs.SetResult(true);
            };
            transform.BeginAnimation(TranslateTransform.YProperty, animation);
            return tcs.Task;
        }

        public static void AnimateRotateInfinitely(RotateTransform transform, double durationPerTurn, bool clockwise = true)
        {
            var animation = new DoubleAnimation
            {
                From = 0,
                To = clockwise ? 360 : -360,
                Duration = TimeSpan.FromSeconds(durationPerTurn),
                RepeatBehavior = RepeatBehavior.Forever
            };
            transform.BeginAnimation(RotateTransform.AngleProperty, animation);
        }

        public static void StopInfiniteAnimation(IAnimatable target, DependencyProperty property)
        {
            target.BeginAnimation(property, null);
        }

        public static void AnimateOpacityForever(UIElement element, double from, double to, double duration, EasingFunctionBase? easingFunction = null)
        {
            var animation = new DoubleAnimation
            {
                From = from,
                To = to,
                Duration = TimeSpan.FromSeconds(duration), 
                AutoReverse = true,                       
                RepeatBehavior = RepeatBehavior.Forever,
                EasingFunction = easingFunction
            };
            element.BeginAnimation(UIElement.OpacityProperty, animation);
        }
    }
}