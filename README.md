# Edz Editor Mods

Two small editor mods for Unity's **Project window**. They only run in the editor and add nothing to your builds.

- **Folder Colors**: give any folder a colour so you can spot it at a glance.
- **Project Navigator**: folder bookmarks plus browser-style back and forward through the assets you select.

Built and tested on Unity 6.4 (6000.4). They should work on any Unity 6.

## Install

1. In Unity, open **Window > Package Manager**.
2. Click **+** at the top left and choose **Install package from git URL...**
3. Paste this and click **Install**:

   ```
   https://github.com/edwarddewolf/edz-unity-sharables.git
   ```

To install a fixed version, add a tag to the end, for example `...edz-unity-sharables.git#v1.0.0`.

To remove it, select **Edz Editor Mods** in Package Manager and click **Remove**.

## Folder Colors

Right-click a folder in the Project window and open **Folder Color**:

- **Set Color...** opens a palette. Pick a colour and the folder icon takes it.
- **Clear Color** removes it.
- **Apply to Children** gives every subfolder the same colour.
- **Clear from Children** removes the colour from every subfolder.

Colours are saved per project in `ProjectSettings/FolderColors.json`. They are stored by folder GUID, so renaming or moving a folder keeps its colour. Commit that file if you want your team to see the same colours.

## Project Navigator

A small bar appears in the Project window's toolbar, just right of the **+** button. It holds **‹ ›** arrows, then one button per bookmarked folder.

### Folder bookmarks
- Right-click a folder and choose **Bookmark** to add a button for it.
- Click a bookmark to jump to that folder and show its contents.
- Right-click a bookmark and choose **Delete Bookmark** to remove it. A bookmark whose folder was deleted shows greyed out as "Missing folder", so you can still remove it.
- Bookmarks are saved per project in `ProjectSettings/FolderBookmarks.json`, by folder GUID, so renaming or moving a folder keeps the bookmark.

### Back and forward
Every time you select a project asset (not a Hierarchy object), it becomes a step in a history, like a web browser. It's handy for clicking from one ScriptableObject into another it references, and then getting back.

- The **‹ ›** buttons. They are greyed out when there is nowhere to go, and their tooltip names the target.
- **Alt+Left** and **Alt+Right**. You can rebind them in **Edit > Shortcuts**, under **EdzUtils**.
- Your mouse's thumb buttons while the pointer is over the Inspector or Project window (Windows only).

If you go back and then select something new, the forward steps are dropped. The history keeps the last 50 steps, survives script recompiles, and is cleared when Unity closes.

### Good to know
Unity has no official way to add things to the Project window's toolbar, so the bar is placed on top of it. A future Unity version could shift it slightly. If anything goes wrong, the mod logs an error tagged `[ProjectNav]` and the editor carries on without the bar.

## Logging
Project Navigator logs warnings and errors with the tag `[ProjectNav]`, so you can filter the Console on it.
