# legally-distinct-control

> [!WARNING]
> **Experimental update for Nuclear Option 0.35.** Expect differences from the original mod. Some features may be missing or behave differently.

An unofficial, non-commercial RTS command mod for **Nuclear Option 0.35**, based on Ground Control (RTS) by simonsimme and contributors. See the [original repository](https://github.com/simonsimme/Ground-Controll-RTS) and the [license](LICENSE).

## Install the preview

1. Install BepInEx 5 for Nuclear Option and close the game.
2. Move any existing GroundControlRts plugin out of `BepInEx/plugins`. Both builds use the same plugin identifier and configuration. Back up any edits to the bundled missions before starting the game.
3. Extract the [preview archive](https://github.com/falcon256/legally-distinct-control/releases/tag/v1.0.0.8-preview) into `BepInEx/plugins`. Keep the DLL and mission JSON files together.
4. Start Nuclear Option. Select **legally-distinct-control Islands**, **legally-distinct-control Inland** or a supported mission and press **F8** to command.

## Command a transport

- Open **Air Command** and select a compatible aircraft. Look under **Loadout → Presets** for **TRANSPORT** entries. **Pylons** lets you choose a payload by name for each compatible bay group. Mirrored bays share one selection.
- Select the loaded aircraft and click **SET LZ**. Rotary aircraft default to **LAND**. Choose **FLY-BY** for parachute cargo. Fixed-wing transports use airdrops.
- Drag **ALTITUDE** in the selection bar. The value beside the order shows the lead aircraft’s measured height above ground. **AUTO** restores the mission default. Rotary aircraft accept cruise orders up to 3,000 m. Terrain avoidance and landing approaches can change actual height.

## Warhead production

The commander panel shows the stockpile even when empty. If it shows no storage, build a bunker near your airbase. Each active enrichment plant produces one warhead every 120 seconds at default settings. Research and escalation requirements still apply.

## Islands and Inland

On Islands, Boscali starts at Cliffline in the northeast and Primeva at Broken Atoll in the southwest. Each side starts with a vehicle depot. Seven neutral airfields offer staging points for transports. Capture the enemy home base to win.

The bundled Inland scenario starts Boscali at Airbase10 and Primeva at Airbase11. Capture the opposing base to win. Docks can launch into local water without a nearby sea lane. The game still handles ship navigation, so routes across disconnected waterways may fail.

The public build excludes the unpublished Leviathan event. Use matching builds for multiplayer. This preview needs in-game testing of deliveries, terrain clearance and ship routing.

## Build from source

Install a recent .NET SDK, Nuclear Option and BepInEx. Run this command in PowerShell, adjusting the game path as needed.

```powershell
dotnet build GroundControlRts.csproj -c Release -p:NoLogs=true "-p:GameDir=C:\Program Files (x86)\Steam\steamapps\common\Nuclear Option"
```

Copy the contents of `bin/stage` into a separate plugin folder. Omit `-p:NoLogs=true` for diagnostic logging. Game assemblies and third-party plugins are not bundled.
