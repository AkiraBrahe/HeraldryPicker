# Heraldry Picker

BattleTech mod that improves the customization screen with two key features:

1. **Heraldry Picker:** Adds a dedicated "Heraldries" tab to the existing crest selection menu that lets you browse, preview, and instantly apply all faction heraldries available in the game (vanilla and modded).
2. **Color ID Helper:** Adds the actual color ID names right onto the swatches of the color selection menu. This is particularly useful for modders creating new `HeraldryDef` files, as it lets them quickly identify which color is which.

> [!TIP]
> For non-modders, each faction and unit in BattleTech has its own `HeraldryDef` file that defines its color scheme and emblem (crest). You can find a guide [here](https://steamcommunity.com/sharedfiles/filedetails/?id=2638707115) on how to edit them.

## Usage

1. Download the [latest release](https://github.com/AkiraBrahe/HeraldryPicker/releases/latest) and unpack it into your `Battletech\Mods` folder.
2. On the customization screen, navigate to the crest selection menu and click on the new __Heraldries__ tab.
3.  Within the __Heraldries__ tab:
    *   **Click** an entry to apply its full color scheme.
    *   **Ctrl-click** an entry to apply only its emblem (crest).
> [!NOTE]
> Heraldries can be filtered by faction using the dropdown menu at the top.

### Heraldry Filtering

All heraldries available in the game are automatically exported to `FilterGroups/AllHeraldries.csv` when entering the customization screen. This CSV can be used to check the paint scheme used by the various factions or to create your own custom filter groups for the mod.

To create a custom filter group, rename `AllHeraldries.csv` so it doesn't get overwritten, edit the `Group` column values to your desired group names, and set the `HeraldryFilterGroup` option in the mod config to that filename without the `.csv` extension.

![Heraldry Picker Screenshot](heraldry.png)
