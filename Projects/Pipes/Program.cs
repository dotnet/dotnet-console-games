using System;
using System.Text;
using System.Threading;

#region Level Arrays
	Pipe[,] level1 =
	{
	{ new Pipe(Pipe.Line,   0, 0), new Pipe(Pipe.Corner, 0, 1), new Pipe(Pipe.Corner, 0, 2) },
	{ new Pipe(Pipe.Line,   1, 0), new Pipe(Pipe.Line,   1, 1), new Pipe(Pipe.Line,   1, 2) },
	{ new Pipe(Pipe.Corner, 2, 0), new Pipe(Pipe.Corner, 2, 1), new Pipe(Pipe.Line,   2, 2) },
};

	Pipe[,] level2 =
	{
	{ new Pipe(Pipe.Junction, 0, 0), new Pipe(Pipe.Line,     0, 1), new Pipe(Pipe.Junction, 0, 2), new Pipe(Pipe.Corner,   0, 3) },
	{ new Pipe(Pipe.Line,     1, 0), new Pipe(Pipe.Line,     1, 1), new Pipe(Pipe.Corner,   1, 2), new Pipe(Pipe.Corner,   1, 3) },
	{ new Pipe(Pipe.Corner,   2, 0), new Pipe(Pipe.Cross,    2, 1), new Pipe(Pipe.Corner,   2, 2), new Pipe(Pipe.Line,     2, 3) },
	{ new Pipe(Pipe.Line,     3, 0), new Pipe(Pipe.Junction, 3, 1), new Pipe(Pipe.End,      3, 2), new Pipe(Pipe.Junction, 3, 3) },
};

	Pipe[,] level3 =
	{
	{ new Pipe(Pipe.Corner, 0, 0), new Pipe(Pipe.Edge,   0, 1), new Pipe(Pipe.End,    0, 2) },
	{ new Pipe(Pipe.Edge,   1, 0), new Pipe(Pipe.Corner, 1, 1), new Pipe(Pipe.Line,   1, 2) },
	{ new Pipe(Pipe.Corner, 2, 0), new Pipe(Pipe.Line,   2, 1), new Pipe(Pipe.Corner, 2, 2) },
};

	Pipe[,] level4 =
	{
	{ new Pipe(Pipe.Edge, 0, 0), new Pipe(Pipe.Line,     0, 1), new Pipe(Pipe.Junction, 0, 2), new Pipe(Pipe.Corner,   0, 3) },
	{ new Pipe(Pipe.Line, 1, 0), new Pipe(Pipe.Junction, 1, 1), new Pipe(Pipe.Cross,    1, 2), new Pipe(Pipe.Corner,   1, 3) },
	{ new Pipe(Pipe.Edge, 2, 0), new Pipe(Pipe.Cross,    2, 1), new Pipe(Pipe.Corner,   2, 2), new Pipe(Pipe.Edge,     2, 3) },
	{ new Pipe(Pipe.Line, 3, 0), new Pipe(Pipe.Junction, 3, 1), new Pipe(Pipe.End,      3, 2), new Pipe(Pipe.Junction, 3, 3) },
};

	Pipe[,] level5 =
	{
	{ new Pipe(Pipe.Corner,   0, 0), new Pipe(Pipe.Junction, 0, 1), new Pipe(Pipe.Line,   0, 2), new Pipe(Pipe.Corner, 0, 3), new Pipe(Pipe.End,      0, 4) },
	{ new Pipe(Pipe.Corner,   1, 0), new Pipe(Pipe.Cross,    1, 1), new Pipe(Pipe.Corner, 1, 2), new Pipe(Pipe.End,    1, 3), new Pipe(Pipe.Edge,     1, 4) },
	{ new Pipe(Pipe.Line,     2, 0), new Pipe(Pipe.Line,     2, 1), new Pipe(Pipe.Corner, 2, 2), new Pipe(Pipe.Cross,  2, 3), new Pipe(Pipe.Line,     2, 4) },
	{ new Pipe(Pipe.Junction, 3, 0), new Pipe(Pipe.Line,     3, 1), new Pipe(Pipe.Dual,   3, 2), new Pipe(Pipe.Corner, 3, 3), new Pipe(Pipe.Junction, 3, 4) },
	{ new Pipe(Pipe.End,      4, 0), new Pipe(Pipe.Junction, 4, 1), new Pipe(Pipe.Corner, 4, 2), new Pipe(Pipe.Line,   4, 3), new Pipe(Pipe.Edge,     4, 4) },
};

	Pipe[][,] levels =
	{
	level1,
	level2,
	level3,
	level4,
	level5
};
	#endregion

