using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

public class CoffeeShop
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("location")]
    public string Location { get; set; }

    [JsonPropertyName("rating")]
    public double Rating { get; set; }

    [JsonPropertyName("openingHour")]
    public string OpeningHour { get; set; }

    [JsonPropertyName("closingHour")]
    public string ClosingHour { get; set; }

    public override string ToString()
    {
        string result = "";
        result = result + "ID: " + Id + ", ";
        result = result + "Name: " + Name + ", ";
        result = result + "Location: " + Location + ", ";
        result = result + "Rating: " + Rating + "/5, ";
        result = result + "Hours: " + OpeningHour + "-" + ClosingHour;
        return result;
    }
}

class Program
{
    static void Main()
    {
        string filePath = "coffeeshops.json";

        bool fileExists = File.Exists(filePath);
        if (fileExists == false)
        {
            Console.WriteLine("Error: File not found!");
            return;
        }

        string jsonContent = "";
        try
        {
            jsonContent = File.ReadAllText(filePath);
        }
        catch (Exception e)
        {
            Console.WriteLine("Error reading file: " + e.Message);
            return;
        }

        JsonSerializerOptions options = new JsonSerializerOptions();
        options.PropertyNameCaseInsensitive = true;

        List<CoffeeShop> coffeeShops = new List<CoffeeShop>();
        try
        {
            coffeeShops = JsonSerializer.Deserialize<List<CoffeeShop>>(jsonContent, options);
        }
        catch (Exception e)
        {
            Console.WriteLine("Error parsing JSON: " + e.Message);
            return;
        }

        if (coffeeShops == null)
        {
            Console.WriteLine("Error: coffeeShops is null");
            return;
        }

        if (coffeeShops.Count == 0)
        {
            Console.WriteLine("No coffee shops found in the JSON file");
            return;
        }

        int totalCount = coffeeShops.Count;
        Console.WriteLine("Total coffee shops: " + totalCount);
        Console.WriteLine("");

        Console.WriteLine("Contents of the JSON array:");
        Console.WriteLine("------------------------------------------------------------------------");
        Console.WriteLine("");

        int counter = 0;
        foreach (CoffeeShop shop in coffeeShops)
        {
            counter = counter + 1;
            Console.WriteLine(shop.ToString());
        }

        Console.WriteLine("");
        Console.WriteLine("------------------------------------------------------------------------");
        Console.WriteLine("Finished displaying " + counter + " coffee shops");
    }
}

