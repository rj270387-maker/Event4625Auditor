# Event4625Auditor

Консольный анализатор журналов безопасности Windows (**Event ID 4625**) на **C# (.NET 10)** для автоматического выявления атак перебора паролей (**Brute-Force**) и распыления паролей (**Password Spraying**).

## Возможности и архитектура

Проект построен по принципу единой ответственности (SRP) и разделён на независимые модули:

* **`Models/FailedLogonEvent.cs` / `BruteForceAlert.cs`** — строгие модели данных (`record`) для распарсенных событий неудачного входа и зафиксированных инцидентов.
* **`Core/EventLogReaderService.cs`** — подключение к журналу Windows `Security` (или локальным `.evtx`-файлам) через `System.Diagnostics.Eventing.Reader` с XPath-фильтрацией (`*[System[(EventID=4625)]]`) и парсингом XML-полей (`IpAddress`, `TargetUserName`, `LogonType`, `SubStatus`).
* **`Core/BruteForceAnalyzer.cs`** — движок корреляции на базе алгоритма скользящего временного окна (по умолчанию: `>= 5` неудачных попыток за `60` секунд с одного IP-адреса):
  * **Brute-Force** — целевой перебор паролей к 1–2 учётным записям.
  * **Password Spraying** — попытки входа по `>= 3` уникальным учётным записям с одного IP для обхода политики блокировки аккаунтов.
* **`Core/AlertExporter.cs`** — цветовая индикация инцидентов в консоли и экспорт отчётов в форматированный JSON (`alerts_4625.json`).

## Требования и запуск

* **ОС:** Windows 10 / 11 / Server
* **Стек:** .NET 10 SDK, `System.Diagnostics.EventLog`

```bash
git clone [https://github.com](https://github.com/rj270387-maker/Event4625Auditor)
cd Event4625Auditor
dotnet run
```

### Режимы работы при запуске
1. **`1` — Анализ журнала Windows Security:** сканирование системного журнала безопасности (требуется запуск терминала от имени **Администратора**).
2. **`2` — Демо-симуляция атаки:** генерация тестовой серии неудачных входов для быстрой проверки детектора и экспорта отчёта без прав администратора.

## Пример JSON-отчёта (`alerts_4625.json`)

```json
[
  {
    "AttackType": "Brute-Force",
    "SourceIp": "210.168.15.30",
    "AttemptCount": 6,
    "FirstAttempt": "2026-12-27T18:43:30",
    "LastAttempt": "2026-12-27T18:43:30",
    "TargetedAccounts": [
      "Administrator"
    ]
  }
]
```

---

Разработка утилит на C# / .NET, парсеров и кастомных плагинов под заказ: [Boosty (RJohnDev)](https://boosty.to/rjohn_dev?utm_source=github&utm_medium=repository&utm_campaign=event4625_auditor)