int level = 1;
int pipeCount;
int boardSize;
char[,] board;
Pipe[,] pipes;
bool levelComplete;
bool gameOver = false;
(int row, int col) sink;
(int row, int col) cursor;
(int row, int col) drain;
ConsoleColor defaultcolor = Console.ForegroundColor;

try 
{
	Console.CursorVisible = false;
	Console.WriteLine();
	Console.WriteLine("  Pipes");
	Console.WriteLine();
	Console.WriteLine("  Orient the pipes to allow the water");
	Console.WriteLine("  to flow from the sink to the drain!");
	Console.WriteLine();
	Console.WriteLine("  Controls");
	Console.WriteLine("  - arrow keys: change selected pipe");
	Console.WriteLine("  - spacebar: rotate selected pipe");
	Console.WriteLine("  - S: skip level");
	Console.WriteLine("  - R: randomize board after level 5");
	Console.WriteLine("  - escape: exit game");
	Console.WriteLine();
	Console.WriteLine("  Recommended Window Size: 120 width x 30 height");
	Console.WriteLine();
	Console.WriteLine("  Press any key to begin...");
	Console.ReadKey(true);

	LoadLevel(level1);
	DrawTitle("Level 1");

	while (!gameOver)
	{
		if (Console.KeyAvailable)
		{
			switch (Console.ReadKey(true).Key)
			{
				case ConsoleKey.UpArrow or ConsoleKey.K: cursor.row--; break;
				case ConsoleKey.DownArrow or ConsoleKey.J: cursor.row++; break;
				case ConsoleKey.LeftArrow or ConsoleKey.H: cursor.col--; break;
				case ConsoleKey.RightArrow or ConsoleKey.L: cursor.col++; break;
				case ConsoleKey.R: if (level is 5) RandomizeBoard(); break;
				case ConsoleKey.Spacebar:
					pipes[cursor.row, cursor.col].Rotate();
					WriteToBoard(pipes[cursor.row, cursor.col]);
					break;
				case ConsoleKey.S: levelComplete = true; continue;
				case ConsoleKey.Escape: gameOver = true; continue;
			}

			cursor.row = Math.Clamp(cursor.row, 0, pipeCount - 1);
			cursor.col = Math.Clamp(cursor.col, 0, pipeCount - 1);

			DrawBoard();
			DrawCursor();
			CalculateAndDrawWater();
		}

		if (levelComplete)
		{
			if (level is 5)
			{
				Console.SetCursorPosition(0, 0);
				Console.Write("Gameover! Press [R] to scramble board, scrambled boards may not be solvable. Good Luck!");
			}
			else
			{
				Console.SetCursorPosition(0, 0);
				Console.Write($"Level complete moving to level {level + 1}");
				Thread.Sleep(TimeSpan.FromSeconds(3));

				LoadLevel(levels[level]);
				DrawTitle($"Level {++level}");
			}
		}
	}

	Console.SetCursorPosition(0, boardSize + pipeCount);

	void DrawTitle(string title)
	{
		Console.SetCursorPosition(0, 0);
		Console.Write(title);
	}

	void LoadLevel(Pipe[,] level)
	{
		pipes = level;
		pipeCount = pipes.GetLength(0);
		boardSize = Pipe.TILE_SIZE * pipeCount;
		board = new char[boardSize, boardSize];
		cursor = (0, 0);
		sink = (2, 2);
		drain = (sink.row + boardSize + 1, boardSize - 1);

		Console.Clear();
		Console.SetCursorPosition(0, 1);
		Console.WriteLine(BuildBorder());

		for (int r = 0; r < pipeCount; r++)
		{
			for (int c = 0; c < pipeCount; c++)
			{
				WriteToBoard(pipes[r, c]);
			}
		}

		DrawBoard();
		DrawCursor();
		CalculateAndDrawWater();
	}

	string BuildBorder()
	{
		StringBuilder sb = new();
		int total = pipeCount * Pipe.TILE_SIZE;

		string empty = new(' ', total);
		string horizontal = new('─', total - Pipe.TILE_SIZE);

		sb.AppendLine(" ┌o┐");
		sb.AppendLine($"┌┘ └{horizontal}┐");

		for (int i = 0; i < total; i++)
		{
			sb.AppendLine($"│{empty}│");
		}

		sb.AppendLine($"└{horizontal}┐ ┌┘");
		sb.AppendLine($"{empty}\b\b└o┘");

		return sb.ToString();
	}

	void WriteToBoard(Pipe pipe)
	{
		char[,] mask = pipe.Mask;
		(int row, int col) pos = pipe.GetBoardPosition();
		for (int r = 0; r < Pipe.TILE_SIZE; r++)
		{
			for (int c = 0; c < Pipe.TILE_SIZE; c++)
			{
				board[pos.row + r, pos.col + c] = mask[r, c];
			}
		}
	}

	void RandomizeBoard()
	{
		Random rng = new();
		string[] pipeShapes =
		{
		Pipe.Line,
		Pipe.Corner,
		Pipe.Cross,
		Pipe.Dual,
		Pipe.Junction,
		Pipe.Edge,
		Pipe.End
		};

		Console.SetCursorPosition(drain.col, drain.row);
		Console.Write(' ');
		for (int r = 0; r < pipeCount; r++)
		{
			for (int c = 0; c < pipeCount; c++)
			{
				string shape = pipeShapes[rng.Next(pipeShapes.Length)];
				pipes[r, c] = new Pipe(shape, r, c);
				WriteToBoard(pipes[r, c]);
			}
		}
	}

	void DrawBoard()
	{
		StringBuilder sb = new();
		int rows = board.GetLength(0);
		int cols = board.GetLength(1);

		for (int r = 0; r < rows; r++)
		{
			sb.Append('│');
			for (int c = 0; c < cols; c++)
			{
				sb.Append(board[r, c] is not '\0' ? board[r, c] : ' ');
			}
			sb.AppendLine();
		}

		Console.SetCursorPosition(0, 3);
		Console.Write(sb.ToString());
	}

	void DrawCursor()
	{
		Pipe currentPipe = pipes[cursor.row, cursor.col];
		string shape = currentPipe.PipeString;
		(int row, int col) = currentPipe.GetBoardPosition();

		Console.ForegroundColor = ConsoleColor.DarkGreen;

		for (int i = 0; i < Pipe.TILE_SIZE; i++)
		{
			Console.SetCursorPosition(col + 1, row + i + 3);
			Console.Write(shape[(i * 3)..((i * 3) + 3)]);
		}

		Console.ForegroundColor = defaultcolor;
	}

	void CalculateAndDrawWater()
	{
		Console.ForegroundColor = ConsoleColor.Blue;
		Console.SetCursorPosition(sink.col, sink.row);
		Console.Write('▒');

		levelComplete = false;
		int rows = board.GetLength(0);
		int cols = board.GetLength(1);
		bool[,] visited = new bool[rows, cols];

		FloodFill(0, 1);

		if (levelComplete)
		{
			Console.SetCursorPosition(drain.col, drain.row);
			Console.Write('▒');
		}

		Console.ForegroundColor = defaultcolor;

		void FloodFill(int r, int c)
		{
			if (r < 0 || r >= rows || c < 0 || c >= cols) return;
			if (visited[r, c]) return;
			if (board[r, c] != ' ') return;
			if (r == drain.row - 4 && c == drain.col - 1) levelComplete = true;

			visited[r, c] = true;
			Console.SetCursorPosition(c + 1, r + 3);
			Console.Write('▒');

			FloodFill(r + 1, c);
			FloodFill(r - 1, c);
			FloodFill(r, c + 1);
			FloodFill(r, c - 1);
		}
	}
}
finally
{
	Console.CursorVisible = true;
	Console.ResetColor();
	Console.ForegroundColor = defaultcolor;
	Console.Clear();
}
public class Pipe
{
	public const int TILE_SIZE = 3;

