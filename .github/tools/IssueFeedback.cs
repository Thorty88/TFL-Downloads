#:property PublishAot=false
using System.Diagnostics;
using System.Text.Json;

using var document = JsonDocument.Parse(File.ReadAllText(Environment.GetEnvironmentVariable("GITHUB_EVENT_PATH")!));
var data = document.RootElement;
var issue = data.GetProperty("issue");
var number = issue.GetProperty("number").GetInt32().ToString();
var repo = Environment.GetEnvironmentVariable("GITHUB_REPOSITORY")!;
string message;
switch (data.GetProperty("action").GetString())
{
    case "opened":
        Run("label", "create", "Status: Offen", "--color", "EDEDED", "--force");
        Run("issue", "edit", number, "--add-label", "Status: Offen");
        message = "Danke für deine Meldung! Sie ist eingegangen und wird gesichtet. Rückfragen und Statusupdates erscheinen hier.";
        break;
    case "labeled" when data.GetProperty("label").GetProperty("name").GetString() is "Status: In Arbeit" or "Status: In Bearbeitung":
        if (issue.GetProperty("labels").EnumerateArray().Any(label => label.GetProperty("name").GetString() == "Status: Offen"))
            Run("issue", "edit", number, "--remove-label", "Status: Offen");
        message = "Dieses Issue ist jetzt in Bearbeitung. Sobald es abgeschlossen ist, folgt hier eine Rückmeldung.";
        break;
    case "closed":
        message = issue.GetProperty("state_reason").GetString() == "not_planned"
            ? "Dieses Issue wurde als nicht geplant geschlossen. Danke für deine Rückmeldung."
            : "Dieses Issue wurde abgeschlossen. Wenn die Änderung Teil eines Updates ist, wird dieses Issue in den Versionshinweisen verlinkt. Danke fürs Melden!";
        break;
    default: return;
}
Run("issue", "comment", number, "--body", message);

void Run(params string[] args)
{
    var start = new ProcessStartInfo("gh") { UseShellExecute = false };
    foreach (var arg in args) start.ArgumentList.Add(arg);
    start.ArgumentList.Add("--repo");
    start.ArgumentList.Add(repo);
    using var process = Process.Start(start)!;
    process.WaitForExit();
    if (process.ExitCode != 0) throw new InvalidOperationException("GitHub issue update failed.");
}

