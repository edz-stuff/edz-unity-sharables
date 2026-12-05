# Folder Colors

Give any folder in Unity's Project window a colour so you can spot it at a glance.

## Install

1. In Unity, open **Window > Package Manager**.
2. Click **+** at the top left and choose **Install package from git URL...**
3. Paste this and click **Install**:

   ```
   https://github.com/edwarddewolf/edz-unity-sharables.git?path=/FolderColors
   ```

To install a fixed version, add its tag to the end, for example `...?path=/FolderColors#folder-colors/v1.0.0` (once that release exists). To remove it, select it in Package Manager and click **Remove**.

Editor only: it adds nothing to your builds. Built and tested on Unity 6.4 (6000.4); it should work on any Unity 6.

## How to use

Right-click a folder in the Project window and open **Folder Color**:

- **Set Color...** opens a palette. Pick a colour and the folder icon takes it.
- **Clear Color** removes it.
- **Apply to Children** gives every subfolder the same colour.
- **Clear from Children** removes the colour from every subfolder.

Colours are saved per project in `ProjectSettings/FolderColors.json`. They are stored by folder GUID, so renaming or moving a folder keeps its colour. Commit that file if you want your team to see the same colours.
