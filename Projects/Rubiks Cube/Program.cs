using System;
using static System.Console;
using static System.ConsoleColor;
using static System.ConsoleKey;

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
	CursorVisible = false;
	ForegroundColor = White;
	BackgroundColor = Black;
	Clear();
	WriteLine("Rubik's Cube");
	WriteLine();
	Clear();
	WriteLine("Rubik's Cube");
	WriteLine();
	WriteLine("          1");
	WriteLine("          (top)");
	Write("          "); WriteRow(0, 0); WriteLine();
	Write("          "); WriteRow(0, 1); WriteLine();
	Write("          "); WriteRow(0, 2); WriteLine();
	WriteLine();
	WriteLine(" 2        3        4        5");
	WriteLine(" (left)   (front)  (right)  (back)");
	Write(" "); WriteRow(1, 0); Write("      "); WriteRow(2, 0); Write("      "); WriteRow(3, 0); Write("      "); WriteRow(4, 0); WriteLine();
	Write(" "); WriteRow(1, 1); Write("      "); WriteRow(2, 1); Write("      "); WriteRow(3, 1); Write("      "); WriteRow(4, 1); WriteLine();
	Write(" "); WriteRow(1, 2); Write("      "); WriteRow(2, 2); Write("      "); WriteRow(3, 2); Write("      "); WriteRow(4, 2); WriteLine();
	WriteLine();
	WriteLine("          6");
	WriteLine("          (bottom)");
	Write("          "); WriteRow(5, 0); WriteLine();
	Write("          "); WriteRow(5, 1); WriteLine();
	Write("          "); WriteRow(5, 2); WriteLine();
	WriteLine();
	WriteLine(IsSolved() ? "Puzzle is in solved state! :)" : "Make each face a single color to solve.");
	WriteLine();
	WriteLine("Press [1], [2], [3], [4], [5], or [6] to rotate each face clockwise.");
	WriteLine("Hold [SHIFT] to rotate counter-clockwise.");
	WriteLine("Press [ENTER] to scramble.");
	WriteLine("Press [BACKSPACE] to return the puzzle to a solved state.");
	WriteLine("Press [ESC] to exit game.");
GetInput:
	ConsoleKeyInfo key = ReadKey(true);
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
	ResetColor();
	CursorVisible = true;
}

void WriteRow(int face, int row)
{
	for (int column = 0; column < 3; column++)
	{
		int sticker = cube[face][row, column];
		ForegroundColor = sticker is 0 ? Black : White;
		BackgroundColor = sticker switch
		{
			0 => White,
			1 => Magenta,
			2 => DarkYellow,
			3 => DarkRed,
			4 => DarkGreen,
			5 => DarkBlue,
			_ => throw new NotImplementedException(),
		};
		Write(sticker + 1);
	}
	ForegroundColor = White;
	BackgroundColor = Black;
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
