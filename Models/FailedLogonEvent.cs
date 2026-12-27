namespace Event4625Auditor.Models;

public record FailedLogonEvent(
DateTime Timestamp,
string TargetUserName,
string IpAddress,
int LogonType,
string SubStatus
);