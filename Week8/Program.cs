
using Week8.Variant1;

var file = new FileResource("report.txt");
var network = new NetworkResource("api.company.local");

var manager = new ResourceManager<Resource>();

manager.Add(file);
manager.Add(network);

manager.OpenAll();
Console.WriteLine("-----------------------");

using (var tempFile = new FileResource("temp_log.txt"))
{
    tempFile.Open();
    Console.WriteLine("Working with temporary file...");
} 


Console.WriteLine("-----------------------");
manager.CloseAll();

Console.WriteLine("Done.");