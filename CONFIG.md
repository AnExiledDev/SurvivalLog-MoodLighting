# Mood Lighting settings

Settings live in `BepInEx\config\com.dev.survivallog.moodlighting.cfg`, created the first time the game starts with the mod. Change them in game on the Mod Manager's Mods screen, where they take effect at once, or edit the file while the game is closed. Delete the file to get the defaults back.

The colors of each light are not in this file. Click the light in your home and press **Colors**.

## Lights

| Setting | Default | What it does |
| --- | --- | --- |
| `LightTheRoom` | `true` | Whether this mod's lights light up the room around them. Turned off, the bulbs still glow, but the walls and floor stay dark. Turn it off if a home with many lights runs slowly. The Colors window has the same switch for one light at a time. |
| `RoomLightStrength` | `100` | How strongly this mod's lights light up the room, as a percent. The glow of the bulbs stays the same. Any value from `10` to `300`. |
| `RoomLightRange` | `7` | How far the light of each piece reaches, in meters. A shorter reach is easier on the game when many lights are on. Any value from `1` to `20`. |

## Each light

Every light has its own section with these two settings. The section names and defaults are in the next table. On the Mod Manager's Mods screen (0.14.0 or newer), `Cost` shows as item cards you pick from every item in the game, and the screen says when a light cannot use a list.

| Setting | What it does |
| --- | --- |
| `PowerCost` | Power the light draws while it is on. The LED Light draws 2. Any value from `1` to `50`. |
| `Cost` | What it costs to put the light up from the Decorate screen, written as item id:count pairs split by commas. Up to 7 different items and up to 99 of each. If the list cannot be read or names an item that does not exist, the light goes back to its default cost, and `BepInEx\LogOutput.log` says why. |

| Section | Light | `PowerCost` | `Cost` |
| --- | --- | --- | --- |
| `Fairy` | Fairy Lights | `1` | `20002:2, 20004:1` |
| `Globe` | Globe String Lights | `1` | `20002:3, 20004:1` |
| `Edison` | Cafe Bulbs | `1` | `20002:3, 20004:2` |
| `Classic` | Classic Holiday Lights | `1` | `20002:2, 20003:2` |
| `Lanterns` | Paper Lantern String | `1` | `20001:4, 20004:1` |
| `Icicle` | Icicle Lights | `1` | `20002:3, 20003:1` |
| `Curtain` | Curtain Lights | `2` | `20002:3, 20004:2, 20005:1` |
| `Net` | Net Lights | `1` | `20002:3, 20003:3` |
| `Stars` | Star String Lights | `1` | `20002:2, 20003:2, 20004:1` |
| `Chili` | Chili Pepper Lights | `1` | `20003:4, 20004:1` |
| `Photos` | Photo Clip Lights | `1` | `20001:3, 20004:1` |
| `Ivy` | Ivy Garland Lights | `1` | `20002:2, 20003:3` |
| `Strip` | LED Strip | `1` | `20003:3, 20004:2` |
| `Infinity` | Infinity Mirror | `1` | `20002:5, 20004:2, 20005:2` |
| `Hex` | Hex Light Panels | `2` | `20003:5, 20004:3` |
| `Halo` | Halo Rings | `2` | `20003:2, 20004:4` |
| `Rope` | Rope Light Wave | `1` | `20003:4, 20004:2` |
| `Bar` | Corner Light Bar | `2` | `20003:3, 20004:4` |
| `Heart` | Neon Heart | `1` | `20002:4, 20004:1, 20005:2` |
| `Moon` | Neon Moon and Cloud | `1` | `20002:5, 20004:1, 20005:2` |
| `Bolt` | Neon Lightning | `1` | `20002:3, 20004:1, 20005:2` |
| `Cat` | Neon Cat | `1` | `20002:5, 20004:2, 20005:2` |
| `Ramen` | Neon Noodle Bowl | `1` | `20002:6, 20004:2, 20005:2` |
| `Arrow` | Marquee Arrow | `2` | `20002:3, 20004:5` |
| `Birch` | Birch Twig Tree | `2` | `20002:2, 20004:1, 20005:5` |
| `Jars` | Firefly Jars | `1` | `20002:4, 20005:2` |
| `MoonLamp` | Moon Lamp | `1` | `20003:4, 20005:2` |
| `Lava` | Floor Lava Lamp | `2` | `20002:4, 20004:4` |
| `Paper` | Paper Floor Lamp | `2` | `20001:5, 20005:4` |
| `StarLantern` | Star Lantern | `1` | `20002:4, 20004:2` |
| `StarHook` | Star Wall Lantern | `1` | `20002:4, 20004:3` |

The items in those lists:

| Item id | Item |
| --- | --- |
| `20001` | Scrap Paper |
| `20002` | Broken Glass |
| `20003` | Waste Plastic |
| `20004` | Scrap Metal |
| `20005` | Wood Chips |

## Uninstall

| Setting | Default | What it does |
| --- | --- | --- |
| `UninstallPrep` | `false` | Turn this on before you remove the mod, then load your save. Every package from the mod, in bags, in storage, on the floor and anywhere else in the save, becomes Electronic Components. Placed and packed lights are always saved as LED Lights, so they are already safe. Then save the game, quit, and remove `MoodLighting.dll`. `BepInEx\LogOutput.log` says what was changed. Turning it off again does not change the packages back. |
