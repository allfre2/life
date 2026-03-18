using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

public class Cell : PictureBox
{
    public bool IsAlive { get; private set; }
    public int Id { get; set; }

    public Cell() : base()
    {
    }

    public void Kill()
    {
        IsAlive = false;
        BackColor = Parent?.BackColor ?? SystemColors.Control;
    }

    public void Born()
    {
        IsAlive = true;
        BackColor = Color.Blue;
    }
}

public class GameOfLife : Form
{
    private Cell[] grid;
    private int gridSize;
    
    // UI Elements
    private Panel controlPanel;
    private Panel gridPanel;
    private Button btnStep;
    private Button btnPlayStop;
    private Button btnRandom;
    private Label infoLabel;

    // State
    private bool isPlaying;
    private bool isMouseDown;
    private bool isMouseEditing;
    private bool isFormClosing = false;

    // Rules
    private const int RuleSurviveMin = 2;
    private const int RuleSurviveMax = 3;
    private const int RuleBorn = 3;

    private Thread playThread;
    private static GameOfLife instance;

    public GameOfLife() : this(40)
    {
    }

    public GameOfLife(int size)
    {
        instance = this;
        gridSize = size;
        isPlaying = false;
        isMouseDown = false;
        isMouseEditing = false;
        
        Text = "John Conway's Game Of Life";
        FormClosing += (s, e) => { isFormClosing = true; };
        
        // Try to load and set the icon
        try
        {
            if (System.IO.File.Exists("hacker_game_of_life_patern_by_jrsall92-d4eme1m.png"))
            {
                using (Bitmap bmp = new Bitmap("hacker_game_of_life_patern_by_jrsall92-d4eme1m.png"))
                {
                    Icon = Icon.FromHandle(bmp.GetHicon());
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Could not load icon: " + ex.Message);
        }

        SetupUI();
        InitializeGrid();

        // Enable resizing
        this.Resize += OnFormResize;

        playThread = new Thread(PlayLoop) { IsBackground = true };
        playThread.Start();
    }

    private void SetupUI()
    {
        this.MinimumSize = new Size(300, 300);
        this.Size = new Size(800, 850); // Default larger size

        controlPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 60,
            BackColor = Color.LightGray
        };

        // Initialize Buttons with Symbols/Icons
        btnStep = new Button
        {
            Text = "⏯ Step", // Play/Pause symbol
            Size = new Size(80, 30),
            Location = new Point(10, 10),
            Cursor = Cursors.Hand,
            FlatStyle = FlatStyle.System
        };
        btnStep.Click += OnStepClicked;

        btnPlayStop = new Button
        {
            Text = "▶ Play", // Play symbol
            Size = new Size(80, 30),
            Location = new Point(100, 10),
            Cursor = Cursors.Hand,
            FlatStyle = FlatStyle.System
        };
        btnPlayStop.Click += OnPlayStopClicked;

        btnRandom = new Button
        {
            Text = "Random", // Dice symbol
            Size = new Size(90, 30),
            Location = new Point(190, 10),
            Cursor = Cursors.Hand,
            FlatStyle = FlatStyle.System
        };
        btnRandom.MouseDown += OnRandomStartMouseDown;

        infoLabel = new Label
        {
            Text = "L-Click: Toggle | R-Click Drag: Edit | R-Click Random: Clear",
            Location = new Point(290, 18),
            AutoSize = true,
            ForeColor = Color.DarkSlateGray
        };

        controlPanel.Controls.AddRange(new Control[] { btnStep, btnPlayStop, btnRandom, infoLabel });
        this.Controls.Add(controlPanel);

        gridPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = SystemColors.ControlDark
        };
        this.Controls.Add(gridPanel);
    }

    private void InitializeGrid()
    {
        grid = new Cell[gridSize * gridSize];
        Random random = new Random();
        
        for (int i = 0; i < gridSize * gridSize; ++i)
        {
            grid[i] = new Cell
            {
                Id = i,
                BorderStyle = BorderStyle.FixedSingle,
                Parent = gridPanel
            };

            grid[i].Click += OnCellClicked;
            grid[i].MouseDown += OnCellMouseDown;
            grid[i].MouseUp += OnCellMouseUp;
            grid[i].MouseEnter += OnCellMouseEnter;

            // Random initial state
            int randVal = random.Next(89);
            if ((randVal % 5) == 0 && randVal > 10)
            {
                grid[i].Born();
            }
            else
            {
                grid[i].Kill();
            }

            gridPanel.Controls.Add(grid[i]);
        }
        
        UpdateGridSizeAndLayout();
    }

    private void OnFormResize(object sender, EventArgs e)
    {
        UpdateGridSizeAndLayout();
    }

