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
    private Vector2 tileBounds;
    private Vector2 pillarSize;
    private Vector2 leftPillar;
    private Vector2 rightPillar;

    // Keep the pieces in arrays so loops can check and draw them.
    private Crate[] crates = new Crate[4];
    private Dock[] docks = new Dock[4];

    // An index of -1 means there is no selected or sliding crate.
    private int selectedCrate;
    private int slidingCrate;
    private Vector2 slideTarget;
    private Vector2 slideDirection;
    private float slideSpeed = 480f;

    private int moveLimit = 16;
    private int movesUsed;
    private int cratesDocked;
    private bool won;
    private bool lost;
    private string message = "";

    public void Setup()
    {
        // Set the window size and place the starting pieces.
        Window.SetTitle("Ice Freight");
        Window.SetSize(800, 600);
        ResetBoard();
    }

    public void Update()
    {
        // Check R first so the player can restart after a win or loss.
        if (Input.IsKeyboardKeyPressed(KeyboardKey.R))
        {
            ResetBoard();
        }

        if (!won && !lost)
        {
            // Finish the current slide before reading another move.
            if (slidingCrate >= 0)
            {
                MoveCrate(Time.DeltaTime);
            }
            else
            {
                ReadPlayerInput();
            }
        }

        DrawScene();
    }

    private void ResetBoard()
    {
        boardSize = new Vector2(columns * tileSize, rows * tileSize);
        tileBounds = new Vector2(tileSize, tileSize);
        pillarSize = new Vector2(tileSize, tileSize * 2);
        leftPillar = TilePosition(3, 3);
        rightPillar = TilePosition(6, 3);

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

        // Clear the selection, moves, and result for a fresh game.
        selectedCrate = -1;
        slidingCrate = -1;
        movesUsed = 0;
        cratesDocked = 0;
        won = false;
        lost = false;
        message = "Match each crate to its numbered dock.";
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

        // Use one of four directions for each arrow-key press.
        Vector2 direction = Vector2.Zero;

        if (Input.IsKeyboardKeyPressed(KeyboardKey.Left))
        {
            direction = -Vector2.UnitX;
        }
        else if (Input.IsKeyboardKeyPressed(KeyboardKey.Right))
        {
            direction = Vector2.UnitX;
        }
        else if (Input.IsKeyboardKeyPressed(KeyboardKey.Up))
        {
            direction = -Vector2.UnitY;
        }
        else if (Input.IsKeyboardKeyPressed(KeyboardKey.Down))
        {
            direction = Vector2.UnitY;
        }

        if (selectedCrate >= 0 && direction != Vector2.Zero)
        {
            StartSlide(direction);
        }
    }

    private void SelectCrate(Vector2 mousePosition)
    {
        // Clear the old highlight before checking the clicked tile.
        selectedCrate = -1;
        message = "Click a crate that still needs to be docked.";

        for (int i = 0; i < crates.Length; i++)
        {
            Crate crate = crates[i];
            if (!crate.isDocked && IsPointInTile(mousePosition, crate.position))
            {
                selectedCrate = i;
                message = $"Crate {crate.dockIndex + 1} selected. Tap an arrow key.";
                break;
            }
        }
    }

    private bool IsPointInTile(Vector2 point, Vector2 tilePosition)
    {
        return point.X >= tilePosition.X && point.X < tilePosition.X + tileSize
            && point.Y >= tilePosition.Y && point.Y < tilePosition.Y + tileSize;
    }

    private void StartSlide(Vector2 direction)
    {
        Crate crate = crates[selectedCrate];
        Vector2 matchingDock = docks[crate.dockIndex].position;
        Vector2 target = crate.position;
        Vector2 step = direction * tileSize;
        Vector2 nextTile = target + step;

        // Find the last clear tile before animating the slide.
        // Only the matching dock stops the crate early.
        while (CanEnterTile(nextTile, selectedCrate))
        {
            target = nextTile;
            if (target == matchingDock)
            {
                break;
            }

            nextTile += step;
        }

        if (target == crate.position)
        {
            message = "Blocked. Try another direction.";
        }
        else
        {
            slideTarget = target;
            slideDirection = Vector2.Normalize(target - crate.position);
            slidingCrate = selectedCrate;
            movesUsed++;
            message = $"Crate {crate.dockIndex + 1} sliding...";
        }
    }

    private bool CanEnterTile(Vector2 position, int movingIndex)
    {
        // Check all four sides against the wall of the warehouse.
        if (position.X < boardOrigin.X || position.X + tileSize > boardOrigin.X + boardSize.X
            || position.Y < boardOrigin.Y || position.Y + tileSize > boardOrigin.Y + boardSize.Y)
        {
            return false;
        }

        if (RectanglesOverlap(position, tileBounds, leftPillar, pillarSize)
            || RectanglesOverlap(position, tileBounds, rightPillar, pillarSize))
        {
            return false;
        }

        // Docked crates also block slides.
        for (int i = 0; i < crates.Length; i++)
        {
            if (i != movingIndex && RectanglesOverlap(position, tileBounds, crates[i].position, tileBounds))
            {
                return false;
            }
        }

        return true;
    }

    private bool RectanglesOverlap(Vector2 positionA, Vector2 sizeA, Vector2 positionB, Vector2 sizeB)
    {
        // A collision needs overlap on both axes. Tile edges can touch.
        return positionA.X < positionB.X + sizeB.X && positionA.X + sizeA.X > positionB.X
            && positionA.Y < positionB.Y + sizeB.Y && positionA.Y + sizeA.Y > positionB.Y;
    }

    private void MoveCrate(float deltaTime)
    {
        Crate crate = crates[slidingCrate];
        Vector2 remaining = slideTarget - crate.position;
        float distanceThisFrame = slideSpeed * deltaTime;

        // Snap to the target if this frame would carry the crate past it.
        if (remaining.Length() > distanceThisFrame)
        {
            crate.position += slideDirection * distanceThisFrame;
        }
        else
        {
            crate.position = slideTarget;
            slidingCrate = -1;
            message = "Tap an arrow to slide again, or click another crate.";

            // Lock the crate once it reaches its own dock.
            if (crate.position == docks[crate.dockIndex].position)
            {
                crate.isDocked = true;
                cratesDocked++;
                selectedCrate = -1;
                message = $"Crate {crate.dockIndex + 1} docked. Click another crate.";
            }

            // Check for a win first so docking on the final move still wins.
            if (cratesDocked == crates.Length)
            {
                won = true;
                message = "YOU WIN! All four crates docked. Press R to restart.";
            }
            else if (movesUsed >= moveLimit)
            {
                lost = true;
                message = "YOU LOSE! Out of moves. Press R to restart.";
            }
        }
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

        Draw.FillColor = new Color(65, 91, 111);
        Draw.LineSize = 0;
        Draw.Rectangle(leftPillar.X, leftPillar.Y, pillarSize.X, pillarSize.Y);
        Draw.Rectangle(rightPillar.X, rightPillar.Y, pillarSize.X, pillarSize.Y);

        // Draw the docks first so crates appear on top.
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
        Text.Draw($"Moves: {movesUsed}/{moveLimit}     Docked: {cratesDocked}/{crates.Length}", new Vector2(150, 49));
        Text.Draw("Click a crate. Tap an arrow to slide. R restarts.", new Vector2(150, 78));
        Text.Draw(message, new Vector2(150, 541));
    }
}

public class Crate
{
    public Vector2 position;
    public int dockIndex;
    public bool isDocked;

    public Crate(Vector2 position, int dockIndex)
    {
        this.position = position;
        this.dockIndex = dockIndex;
        isDocked = false;
    }

    public void DrawCrate(float tileSize, Color color, bool isSelected)
    {
        Draw.FillColor = color;
        Draw.LineColor = Color.DarkGray;
        Draw.LineSize = 2;

        // A thicker outline shows the selected crate.
        if (isSelected)
        {
            Draw.LineColor = Color.Black;
            Draw.LineSize = 4;
        }

        Draw.Rectangle(position.X + 5, position.Y + 5, tileSize - 10, tileSize - 10);
        Text.Draw($"{dockIndex + 1}", position + new Vector2(17, 12));

        if (isDocked)
        {
            Draw.FillColor = new Color(48, 160, 86);
            Draw.LineSize = 0;
            Draw.Circle(position.X + 36, position.Y + 36, 4);
        }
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
