using System;
using System.Windows;
using System.Windows.Controls;

namespace Webhook_Sender.Views
{
    public partial class HelpView : UserControl
    {
        public event Action? BackRequested;

        public HelpView()
        {
            InitializeComponent();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke();
        }
    }
}
