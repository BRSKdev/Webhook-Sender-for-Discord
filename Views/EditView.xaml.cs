using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Webhook_Sender.Services;

namespace Webhook_Sender.Views
{
    public partial class EditView : UserControl
    {
        private List<WebhookEntry> webhooks = new();
        public event Action? WebhooksChanged;
        public event Action? BackRequested;

        public EditView()
        {
            InitializeComponent();
            LoadWebhooks();
        }

        private void LoadWebhooks()
        {
            webhooks = Webhook.Load();
            WebhookList.ItemsSource = webhooks;
            WebhookList.Items.Refresh();
        }

        private void AddWebhook_Click(object sender, RoutedEventArgs e)
        {
            string name = NewWebhookName.Text.Trim();
            string url = NewWebhookUrl.Text.Trim();
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(url))
            {
                MessageBox.Show("Name and URL cannot be empty.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            webhooks.Add(new WebhookEntry { Name = name, Url = url });
            Webhook.Save(webhooks);
            LoadWebhooks();

            NewWebhookName.Clear();
            NewWebhookUrl.Clear();

            WebhooksChanged?.Invoke();

        }

        private void RemoveWebhook_Click(object sender, RoutedEventArgs e)
        {
            if (WebhookList.SelectedItem is WebhookEntry selected)
            {
                webhooks.Remove(selected);
                Webhook.Save(webhooks);
                LoadWebhooks();

                WebhooksChanged?.Invoke();
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke();
        }
    }
}
