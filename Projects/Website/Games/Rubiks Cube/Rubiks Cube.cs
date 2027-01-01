using System;
using System.Threading.Tasks;

//using static System.Console;
using static System.ConsoleColor;
using static System.ConsoleKey;

namespace Website.Games.Rubiks_Cube;

public class Rubiks_Cube
{
	public readonly BlazorConsole Console = new();

	public async Task Run()
	{
		int[][,] cube =
		[
			new int[3, 3],
			new int[3, 3],
			new int[3, 3],
			new int[3, 3],
			new int[3, 3],
			new int[3, 3]
		];

		try
		{
			InitializeCube();
		DrawState:
			Console.CursorVisible = false;
			Console.ForegroundColor = White;
			Console.BackgroundColor = Black;
			await Console.Clear();
			await Console.WriteLine("Rubik's Cube");
			await Console.WriteLine();
			await Console.Clear();
			await Console.WriteLine("Rubik's Cube");
			await Console.WriteLine();
			await Console.WriteLine("          1");
			await Console.WriteLine("          (top)");
			await Console.Write("          "); await WriteRow(0, 0); await Console.WriteLine();
			await Console.Write("          "); await WriteRow(0, 1); await Console.WriteLine();
			await Console.Write("          "); await WriteRow(0, 2); await Console.WriteLine();
			await Console.WriteLine();
			await Console.WriteLine(" 2        3        4        5");
			await Console.WriteLine(" (left)   (front)  (right)  (back)");
			await Console.Write(" "); await WriteRow(1, 0); await Console.Write("      "); await WriteRow(2, 0); await Console.Write("      "); await WriteRow(3, 0); await Console.Write("      "); await WriteRow(4, 0); await Console.WriteLine();
			await Console.Write(" "); await WriteRow(1, 1); await Console.Write("      "); await WriteRow(2, 1); await Console.Write("      "); await WriteRow(3, 1); await Console.Write("      "); await WriteRow(4, 1); await Console.WriteLine();
			await Console.Write(" "); await WriteRow(1, 2); await Console.Write("      "); await WriteRow(2, 2); await Console.Write("      "); await WriteRow(3, 2); await Console.Write("      "); await WriteRow(4, 2); await Console.WriteLine();
			await Console.WriteLine();
			await Console.WriteLine("          6");
			await Console.WriteLine("          (bottom)");
			await Console.Write("          "); await WriteRow(5, 0); await Console.WriteLine();
			await Console.Write("          "); await WriteRow(5, 1); await Console.WriteLine();
			await Console.Write("          "); await WriteRow(5, 2); await Console.WriteLine();
			await Console.WriteLine();
			await Console.WriteLine(IsSolved() ? "Puzzle is in solved state! :)" : "Make each face a single color to solve.");
			await Console.WriteLine();
			await Console.WriteLine("Press [1], [2], [3], [4], [5], or [6] to rotate each face clockwise.");
			await Console.WriteLine("Hold [SHIFT] to rotate counter-clockwise.");
			await Console.WriteLine("Press [ENTER] to scramble.");
			await Console.WriteLine("Press [BACKSPACE] to return the puzzle to a solved state.");
			await Console.WriteLine("Press [ESC] to exit game.");
		GetInput:
			ConsoleKeyInfo key = await Console.ReadKey(true);
			switch (key.Key, (key.Modifiers & ConsoleModifiers.Shift) is ConsoleModifiers.Shift)
			{
				case (Enter, _): Scramble(); goto DrawState;
				case (D1, false): case (NumPad1, false): Rotate(0); goto DrawState;
				case (D2, false): case (NumPad2, false): Rotate(1); goto DrawState;
				case (D3, false): case (NumPad3, false): Rotate(2); goto DrawState;
				case (D4, false): case (NumPad4, false): Rotate(3); goto DrawState;
				case (D5, false): case (NumPad5, false): Rotate(4); goto DrawState;
				case (D6, false): case (NumPad6, false): Rotate(5); goto DrawState;
				case (D1, true): case (NumPad1, true): Rotate(0); Rotate(0); Rotate(0); goto DrawState;
				case (D2, true): case (NumPad2, true): Rotate(1); Rotate(1); Rotate(1); goto DrawState;
				case (D3, true): case (NumPad3, true): Rotate(2); Rotate(2); Rotate(2); goto DrawState;
				case (D4, true): case (NumPad4, true): Rotate(3); Rotate(3); Rotate(3); goto DrawState;
				case (D5, true): case (NumPad5, true): Rotate(4); Rotate(4); Rotate(4); goto DrawState;
				case (D6, true): case (NumPad6, true): Rotate(5); Rotate(5); Rotate(5); goto DrawState;
				case (Backspace, _): InitializeCube(); goto DrawState;
				case (Escape, _): return;
				default: goto GetInput;
			}
		}
		finally
		{
			Console.ResetColor();
			Console.CursorVisible = true;
		}

		async Task WriteRow(int face, int row)
		{
			for (int column = 0; column < 3; column++)
			{
				int sticker = cube[face][row, column];
				Console.ForegroundColor = sticker is 0 ? Black : White;
				Console.BackgroundColor = sticker switch
				{
					0 => White,
					1 => Magenta,
					2 => DarkYellow,
					3 => DarkRed,
					4 => DarkGreen,
					5 => DarkBlue,
					_ => throw new NotImplementedException(),
				};
				await Console.Write(sticker + 1);
			}
			Console.ForegroundColor = White;
			Console.BackgroundColor = Black;
		}

		void InitializeCube()
		{
			for (ushort face = 0; face < 6; face++)
				for (int row = 0; row < 3; row++)
					for (int column = 0; column < 3; column++)
						cube[face][row, column] = face;
		}

		void Scramble()
		{
			do
			{
				for (int i = 0; i < 25; i++)
				{
					Rotate(Random.Shared.Next(0, 6));
				}
			} while (IsSolved());
		}

		bool IsSolved()
		{
			for (ushort face = 0; face < 6; face++)
				for (int row = 0; row < 3; row++)
					for (int column = 0; column < 3; column++)
						if (cube[face][row, column] != face)
							return false;
			return true;
		}

		void Rotate(int face)
		{
			// rotate face
			(
				cube[face][0, 0], cube[face][0, 1], cube[face][0, 2],
				cube[face][1, 0], /*   center,   */ cube[face][1, 2],
				cube[face][2, 0], cube[face][2, 1], cube[face][2, 2]
			) =
			(
				cube[face][2, 0], cube[face][1, 0], cube[face][0, 0],
				cube[face][2, 1], /*   center,   */ cube[face][0, 1],
				cube[face][2, 2], cube[face][1, 2], cube[face][0, 2]
			);
			// rotate edges of the face
			switch (face)
			{
				case 0:
					(
						cube[1][0, 0], cube[1][0, 1], cube[1][0, 2],
						cube[2][0, 0], cube[2][0, 1], cube[2][0, 2],
						cube[3][0, 0], cube[3][0, 1], cube[3][0, 2],
						cube[4][0, 0], cube[4][0, 1], cube[4][0, 2]
					) =
					(
						cube[2][0, 0], cube[2][0, 1], cube[2][0, 2],
						cube[3][0, 0], cube[3][0, 1], cube[3][0, 2],
						cube[4][0, 0], cube[4][0, 1], cube[4][0, 2],
						cube[1][0, 0], cube[1][0, 1], cube[1][0, 2]
					);
					break;
				case 1:
					(
						cube[0][0, 0], cube[0][1, 0], cube[0][2, 0],
						cube[2][0, 0], cube[2][1, 0], cube[2][2, 0],
						cube[5][0, 0], cube[5][1, 0], cube[5][2, 0],
						cube[4][0, 2], cube[4][1, 2], cube[4][2, 2]
					) =
					(
						cube[4][0, 2], cube[4][1, 2], cube[4][2, 2],
						cube[0][0, 0], cube[0][1, 0], cube[0][2, 0],
						cube[2][0, 0], cube[2][1, 0], cube[2][2, 0],
						cube[5][0, 0], cube[5][1, 0], cube[5][2, 0]
					);
					break;
				case 2:
					(
						cube[0][2, 0], cube[0][2, 1], cube[0][2, 2],
						cube[1][0, 2], cube[1][1, 2], cube[1][2, 2],
						cube[3][0, 0], cube[3][1, 0], cube[3][2, 0],
						cube[5][0, 0], cube[5][0, 1], cube[5][0, 2]
					) =
					(
						cube[1][0, 2], cube[1][1, 2], cube[1][2, 2],
						cube[5][0, 0], cube[5][0, 1], cube[5][0, 2],
						cube[0][2, 0], cube[0][2, 1], cube[0][2, 2],
						cube[3][0, 0], cube[3][1, 0], cube[3][2, 0]
					);
					break;
				case 3:
					(
						cube[0][0, 2], cube[0][1, 2], cube[0][2, 2],
						cube[2][0, 2], cube[2][1, 2], cube[2][2, 2],
						cube[4][0, 0], cube[4][1, 0], cube[4][2, 0],
						cube[5][0, 2], cube[5][1, 2], cube[5][2, 2]
					) =
					(
						cube[2][0, 2], cube[2][1, 2], cube[2][2, 2],
						cube[5][0, 2], cube[5][1, 2], cube[5][2, 2],
						cube[0][0, 2], cube[0][1, 2], cube[0][2, 2],
						cube[4][0, 0], cube[4][1, 0], cube[4][2, 0]
					);
					break;
				case 4:
					(
						cube[0][0, 0], cube[0][0, 1], cube[0][0, 2],
						cube[1][0, 0], cube[1][1, 0], cube[1][2, 0],
						cube[3][0, 2], cube[3][1, 2], cube[3][2, 2],
						cube[5][2, 0], cube[5][2, 1], cube[5][2, 2]
					) =
					(
						cube[3][0, 2], cube[3][1, 2], cube[3][2, 2],
						cube[0][0, 0], cube[0][0, 1], cube[0][0, 2],
						cube[5][2, 0], cube[5][2, 1], cube[5][2, 2],
						cube[1][0, 0], cube[1][1, 0], cube[1][2, 0]
					);
					break;
				case 5:
					(
						cube[1][2, 0], cube[1][2, 1], cube[1][2, 2],
						cube[2][2, 0], cube[2][2, 1], cube[2][2, 2],
						cube[3][2, 0], cube[3][2, 1], cube[3][2, 2],
						cube[4][2, 0], cube[4][2, 1], cube[4][2, 2]
					) =
					(
						cube[4][2, 0], cube[4][2, 1], cube[4][2, 2],
						cube[1][2, 0], cube[1][2, 1], cube[1][2, 2],
						cube[2][2, 0], cube[2][2, 1], cube[2][2, 2],
						cube[3][2, 0], cube[3][2, 1], cube[3][2, 2]
					);
					break;
			}
		}
	}
}
