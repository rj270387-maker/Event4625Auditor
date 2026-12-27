using System.Diagnostics.Eventing.Reader;
using System.Runtime.Versioning;
using System.Xml.Linq;
using Event4625Auditor.Models;

namespace Event4625Auditor.Core;

[SupportedOSPlatform("windows")]
public class EventLogReaderService
{
    private string GetEventDataValue(XDocument doc, string fieldName)
    {
       return doc.Descendants()
        .FirstOrDefault(x => x.Name.LocalName == "Data" && x.Attribute("Name")?.Value == fieldName)?.Value ??string.Empty;
    }
    public List<FailedLogonEvent> ReadFailedLogons(string logPathOrName = "Security", bool IsFile = false, int maxEvent = 1000)
    {
        var events = new List<FailedLogonEvent>();      
        PathType pathType = IsFile ? PathType.FilePath : PathType.LogName;
        string query = "*[System[(EventID=4625)]]";
        try
        {
            var logQuery = new EventLogQuery(logPathOrName, pathType, query) { ReverseDirection = true};
            using var reader = new EventLogReader(logQuery);
        EventRecord? record;
        while ((record = reader.ReadEvent()) !=null && events.Count < maxEvent)
        {
            using (record)
            {
                var doc = XDocument.Parse(record.ToXml());
                string ipAddress = GetEventDataValue(doc, "IpAddress");
                if(string.IsNullOrWhiteSpace(ipAddress) || ipAddress == "-") continue;
                string UserName = GetEventDataValue(doc, "TargetUserName");
                if(string.IsNullOrWhiteSpace(UserName) || UserName == "-")
                {
                    UserName = "Unknown";
                }
                string logonTypeStr = GetEventDataValue(doc, "LogonType");
                int.TryParse(logonTypeStr, out int logonType);
                string subStatus = GetEventDataValue(doc, "SubStatus");
                if(string.IsNullOrWhiteSpace(subStatus) || subStatus == "-")
                    {
                        subStatus = "Unknown";
                    }
                events.Add(new FailedLogonEvent(record.TimeCreated ?? DateTime.Now, UserName, ipAddress, logonType, subStatus));
            }
        }
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine($"Ошибка: для чтения журнала Security запустите программу от имени Администратора");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка чтения журнала: {ex.Message}");
        }
   
        return events;
    }
}

