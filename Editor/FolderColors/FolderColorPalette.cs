using UnityEngine;

namespace EdzUtils
{
    public static class FolderColorPalette
    {
        public const int Columns = 8;

        public static readonly Color[] Colors = new Color[]
        {
            // Row 1: Reds → Yellows
            new Color(0.91f, 0.30f, 0.24f),  // Red
            new Color(0.75f, 0.22f, 0.17f),  // Scarlet
            new Color(1.00f, 0.42f, 0.42f),  // Coral
            new Color(0.98f, 0.55f, 0.38f),  // Salmon
            new Color(0.90f, 0.49f, 0.13f),  // Orange
            new Color(0.95f, 0.61f, 0.07f),  // Amber
            new Color(0.95f, 0.77f, 0.06f),  // Yellow
            new Color(1.00f, 0.84f, 0.00f),  // Gold

            // Row 2: Greens → Cyans
            new Color(0.80f, 0.86f, 0.22f),  // Lime
            new Color(0.18f, 0.80f, 0.44f),  // Green
            new Color(0.00f, 0.78f, 0.33f),  // Emerald
            new Color(0.00f, 0.90f, 0.63f),  // Mint
            new Color(0.10f, 0.74f, 0.61f),  // Teal
            new Color(0.00f, 0.74f, 0.83f),  // Cyan
            new Color(0.31f, 0.76f, 0.97f),  // Sky
            new Color(0.00f, 0.65f, 1.00f),  // Azure

            // Row 3: Blues → Pinks
            new Color(0.20f, 0.60f, 0.86f),  // Blue
            new Color(0.16f, 0.50f, 0.73f),  // Indigo
            new Color(0.40f, 0.35f, 0.80f),  // Iris
            new Color(0.61f, 0.35f, 0.71f),  // Purple
            new Color(0.56f, 0.27f, 0.68f),  // Violet
            new Color(0.70f, 0.62f, 0.86f),  // Lavender
            new Color(0.88f, 0.25f, 0.98f),  // Magenta
            new Color(0.91f, 0.12f, 0.39f),  // Pink

            // Row 4: Warm neutrals → Cool neutrals
            new Color(0.96f, 0.56f, 0.69f),  // Rose
            new Color(0.69f, 0.19f, 0.38f),  // Maroon
            new Color(0.47f, 0.33f, 0.28f),  // Brown
            new Color(0.84f, 0.80f, 0.78f),  // Tan
            new Color(0.60f, 0.60f, 0.20f),  // Olive
            new Color(0.38f, 0.49f, 0.55f),  // Slate
            new Color(0.56f, 0.64f, 0.68f),  // Steel
            new Color(0.33f, 0.38f, 0.44f),  // Charcoal
        };

        public static readonly string[] Names = new string[]
        {
            "Red",     "Scarlet", "Coral",   "Salmon",
            "Orange",  "Amber",   "Yellow",  "Gold",
            "Lime",    "Green",   "Emerald", "Mint",
            "Teal",    "Cyan",    "Sky",     "Azure",
            "Blue",    "Indigo",  "Iris",    "Purple",
            "Violet",  "Lavender","Magenta", "Pink",
            "Rose",    "Maroon",  "Brown",   "Tan",
            "Olive",   "Slate",   "Steel",   "Charcoal",
        };

        public static Color GetColor(int index)
        {
            if (index < 0 || index >= Colors.Length)
                return Color.white;

            return Colors[index];
        }

        public static string GetName(int index)
        {
            if (index < 0 || index >= Names.Length)
                return "Unknown";

            return Names[index];
        }
    }
}
