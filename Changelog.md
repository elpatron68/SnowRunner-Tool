# SnowRunner-Tool Changes

## v1.0.5.6 (19.12.2026)
- Update UI framework to MahApps.Metro 3.0.0 and ControlzEx 7.0.4

## v1.0.5.5 (19.12.2026)
- Fix startup crash after dependency updates (ControlzEx reverted to 5.x for MahApps.Metro 2.x, replaced icon removed in IconPacks 6)
- Fix Zip Slip vulnerability when extracting archives (CodeQL)
- Update NuGet packages (Serilog 4.4.2, Serilog.Sinks.Console 6.1.2, Serilog.Sinks.File 8.0.0, test packages)

## v1.0.5.4 (19.09.2026)
- Migrate to .NET 8 / SDK-style project
- Fix cheat crash with negative money and profile JSON parsing (#42, #49)
- Fix empty save stubs blocking copy destinations (#44)
- Fix total backups counter refresh (#41)
- Harden autobackup (game-save cycles) and context-menu restore (#39)
- Add unit tests for save JSON / cheat slot logic
- Update NuGet packages; refresh Readme badges and docs

## v1.0.5.2 (23.10.2022)
- Delete files using system´s recycle bin
- Copy a save game slot to another (empty) one

## v1.0.5.1 (16.10.2022)
- Fixed a bug which deleted backup files while moving old backups to new location at the first start of v1.0.5.0
- Fixed a bug preventing the tool to start if Steam client is not installed
- Made update check more resistant against failures

## v1.0.5.0 (15.10.2022)
- Add support for Steam platform
- Remove PAK backup functionality
- UI changes

## v1.0.4.0 (21.08.2022)

- Option to restore a single save game slot (#1 - #4) or all slots from a backup
- Cheat money in all slots #1 - #4
- Cheat XP in all slots #1 - #4
- Option to donate with PayPal after restoring a backup
- Fixed some logging issues
- Dependencies updated

## v1.0.3.4 (04.06.2020)

- Select multiple rows in backup list for deletion
- Detect Windows 7 and disable update check
- Set default window position to 0/0 and reduce default size
- Fixed issue when last backup in list is deleted
- Some minor changes

## v1.0.3.2 (30.5.2020)

- Add icons to all menu items
- Refresh table and title after automatic backup
- Check for update at start, send toast notification


## v1.0.3.1 (24.05.2020)

- Reveal backup in explorer (right click)
- Rename backup in the list
- Autobackup feature, see Readme
- Fixed a bug that led to duplicate backup attempts when changing money or XP


## v1.0.3.0 (21.05.2020)

- Cheat experience points (XP).
- Backup and restore `initial.pak`.
- Create a backup while you are playing the game (just hit `F2`).
- Rearranged menus.
- Delete backups (via right click)
- Overhaul UI.
- Remove support for 3rd party backups.
- Check for updates, download update file.
- Main window is now resizable. Size and position are saved.
- Restoring a backup is only available if the game is not running.