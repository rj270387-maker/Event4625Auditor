namespace Event4625Auditor.Models;

public record BruteForceAlert(
string AttackType,
string SourceIp,
int AttempCount,
DateTime FirstAttempt,
DateTime LastAttemp,
List<string> TargetedAccounts
);