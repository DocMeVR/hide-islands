# DocMe Hide Mesh Islands

Hides small parts of a VRChat avatar mesh without touching the model file: a highlight that sits over a new eye, a sticker, a decoration you never wanted. Nothing is lost, and everything can be brought back.

## Install

Add the DocMe Tools listing to the VRChat Creator Companion: https://docmevr.github.io/vpm, then add **DocMe Hide Mesh Islands** to your project. The DocMe Eye Installer depends on this package, so VCC installs it alongside.

## Use

1. Open **Tools > DocMe > Hide Mesh Islands** and pick the avatar (the selected one is offered).
2. Press **Select parts to hide** and click parts in the Scene view. Each click selects one connected piece, shown in red; a second click unselects it.
3. Press **Hide selected parts** (or Enter in the Scene view). The parts are hidden in one go.
4. **Undo last** takes back the last selection, or the last hidden part when nothing is selected. **Show all** brings everything back.

A message that has a fix in the guide (a missed click, a part too big to hide) shows a **How to fix** button that opens it on docme.dev.

Hidden parts are folded away by a blendshape on a copy of the mesh, so the original mesh asset stays untouched. If another blendshape pulls a folded part back into view, turn on *Delete hidden parts instead of folding them* under Advanced.

The avatar remembers what was hidden. If the model file is reimported (after an edit in Blender, say), the hidden parts are rebuilt on the new mesh automatically; turn that off under Advanced if you prefer to do it by hand.

Generated meshes are written to `Assets/DocMe Generated/Meshes`.

### Cleaning up

A face copy with many blendshapes can be hundreds of MB. Mesh files that Show all, a new hide or an undo leave unused stay until Unity next starts, so Undo keeps working. Then the ones no scene, prefab or animation in the project uses are deleted. Files left by a deleted avatar copy wait for the menu below.

**Tools > DocMe > Delete Unused Generated Meshes** finds the files nothing in the project uses, says how much space they take, and asks before deleting them. It skips the files from the current session, and it only looks in the folders the DocMe eye and hide tools write to.

## Language

The window shows English or Japanese. It follows your PC's language until you pick one at the top of the window. With an NDMF tool installed (Modular Avatar, AvatarDoc) it shares that tool's language setting.

## For tool authors

The package also carries the mesh library the DocMe Eye Installer is built on: island flood fill, scene picking, pick storage that survives a reimport, and the reimport watcher. A tool that builds on top of a hidden mesh registers an `IReapplyHandler` and, if it owns vertices a click must not hide, adds a function to `HideIslandsCore.ProtectedVertices`.

## License

MIT. See `LICENSE.md`.