	public const string Line = "█ ██ ██ █";
	public const string Corner = "████  █ █";
	public const string Dual = "█   █   █";
	public const string Junction = "███   █ █";
	public const string Cross = "█ █   █ █";
	public const string Edge = "█  ██ ███";
	public const string End = "███  ████";

	public int Row, Col;
	public string PipeString;

	public char[,] Mask => StringToMask(PipeString);

	public Pipe(string pipeString, int row, int col)
	{
		PipeString = pipeString;
		Row = row;
		Col = col;
	}

	public void Rotate()
	{
		char[,] mask = Mask;
		int n = mask.GetLength(0);
		char[,] rotated = new char[n, n];

		for (int i = 0; i < n; i++)
		{
			for (int j = 0; j < n; j++)
			{
				rotated[j, n - 1 - i] = mask[i, j];
			}
		}

		PipeString = MaskToString(rotated);
	}

	private static char[,] StringToMask(string s) => new char[,]
	{
		{ s[0], s[1], s[2] },
		{ s[3], s[4], s[5] },
		{ s[6], s[7], s[8] }
	};


	private static string MaskToString(char[,] mask)
	{
		StringBuilder sb = new();

		for (int r = 0; r < mask.GetLength(0); r++)
		{
			for (int c = 0; c < mask.GetLength(1); c++)
			{
				sb.Append(mask[r, c]);
			}
		}

		return sb.ToString();
	}

	public (int row, int col) GetBoardPosition()
	{
		return (Row * TILE_SIZE, Col * TILE_SIZE);
	}
}
