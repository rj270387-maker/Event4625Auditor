using System.Reflection.Metadata;
using Event4625Auditor.Core;
using Event4625Auditor.Models;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var reader = new EventLogReaderService();
var analyzer = new BruteForceAnalyzer();
var exporter = new AlertExporter();

Console.WriteLine($"1 - Анализ журнала WindowsSecurity");
Console.WriteLine($"2 - Демо-симуляция атаки");

string? choice = Console.ReadLine();

        var events = new List<FailedLogonEvent>();
            if (choice == "2")
                {
                    events.Add(new FailedLogonEvent(DateTime.Now.AddSeconds(-15), "Administrator","210.168.15.30", 10, "0x0000006a"));
                    events.Add(new FailedLogonEvent(DateTime.Now.AddSeconds(-15), "Administrator","210.168.15.30", 10, "0x0000006a"));
                    events.Add(new FailedLogonEvent(DateTime.Now.AddSeconds(-15), "Administrator","210.168.15.30", 10, "0x0000006a"));
                    events.Add(new FailedLogonEvent(DateTime.Now.AddSeconds(-15), "Administrator","210.168.15.30", 10, "0x0000006a"));
                    events.Add(new FailedLogonEvent(DateTime.Now.AddSeconds(-15), "Administrator","210.168.15.30", 10, "0x0000006a"));
                    events.Add(new FailedLogonEvent(DateTime.Now.AddSeconds(-15), "Administrator","210.168.15.30", 10, "0x0000006a"));
                }

            else
                {
                    events = reader.ReadFailedLogons();
                }
        var alerts = analyzer.Analyze(events);
        exporter.PrintAlerts(alerts);
        exporter.SaveToJson(alerts);
        
