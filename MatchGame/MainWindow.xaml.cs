using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MatchGame
{
    using System.Windows.Threading;
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        DispatcherTimer timer = new DispatcherTimer();
        int tenthOfSecondsElapsed;
        int matchesFound;
        int bestTime;

        public MainWindow()
        {
            InitializeComponent();
            timer.Interval = TimeSpan.FromSeconds(0.1);
            timer.Tick += Timer_Tick;
            SetUpGame();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            tenthOfSecondsElapsed--;
            timeTextBlock.Text = (tenthOfSecondsElapsed / 10F).ToString("0.0s");
            if (matchesFound == 8)
            {
                if (tenthOfSecondsElapsed > bestTime)
                {
                    bestTime = tenthOfSecondsElapsed;
                }
                timer.Stop();
                timeTextBlock.Text = (bestTime / 10F).ToString("0.0s") + " - Best Time";
            }
            if (tenthOfSecondsElapsed == 0)
            {
                timer.Stop();
                timeTextBlock.Text = "Time's up!";
            }
        }

        private void SetUpGame()
        {
            List<(string, string)> animalEmoji = new List<(string, string)>()
            {
                ("🐙", "🐙"),
                ("🐡", "🐡"),
                ("🐘", "🐘"),
                ("🐳", "🐳"),
                ("🐪", "🐪"),
                ("🦒", "🦒"),
                ("🦘", "🦘"),
                ("🦔", "🦔"),
                ("🦁", "🦁"),
                ("🦭", "🦭"),
                ("🐩", "🐩"),
                ("🐈", "🐈"),
                ("🐢","🐢"),
                ("🦧", "🦧"),
                ("🦛", "🦛"),
            };
            List<string> animalEmojiUsable = new List<string>();
            for (int i = 0; i < 8; i++)
            {
                int index = new Random().Next(animalEmoji.Count);
                animalEmojiUsable.Add(animalEmoji[index].Item1);
                animalEmojiUsable.Add(animalEmoji[index].Item2);
                animalEmoji.RemoveAt(index);
            }

            Random random = new Random();

            foreach (TextBlock textBlock in mainGrid.Children.OfType<TextBlock>())
            {
                if (textBlock.Name != "timeTextBlock")
                {
                    int index = random.Next(animalEmojiUsable.Count);
                    string nextEmoji = animalEmojiUsable[index];
                    textBlock.Text = nextEmoji;
                    textBlock.Visibility = Visibility.Visible;
                    animalEmojiUsable.RemoveAt(index);
                }
            }

            timer.Start();
            tenthOfSecondsElapsed = 100;
            matchesFound = 0;
        }

        TextBlock lastTextBlockClicked;
        bool findingMatch = false;

        private void TextBlock_MouseDown(object sender, MouseButtonEventArgs e)
        {
            TextBlock textBlock = sender as TextBlock;
            if (findingMatch == false)
            {
                textBlock.Visibility = Visibility.Hidden;
                lastTextBlockClicked = textBlock;
                findingMatch = true;
            }
            else if (textBlock.Text == lastTextBlockClicked.Text)
            {
                matchesFound++;
                textBlock.Visibility = Visibility.Hidden;
                findingMatch = false;
            }
            else
            {
                lastTextBlockClicked.Visibility = Visibility.Visible;
                findingMatch = false;
            }
        }

        private void timeTextBlock_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (matchesFound == 8 || tenthOfSecondsElapsed == 0)
            {
                SetUpGame();
            }
        }
    }
}