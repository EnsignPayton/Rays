using System.Reflection;
using Raylib_cs;
using VSort;

Raylib.InitWindow(
    Constants.WindowWidth,
    Constants.WindowHeight,
    Assembly.GetEntryAssembly()?.GetName().Name ?? string.Empty);
Raylib.SetTargetFPS(240);

bool wasKeyPressed = false;
bool shouldUpdate = true;

using var context = new SortContext();
while (!Raylib.WindowShouldClose())
{
    if (shouldUpdate)
    {
        context.Update();
    }

    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.Black);
    context.Draw();
    Raylib.EndDrawing();

    if (!wasKeyPressed && Raylib.IsKeyPressed(KeyboardKey.Space))
    {
        wasKeyPressed = true;
        shouldUpdate = !shouldUpdate;
    }
    else if (wasKeyPressed && !Raylib.IsKeyPressed(KeyboardKey.Space))
    {
        wasKeyPressed = false;
    }
}
