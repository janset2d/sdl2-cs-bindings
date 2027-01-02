# Playground

Small programs that show how to use the Janset.SDL packages. Take one, run it, change it.

You need the [.NET SDK](https://dotnet.microsoft.com/download), version 10 or newer, and nothing else: the packages come from
nuget.org and bring SDL with them.

```bash
git clone https://github.com/janset2d/sdl2-cs-bindings.git
cd sdl2-cs-bindings/playground/sdl2/Pong
dotnet run
```

Run `dotnet run` inside the folder of the program. From the top folder of the repository, .NET asks for the newer SDK that
the libraries themselves are built with.

## What do you want to learn?

| Program | Shows | Packages |
|---|---|---|
| [Sketch](sdl2/Sketch/) | Draw with the mouse or a game controller, and read keys | Core |
| [Viewer](sdl2/Viewer/) | Open any picture, play a GIF, take a dropped file, save a PNG | Core, Image |
| [Sounds](sdl2/Sounds/) | Play music and effects at once, left and right, and see the sound | Core, Mixer |
| [Typing](sdl2/Typing/) | Make a text box: typing, line breaks, bold, paste | Core, Ttf |
| [Clock](sdl2/Clock/) | Draw circles, thick lines and polygons | Core, Gfx |
| [Chat](sdl2/Chat/) | Let programs talk to each other over TCP | Net |
| [Pong](sdl2/Pong/) | A whole small game: window, keys, movement, shapes, text and sound | Core, Gfx, Ttf |

Each program starts in its `Program.cs`, which reads from top to bottom.

### Sketch

You see a pen that draws a flower in the colours of the rainbow. When you begin to draw, the paper is yours.

| Do | Happens |
|---|---|
| Hold the left mouse button and move | draws |
| Hold the right one | erases |
| Turn the mouse wheel | makes the pen thicker or thinner |
| Game controller: A and the left stick | draws as well |
| C | clears the paper |
| Another key | the title names it |
| Esc | ends |

### Viewer

You see a boat at dusk, and the water moves. Then bring your own picture: PNG, JPEG, WebP, AVIF, TIFF, BMP or GIF.

| Do | Happens |
|---|---|
| Drop a file on the window | shows it; the title has its name and size |
| Turn the mouse wheel | zooms |
| S | saves what you see as `viewer.png` in the folder where you started the program |
| Esc | ends |

### Sounds

You hear quiet music that repeats. You see three pads and a white line over them, which draws everything that you hear as a wave.

| Do | Happens |
|---|---|
| Click a pad, or press 1, 2, 3 | plays a drum, a clap or a bell; the pad is bright as long as it sounds |
| Click further left or right | the sound is louder on that side |
| M | pauses the music and lets it go on |
| Turn the mouse wheel | makes the music louder or quieter |
| Esc | ends |

### Typing

You see a Turkish proverb, and the cursor waits behind it. Type in English, Turkish, Russian and many other European languages.

| Do | Happens |
|---|---|
| Ctrl+V, on a Mac also Command+V | pastes |
| F1, F2 | bold, italic |
| F3 | puts the text on the left, in the middle or on the right |
| Esc | ends |

### Clock

You see the time of your machine. A yellow field grows with each second and begins anew with each minute. Esc ends.

### Chat

Start it in one terminal: it waits for others. Start it again in a second and a third terminal: each one finds the first. What you type
in one appears in all the others, with the name of who wrote it. There is room for 15 guests. An empty line ends the program.

SDL_net opens its door to the whole network, not only to your machine, so Windows may ask whether you allow that. You can refuse:
programs on the same machine reach each other without it.

### Pong

| Key | Does |
|---|---|
| W, S | move the left paddle |
| Up, Down | move the right paddle; the computer plays it until you press one of them |
| Space | serves, and starts a new game after somebody has 11 points |
| Esc | ends |

You see two paddles, a yellow ball and the score. You hear a high tone when a paddle hits the ball, a lower one when the
ball hits the top or the bottom, and a long low one for each point. The program calculates the tones itself.

## With packages that you built yourself

After a [local setup](../docs/engineering/developing.md#fresh-clone-and-package-first-setup) the programs can use those
packages:

```bash
dotnet run -p:UseLocalPackages=true
```

For an IDE, put the same switch into `playground/Directory.Build.props.user`, which git ignores. Pong prints the
version that it runs with.

```xml
<Project>
  <PropertyGroup>
    <UseLocalPackages>true</UseLocalPackages>
  </PropertyGroup>
</Project>
```

## For who adds a program

Add it to `Playground.slnx` too: CI builds only what stands there. An IDE opens all programs with that file.
