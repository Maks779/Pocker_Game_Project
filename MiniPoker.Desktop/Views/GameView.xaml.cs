using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using MiniPoker.Desktop.ViewModels;

namespace MiniPoker.Desktop.Views;

public partial class GameView : UserControl
{
    public GameView()
    {
        InitializeComponent();

        // Auto-scroll game log
        if (LogListBox != null)
        {
            ((INotifyCollectionChanged)LogListBox.Items).CollectionChanged += (_, _) =>
            {
                if (LogListBox.Items.Count > 0)
                    LogListBox.ScrollIntoView(LogListBox.Items[^1]);
            };
        }

        Loaded += GameView_Loaded;
    }

    private void GameView_Loaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is GameViewModel vm)
        {
            vm.BotPlayerInfos.CollectionChanged += (_, _) => ArrangeBots();
        }

        // Re-arrange on resize
        if (BotCanvas != null)
        {
            BotCanvas.SizeChanged += (_, _) => ArrangeBots();
        }
    }

    private void ArrangeBots()
    {
        if (DataContext is not GameViewModel vm) return;
        if (BotCanvas == null) return;

        BotCanvas.Children.Clear();

        var bots = vm.BotPlayerInfos;
        if (bots.Count == 0) return;

        double canvasWidth = BotCanvas.ActualWidth > 0 ? BotCanvas.ActualWidth : 700;
        double canvasHeight = BotCanvas.ActualHeight > 0 ? BotCanvas.ActualHeight : 200;

        // Arrange bots in a semicircle arc across the top
        double centerX = canvasWidth / 2;
        double radiusX = canvasWidth * 0.38;
        double radiusY = canvasHeight * 0.7;
        double startAngle = Math.PI * 0.15; // ~27 degrees from left
        double endAngle = Math.PI * 0.85;   // ~153 degrees

        for (int i = 0; i < bots.Count; i++)
        {
            double t = bots.Count == 1 ? 0.5 : (double)i / (bots.Count - 1);
            double angle = startAngle + t * (endAngle - startAngle);

            double x = centerX - radiusX * Math.Cos(angle);
            double y = radiusY - radiusY * Math.Sin(angle) * 0.6;

            var bot = bots[i];
            var element = CreateBotSeat(bot);

            Canvas.SetLeft(element, x - 70); // center the 140px element
            Canvas.SetTop(element, y);
            BotCanvas.Children.Add(element);
        }
    }

    private Border CreateBotSeat(PlayerDisplayInfo bot)
    {
        var statusColor = bot.Status switch
        {
            "FOLD" => Color.FromRgb(100, 100, 100),
            "ALL-IN" => Color.FromRgb(220, 50, 80),
            "OUT" => Color.FromRgb(60, 60, 60),
            _ => Color.FromRgb(78, 204, 163)
        };

        var borderBrush = bot.IsActive
            ? new SolidColorBrush(Color.FromRgb(240, 192, 64))
            : new SolidColorBrush(Colors.Transparent);

        // Card back mini
        var cardBack = new Border
        {
            Width = 26, Height = 36, CornerRadius = new CornerRadius(3),
            Margin = new Thickness(1, 0, 1, 0),
            BorderBrush = new SolidColorBrush(Color.FromRgb(68, 85, 102)),
            BorderThickness = new Thickness(1),
            Background = new LinearGradientBrush(
                Color.FromRgb(26, 58, 92), Color.FromRgb(44, 90, 140), 45),
            Child = new TextBlock
            {
                Text = "🂠", FontSize = 13,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = new SolidColorBrush(Color.FromRgb(68, 136, 187))
            }
        };
        var cardBack2 = new Border
        {
            Width = 26, Height = 36, CornerRadius = new CornerRadius(3),
            Margin = new Thickness(1, 0, 1, 0),
            BorderBrush = new SolidColorBrush(Color.FromRgb(68, 85, 102)),
            BorderThickness = new Thickness(1),
            Background = new LinearGradientBrush(
                Color.FromRgb(26, 58, 92), Color.FromRgb(44, 90, 140), 45),
            Child = new TextBlock
            {
                Text = "🂠", FontSize = 13,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = new SolidColorBrush(Color.FromRgb(68, 136, 187))
            }
        };

        var cardsPanel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 0, 0, 3)
        };
        cardsPanel.Children.Add(cardBack);
        cardsPanel.Children.Add(cardBack2);

        var nameText = new TextBlock
        {
            Text = bot.Name, FontSize = 12, FontWeight = FontWeights.SemiBold,
            HorizontalAlignment = HorizontalAlignment.Center,
            Foreground = new SolidColorBrush(Color.FromRgb(234, 234, 234))
        };

        var chipsPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
        chipsPanel.Children.Add(new TextBlock { Text = "💰", FontSize = 9 });
        chipsPanel.Children.Add(new TextBlock
        {
            Text = bot.Chips.ToString("N0"), FontSize = 11, FontWeight = FontWeights.Bold,
            Foreground = new SolidColorBrush(Color.FromRgb(240, 192, 64)),
            Margin = new Thickness(3, 0, 0, 0)
        });

        var statusBorder = new Border
        {
            CornerRadius = new CornerRadius(3), Padding = new Thickness(6, 1, 6, 1),
            HorizontalAlignment = HorizontalAlignment.Center,
            Background = new SolidColorBrush(Color.FromRgb(10, 21, 37)),
            Margin = new Thickness(0, 2, 0, 0),
            Child = new TextBlock
            {
                Text = bot.Status, FontSize = 9,
                Foreground = new SolidColorBrush(statusColor),
                HorizontalAlignment = HorizontalAlignment.Center
            }
        };

        var content = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center };
        content.Children.Add(cardsPanel);
        content.Children.Add(nameText);
        content.Children.Add(chipsPanel);
        content.Children.Add(statusBorder);

        return new Border
        {
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(10, 6, 10, 6),
            MinWidth = 140,
            BorderThickness = new Thickness(2),
            BorderBrush = borderBrush,
            Background = new SolidColorBrush(Color.FromRgb(20, 32, 58)),
            Effect = new DropShadowEffect { BlurRadius = 8, ShadowDepth = 3, Opacity = 0.5 },
            Child = content
        };
    }

    private void DecreaseBots(object sender, RoutedEventArgs e)
    {
        if (DataContext is GameViewModel vm && vm.BotCount > 1)
            vm.BotCount--;
    }

    private void IncreaseBots(object sender, RoutedEventArgs e)
    {
        if (DataContext is GameViewModel vm && vm.BotCount < 5)
            vm.BotCount++;
    }
}
