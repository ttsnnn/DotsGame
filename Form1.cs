using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_2_DotsGame
{
    public partial class Form1 : Form
    {
        private GameServer server;
        private GameClient client;
        private GameState gameState;
        private TournamentManager tournament;
        private string ipAddress;
        private int portNumber;
        private List<Point> player1Dots = new List<Point>();
        private List<Point> player2Dots = new List<Point>();
        private int cellSize = 50;
        private int dotRadius = 6;
        private int currentRound = 1;
        private int maxRounds = 3;
        private List<PlayerStats> savedNormalModeStats = new List<PlayerStats>();
        private bool isMyTurn = false;
        private bool roundEnding = false;
        private bool tournamentEnding = false;
        private bool playerSyncApplied = false;
        private bool haveBackedUpNormalStats = false;
        private int serverWins = 0;
        private int clientWins = 0;
        private List<(List<Point> polygon, int playerIndex)> capturedPolygons = new List<(List<Point>, int)>();

        public Form1()
        {
            InitializeComponent();
            btnToggleTournament.Enabled = false;
            gameState = new GameState();
            InitializeGrid();
            tournament = new TournamentManager();
            cellSize = Math.Max(10, panelGame.Width / gameState.BoardSize);
            dotRadius = Math.Max(3, cellSize / 6);
            lblTurn.Text = $"Current turn: {gameState.CurrentPlayer.Name}";
            UpdateGrid();
            panelGame.BackgroundImage = new Bitmap(panelGame.Width, panelGame.Height);
            panelGame.BackgroundImageLayout = ImageLayout.None;
        }

        private void InitializeGrid()
        {
            gridStats.Columns.Clear();
            gridStats.Rows.Clear();

            gridStats.Columns.Add("Player", "Player");
            gridStats.Columns.Add("Score", "Score");
            gridStats.Columns.Add("Steps", "Steps");
            gridStats.Columns.Add("Distance", "Distance");
            gridStats.Columns.Add("NormalWins", "Normal Wins");
            gridStats.Columns.Add("TournamentWins", "Tournament Wins");
            gridStats.Columns.Add("Level", "Level");

            foreach (var p in gameState.Players)
            {
                gridStats.Rows.Add(p.Name, p.Score, p.Steps, p.Distance, p.NormalWins, p.TournamentWins, p.Level);
            }
        }

        private void UpdateGrid()
        {
            for (int i = 0; i < gameState.Players.Count; i++)
            {
                var p = gameState.Players[i];
                gridStats.Rows[i].Cells["Score"].Value = p.Score;
                gridStats.Rows[i].Cells["Steps"].Value = p.Steps;
                gridStats.Rows[i].Cells["Distance"].Value = Math.Round(p.Distance, 1);
                gridStats.Rows[i].Cells["NormalWins"].Value = p.NormalWins;
                gridStats.Rows[i].Cells["TournamentWins"].Value = p.TournamentWins;
                gridStats.Rows[i].Cells["Level"].Value = p.Level;
            }
        }

        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            ipAddress = txtIp.Text;
            int.TryParse(txtPort.Text, out portNumber);
            lstEvents.Items.Add($"Settings saved: IP={ipAddress}, Port={portNumber}");
        }

        private void btnCreateServer_Click(object sender, EventArgs e)
        {
            server = new GameServer(lstEvents);
            server.StartServer(ipAddress, portNumber);

            isMyTurn = true;
            lstEvents.Items.Add("Server starts first!");
            btnToggleTournament.Enabled = true;
        }

        private void btnJoinClient_Click(object sender, EventArgs e)
        {
            client = new GameClient(lstEvents);
            client.Connect(ipAddress, portNumber);
            client.SendMessage("Hello from client!");

            isMyTurn = false;
            lstEvents.Items.Add("Waiting for server move...");
            btnToggleTournament.Enabled = true;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            client?.Disconnect();
            server?.StopServer();
            Application.Exit();
        }

        private void panelGame_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            Pen gridPen = new Pen(Color.LightGray, 1);

            int size = gameState.BoardSize;
            int total = size * cellSize;
            for (int x = 0; x <= size; x++)
                g.DrawLine(gridPen, x * cellSize, 0, x * cellSize, total);

            for (int y = 0; y <= size; y++)
                g.DrawLine(gridPen, 0, y * cellSize, total, y * cellSize);

            int r = Math.Max(2, cellSize / 6);

            foreach (var p in player1Dots)
            {
                var px = p.X * cellSize;
                var py = p.Y * cellSize;
                g.FillEllipse(Brushes.Blue, px - r, py - r, r * 2, r * 2);
            }

            foreach (var p in player2Dots)
            {
                var px = p.X * cellSize;
                var py = p.Y * cellSize;
                g.FillEllipse(Brushes.Red, px - r, py - r, r * 2, r * 2);
            }

            foreach (var (poly, ownerIndex) in capturedPolygons)
            {
                var points = poly.Select(p => new Point(p.X * cellSize, p.Y * cellSize)).ToArray();
                var pen = (ownerIndex == 0) ? new Pen(Color.Blue, 2) : new Pen(Color.Red, 2);
                var fillColor = (ownerIndex == 0) ? Color.FromArgb(60, Color.Blue) : Color.FromArgb(60, Color.Red);

                using (var brush = new SolidBrush(fillColor))
                    g.FillPolygon(brush, points);
                g.DrawPolygon(pen, points);
            }
        }

        private void ResetBoard()
        {
            player1Dots.Clear();
            player2Dots.Clear();
            gameState.ResetGame();
            lblTurn.Text = $"Current turn: {gameState.CurrentPlayer.Name}";
            player1Dots.Clear();
            player2Dots.Clear();
            panelGame.Invalidate();
            capturedPolygons.Clear();
        }

        public void MakeMove(Point newDot, int playerIndex)
        {
            if (player1Dots.Contains(newDot) || player2Dots.Contains(newDot))
                return;

            if (playerIndex == 0)
            {
                player1Dots.Add(newDot);
                gameState.Players[0].Steps++;
            }
            else
            {
                player2Dots.Add(newDot);
                gameState.Players[1].Steps++;
            }
            lstEvents.Items.Add($"Player {playerIndex + 1} placed dot at ({newDot.X},{newDot.Y})");

            int captured = CheckForCapturedDots(playerIndex);
            if (captured > 0)
            {
                int pointsPer = 10;
                int points = captured * pointsPer;
                gameState.Players[playerIndex].AddScore(points);
                lstEvents.Items.Add($"Player {playerIndex + 1} captured {captured} opponent dot(s) and earned {points} points!");
            }

            gameState.Players[playerIndex].AddDistance(1.0);

            UpdateGrid();

            if (gameState.TournamentMode)
                CheckRoundEndCondition();
            else
                CheckNormalGameEndConditionFast();

            gameState.CurrentPlayerIndex = (playerIndex + 1) % 2;
            lblTurn.Text = $"Current turn: {gameState.CurrentPlayer.Name}";

            if (server != null)
            {
                isMyTurn = (gameState.CurrentPlayerIndex == 0);
            }
            else if (client != null)
            {
                isMyTurn = (gameState.CurrentPlayerIndex == 1);
            }
            else
            {
                isMyTurn = true;
            }

            panelGame.Invalidate();
        }
        private void panelGame_MouseClick(object sender, MouseEventArgs e)
        {
            if (roundEnding)
            {
                lstEvents.Items.Add("Round syncing — moves temporarily disabled.");
                return;
            }

            if (!isMyTurn)
            {
                lstEvents.Items.Add("It's not your turn!");
                return;
            }

            int gridX = (int)Math.Round((double)e.X / cellSize);
            int gridY = (int)Math.Round((double)e.Y / cellSize);

            gridX = Math.Max(0, Math.Min(gameState.BoardSize, gridX));
            gridY = Math.Max(0, Math.Min(gameState.BoardSize, gridY));

            Point newDot = new Point(gridX, gridY);

            if (player1Dots.Contains(newDot) || player2Dots.Contains(newDot))
                return;

            int myPlayerIndex;
            if (server != null) myPlayerIndex = 0;
            else if (client != null) myPlayerIndex = 1;
            else myPlayerIndex = gameState.CurrentPlayerIndex;

            MakeMove(newDot, myPlayerIndex);

            string msg = $"{newDot.X},{newDot.Y},{myPlayerIndex}";
            if (client != null)
                client.SendMessage(msg);
            else if (server != null)
                server.BroadcastMessage(msg);

            isMyTurn = false;
        }


        private void btnToggleTournament_Click(object sender, EventArgs e)
        {
            if (server == null && client == null)
            {
                MessageBox.Show("Both players must be connected before starting a tournament.");
                return;
            }

            if (client != null)
            {
                MessageBox.Show("Only the server can start or stop a tournament.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!gameState.TournamentMode)
            {
                savedNormalModeStats = gameState.Players
                    .Select(p => new PlayerStats(p.Name)
                    {
                        Score = p.Score,
                        Steps = p.Steps,
                        Distance = p.Distance,
                        Level = p.Level,
                        TournamentWins = p.TournamentWins
                    })
                    .ToList();

                haveBackedUpNormalStats = true; 

                gameState.TournamentMode = true;
                currentRound = 1;

                foreach (var p in gameState.Players)
                {
                    p.Score = 0;
                    p.Steps = 0;
                    p.Distance = 0;
                }

                player1Dots.Clear();
                player2Dots.Clear();
                panelGame.Invalidate();
                capturedPolygons.Clear();
                serverWins = 0;
                clientWins = 0;

                gameState.CurrentPlayerIndex = 0; 
                isMyTurn = true;

                UpdateGrid();
                lblTurn.Text = $"Current turn: {gameState.CurrentPlayer.Name}";
                lstEvents.Items.Add("Tournament started! Round 1 begins.");

                if (server != null)
                {
                    server.BroadcastMessage("SYS:TOURNAMENT_START");
                    System.Threading.Thread.Sleep(50);
                    server.BroadcastMessage("SYS:SET_TURN,0");
                }
            }
            else
            {
                EndTournamentManually();
            }
        }


        public void HandleSystemMessage(string command)
        {
            if (command.StartsWith("SYS:"))
                command = command.Substring(4);
            if (command.StartsWith("PLAYER_SYNC"))
            {
                try
                {
                    var data = command.Split(',');
                    if (data.Length >= 9) 
                    {
                        string name = data[1].Replace("\\,", ",");
                        int score = int.Parse(data[2]);
                        int steps = int.Parse(data[3]);
                        double distance = double.Parse(data[4]);
                        int level = int.Parse(data[5]);
                        int tournamentWins = int.Parse(data[6]);
                        int normalWins = int.Parse(data[7]);

                        var player = gameState.Players.FirstOrDefault(p => p.Name == name);
                        if (player != null)
                        {
                            player.Score = score;
                            player.Steps = steps;
                            player.Distance = distance;
                            player.Level = level;
                            player.TournamentWins = tournamentWins;
                            player.NormalWins = normalWins; 
                        }

                        UpdateGrid();
                        panelGame.Invalidate();
                    }
                }
                catch (Exception ex)
                {
                    lstEvents.Items.Add($"Error syncing player data: {ex.Message}");
                    lstEvents.Items.Add(command);
                }
                return;
            }
            if (command == "NORMAL_GAME")
            {
                gameState.TournamentMode = false;
                player1Dots.Clear();
                player2Dots.Clear();
                capturedPolygons.Clear();

                UpdateGrid();
                lstEvents.Items.Add("Requesting full state from server...");
                if (client != null)
                    client.SendMessage("SYS:REQUEST_STATE");
                panelGame.Invalidate();

                lblTurn.Text = $"Current turn: {gameState.CurrentPlayer.Name}";
                lstEvents.Items.Add("Tournament finished and stats synced.");
                return;
            }

            if (command == "TOURNAMENT_START")
            {
                gameState.TournamentMode = true;
                currentRound = 1;

                foreach (var p in gameState.Players)
                {
                    p.Score = 0;
                    p.Steps = 0;
                    p.Distance = 0;
                }

                player1Dots.Clear();
                player2Dots.Clear();
                capturedPolygons.Clear(); 

                gameState.CurrentPlayerIndex = 0;
                isMyTurn = (client != null ? false : true);

                UpdateGrid();
                panelGame.Invalidate();

                lstEvents.Items.Add("Tournament started! Round 1 begins.");
                lblTurn.Text = $"Current turn: {gameState.CurrentPlayer.Name}";
                return;
            }

            if (command == "TOURNAMENT_END")
            {
                gameState.TournamentMode = false;

                player1Dots.Clear();
                player2Dots.Clear();
                panelGame.Invalidate();

                UpdateGrid();
                lblTurn.Text = $"Current turn: {gameState.CurrentPlayer.Name}";

                lstEvents.Items.Add("Tournament finished and stats synced.");
                MessageBox.Show("Tournament finished!", "Result");
                return;
            }

            if (command.StartsWith("SET_TURN"))
            {
                var parts = command.Split(',');
                if (parts.Length == 2 && int.TryParse(parts[1], out int turnIdx))
                {
                    gameState.CurrentPlayerIndex = turnIdx;

                    if (server != null)
                    {
                        isMyTurn = (turnIdx == 0);
                        lstEvents.Items.Add($"[SERVER] SET_TURN received: {turnIdx}, isMyTurn: {isMyTurn}");
                    }
                    else if (client != null)
                    {
                        isMyTurn = (turnIdx == 1);
                        lstEvents.Items.Add($"[CLIENT] SET_TURN received: {turnIdx}, isMyTurn: {isMyTurn}");
                    }

                    lblTurn.Text = $"Current turn: {gameState.CurrentPlayer.Name}";
                    panelGame.Invalidate();
                }
                return;
            }
            if (command.StartsWith("SET_LEVEL"))
            {
                var parts = command.Split(',');
                if (parts.Length == 2 && int.TryParse(parts[1], out int newSize))
                {
                    gameState.SetBoardSize(newSize);
                    cellSize = Math.Max(10, panelGame.Width / gameState.BoardSize);
                    dotRadius = Math.Max(3, cellSize / 6);
                    UpdateGrid();
                    panelGame.Invalidate();
                    lstEvents.Items.Add($"Board size synced to {newSize}x{newSize}");
                }
                return;
            }
            if (command.StartsWith("INIT_STATE|"))
            {
                try
                {
                    string[] sections = command.Split('|');
                    foreach (var section in sections)
                    {
                        if (section.StartsWith("PLAYERS:"))
                        {
                            string[] players = section.Substring(8).Split(';');
                            for (int i = 0; i < players.Length && i < gameState.Players.Count; i++)
                            {
                                if (string.IsNullOrWhiteSpace(players[i])) continue;

                                string[] pData = players[i].Split(',');
                                if (pData.Length >= 7)
                                {
                                    var p = gameState.Players[i];
                                    p.Name = pData[0].Replace("\\,", ",");
                                    p.Score = int.Parse(pData[1]);
                                    p.Steps = int.Parse(pData[2]);
                                    p.Distance = double.Parse(pData[3]);
                                    p.Level = int.Parse(pData[4]);
                                    p.TournamentWins = int.Parse(pData[5]);
                                    p.NormalWins = int.Parse(pData[6]);
                                }
                            }
                        }
                    }

                    UpdateGrid();
                    panelGame.Invalidate();
                    lblTurn.Text = $"Current turn: {gameState.CurrentPlayer.Name}";
                    if (client != null)
                    {
                        isMyTurn = (gameState.CurrentPlayerIndex == 1);
                    }
                    else if (server != null)
                    {
                        isMyTurn = (gameState.CurrentPlayerIndex == 0);
                    }

                    lblTurn.Text = $"Current turn: {gameState.CurrentPlayer.Name}";
                    lstEvents.Items.Add($"Turn synced: now {(isMyTurn ? "MY" : "opponent's")} turn.");
                    lstEvents.Items.Add("Full state reloaded from server after normal game.");
                }
                catch (Exception ex)
                {
                    lstEvents.Items.Add($"Error parsing INIT_STATE: {ex.Message}");
                }

                return;
            }
            if (command.StartsWith("ROUND_RESULT"))
            {
                var parts = command.Split(',');
                if (parts.Length >= 3)
                {
                    string winnerName = parts[2];
                    lstEvents.Items.Add($"Round finished! Winner: {winnerName}");
                    MessageBox.Show($"Round finished!\nWinner: {winnerName}",
                        "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    var winner = gameState.Players.FirstOrDefault(p => p.Name == winnerName);
                    if (server == null)
                        lstEvents.Items.Add("Round result received from server (no score change).");
                }

                player1Dots.Clear();
                player2Dots.Clear();
                foreach (var p in gameState.Players)
                    p.ResetRound();

                UpdateGrid();
                panelGame.Invalidate();
                lstEvents.Items.Add("Board cleared after game end.");

                gameState.TournamentMode = false;

                lblTurn.Text = $"Current turn: {gameState.CurrentPlayer.Name}";
                lstEvents.Items.Add("Tournament finished (single round mode).");

                return;
            }

            if (command.StartsWith("ROUND_SYNC"))
            {
                var parts = command.Split(',');
                if (parts.Length >= 2 && int.TryParse(parts[1], out int roundNum))
                    currentRound = roundNum;

                player1Dots.Clear();
                player2Dots.Clear();
                foreach (var p in gameState.Players)
                    p.ResetRound();

                gameState.CurrentPlayerIndex = 0;
                roundEnding = false;

                isMyTurn = (server != null);

                UpdateGrid();
                panelGame.Invalidate();

                lstEvents.Items.Add($"--- Round {currentRound} started ---");
                lblTurn.Text = $"Current turn: {gameState.CurrentPlayer.Name}";
                return;
            }
            if (command.StartsWith("NORMAL_END"))
            {
                var parts = command.Split(',');
                string winnerName = parts.Length > 1 ? parts[1] : "Невідомо";
                lstEvents.Items.Add($"Поле заповнене. Переможець: {winnerName}");
                MessageBox.Show($"Поле заповнене!\nПереможець: {winnerName}", "Результат гри", MessageBoxButtons.OK, MessageBoxIcon.Information);

                player1Dots.Clear();
                player2Dots.Clear();
                capturedPolygons.Clear();
                foreach (var p in gameState.Players)
                {
                    p.Score = 0;
                    p.Steps = 0;
                    p.Distance = 0.0;
                }

                isMyTurn = false;

                lblTurn.Text = "Очікування ходу сервера...";
                UpdateGrid();
                panelGame.Invalidate();

                lstEvents.Items.Add("Гра завершена. Очікуємо хід сервера.");
                return;
            }
            if (command == "NEXT_LEVEL")
            {
                gameState.IncreaseLevel();
                foreach (var p in gameState.Players)
                    p.Level = gameState.CurrentLevel;

                cellSize = Math.Max(10, panelGame.Width / gameState.BoardSize);
                UpdateGrid();
                panelGame.Invalidate();

                lstEvents.Items.Add($"Level increased to {gameState.CurrentLevel}");
                return;
            }
            if (command == "TOURNAMENT_OFF")
            {
                gameState.TournamentMode = false;
                player1Dots.Clear();
                player2Dots.Clear();
                capturedPolygons.Clear();

                UpdateGrid();
                panelGame.Invalidate();

                lblTurn.Text = $"Current turn: {gameState.CurrentPlayer.Name}";
                lstEvents.Items.Add("Tournament manually stopped and data restored.");

                if (client != null)
                {
                    client.SendMessage("SYS:REQUEST_STATE");
                }

                return;
            }

            try
            {
                var parts = command.Split(',');
                if (parts.Length == 3 &&
                    int.TryParse(parts[0], out int x) &&
                    int.TryParse(parts[1], out int y) &&
                    int.TryParse(parts[2], out int playerIndex))
                {
                    var pt = new Point(x, y);
                    MakeMove(pt, playerIndex);
                }
            }
            catch { }
        }

        private List<Point> ComputeConvexHull(List<Point> points)
        {
            var pts = points.Select(p => new Point(p.X, p.Y)).Distinct().ToList();
            if (pts.Count <= 1) return new List<Point>(pts);

            pts.Sort((a, b) =>
            {
                if (a.X != b.X) return a.X.CompareTo(b.X);
                return a.Y.CompareTo(b.Y);
            });

            List<Point> lower = new List<Point>();
            foreach (var p in pts)
            {
                while (lower.Count >= 2 && Cross(lower[lower.Count - 2], lower[lower.Count - 1], p) <= 0)
                    lower.RemoveAt(lower.Count - 1);
                lower.Add(p);
            }

            List<Point> upper = new List<Point>();
            for (int i = pts.Count - 1; i >= 0; i--)
            {
                var p = pts[i];
                while (upper.Count >= 2 && Cross(upper[upper.Count - 2], upper[upper.Count - 1], p) <= 0)
                    upper.RemoveAt(upper.Count - 1);
                upper.Add(p);
            }

            lower.RemoveAt(lower.Count - 1);
            upper.RemoveAt(upper.Count - 1);

            var hull = new List<Point>();
            hull.AddRange(lower);
            hull.AddRange(upper);
            return hull;
        }

        private long Cross(Point a, Point b, Point c)
        {
            long ABx = b.X - a.X;
            long ABy = b.Y - a.Y;
            long ACx = c.X - a.X;
            long ACy = c.Y - a.Y;
            return ABx * ACy - ABy * ACx;
        }


        private IEnumerable<Point> GetNeighbors(Point p, HashSet<Point> pts)
        {
            for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue;
                    var nb = new Point(p.X + dx, p.Y + dy);
                    if (pts.Contains(nb))
                        yield return nb;
                }
        }

        private string NormalizeCycle(List<Point> cycle)
        {
            int n = cycle.Count;
            int best = 0;
            for (int i = 1; i < n; i++)
            {
                if (cycle[i].X < cycle[best].X || (cycle[i].X == cycle[best].X && cycle[i].Y < cycle[best].Y))
                    best = i;
            }

            var seq1 = new List<Point>();
            for (int i = 0; i < n; i++) seq1.Add(cycle[(best + i) % n]);

            var seq2 = new List<Point>();
            for (int i = 0; i < n; i++) seq2.Add(cycle[(best - i + n) % n]);

            string s1 = string.Join(";", seq1.Select(p => $"{p.X},{p.Y}"));
            string s2 = string.Join(";", seq2.Select(p => $"{p.X},{p.Y}"));

            return String.CompareOrdinal(s1, s2) <= 0 ? s1 : s2;
        }

        private HashSet<string> FindAllSimpleCycles(HashSet<Point> nodes, int maxCycleLength = 30)
        {
            var cycles = new HashSet<string>();
            var adjacency = new Dictionary<Point, List<Point>>();
            foreach (var p in nodes)
                adjacency[p] = GetNeighbors(p, nodes).ToList();

            var ordered = nodes.OrderBy(p => p.X).ThenBy(p => p.Y).ToList();

            var index = new Dictionary<Point, int>();
            for (int i = 0; i < ordered.Count; i++) index[ordered[i]] = i;

            var stack = new List<Point>();
            var blocked = new HashSet<Point>();

            void Dfs(Point start, Point current)
            {
                if (stack.Count > maxCycleLength) return;

                foreach (var nb in adjacency[current])
                {
                    if (index[nb] < index[start]) continue;

                    if (nb.Equals(start) && stack.Count >= 3)
                    {
                        var cyc = new List<Point>(stack);
                        var key = NormalizeCycle(cyc);
                        cycles.Add(key);
                    }
                    else if (!stack.Contains(nb))
                    {
                        stack.Add(nb);
                        Dfs(start, nb);
                        stack.RemoveAt(stack.Count - 1);
                    }
                }
            }

            for (int i = 0; i < ordered.Count; i++)
            {
                var start = ordered[i];
                stack.Clear();
                stack.Add(start);
                Dfs(start, start);
            }

            return cycles;
        }

        private bool PointInPolygon(Point test, List<Point> polygon)
        {
            if (polygon == null || polygon.Count < 3) return false;
            bool inside = false;
            int n = polygon.Count;
            for (int i = 0, j = n - 1; i < n; j = i++)
            {
                double xi = polygon[i].X, yi = polygon[i].Y;
                double xj = polygon[j].X, yj = polygon[j].Y;

                bool intersect = ((yi > test.Y) != (yj > test.Y)) &&
                                 (test.X < (xj - xi) * (test.Y - yi) / (yj - yi + 0.0) + xi);
                if (intersect) inside = !inside;
            }
            return inside;
        }

        private int CheckForCapturedDots(int playerIndex)
        {
            var ownerList = (playerIndex == 0) ? player1Dots : player2Dots;
            var oppList = (playerIndex == 0) ? player2Dots : player1Dots;
            if (ownerList.Count < 4 || oppList.Count == 0)
                return 0;
            if (!gameState.TournamentMode && ownerList.Count > 80)
                return 0;
            var ownerSet = new HashSet<Point>(ownerList);
            var cyclesKeys = FindAllSimpleCycles(ownerSet, maxCycleLength: 40);
            if (cyclesKeys.Count == 0) return 0;

            int capturedCount = 0;
            var capturedThisTurn = new HashSet<Point>(); 

            foreach (var key in cyclesKeys)
            {
                var nodes = key.Split(';').Select(s =>
                {
                    var parts = s.Split(',');
                    return new Point(int.Parse(parts[0]), int.Parse(parts[1]));
                }).ToList();

                foreach (var op in oppList.ToList()) 
                {
                    if (PointInPolygon(op, nodes) && !capturedThisTurn.Contains(op))
                    {
                        capturedThisTurn.Add(op);
                        capturedCount++;
                    }
                }

                string polygonKey = string.Join(";", nodes.Select(p => $"{p.X},{p.Y}"));
                bool alreadyExists = capturedPolygons.Any(cp =>
                    string.Join(";", cp.polygon.Select(p => $"{p.X},{p.Y}")) == polygonKey);

                if (!alreadyExists && capturedThisTurn.Any(p => PointInPolygon(p, nodes)))
                {
                    capturedPolygons.Add((new List<Point>(nodes), playerIndex));
                }
            }

            foreach (var captured in capturedThisTurn)
            {
                oppList.Remove(captured);
            }

            panelGame.Invalidate();
            return capturedCount;
        }

        private void StartRound()
        {
            lstEvents.Items.Add($"=== Початок раунду {currentRound} ===");
            player1Dots.Clear();
            player2Dots.Clear();
            panelGame.Invalidate();

            foreach (var p in gameState.Players)
            {
                p.Steps = 0;
                p.Distance = 0;
                p.Score = 0;
            }

            UpdateGrid();
            capturedPolygons.Clear();
            lblTurn.Text = $"Current turn: {gameState.CurrentPlayer.Name}";
        }

        private void CheckRoundEndCondition()
        {
            var maxScore = gameState.Players.Max(p => p.Score);
            if (maxScore >= 200)
            {
                EndRound();
            }
        }

        private void EndRound()
        {
            roundEnding = true;

            var maxScore = gameState.Players.Max(p => p.Score);
            var winner = gameState.Players.First(p => p.Score == maxScore);
            string winnerName = winner.Name;

            lstEvents.Items.Add($"Турнір завершено! Переможець: {winnerName}");
            MessageBox.Show($"Турнір завершено!\nПереможець: {winnerName}",
                "Результат турніру", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (server != null)
                winner.TournamentWins++;

            if (server != null)
            {
                server.BroadcastMessage($"SYS:ROUND_RESULT,1,{winnerName}");

                foreach (var p in gameState.Players)
                {
                    string msg = $"SYS:PLAYER_SYNC,{p.Name.Replace(",", "\\,")},{p.Score},{p.Steps},{p.Distance},{p.Level},{p.TournamentWins},{p.NormalWins}\n";
                    server.BroadcastMessage(msg);
                }

                System.Threading.Thread.Sleep(100);
                server.BroadcastMessage(GetStateString());
                System.Threading.Thread.Sleep(50);
                server.BroadcastMessage("SYS:SET_TURN,0");
                System.Threading.Thread.Sleep(50);
                server.BroadcastMessage("SYS:TOURNAMENT_OFF");
            }

            player1Dots.Clear();
            player2Dots.Clear();
            capturedPolygons.Clear();
            panelGame.Invalidate();

            foreach (var p in gameState.Players)
                p.ResetRound();

            UpdateGrid();

            gameState.TournamentMode = false;
            currentRound = 1;
            roundEnding = false;

            lblTurn.Text = $"Current turn: {gameState.CurrentPlayer.Name}";
            lstEvents.Items.Add("Турнір завершено та синхронізовано.");
            player1Dots.Clear();
            player2Dots.Clear();
            capturedPolygons.Clear();
            panelGame.Invalidate();

            if (server != null)
            {
                System.Threading.Thread.Sleep(100);
                server.BroadcastMessage(GetStateString());
            }

            lstEvents.Items.Add("Поле очищено після турнірного раунду.");
        }

        private void EndTournament()
        {
            if (tournamentEnding) return;
            tournamentEnding = true;

            gameState.TournamentMode = false;
            var champion = gameState.Players.OrderByDescending(p => p.TournamentWins).First();
            lstEvents.Items.Add($"Турнір завершено! Чемпіон: {champion.Name}");

            foreach (var p in gameState.Players)
            {
                p.Score = 0;
                p.Steps = 0;
                p.Distance = 0;
            }
            UpdateGrid();
            panelGame.Invalidate();

            if (server != null)
            {
                foreach (var p in gameState.Players)
                {
                    string msg = $"SYS:PLAYER_SYNC,{p.Name.Replace(",", "\\,")},{p.Score},{p.Steps},{p.Distance},{p.Level},{p.TournamentWins},{p.NormalWins}\n";
                    server.BroadcastMessage(msg);
                }

                System.Threading.Thread.Sleep(100);
                server.BroadcastMessage(GetStateString());
            }

            if (server != null)
                server.BroadcastMessage("SYS:TOURNAMENT_OFF");
            else if (client != null)
                client.SendMessage("SYS:TOURNAMENT_OFF");

            tournamentEnding = false;
            roundEnding = false;
            capturedPolygons.Clear();
            panelGame.Invalidate();
        }

        private void EndTournamentManually()
        {
            lstEvents.Items.Add("Tournament mode OFF (ви зупинили турнір)");
            gameState.TournamentMode = false;
            player1Dots.Clear();
            player2Dots.Clear();

            if (haveBackedUpNormalStats && savedNormalModeStats != null)
            {
                for (int i = 0; i < gameState.Players.Count && i < savedNormalModeStats.Count; i++)
                {
                    gameState.Players[i].Score = savedNormalModeStats[i].Score;
                    gameState.Players[i].Steps = savedNormalModeStats[i].Steps;
                    gameState.Players[i].Distance = savedNormalModeStats[i].Distance;
                    gameState.Players[i].Level = savedNormalModeStats[i].Level;
                }
                haveBackedUpNormalStats = false;
            }

            UpdateGrid();
            panelGame.Invalidate();

            if (server != null)
            {
                foreach (var p in gameState.Players)
                {
                    string msg = $"SYS:PLAYER_SYNC,{p.Name.Replace(",", "\\,")},{p.Score},{p.Steps},{p.Distance},{p.Level},{p.TournamentWins},{p.NormalWins}\n";
                    server.BroadcastMessage(msg);
                }

                System.Threading.Thread.Sleep(100);
                server.BroadcastMessage(GetStateString());

                System.Threading.Thread.Sleep(50);
                server.BroadcastMessage("SYS:SET_TURN,0");

                System.Threading.Thread.Sleep(50);
                server.BroadcastMessage("SYS:TOURNAMENT_OFF");

                isMyTurn = true;
            }
            else if (client != null)
            {
                client.SendMessage("SYS:TOURNAMENT_OFF");
            }
            if (server != null)
            {
                foreach (var p in gameState.Players)
                {
                    string msg = $"SYS:PLAYER_SYNC,{p.Name.Replace(",", "\\,")},{p.Score},{p.Steps},{p.Distance},{p.Level},{p.TournamentWins},{p.NormalWins}\n";
                    server.BroadcastMessage(msg);
                }

                System.Threading.Thread.Sleep(100);
                server.BroadcastMessage(GetStateString());
            }

            lblTurn.Text = $"Current turn: {gameState.CurrentPlayer.Name}";
            capturedPolygons.Clear();
            panelGame.Invalidate();
        }
        public string GetStateString()
        {
            var sb = new StringBuilder("SYS:INIT_STATE|");
            sb.Append("GLOBALS:");
            sb.Append(gameState.BoardSize).Append(",");
            sb.Append(gameState.CurrentLevel).Append(",");
            sb.Append(gameState.CurrentPlayerIndex).Append(",");
            sb.Append(gameState.TournamentMode ? "1" : "0").Append(",");
            sb.Append(currentRound).Append("|");

            sb.Append("PLAYERS:");
            foreach (var p in gameState.Players)
            {
                sb.Append(p.Name.Replace(",", "\\,")).Append(",");
                sb.Append(p.Score).Append(",");
                sb.Append(p.Steps).Append(",");
                sb.Append(p.Distance).Append(",");
                sb.Append(p.Level).Append(",");
                sb.Append(p.TournamentWins).Append(",");
                sb.Append(p.NormalWins).Append(";");
            }
            sb.Append("|");

            sb.Append("P1DOTS:");
            sb.Append(string.Join(";", player1Dots.Select(p => $"{p.X},{p.Y}")));
            sb.Append("|");

            sb.Append("P2DOTS:");
            sb.Append(string.Join(";", player2Dots.Select(p => $"{p.X},{p.Y}")));
            sb.Append("|");

            return sb.ToString();
        }
        private void EndTournamentAuto()
        {
            gameState.TournamentMode = false;

            string champion;
            if (serverWins > clientWins)
            {
                champion = gameState.Players[0].Name;
                gameState.Players[0].TournamentWins++;
            }
            else if (clientWins > serverWins)
            {
                champion = gameState.Players[1].Name;
                gameState.Players[1].TournamentWins++;
            }
            else
            {
                champion = "Draw!";
            }

            lstEvents.Items.Add($"Tournament finished! Champion: {champion}");

            MessageBox.Show(
                $"🏆 Tournament finished!\nChampion: {champion}\n\nFinal Score:\n" +
                $"{gameState.Players[0].Name}: {serverWins} wins\n" +
                $"{gameState.Players[1].Name}: {clientWins} wins",
                "Tournament Result", MessageBoxButtons.OK, MessageBoxIcon.Information);

            foreach (var p in gameState.Players)
            {
                p.Score = 0;
                p.Steps = 0;
                p.Distance = 0;
            }

            player1Dots.Clear();
            player2Dots.Clear();
            currentRound = 1;
            serverWins = 0;
            clientWins = 0;

            UpdateGrid();
            panelGame.Invalidate();

            if (server != null)
            {
                server.BroadcastMessage("SYS:TOURNAMENT_END");
                System.Threading.Thread.Sleep(100);
                server.BroadcastMessage(GetStateString());
            }

            isMyTurn = (server != null);
            lblTurn.Text = $"Current turn: {gameState.CurrentPlayer.Name}";
        }
        private void SetFixedLevel(int size)
        {
            if (gameState.TournamentMode)
            {
                MessageBox.Show("You cannot change level during a tournament.",
                    "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (client != null)
            {
                MessageBox.Show("Only the server can change the level.",
                    "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            gameState.SetBoardSize(size);

            cellSize = Math.Max(10, panelGame.Width / gameState.BoardSize);
            dotRadius = Math.Max(3, cellSize / 6);

            UpdateGrid();
            panelGame.Invalidate();

            lstEvents.Items.Add($"Board size changed to {size}x{size} (Level {gameState.CurrentLevel})");

            if (server != null)
                server.BroadcastMessage($"SYS:SET_LEVEL,{size}");
        }

        private void btnLevel10_Click(object sender, EventArgs e)
        {
            SetFixedLevel(10);
        }

        private void btnLevel20_Click(object sender, EventArgs e)
        {
            SetFixedLevel(20);
        }

        private void btnLevel15_Click(object sender, EventArgs e)
        {
            SetFixedLevel(15);
        }

        private void btnLevel25_Click(object sender, EventArgs e)
        {
            SetFixedLevel(25);
        }

        private void btnNormalGame_Click(object sender, EventArgs e)
        {
            tournament.ResetTournament(gameState.Players);
            gameState.TournamentMode = false;

            if (haveBackedUpNormalStats && savedNormalModeStats != null)
            {
                for (int i = 0; i < gameState.Players.Count && i < savedNormalModeStats.Count; i++)
                {
                    gameState.Players[i].Score = savedNormalModeStats[i].Score;
                    gameState.Players[i].Steps = savedNormalModeStats[i].Steps;
                    gameState.Players[i].Distance = savedNormalModeStats[i].Distance;
                    gameState.Players[i].Level = savedNormalModeStats[i].Level;
                }
            }

            UpdateGrid();
            panelGame.Invalidate();
            lstEvents.Items.Add("Відновлено звичайну гру.");

            if (server != null)
            {
                server.BroadcastMessage("SYS:NORMAL_GAME");
                System.Threading.Thread.Sleep(100);

                foreach (var p in gameState.Players)
                {
                    string msg = $"SYS:PLAYER_SYNC,{p.Name.Replace(",", "\\,")},{p.Score},{p.Steps},{p.Distance},{p.Level},{p.TournamentWins},{p.NormalWins}\n";
                    server.BroadcastMessage(msg);
                }

                System.Threading.Thread.Sleep(100);
                server.BroadcastMessage(GetStateString());
            }
        }

        private void CheckNormalGameEndConditionFast()
        {
            if (gameState.TournamentMode)
                return;

            foreach (var player in gameState.Players)
            {
                if (player.Score >= 100)
                {
                    EndNormalGameFast(player);
                    return;
                }
            }

            int totalCells = (gameState.BoardSize + 1) * (gameState.BoardSize + 1);
            int filledCells = player1Dots.Count + player2Dots.Count;

            if (filledCells >= totalCells)
            {
                var winner = gameState.Players.OrderByDescending(p => p.Score).First();
                EndNormalGameFast(winner);
            }
        }

        private void EndNormalGameFast(PlayerStats winner)
        {
            string winnerName = winner?.Name ?? "Немає переможця";
            lstEvents.Items.Add($"Гравець {winnerName} набрав 100 очок — перемога у звичайній грі!");

            MessageBox.Show(
                $"Переможець: {winnerName}\nВін набрав 100 очок!",
                "Гра завершена", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (server != null)
                winner.NormalWins++;

            player1Dots.Clear();
            player2Dots.Clear();
            capturedPolygons.Clear();

            foreach (var p in gameState.Players)
            {
                p.Score = 0;
                p.Steps = 0;
                p.Distance = 0.0;
            }

            UpdateGrid();
            panelGame.Invalidate();

            if (server != null)
            {
                gameState.CurrentPlayerIndex = 0;
                isMyTurn = true;
                lblTurn.Text = $"Current turn: {gameState.CurrentPlayer.Name}";

                server.BroadcastMessage($"SYS:NORMAL_END,{winnerName}");

                System.Threading.Thread.Sleep(50);
                foreach (var p in gameState.Players)
                {
                    string msg = $"SYS:PLAYER_SYNC,{p.Name.Replace(",", "\\,")},{p.Score},{p.Steps},{p.Distance},{p.Level},{p.TournamentWins},{p.NormalWins}";
                    server.BroadcastMessage(msg);
                }

                System.Threading.Thread.Sleep(50);
                server.BroadcastMessage(GetStateString());

                System.Threading.Thread.Sleep(50);
                server.BroadcastMessage("SYS:SET_TURN,0");

                lstEvents.Items.Add("Звичайна гра завершена. Хід повернено серверу.");
            }
            else if (client != null)
            {
                isMyTurn = false;
                lblTurn.Text = "Очікування ходу сервера...";
            }

            gameState.TournamentMode = false;
            lstEvents.Items.Add("Звичайна гра завершена. Поле очищено, дані оновлені.");
        }
    }
}