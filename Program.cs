using System.Text.Json;


// Part 1
string jsonString = File.ReadAllText("inputday2.json");

string map = "roygbv"; //The map of colors in order (red, orange, yellow, green, blue, violet)
int position = 0; //The current position on the map (starting at red)
long steps = 0; //The total number of steps taken so far

foreach (char color in jsonString) //Iterates through each character in the JSON string
{
    if (!map.Contains(color)) continue; //Skips any character that is not a color on the map

    do // Taking steps on the map until it finds the correct color for the current assignment
    {
        position++;
        if (position == 6) position = 0; //Wraps around to the beginning of the map if it goes past the last color
        steps++;
    }
    while (map[position] != color); //Keeps moving until it finds the correct color
}
Console.WriteLine($"Total steps taken: {steps}");

//**********************************************************************************************
// Part 2

string sortedProgramme = "";

foreach (char color in "rvbgyo")
{ 
    int number = jsonString.Count(c => c == color); //Counts how many times the current color appears
                                                    //in the JSON string
    sortedProgramme += new string(color, number);   //Appends the current color to the sorted programme
                                                    //string as many times as it appears in the JSON string
}

position = 0; //Resets the position on the map to the beginning
steps = 0; //Resets the total number of steps taken to 0

foreach (char color in sortedProgramme) //Iterates through each character in the sorted programme string
{
    do // Taking steps on the map until it finds the correct color for the current assignment
    {
        position++;
        if (position == 6) position = 0; //Wraps around to the beginning of the map if it goes past the last color
        steps++;
    }
    while (map[position] != color); //Keeps moving until it finds the correct color
}
Console.WriteLine($"Total steps taken in Part 2: {steps}");

