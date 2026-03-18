# John Conway's Game of Life

A long, long time ago ...

Playing with John Conway's Game of Life. A C# implementation of [Conway's Game of Life](https://en.wikipedia.org/wiki/Conway%27s_Game_of_Life) using `System.Windows.Forms`, runnable on Linux via Mono.

Refactored using [Google's Antigravity](https://antigravity.google/download/linux).
---

### Dependencies

```bash
sudo apt update
sudo apt install mono-complete
```
---

## Build

```bash
mcs -r:System.Windows.Forms -r:System.Drawing life.cs
```

---

## Run

```bash
mono life.exe
```

You can also pass an optional grid size argument (default is 40):

```bash
mono life.exe 60
```

---

## Controls

| Action | Effect |
|--------|--------|
| **Left-click** a cell | Toggle cell alive/dead |
| **⏯ Step** button | Advance one generation |
| **▶ Play / ⏹ Stop** button | Start/stop auto-play |
| **🎲 Random** button (left-click) | Randomize the grid |
| **🎲 Random** button (right-click) | Clear the grid |
| **Right-click drag** on cells | Enter paint mode (draw alive cells) |

---

## Screenshots

![demo](life.gif)