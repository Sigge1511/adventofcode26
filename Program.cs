using System.Text.Json;



string jsonString = File.ReadAllText("inputday1.json");
List<int> inputIdList = JsonSerializer.Deserialize<List<int>>(jsonString);


//Part 1 Finding the three most repeated IDs and multiplying them together
var repeated = inputIdList
    .GroupBy(x => x) // groups IDs by value
    .Where(g => g.Count() > 1) // Checks if the group has more than one occurance (i.e., repeats)
    .Select(g => new { Value = g.Key, Count = g.Count() }) //Seperates the value and the count of repeats the group
    .OrderByDescending(x => x.Count) // Orders the list by the count of repeats
    .ToList();
var multiplied = 1;
foreach (var id in repeated.Take(3))
{
    multiplied = multiplied * id.Value;
    Console.WriteLine(multiplied);
}
//***************************************************************************

//Part 2 Finding the three least repeated IDs and multiplying them together
//This time I removed the requirement for the group to have more than one occurance,
//as we want to include IDs that only appear once in the list.
var leastRepeated = inputIdList
    .GroupBy(x => x) // groups IDs by value
    .Select(g => new { Value = g.Key, Count = g.Count() }) //Seperates the value and the count of repeats the group
    .OrderBy(x => x.Count) // Orders the list by the count of repeats
    .ToList();

var leastMultiplied = 1;
foreach (var id in leastRepeated.Take(3))
{
    leastMultiplied = leastMultiplied * id.Value;
    Console.WriteLine(leastMultiplied);
}
//***************************************************************************
