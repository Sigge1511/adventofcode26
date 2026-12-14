using System.Text.Json;


// Part 1
string[] map = File.ReadAllLines("inputday3.txt"); //Setting map as array
int rows = map.Length;
int columns = map[0].Length;
long countOfSquares = 0;

long rotatedCountOfSquares = 0;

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

        //****** PART 2 ********************************************************************************
        // Looking for rotated squares (diamonds) starting from the current '#' position.
        // The rightstep variable represents the horizontal distance from the current '#' position to the right upper corner of the diamond.
        // The steps variable represents the vertical distance from the current '#' position to the left lower corner of the diamond.

        for (int rightstep = 1; column + rightstep < columns; rightstep++)
        {
            for (int steps = 1; row + rightstep + steps < rows && column - steps >= 0; steps++)
            {
                if (map[row + steps][column + rightstep] == '#' && // Check right upper corner
                    map[row + rightstep][column - steps] == '#' && // Check left lower corner
                    map[row + rightstep + steps][column + rightstep - steps] == '#') // Check right lower corner
                {
                    rotatedCountOfSquares++;
                }
            }
        }
    }
}
Console.WriteLine($"Total number of straight squares: {countOfSquares}");

long totalCountOfSquares = countOfSquares + rotatedCountOfSquares;
Console.WriteLine($"Total number of squares (including rotated): {totalCountOfSquares}");