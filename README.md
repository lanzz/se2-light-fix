# SE2 Light Fix

A Space Engineers 2 plugin that stops a ship's point lights (interior lights, corner lights and the like) from fading to darkness when many of them are on screen at once, for example a well-lit mining ship deep in a borehole.

## Before you run it

This is a prototype plugin, not part of the game. A plugin is code that runs inside Space
Engineers 2 with the same access to your PC as any program you start, and it is not signed or
checked by anyone. Only run it if you trust the person who gave you this zip, and back up any
save you care about first.

## The problem

The game's renderer has a performance governor for point lights. When the lights on screen overlap heavily (more than about 32 per screen tile on average), it shrinks the range of every point light by up to 20% per frame, and lets it grow back by only 2% per frame. In a tight space full of lights this takes a few seconds: the lights keep their glow and glare but stop lighting anything around them. Light returns only slowly after you leave. Switching lights off and on doesn't help. Spot lights are not affected.

## The fix

Each frame, just before the governor runs, the plugin keeps the point light range at or above a minimum. By default that minimum is full range, so lights always look as intended.

The governor exists to save GPU time. In testing, a ship with about 130 point lights in a borehole showed no noticeable frame rate drop. If a scene does get slow, lower the minimum in `settings.json` next to the plugin DLL. The file is created on first run and re-read while the game runs:

```json
{
  "minPointLightRange": 1.0
}
```

`1.0` is always full range, `0.6` lets the governor go down to 60%, and `0` turns the fix off.

## Try it

1. Unzip anywhere.
2. Double-click `launch.cmd`. It finds Space Engineers 2 through Steam and starts it with the plugin.
   If it can't find Steam, run `.\find-game.ps1 -SteamDir "<folder containing steam.exe>"` once in PowerShell.
3. Take a ship with plenty of interior lights into a tight space. The lights stay bright.

Prefer starting from Steam? Add this to the game's Launch Options instead:
`-plugins:"C:\full\path\to\SE2LightFix.dll"`

## Known limits

- Rendering only: no gameplay or save changes, so it should be safe in multiplayer. Tested in single player only.
- Built against Space Engineers 2 4.1.1.97 (Steam). A game update can break it; the plugin log then says the feature is OFF and the game runs unchanged.

## Logs

- Plugin: `%APPDATA%\SpaceEngineers2\LightFix\`
- Game: `%APPDATA%\SpaceEngineers2\Temp\Logs\` (search for "Plugin NOT loaded" if nothing happens)

## Third-party

Uses [Harmony](https://github.com/pardeike/Harmony) (`0Harmony.dll`), MIT licence - see
`0Harmony-LICENSE.txt`.

## Build from source

`run-game.ps1` builds, deploys a copy to `bin\Deploy` and launches the game.
`package.ps1` makes the shareable zip in `dist\`.
