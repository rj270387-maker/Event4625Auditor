using Event4625Auditor.Models;

namespace Event4625Auditor.Core;

public class BruteForceAnalyzer
{
    public List<BruteForceAlert> Analyze(List<FailedLogonEvent> events, int threshold = 5, int windowsSeconds = 60)
        {
            var alerts = new List<BruteForceAlert>();
            var groupedByIp = events.GroupBy(e => e.IpAddress);

            foreach (var group in groupedByIp)
            {
                var ipEvents = group.OrderBy(e => e.Timestamp).ToList();
                if (ipEvents.Count < threshold) continue;
                for (int i = 0; i <= ipEvents.Count - threshold; i++)
                {
                    var srartEvent = ipEvents[i];
                    var endEvent = ipEvents[i + threshold - 1];
                    double duration = (endEvent.Timestamp - srartEvent.Timestamp).TotalSeconds;
                    if (duration <= windowsSeconds)
                    {
                        var windowEnd = srartEvent.Timestamp.AddSeconds(windowsSeconds);
                        var windowEvents = ipEvents.Where(e => e.Timestamp >= srartEvent.Timestamp && e.Timestamp <= windowEnd).ToList();
                        var accounts = windowEvents.Select(e => e.TargetUserName).Distinct().ToList();
                        String attackType = accounts.Count > 3 ? "Password Spraing" : "Brute-Force";
                        alerts.Add(new BruteForceAlert(attackType, srartEvent.IpAddress, windowEvents.Count, srartEvent.Timestamp, endEvent.Timestamp, accounts));
                        break;
                    }
                }
            }
            return alerts;
        }
}