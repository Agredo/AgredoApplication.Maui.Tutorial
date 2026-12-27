# AgredoApplication.Maui.Tutorial

[English](README.md) · **Deutsch**

Tutorials für .NET MAUI, die darauf reagieren, was jemand tut. Die App meldet Ereignisse wie `workout.finished`, und vier Bausteine nutzen sie:

| Baustein | Was er macht | Gut für |
|---|---|---|
| **Tour** | hebt ein Element nach dem anderen hervor und erklärt es | den ersten Blick auf eine Seite |
| **Mitmach-Schritt** | die Tour wartet, bis etwas getan wurde | alles, was man beim Tun lernt |
| **Tipp** | ein Hinweis im passenden Moment, bis er verstanden ist | Funktionen, die leicht übersehen werden |
| **Checkliste** | erste Schritte, die sich selbst abhaken | die ersten Tage mit der App |

Eine Tour lässt sich jederzeit beenden. Tipps kommen von Haus aus höchstens einmal am Tag.

## Einrichten

Setzt .NET 11 voraus. `AgredoApplication.Maui.Tutorial` zielt auf `net11.0` sowie `net11.0-android`, `net11.0-ios` (15.0 und neuer), `net11.0-maccatalyst` (15.0 und neuer) und `net11.0-windows10.0.19041.0`. Apps auf einem neueren Windows-Build, etwa `net11.0-windows10.0.26100.0`, können es ebenfalls nutzen.

```
dotnet add package AgredoApplication.Maui.Tutorial
```

Eigene Projekte für ViewModels und Services brauchen nur `AgredoApplication.Tutorial`, das kein MAUI kennt.

1. `builder.UseAgredoTutorial(_ => new TutorialPlan { … })` legt Touren, Tipps und Checklisten fest. Ein vollständiges Beispiel steht in der [englischen README](README.md#setup).
2. Im Konstruktor der App `TutorialHost` übernehmen und `tutorials.Attach(this)` aufrufen.
3. Elemente in XAML benennen: `tutorial:TutorialTarget.Name="list.add"`.
4. Ereignisse melden: `tutorial.Report("entry.saved")` über `ITutorialEngine`.
5. Bei Bedarf eine Checkliste anzeigen: `<tutorial:ChecklistView ChecklistId="start" />`.

Bedingungen lassen sich verbinden: `When.Happened("list.opened", 5) & When.Never("search.used")`.

## Anpassen

- **Aussehen:** `options.Theme` und `options.DarkTheme`, am einfachsten mit `TutorialTheme.Light with { … }`
- **Texte der Knöpfe:** `options.Labels`, Deutsch und Englisch sind eingebaut
- **Texte aus Ressourcen:** `new TutorialText(() => Strings.Title)`, folgt einem Sprachwechsel
- **Bilder und Animationen:** `Visual` setzen und mit `options.CreateVisual` in eine Ansicht verwandeln
- **Eigene Sprechblase:** `options.CreateBubble`, die Einzelteile liefert `TutorialViews`
- **Anderer Speicher:** eigenen `ITutorialStore` vor `UseAgredoTutorial` registrieren
- **Navigation ohne Shell:** `options.Navigate`
- **Geänderte Tour erneut zeigen:** `Version` erhöhen

## Gut zu wissen

- Das hervorgehobene Element ist wirklich frei und lässt sich während der Tour benutzen, auch mit einem Screenreader.
- Tabs, Navigationsleiste und Menü gehören dem System und lassen sich nicht hervorheben.
- Zeilen in einer `CollectionView` werden nicht zuverlässig getroffen. Besser die Liste selbst oder einen Knopf daneben nehmen.
- Fehlt ein Element, geht die Tour nach drei Sekunden ohne es weiter.
- Der erste Hinweis legt den Inhalt der Seite in ein `TutorialLayer`. Wer das vermeiden will, nimmt es gleich als Wurzel der Seite.
- Nach Touren und Tipps wird gesucht, wenn eine Seite erscheint oder ein Ereignis gemeldet wird.

## Veröffentlichen

Jeder gemergte Pull Request veröffentlicht beide Pakete auf nuget.org und legt ein GitHub-Release an. Normal folgt auf 0.1.0 die 0.1.1. Die Labels `minor` und `major` erhöhen stattdessen diese Stelle, `no-release` veröffentlicht nichts, reine Änderungen an der Doku ebenfalls nicht. Der Workflow lässt sich auch von Hand starten.

## Lizenz

[MIT](LICENSE)
