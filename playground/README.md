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
| [Pong](sdl2/Pong/) | A whole small game: window, keys, movement, shapes, text and sound | Core, Gfx, Ttf |

### Pong

| Key | Does |
|---|---|
| W, S | move the left paddle |
| Up, Down | move the right paddle; the computer plays it until you press one of them |
| Space | serves, and starts a new game after somebody has 11 points |
| Esc | ends |

You see two paddles, a yellow ball and the score. You hear a high tone when a paddle hits the ball, a lower one when the
ball hits the top or the bottom, and a long low one for each point. The program calculates the tones itself.

Start reading in [Program.cs](sdl2/Pong/Program.cs).

## With packages that you built yourself

After a [local setup](../docs/engineering/developing.md#fresh-clone-and-package-first-setup) the programs can use those
packages:

```bash
dotnet run -p:UseLocalPackages=true
```

For an IDE, put the same switch into `playground/Directory.Build.props.user`, which git ignores. The program prints the
version that it runs with.

```xml
<Project>
  <PropertyGroup>
    <UseLocalPackages>true</UseLocalPackages>
  </PropertyGroup>
</Project>
```
