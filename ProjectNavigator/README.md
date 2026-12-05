# Project Navigator

Folder bookmarks plus browser-style back and forward through the assets you select, in Unity's Project window toolbar.

## Install

1. In Unity, open **Window > Package Manager**.
2. Click **+** at the top left and choose **Install package from git URL...**
3. Paste this and click **Install**:

   ```
   https://github.com/edwarddewolf/edz-unity-sharables.git?path=/ProjectNavigator
   ```

To install a fixed version, add its tag to the end, for example `...?path=/ProjectNavigator#project-navigator/v1.0.0` (once that release exists). To remove it, select it in Package Manager and click **Remove**.

Editor only: it adds nothing to your builds. Built and tested on Unity 6.4 (6000.4); it should work on any Unity 6.

## How to use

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
Unity has no official way to add things to the Project window's toolbar, so the bar is placed on top of it. A future Unity version could shift it slightly. If anything goes wrong, the mod logs an error tagged `[ProjectNav]` (filter the Console on it) and the editor carries on without the bar.
