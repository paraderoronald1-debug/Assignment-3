class Asset
{
    public string assetID;
    public string assetName;
    public string department;
    public double value;

    public Asset(string id, string name, string dept, double val)
    {
        assetID = id;
        assetName = name;
        department = dept;
        value = val;
    }

    public void displayInfo()
    {
        Console.WriteLine("Asset ID: " + assetID);
        Console.WriteLine("Asset Name: " + assetName);
        Console.WriteLine("Department: " + department);
        Console.WriteLine("Value: " + value);
        Console.WriteLine();
    }
}

class Program
{
    static void Main(string[] args)
    {
        List<Asset> assets = new List<Asset>()
        {
            new Asset("A001", "Laptop", "IT Department", 60000),
            new Asset("A002", "Office Printer", "Admin Department", 25000),
            new Asset("A003", "Server", "IT Department", 120000),
            new Asset("A004", "Projector", "Education Department", 45000),
            new Asset("A005", "Office Chairs", "HR Department", 15000)
        };

        string filePath = @"C:\Users\Ronald\source\repos\Assignment 3\assets.txt";

        using (StreamWriter writer = new StreamWriter(filePath))
        {
            foreach (var asset in assets)
            {
                writer.WriteLine(asset.assetID + "," + asset.assetName + "," + asset.department + "," + asset.value);
            }
        }

        List<Asset> fileAssets = new List<Asset>();

        foreach (string line in File.ReadAllLines(filePath))
        {
            string[] parts = line.Split(',');

            Asset asset = new Asset(
                parts[0],
                parts[1],
                parts[2],
                double.Parse(parts[3])
            );

            fileAssets.Add(asset);
        }

        Console.WriteLine("All Asset Records:\n");

        foreach (var asset in fileAssets)
        {
            asset.displayInfo();
        }

        Console.WriteLine("Assets with Value greater than 50000:\n");

        var filteredAssets = fileAssets.Where(a => a.value > 50000);

        foreach (var asset in filteredAssets)
        {
            asset.displayInfo();
        }
    }
}