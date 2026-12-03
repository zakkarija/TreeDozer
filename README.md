# TreeDozer

A Cities: Skylines II mod that adds a tree removal brush to the bulldozer. Unlike the vanilla tree brush, which only removes the species you have selected, TreeDozer removes every tree under the brush, whatever type it is.

[Get it on Paradox Mods](https://mods.paradoxplaza.com/mods/165916/Windows)

## Using it

- Select the bulldozer and click the TreeDozer (tree) button in its tool options panel, or press Shift + T.
- Hold left click and drag to remove every tree inside the green circle.
- Resize the brush with the arrow buttons in the panel or the = / - keys (2 m to 200 m).

## Building

Requires the Cities: Skylines II modding toolchain (install it from the game's Options → Modding), which provides the .NET SDK, Node.js and the `CSII_*` environment variables.

```
dotnet build -c Release
```

This builds the C# mod and the UI module (`UI/`) and deploys both to the game's local `Mods/TreeDozer` folder. Close the game first, since it locks the mod files.

## Project layout

- `Mod.cs`, `Setting.cs`: mod entry point, options and key bindings.
- `TreeDozerTool.cs`: the brush tool; a Burst job removes trees inside the brush radius.
- `TreeDozerToggleSystem.cs`: the toggle key binding.
- `TreeDozerUISystem.cs`: bindings between C# and the UI module.
- `UI/`: the React/TypeScript module that adds the TreeDozer section to the bulldozer panel.

## License

MIT, see [LICENSE](LICENSE). Parts of the UI integration are adapted from yenyang's Better Bulldozer, see [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).

## Support

If TreeDozer saves you some time, you can [buy me a coffee](https://ko-fi.com/zakkarija).
