Webhook Sender for Discord

A modern Windows desktop application for sending Discord webhook messages.
Built with WPF (.NET) and MaterialDesignInXAML.


FEATURES
--------

- Send Discord webhook messages with:
  - Custom username
  - Custom avatar URL
- Manage multiple webhooks:
  - Add named webhooks
  - Remove webhooks
  - Automatically saved between restarts
- Select webhook from a dropdown before sending
- Clean, modern UI with custom title bar
- No Discord bot token required


REQUIREMENTS
------------

- Windows 10 / 11
- .NET Desktop Runtime (matching the target framework)
- Visual Studio 2022 (recommended)


BUILD & RUN
-----------

1. Clone the repository:

   git clone https://github.com/YOUR_USERNAME/webhook-sender.git

2. Open the solution in Visual Studio
3. Press Run


USAGE
-----

Main View:
- Select a webhook from the dropdown
- (Optional) Enter a username and avatar URL
- Type your message
- Click "Send Message"

Edit View:
- Add new webhooks by name and URL
- Remove existing webhooks
- Changes are saved automatically and applied instantly


DATA STORAGE
------------

Webhook configurations are stored locally in:

webhooks.json

The file is created automatically in the application directory.
No data is sent anywhere except to the selected Discord webhook.


TECH STACK
----------

- C# (.NET / WPF)
- MaterialDesignInXAML
- System.Text.Json


SECURITY NOTE
-------------

Discord webhooks grant direct access to a channel.
Do NOT share webhook URLs publicly.


LICENSE
-------

MIT License
Free to use, modify and distribute.


AUTHOR
------

BRSK Developer
