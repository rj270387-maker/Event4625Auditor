using System.Text.Json;
using Event4625Auditor.Models;

namespace Event4625Auditor.Core;

public class AlertExporter
{
    public void PrintAlerts(List<BruteForceAlert> alerts)
    {
        if (alerts.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Угроз не обнаружено");
            Console.ResetColor();
           return;
        }
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Угрозы обнаружены:");
        foreach (var alert in alerts)
        {
            Console.WriteLine($"Attack Type: {alert.AttackType}");
            Console.WriteLine($"Source IP: {alert.SourceIp}");
            Console.WriteLine($"Attempt Count: {alert.AttempCount}");
            Console.WriteLine($"First Attempt: {alert.FirstAttempt}");
            Console.WriteLine($"Last Attempt: {alert.LastAttemp}");
            Console.WriteLine($"Targeted Accounts: {string.Join(", ", alert.TargetedAccounts)}");
            Console.WriteLine();
        }       
        Console.ResetColor();
        }
    public void SaveToJson(List<BruteForceAlert>alerts, string filePath = "alerts_4625.json")
    {
        if (alerts.Count == 0) return;
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        string json = JsonSerializer.Serialize(alerts, options);
        File.WriteAllText(filePath, json);
        Console.WriteLine($"Отчёт сохранен в файл {filePath}");

    }
}    

    