    private void UpdateGridSizeAndLayout()
    {
        if (gridPanel == null || grid == null) return;

        // Calculate maximum square size that fits in the panel
        int pWidth = gridPanel.Width;
        int pHeight = gridPanel.Height;
        int availableSpace = Math.Min(pWidth, pHeight) - 20; // 10px margin
        
        if (availableSpace <= 0) return;

        int cellSize = availableSpace / gridSize;
        int actualGridPxSize = cellSize * gridSize;

        // Center the grid in the panel
        int startX = (pWidth - actualGridPxSize) / 2;
        int startY = (pHeight - actualGridPxSize) / 2;

        gridPanel.SuspendLayout();

        for (int i = 0; i < gridSize * gridSize; i++)
        {
            int row = i / gridSize;
            int col = i % gridSize;

            grid[i].Size = new Size(cellSize, cellSize);
            grid[i].Location = new Point(startX + (col * cellSize), startY + (row * cellSize));
        }

        gridPanel.ResumeLayout();
    }

    private int CountAliveNeighbors(int index)
    {
        int count = 0;
        int row = index / gridSize;
        int col = index % gridSize;

        for (int r = row - 1; r <= row + 1; r++)
        {
            for (int c = col - 1; c <= col + 1; c++)
            {
                if (r == row && c == col) continue; // Skip self

                if (r >= 0 && r < gridSize && c >= 0 && c < gridSize)
                {
                    int neighborIndex = r * gridSize + c;
                    if (grid[neighborIndex].IsAlive)
                    {
                        count++;
                    }
                }
            }
        }
        return count;
    }

    private void OnRandomStartMouseDown(object sender, MouseEventArgs e)
    {
        if (isPlaying) return;

        if (e.Button == MouseButtons.Right)
        {
            for (int i = 0; i < gridSize * gridSize; ++i)
            {
                grid[i].Kill();
            }
        }
        else
        {
            Random random = new Random();
            for (int i = 0; i < gridSize * gridSize; ++i)
            {
                int randVal = random.Next(89);
                if ((randVal % 5) == 0 && randVal > 10)
                    grid[i].Born();
                else
                    grid[i].Kill();
            }
        }
    }

    private void OnStepClicked(object sender, EventArgs e)
    {
        if (!isPlaying)
        {
            ComputeNextGeneration();
        }
    }

    private void OnCellMouseEnter(object sender, EventArgs e)
    {
        if (isPlaying) return;
        
        if (isMouseEditing && sender is Cell cell)
        {
            cell.Born();
        }
    }

    public void ComputeNextGeneration()
    {
        bool[] nextState = new bool[gridSize * gridSize];

        for (int i = 0; i < gridSize * gridSize; ++i)
        {
            int aliveNeighbors = CountAliveNeighbors(i);
            nextState[i] = grid[i].IsAlive;

            if (!grid[i].IsAlive && aliveNeighbors == RuleBorn)
            {
                nextState[i] = true;
            }
            else if (grid[i].IsAlive && (aliveNeighbors < RuleSurviveMin || aliveNeighbors > RuleSurviveMax))
            {
                nextState[i] = false;
            }
        }

        for (int i = 0; i < gridSize * gridSize; ++i)
        {
            if (nextState[i])
            {
                grid[i].Born();
            }
            else
            {
                grid[i].Kill();
            }
        }
    }

    private void OnCellClicked(object sender, EventArgs e)
    {
        if (isPlaying) return;
        
        if (sender is Cell cell)
        {
            if (cell.IsAlive)
                cell.Kill();
            else
                cell.Born();
        }
    }

    private void OnPlayStopClicked(object sender, EventArgs e)
    {
        if (isPlaying)
        {
            isPlaying = false;
            btnPlayStop.Text = "▶ Play";
            btnPlayStop.BackColor = SystemColors.Control;
        }
        else
        {
            isPlaying = true;
            btnPlayStop.Text = "⏹ Stop";
            btnPlayStop.BackColor = Color.LightCoral;
        }
    }

    private void OnCellMouseDown(object sender, MouseEventArgs e)
    {
        isMouseDown = true;
        if (e.Button == MouseButtons.Right)
        {
            isMouseEditing = !isMouseEditing;
        }
    }

    private void OnCellMouseUp(object sender, MouseEventArgs e)
    {
        isMouseDown = false;
    }

    private static void PlayLoop()
    {
        while (true)
        {
            if (instance != null && instance.isPlaying && !instance.isFormClosing)
            {
                try
                {
                    instance.Invoke((MethodInvoker)delegate
                    {
                        if (instance.isPlaying && !instance.isFormClosing)
                            instance.ComputeNextGeneration();
                    });
                }
                catch
                {
                    break;
                }
            }
            
            Thread.Sleep(100);
        }
    }

    [STAThread]
    static void Main(string[] args)
    {
        int size = 20;
        if (args.Length > 0)
        {
            if (int.TryParse(args[0], out int parsedSize))
            {
                size = parsedSize;
            }
        }

        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new GameOfLife(size));
    }
}
