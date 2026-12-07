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

    private Crate[] crates = new Crate[4];
    private Dock[] docks = new Dock[4];

    // An index of -1 means there is no selected crate.
    private int selectedCrate;

    private string message = "";

    public void Setup()
    {
        Window.SetTitle("Ice Freight");
        Window.SetSize(800, 600);
        ResetBoard();
    }

    public void Update()
    {
        ReadPlayerInput();
        DrawScene();
    }

    private void ResetBoard()
    {
        boardSize = new Vector2(columns * tileSize, rows * tileSize);

        // Tile coordinates start at the upper-left corner of the board.
        docks[0] = new Dock(TilePosition(9, 2), new Color(250, 179, 126), 1);
        docks[1] = new Dock(TilePosition(0, 6), new Color(116, 211, 185), 2);
        docks[2] = new Dock(TilePosition(7, 7), new Color(245, 216, 114), 3);
        docks[3] = new Dock(TilePosition(2, 0), new Color(194, 174, 242), 4);

        // Each crate stores the index of its matching dock.
        crates[0] = new Crate(TilePosition(2, 2), 0);
        crates[1] = new Crate(TilePosition(4, 5), 1);
        crates[2] = new Crate(TilePosition(8, 1), 2);
        crates[3] = new Crate(TilePosition(9, 5), 3);

        selectedCrate = -1;
        message = "No crate selected.";
    }

    private Vector2 TilePosition(int column, int row)
    {
        return boardOrigin + new Vector2(column * tileSize, row * tileSize);
    }

    private void ReadPlayerInput()
    {
        if (Input.IsMouseButtonPressed(MouseButton.Left))
        {
            SelectCrate(Input.GetMousePosition());
        }
    }

    private void SelectCrate(Vector2 mousePosition)
    {
        selectedCrate = -1;
        message = "No crate selected.";

        for (int i = 0; i < crates.Length; i++)
        {
            Crate crate = crates[i];
            if (IsPointInTile(mousePosition, crate.position))
            {
                selectedCrate = i;
                message = $"Crate {crate.dockIndex + 1} selected.";
                break;
            }
        }
    }

    private bool IsPointInTile(Vector2 point, Vector2 tilePosition)
    {
        return point.X >= tilePosition.X && point.X < tilePosition.X + tileSize
            && point.Y >= tilePosition.Y && point.Y < tilePosition.Y + tileSize;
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

        for (int i = 0; i < docks.Length; i++)
        {
            docks[i].DrawDock(tileSize);
        }

        for (int i = 0; i < crates.Length; i++)
        {
            Crate crate = crates[i];
            crate.DrawCrate(tileSize, docks[crate.dockIndex].color, i == selectedCrate);
        }

        Text.Draw("ICE FREIGHT", new Vector2(150, 20));
        Text.Draw("Click a crate to highlight it.", new Vector2(150, 78));
        Text.Draw(message, new Vector2(150, 541));
    }
}

public class Crate
{
    public Vector2 position;
    public int dockIndex;

    public Crate(Vector2 position, int dockIndex)
    {
        this.position = position;
        this.dockIndex = dockIndex;
    }

    public void DrawCrate(float tileSize, Color color, bool isSelected)
    {
        Draw.FillColor = color;
        Draw.LineColor = Color.DarkGray;
        Draw.LineSize = 2;

        if (isSelected)
        {
            Draw.LineColor = Color.Black;
            Draw.LineSize = 4;
        }

        Draw.Rectangle(position.X + 5, position.Y + 5, tileSize - 10, tileSize - 10);
        Text.Draw($"{dockIndex + 1}", position + new Vector2(17, 12));
    }
}

public class Dock
{
    public Vector2 position;
    public Color color;
    public int number;

    public Dock(Vector2 position, Color color, int number)
    {
        this.position = position;
        this.color = color;
        this.number = number;
    }

    public void DrawDock(float tileSize)
    {
        Draw.FillColor = Color.OffWhite;
        Draw.LineColor = color;
        Draw.LineSize = 4;
        Draw.Rectangle(position.X + 5, position.Y + 5, tileSize - 10, tileSize - 10);
        Text.Draw($"{number}", position + new Vector2(17, 12));
    }
}
