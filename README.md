# Battleships (C#)

A console Battleships game in C#. Made locally and uploaded here.

## How to play

Ships are placed randomly on a 10x10 grid. Type a coordinate like `A5` to shoot.

- `~` water
- `/` hit but ship still alive
- `\` destroyed ship (shows red)
- `O` miss, or water revealed around a sunken ship

You win when all ships are gone.

## Ships

- 1x size 4
- 2x size 3
- 2x size 2

## Run

```bash
dotnet run
```

## Files

- `Ship.cs` — ship class, handles orientation and coordinates
- `Battlefield.cs` — all the game logic, placement, shooting, etc
- `Program.cs` — just the game loop
