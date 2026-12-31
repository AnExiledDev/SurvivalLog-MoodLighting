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

Every light has its own section with these six settings. The section names and defaults are in the next table. On the Mod Manager's Mods screen (0.14.0 or newer), `Materials` and `Returns` show as item cards you pick from every item in the game, and the screen says when a light cannot use a list.

| Setting | What it does |
| --- | --- |
| `PowerCost` | Power the light draws while it is on. The LED Light draws 2. Any value from `1` to `50`. |
| `Materials` | What crafting its package takes, written as item id:count pairs split by commas. Up to 7 different items and up to 99 of each. A list the game cannot use (one it cannot read, an item that does not exist, a dye, or the same materials as another recipe) falls back to the default, with a line in `BepInEx\LogOutput.log` saying why. |
| `Returns` | What the light gives back when you take it down, written like `Materials`. Blank by default, which gives back the share of its materials set by `ReturnPercent`. `none` gives nothing back. A list gives back exactly what it names, and it can name any item in the game. Up to 7 different items and up to 99 of each. A list the game cannot use gives back the `ReturnPercent` share instead, with a line in `BepInEx\LogOutput.log` saying why. |
| `CraftLevel` | The Production level you need to craft it. Its recipe shows at the workbench once you reach it. Any value from `2` to `5`. |
| `ShopPrice` | What the furniture shops ask for it before the disaster. The Sofa costs 20 there. Any value from `0` to `9999`. |
| `ShopStock` | How many each furniture shop has for sale before the disaster. These are the shops that sell the Sofa. `0` takes them off the shelves. If a shop already has more than this, its stock drops to this number. Lights you already bought stay yours. Any value from `0` to `20`. |

| Section | Light | `PowerCost` | `Materials` | `CraftLevel` | `ShopPrice` | `ShopStock` |
| --- | --- | --- | --- | --- | --- | --- |
| `Fairy` | Fairy Lights | `1` | `20372:2, 20002:1` | `2` | `15` | `1` |
| `Globe` | Globe String Lights | `1` | `20372:2, 20002:3` | `2` | `20` | `1` |
| `Edison` | Cafe Bulbs | `1` | `20372:2, 20002:3, 20004:1` | `2` | `25` | `1` |
| `Classic` | Classic Holiday Lights | `1` | `20372:2, 20002:2, 20003:1` | `2` | `20` | `1` |
| `Lanterns` | Paper Lantern String | `1` | `20372:1, 20001:4, 20002:1` | `2` | `25` | `1` |
| `Icicle` | Icicle Lights | `1` | `20372:2, 20103:1, 20002:1` | `2` | `20` | `1` |
| `Curtain` | Curtain Lights | `2` | `20372:4, 20002:2, 20376:1` | `3` | `40` | `1` |
| `Net` | Net Lights | `1` | `20372:4, 20002:2` | `3` | `30` | `1` |
| `Stars` | Star String Lights | `1` | `20372:2, 20103:1, 20002:2` | `2` | `20` | `1` |
| `Chili` | Chili Pepper Lights | `1` | `20372:2, 20003:3` | `2` | `20` | `1` |
| `Photos` | Photo Clip Lights | `1` | `20372:1, 20001:2, 20376:1` | `2` | `20` | `1` |
| `Ivy` | Ivy Garland Lights | `1` | `20372:2, 20103:2, 20002:1` | `2` | `25` | `1` |
| `Strip` | LED Strip | `1` | `20372:1, 20210:1, 20003:2` | `3` | `35` | `1` |
| `Infinity` | Infinity Mirror | `1` | `20210:2, 20002:4, 20376:2` | `4` | `70` | `1` |
| `Hex` | Hex Light Panels | `2` | `20210:2, 20103:3` | `4` | `70` | `1` |
| `Halo` | Halo Rings | `2` | `20210:1, 20361:2, 20103:1` | `3` | `60` | `1` |
| `Rope` | Rope Light Wave | `1` | `20372:2, 20103:2` | `3` | `35` | `1` |
| `Bar` | Corner Light Bar | `2` | `20210:2, 20360:1, 20003:1` | `3` | `60` | `1` |
| `Heart` | Neon Heart | `1` | `20372:1, 20002:3, 20106:1` | `3` | `45` | `1` |
| `Moon` | Neon Moon and Cloud | `1` | `20372:1, 20002:4, 20106:1` | `3` | `45` | `1` |
| `Bolt` | Neon Lightning | `1` | `20372:1, 20002:2, 20106:1` | `3` | `45` | `1` |
| `Cat` | Neon Cat | `1` | `20372:2, 20002:4, 20106:1` | `3` | `50` | `1` |
| `Ramen` | Neon Noodle Bowl | `1` | `20372:2, 20002:5, 20106:1` | `3` | `50` | `1` |
| `Arrow` | Marquee Arrow | `2` | `20372:2, 20002:3, 20360:2` | `4` | `60` | `1` |
| `Birch` | Birch Twig Tree | `2` | `20376:3, 20372:1, 20002:1` | `3` | `50` | `1` |
| `Jars` | Firefly Jars | `1` | `20376:1, 20372:1, 20002:3` | `2` | `25` | `1` |
| `MoonLamp` | Moon Lamp | `1` | `20376:1, 20210:1, 20103:2` | `3` | `45` | `1` |
| `Lava` | Floor Lava Lamp | `2` | `20210:1, 20002:3, 20004:2` | `4` | `65` | `1` |
| `Paper` | Paper Floor Lamp | `2` | `20376:3, 20001:4, 20372:1` | `3` | `45` | `1` |
| `StarLantern` | Star Lantern | `1` | `20372:1, 20002:3, 20360:1` | `3` | `45` | `1` |
| `StarHook` | Star Wall Lantern | `1` | `20372:1, 20002:3, 20360:1, 20361:1` | `3` | `50` | `1` |

The items in those lists:

| Item id | Item |
| --- | --- |
| `20001` | Scrap Paper |
| `20002` | Broken Glass |
| `20003` | Waste Plastic |
| `20004` | Scrap Metal |
| `20103` | Plastic Sheet |
| `20106` | Wooden Plank |
| `20210` | Electronic Components |
| `20360` | Fine Sheet Metal |
| `20361` | Iron Rod |
| `20372` | Electrical Wire |
| `20376` | Wood Strip |

## Dismantle

| Setting | Default | What it does |
| --- | --- | --- |
| `ReturnPercent` | `50` | How much of its materials a light gives back when you take it down, as a percent of its recipe. `50` is about half, like other furniture in the game. `0` gives nothing back and `100` gives back everything. The total is rounded down, but it is always at least one item unless this is `0`. A light whose `Returns` is filled in gives back that list instead. Any value from `0` to `100`. |

## Uninstall

| Setting | Default | What it does |
| --- | --- | --- |
| `UninstallPrep` | `false` | Turn this on before you remove the mod, then load your save. Every package from the mod, in bags, in storage, on the floor and anywhere else in the save, becomes Electronic Components. The shops also stop selling the lights. Placed and packed lights are always saved as LED Lights, so they are already safe. Then save the game, quit, and remove `MoodLighting.dll`. `BepInEx\LogOutput.log` says what was changed. Turning it off again does not change the packages back. |
