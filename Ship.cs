using System;
namespace Battleships
{
	public class Ship
	{
		public bool Horizontal { get; private set; }
		public int SizeX { get; private set; }
		public int SizeY { get; private set; }
		public List<int[]> Coords {get; private set; }
		public List<int[]> ShotCoords { get; private set; }

		public Ship(int size)
		{
			Coords = new List<int[]>();
			ShotCoords = new List<int[]>();

			// Randomly orient the ship horizontally or vertically
			Random random = new();
			if (random.Next(0, 2) == 0)
			{
				Horizontal = false;
				SizeX = 1;
				SizeY = size;
			}
			else
			{
				Horizontal = true;
				SizeX = size;
				SizeY = 1;
			}
		}
	}
}
