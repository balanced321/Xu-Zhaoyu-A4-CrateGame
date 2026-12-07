using System;
using System.Numerics;

namespace MohawkGame2D;

public class Game
{
    // The board is 10 columns by 8 rows of 50-pixel tiles.
    private Vector2 boardOrigin = new Vector2(150, 114);
    private int columns = 10;
    private int rows = 8;
    private float tileSize = 50f;
    private Vector2 boardSize;

    public void Setup()
    {
        Window.SetTitle("Ice Freight");
        Window.SetSize(800, 600);
        boardSize = new Vector2(columns * tileSize, rows * tileSize);
    }

    public void Update()
    {
        DrawScene();
    }

    private void DrawScene()
    {
        Window.ClearBackground(new Color(246, 249, 252));
        Draw.FillColor = new Color(222, 239, 247);
        Draw.LineColor = new Color(97, 133, 156);
        Draw.LineSize = 2;
        Draw.Rectangle(boardOrigin.X, boardOrigin.Y, boardSize.X, boardSize.Y);

        // The grid shows where crates can stop and turn.
        Draw.LineColor = new Color(179, 204, 221);
        Draw.LineSize = 1;

        for (int column = 1; column < columns; column++)
        {
            float x = boardOrigin.X + column * tileSize;
            Draw.Line(x, boardOrigin.Y, x, boardOrigin.Y + boardSize.Y);
        }

        for (int row = 1; row < rows; row++)
        {
            float y = boardOrigin.Y + row * tileSize;
            Draw.Line(boardOrigin.X, y, boardOrigin.X + boardSize.X, y);
        }

        Text.Draw("ICE FREIGHT", new Vector2(150, 20));
    }
}
