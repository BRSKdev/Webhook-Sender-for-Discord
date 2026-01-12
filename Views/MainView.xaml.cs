using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Webhook_Sender.Services;

namespace Webhook_Sender.Views
{
    public partial class MainView : UserControl
    {
        private List<WebhookEntry> webhooks = new();

        public MainView()
        {
            InitializeComponent();
            LoadWebhooks();
        }

        private void LoadWebhooks()
        {
            webhooks = Webhook.Load();
            WebhookDropdown.ItemsSource = null;
            WebhookDropdown.ItemsSource = webhooks;
            WebhookDropdown.DisplayMemberPath = "Name";
            if (webhooks.Count > 0)
                WebhookDropdown.SelectedIndex = 0;
        }

        public void RefreshWebhooks()
        {
            LoadWebhooks();
        }

        private void ClearFields()
        {
            WxUsername.Clear();
            WxAvatarURL.Clear();
            WxMessage.Clear();
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            if (WebhookDropdown.SelectedItem is not WebhookEntry selected)
            {
                MessageBox.Show("Please select a webhook.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string username = WxUsername.Text;
            string avatarUrl = WxAvatarURL.Text;
            string message = WxMessage.Text ?? "";

            if (!string.IsNullOrWhiteSpace(message))
            {
                var senderObj = new Sender(selected.Url);
                await senderObj.SendMessage(message, username, avatarUrl);
                ClearFields();
            }
            else
            {
                MessageBox.Show("Message field cannot be empty.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
