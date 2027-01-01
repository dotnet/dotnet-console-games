<h1 align="center">
	Rubik's Cube
</h1>

<p align="center">
	<a href="https://github.com/dotnet/dotnet-console-games"><img src="../../.github/resources/github-repo-black.svg" alt="GitHub repo"></a>
	<a href="https://docs.microsoft.com/en-us/dotnet/csharp/"><img src="../../.github/resources/language-csharp.svg" alt="Language C#"></a>
	<a href="https://dotnet.microsoft.com/download"><img src="../../.github/resources/dotnet-badge.svg" title="Target Framework" alt="Target Framework"></a>
	<a href="https://github.com/dotnet/dotnet-console-games/actions"><img src="https://github.com/dotnet/dotnet-console-games/workflows/Rubiks%20Cube%20Build/badge.svg" title="Goto Build" alt="Build"></a>
	<a href="https://discord.gg/4XbQbwF"><img src="../../.github/resources/discord-badge.svg" title="Go To Discord Server" alt="Discord"></a>
	<a href="../../LICENSE"><img src="../../.github/resources/license-MIT-green.svg" alt="License"></a>
</p>

<p align="center">
	You can play this game in your browser:
	<br />
	<a href="https://dotnet.github.io/dotnet-console-games/Rubiks%20Cube" alt="Play Now">
		<sub><img height="40"src="../../.github/resources/play-badge.svg" alt="Play Now"></sub>
	</a>
	<br />
	<sup>Hosted On GitHub Pages</sup>
</p>

Rubik's Cube is a 3x3x3 cube where you can rotate each face of the cube and thus scramble the components of the cube. It is considered to be solved when each side of the cube is a solid color.

```cs
          1
          (top)
          311
          615
          126

 2        3        4        5
 (left)   (front)  (right)  (back)
 236      235      326      224
 425      435      641      353
 514      164      615      361

          6
          (bottom)
          423
          564
          542
```

## Input

- `1`, `2`, `3`, `4`, `5`, `6`: rotate that face clockwise
- `shift` + (`1`, `2`, `3`, `4`, `5`, `6`): rotate that face counter-clockwise
- `enter`: scramble the cube
- `backspace`: return the cube to a solved state
- `escape`: exit game

## Downloads

[win-x64](https://github.com/dotnet/dotnet-console-games/raw/binaries/win-x64/Rubiks%20Cube.exe)

[linux-x64](https://github.com/dotnet/dotnet-console-games/raw/binaries/linux-x64/Rubiks%20Cube)

[osx-x64](https://github.com/dotnet/dotnet-console-games/raw/binaries/osx-x64/Rubiks%20Cube)
