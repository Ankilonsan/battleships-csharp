using System;
namespace Battleships
{
	public class Battlefield
	{
		List<string> letters = new() { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J" };
		char[,] field = new char[10, 10];
		bool[,] takenFields = new bool[10, 10];
		List<Ship> ships = new();
		List<string> shotFields = new();


		public bool CheckVictory()
		{
			// All ships have been removed from the list when fully sunk
			return ships.Count == 0;
		}

		public void Print()
		{
			Console.ForegroundColor = ConsoleColor.Gray;
			Console.Write("  0 1 2 3 4 5 6 7 8 9\n");
			for (int i = 0; i < letters.Count; i++)
			{
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write($"{letters[i]} ");
				for (int j = 0; j < 10; j++)
				{
                    Console.ForegroundColor = ConsoleColor.Gray;
                    if (field[i, j] == '\0') {
						field[i, j] = '~';
					}
					// Highlight destroyed ship cells in dark red
					if (field[i, j] == '\\')
					{
						Console.ForegroundColor = ConsoleColor.DarkRed;
					}
					Console.Write(field[i, j] + " ");
				}
				Console.WriteLine("");
			}
		}

		public void ShipsPlacement()
		{
			// Place ships of sizes 4, 3, 3, 2 (standard Battleships setup)
			int[] quantity = { 2, 3, 3, 4 };
			for (int i = quantity.Length; i > 0; i--)
			{
				for (int j = 0; j < quantity[4-i]; j++)
				{
					Ship ship = new(i);
					ships.Add(ship);
					ShipPlacement(ship);
				}
			}
		}

		private void ShipPlacement(Ship ship)
		{
			Random random = new();
			int row, column;
			// Retry random positions until a valid non-overlapping placement is found
			while (true)
			{
                if (ship.Horizontal)
                {
                    column = random.Next(0, 11 - ship.SizeX);
                    row = random.Next(0, 10);
                }
                else
                {
                    row = random.Next(0, 11 - ship.SizeY);
                    column = random.Next(0, 10);
                }
                if (CheckPlacement(column, row, ship))
                {
                    for (int i = column; i < column + ship.SizeX; i++)
                    {
                        for (int j = row; j < row + ship.SizeY; j++)
                        {
                            takenFields[i, j] = true;
                            int[] coords = { i, j };
                            ship.Coords.Add(coords);
                        }
                    }
					break;
                }
            }
		}

		private bool CheckPlacement(int column, int row, Ship ship)
		{
			// Check the ship's bounding box plus one cell of padding on each side
			for (int i = column - 1; i < column + ship.SizeX + 1; i++)
			{
				for (int j = row - 1; j < row + ship.SizeY + 1; j++)
				{
					if (i < 0 || i > 9 || j < 0 || j > 9)
					{
						continue;
					}
					if (takenFields[i, j])
					{
						return false;
					}
				}
			}
			return true;
		}

		public bool ShootAt(string square)
		{
			if (shotFields.Contains(square))
			{
				Console.WriteLine("You have already shot here");
				return false;
			}
			int row, column;
			try
			{
                column = letters.IndexOf(square[0].ToString().ToUpper());
                row = int.Parse(square[1].ToString());
            }
			catch(Exception e)
			{
				Console.WriteLine(e);
				return false;
			}
			if (takenFields[column, row])
			{
				foreach (Ship ship in ships)
				{
					foreach (int[] coords in ship.Coords)
					{
						if (coords[0] == column && coords[1] == row)
						{
							takenFields[column, row] = false;
							ship.ShotCoords.Add(coords);

							// Ship is sunk when all its cells have been hit
                            if (ship.SizeX * ship.SizeY == ship.ShotCoords.Count)
							{
								Console.WriteLine("Ship destroyed");
								Reveal(ship);
								ships.Remove(ship);
                            }
							else
							{
								Console.WriteLine("You hit a ship");
                                field[column, row] = '/';
                            }
							shotFields.Add(square);
                            return true;
						}
					}
				}
			}
			Console.WriteLine("You missed");
			field[column, row] = 'O';
			return false;
		}

		private void Reveal(Ship ship)
		{
			// Mark the surrounding area as water, then highlight the wreck
			for (int i = ship.Coords[0][0] - 1; i <= ship.Coords[0][0] + ship.SizeX; i++)
			{
                for (int j = ship.Coords[0][1] - 1; j <= ship.Coords[0][1] + ship.SizeY; j++)
                {
					if (i < 0 || j < 0 || j > 9 || i > 9)
					{
						continue;
					}
					field[i, j] = 'O';
                }
            }
			foreach (int[] coords in ship.Coords)
			{
				field[coords[0], coords[1]] = '\\';
			}
		}
	}
}
