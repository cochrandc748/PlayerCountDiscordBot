DiscordPlayerCountBot - Modified Fork

This project is a modified fork of PlayerCountDiscordBot by GravityWolfNotAmused.

Original project:
https://github.com/GravityWolfNotAmused/PlayerCountDiscordBot

This version has been modified to simplify setup and focus on the server types I use.

Current supported providers:
- A2S
  - Intended for Steam servers such as DayZ and Valheim
- RCON
  - Intended for ARK: Survival Ascended using ARK RCON

Main changes in this fork:
- Replaced the old Steam API/server-directory lookup with direct A2S queries
- Added/updated ARK: Survival Ascended RCON player-count handling
- Added configurable MaxPlayers support for RCON servers
- Removed unused providers and legacy game-specific code
- Simplified provider configuration
- ProviderType now uses readable values such as:
  "A2S"
  "RCON"
- Cleaned up old Steam API / BattleMetrics requirements
- Simplified the configuration and internal code structure

FIRST RUN
---------

Run:

DiscordPlayerCountBot.exe

If Config.json does not exist, the program will create a default Config.json file.

After the config is created:

1. Close the program if it is waiting for input.
2. Open Config.json in a text editor.
3. Enter your own Discord bot token and server information.
4. Save Config.json.
5. Run DiscordPlayerCountBot.exe again.
6. Note: RCON password is only to be used when setting up an ARK ASA server. It is not used for A2S inquiries. 

A2S CONFIGURATION
-----------------

Use A2S for servers that support direct A2S_INFO queries.

Example:

{
  "Name": "My DayZ Server",
  "Address": "192.168.1.100:27016",
  "Token": "YOUR_DISCORD_BOT_TOKEN",
  "Status": 0,
  "UseNameAsLabel": false,
  "ProviderType": "A2S",
  "ChannelID": null,
  "StatusFormat": null,
  "SunriseHour": null,
  "SunsetHour": null,
  "RconServiceName": null,
  "MaxPlayers": null
}

The Address field should contain the server's A2S/query port.

RCON / ARK: SURVIVAL ASCENDED
-----------------------------

For ARK: Survival Ascended, use:

"ProviderType": "RCON"

and:

"RconServiceName": "Ark"

Example:

{
  "Name": "My ASA Server",
  "Address": "192.168.1.100:27050",
  "Token": "YOUR_DISCORD_BOT_TOKEN",
  "Status": 0,
  "UseNameAsLabel": false,
  "ProviderType": "RCON",
  "ChannelID": null,
  "StatusFormat": null,
  "SunriseHour": null,
  "SunsetHour": null,
  "RconServiceName": "Ark",
  "MaxPlayers": 20
}

For RCON servers, the Address field should contain the RCON port.

The RCON password is stored in the ApplicationTokens section:

"ApplicationTokens": {
  "RconPassword": "YOUR_RCON_PASSWORD"
}

IMPORTANT
---------

Do not share your Config.json publicly.

It may contain:
- Discord bot tokens
- RCON passwords
- Server addresses
- Other private configuration information

Multiple servers can be configured in the ServerInformation array.

Each server entry can use its own Discord bot token.

LICENSE / CREDIT
----------------

This project is based on PlayerCountDiscordBot by GravityWolfNotAmused.

Original project:
https://github.com/GravityWolfNotAmused/PlayerCountDiscordBot

The original project is licensed under the MIT License.

This distribution should include the original LICENSE file.

Modifications by Dustin Cochran , 2026.