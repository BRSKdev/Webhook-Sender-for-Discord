using System.Windows;
using System.Windows.Input;
using Webhook_Sender.Views;

namespace Webhook_Sender
{
    public partial class MainWindow : Window
    {
        private readonly MainView mainView;
        private readonly EditView editView;
        private readonly HelpView helpView;

        public MainWindow()
        {
            InitializeComponent();

            mainView = new MainView();
            editView = new EditView();
            helpView = new HelpView();

            editView.BackRequested += () => ShowMainView();
            helpView.BackRequested += () => ShowMainView();
            editView.WebhooksChanged += () => mainView.RefreshWebhooks();

            ShowMainView();
        }

        private void ShowMainView()
        {
            MainContent.Children.Clear();
            MainContent.Children.Add(mainView);
        }

        private void ShowEditView_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Children.Clear();
            MainContent.Children.Add(editView);
        }

        private void ShowHelpView_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Children.Clear();
            MainContent.Children.Add(helpView);
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                this.DragMove();
        }

        private void Minimize_Click(object sender, RoutedEventArgs e) => this.WindowState = WindowState.Minimized;
        private void Close_Click(object sender, RoutedEventArgs e) => this.Close();
    }
}
