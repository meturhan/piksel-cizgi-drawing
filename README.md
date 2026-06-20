# Piksel Çizgi — Pixel-Level Drawing Canvas

**A C# WinForms pixel-level drawing application that lets you draw lines on a canvas using mouse events, with a custom linked list structure for storing drawing history.**

![Language](https://img.shields.io/badge/language-C%23-blue)
![Platform](https://img.shields.io/badge/platform-.NET%20WinForms-green)
![IDE](https://img.shields.io/badge/IDE-Visual%20Studio%202008-9cf)

---

## Overview

Piksel Çizgi (Turkish for "Pixel Line") is a university project from **May 2008** (Sakarya University, Computer Science) that implements a **pixel-level drawing canvas**. Unlike standard WinForms drawing that uses high-level `Graphics.DrawLine()`, this application draws lines **one pixel at a time** onto a `PictureBox` control.

The project demonstrates:
- **Mouse event handling** (`MouseDown`, `MouseMove`) for capturing drawing input
- **Pixel-level line drawing** using a custom Bresenham-like algorithm
- **Custom linked list data structure** (`MetLine`) for storing drawing history with color information
- **Bitmap pixel manipulation** via `Bitmap.SetPixel()`

---

## Features

- **✏️ Mouse drawing** — click and drag to draw lines on the canvas
- **🔲 Pixel-level rendering** — each point drawn as a single pixel using a 1×1 Bitmap
- **📐 Custom line algorithm** — slope-based interpolation drawing pixel by pixel
- **🧱 MetLine struct** — custom doubly-linked list for storing drawing history (point, color, previous/next pointers)
- **🖼️ PictureBox canvas** — drawing surface hosted in a PictureBox control

---

## How It Works

### Line Drawing Algorithm

The `CizCizgi(p1, p2, kont)` method implements a **pixel-by-pixel line drawing algorithm**:

1. **Calculate deltas**: `x = |p1.X - p2.X|`, `y = |p1.Y - p2.Y|`
2. **Compute slope ratio**: `artim = y / x` (or `x / y` for steep slopes)
3. **Draw pixels**:
   - For shallow slopes (`artim < 1`): iterate X, accumulate Y fractionally
   - For steep slopes (`artim >= 1`): iterate Y, accumulate X fractionally
   - Each pixel drawn using `Graphics.DrawImage(b, point)` where `b` is a 1×1 red Bitmap

```csharp
Bitmap b = new Bitmap(1, 1);
b.SetPixel(0, 0, Color.Red);

while (cP.X != p2.X && cP.Y != p2.Y)
{
    g.DrawImage(b, cP);     // Draw one pixel
    deger += artim;         // Accumulate fractional step
    
    if (deger >= 1)
    {
        deger -= 1;
        // Adjust Y (or X for steep slopes)
    }
    // Increment/decrement primary axis toward target
}
```

### Mouse Interaction

Drawing is triggered by mouse events:

```csharp
// On MouseDown: record the starting point
pictureBox1_MouseDown → stores p1

// On MouseMove: if drag is active, draw line from p1 to current position
pictureBox1_MouseMove → calls CizCizgi(p1, p2, pictureBox1)
```

### MetLine Data Structure

```csharp
public class MetLine
{
    Point p;        // The pixel coordinate
    Color c;        // Current color
    MetLine sonraki; // Next node (forward pointer)
    MetLine onceki;  // Previous node (backward pointer)
    Color oc;       // Original color
}
```

This is a **doubly-linked list** that stores each drawn pixel with:
- Position (`Point p`)
- Color info (`Color c`, `Color oc` — current and original)
- Forward and backward pointers for navigation (`sonraki`/`onceki`)

---

## Project Structure

```
pikselCizgi/
├── Form1.cs              # Main form with drawing logic (175 lines)
├── Form1.Designer.cs     # WinForms designer code
├── Form1.resx            # Form resources
├── Program.cs            # Application entry point
├── pikselCizgi.csproj    # Project file
└── Properties/           # Assembly info
pikselCizgi.sln           # Visual Studio solution file
```

---

## Building & Running

1. **Prerequisites**: .NET Framework 2.0+, Visual Studio 2008+
2. Open `pikselCizgi.sln` in Visual Studio
3. Build and run (F5)
4. Click and drag on the canvas to draw pixel-level lines

---

## Concepts Demonstrated

| Concept | Implementation |
|---------|---------------|
| **Pixel-Level Drawing** | 1×1 Bitmap used to draw individual pixels on a Graphics surface |
| **Mouse Event Handling** | `MouseDown`/`MouseMove` for interactive drawing input |
| **Line Rasterization** | Slope-based incremental pixel positioning algorithm |
| **Linked List (Doubly)** | `MetLine` class with `sonraki`/`onceki` pointers for pixel history |
| **Bitmap Manipulation** | `SetPixel()` on a Bitmap object |
| **WinForms Graphics** | `CreateGraphics()`, `DrawImage()` for custom rendering |

---

## License

Academic project — provided as-is for educational purposes.
