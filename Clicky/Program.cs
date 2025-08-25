using System.Numerics;

Raylib.InitWindow(1366, 768, "Clicky");
Raylib.SetTargetFPS(60);

var btnRect = new Rectangle(64, 768 - 128 - 64, 1366 - 128, 128);
var btnLatch = false;
long count = 0;

while (!Raylib.WindowShouldClose())
{
    var mPos = Raylib.GetMousePosition();
    var btnHover = Contains(btnRect, mPos);
    var btnClick = btnHover && Raylib.IsMouseButtonDown(MouseButton.Left);

    if (btnClick)
    {
        if (!btnLatch) count++;
        btnLatch = true;
    }
    else
    {
        btnLatch = false;
    }

    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.Black);
    Raylib.DrawText($"{Raylib.GetFPS()} FPS", 16, 16, 16, Color.White);

    var countText = count.ToString();
    var countWidth = Raylib.MeasureText(countText, 64);
    Raylib.DrawText(countText, (1366 - countWidth) / 2, 128, 64, Color.White);

    if (btnHover)
    {
        var color = btnClick ? Color.Gray : Color.DarkGray;
        Raylib.DrawRectangleV(btnRect.Position, btnRect.Size, color);
    }

    var btnTextWidth = Raylib.MeasureText("Click Me", 32);
    Raylib.DrawText("Click Me", (1366 - btnTextWidth) / 2, 768 - 128 - 16, 32, Color.White);
    Raylib.DrawRectangleLinesEx(btnRect, 4, Color.White);

    Raylib.EndDrawing();
}

static bool Contains(Rectangle rect, Vector2 pos)
{
    return pos.X > rect.X && pos.X < rect.X + rect.Width && pos.Y > rect.Y && pos.Y < rect.Y + rect.Height;
}