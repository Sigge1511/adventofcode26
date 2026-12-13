using System.Text.Json;


// Part 1
string[] map = File.ReadAllLines("inputday3.txt"); //Setting map as array
int rows = map.Length;
int columns = map[0].Length;
long countOfSquares = 0;

for (int row = 0; row < rows; row++) // Loop through each row
{
    for (int column = 0; column < columns; column++) // Loop through each column
    {
        if (map[row][column] != '#') continue; // If the current cell is not a '#',
                                               // skip to the next iteration

        // When finging a '#', check for squares of increasing size.
        // S represents the size of the square, starting from 1 (the smallest possible square).
        for (int s=1; row + s < rows && column + s < columns; s++) 
        {
            if (map[row][column + s] == '#' && // Check right upper corner
                map[row + s][column] == '#' && // Check left lower corner
                map[row + s][column + s] == '#') // Check right lower corner
            {
                countOfSquares++;
            }
        }
    }
}
Console.WriteLine($"Total number of squares: {countOfSquares}");
