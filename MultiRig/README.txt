===============================================================================
                              MultiRig.Net 1.1
===============================================================================

  OmniRig 2.1 compatible CAT server for Windows (64 bit)

  OmniRig          (c) 2003 Alex Shovkoplyas, VE3NEA
  OmniRig 2.1      (c) 2020 Stephan Andratsch, sponsored by HB9RYZ
  MultiRig.Net     (c) 2026 Klaus Schrödl, DF6NP (C# port)

  GNU General Public License v3 (GPL-3.0-or-later), see LICENSE
  Homepage: http://www.hb9ryz.ch/multirig/index.html

==============================================================================
 ENGLISH
===============================================================================

1. What is MultiRig.Net?
------------------------
MultiRig.Net is a re-implementation based on OmniRig 2.1 in C# (.NET Framework 4.8).
It controls up to four transceivers via CAT (serial / USB) and makes them
available to other programs through the OmniRig 2.1 COM interface.

MultiRig.Net is functionally identical to OmniRig 2.1 and uses the same COM
identifiers. Programs that work with OmniRig 2.1 (e.g. HDSDR) work with
MultiRig.Net without any change.

OmniRig 1.x is independent and may remain installed.

Requirements: Windows 10 or 11 (64 bit), .NET Framework 4.8
(included in Windows 10 version 1903 and later and in Windows 11).


2. Installation
---------------
IMPORTANT: Please uninstall any existing installation of OmniRig 2.1
(omnirig2.exe) first. Both programs use the same COM interface and would
overwrite each other's registration.

The setup copies MultiRig.Net to
    C:\Program Files\MultiRig.Net\
and registers it as COM server. This requires administrator rights.

Manual registration (only if needed, command prompt as administrator, in the
program folder):
    MultiRig.exe /regserver       register
    MultiRig.exe /unregserver     remove registration
    add /s                        no messages

If the program folder is moved, run /regserver again. The file OmniRig2.tlb
must always be next to MultiRig.exe.


3. Uninstallation
-----------------
Close MultiRig.Net first (and all programs using it), then uninstall via
"Apps & features". Settings and rig files in %APPDATA%\MultiRig.Net are kept.


4. Files and folders
--------------------
Program          C:\Program Files\MultiRig.Net\
                   MultiRig.exe, MultiRig.Net.tlb, LICENSE, Languages\, Rigs\
Settings         %APPDATA%\MultiRig.Net\MultiRig.Net.ini
Rig files        %APPDATA%\MultiRig.Net\Rigs\
  not loaded     %APPDATA%\MultiRig.Net\Rigs\Unused\
Own languages    %APPDATA%\MultiRig.Net\Languages\
Log file         %APPDATA%\MultiRig.Net\MultiRig.Net.log

%APPDATA% is usually C:\Users\<name>\AppData\Roaming.
The folders can also be opened from the "MultiRig" menu.

On the first start MultiRig.Net creates these folders and copies the rig
files delivered in the program folder to Rigs\. Own or modified rig files
are never overwritten.


5. First start and configuration
--------------------------------
MultiRig.Net starts automatically as soon as a program such as HDSDR
accesses it. It can also be started directly from the Start menu.

The window has one tab "Rig 1" to "Rig 4" per transceiver:
  Name              any name, shown on the tab
  Rig type          rig description (rig file), NONE = not used
  Port              COM port of the rig; ports not present are marked
  Poll interval     how often the rig is polled (default 500 ms)
  Timeout           time to wait for a reply (default 4000 ms)
  Baud rate, data bits, parity, stop bits, RTS, DTR
                    must match the CAT settings of the rig

"Apply" activates the changes immediately, "OK" applies and closes the window.
Only rigs whose settings have changed are restarted.

The list below the tabs shows status, frequency, mode and split of all rigs.
The status LED is also shown on the tabs: green = on-line, red = configured
but not connected, gray = not configured (NONE).
The status bar shows the active rigs and the number of loaded rig files. The
number of connected programs (clients) is shown as a tooltip.

Menu MultiRig -> Manage rig files: moves rig files you do not need to the
folder Unused and back. Only active rig files are loaded at startup, the fewer
there are, the faster MultiRig.Net starts. Files used by a rig remain active.

Closing the window: while programs are still connected, the window is only
hidden and MultiRig.Net keeps running. It terminates by itself when the last
program disconnects.


6. Language
-----------
Menu MultiRig -> Language. Included are English (built in), German, French,
Italian, Spanish, Dutch and Polish.

Your own translation:
  1. Menu MultiRig -> Language -> Export language template...
  2. In the line <Language ...> enter code (e.g. "sv") and name
     (e.g. "Svenska") and translate the texts. Instructions are in the header
     of the file.
  3. Save the file as UTF-8 in the folder for own languages (see 4.) and
     restart MultiRig.Net.

Missing texts are shown in English. A faulty language file is not loaded:
MultiRig.Net reports the line with the error and uses English. Corrections
and new languages are welcome!


7. Appearance (dark mode)
-------------------------
Menu MultiRig -> Appearance: Light, Dark or Windows setting.
With "Windows setting" MultiRig.Net follows the light / dark app mode of
Windows. Message boxes stay light for technical reasons.


8. Troubleshooting
------------------
Status "Rig is not responding"
  - Check COM port, baud rate etc. and compare with the settings of the rig.
    For Icom rigs also the CI-V address in the rig file.
  - Is the COM port used by another program (e.g. a logbook with its own
    CAT control)?

Rig file missing in the list
  - Faulty rig files are not loaded. The button "Error list..." shows why.

A program cannot connect (error CO_E_SERVER_EXEC_FAILURE or 0x80080005)
  - The program and MultiRig.Net must run with the same rights. If the program
    runs "as administrator" and MultiRig.Net does not (or vice versa), Windows
    refuses the connection. Start both normally.
  - Check the registration or run /regserver again (see 2.).

Frequency or split not shown
  - MultiRig.Net only shows values that the rig file can read.

Log file
  Add to MultiRig.Net.ini and restart MultiRig.Net:
      [Debug]
      Log=1
  Log=1 writes continuously to the log file. It is recreated at every
  start, the previous log is lost.
  Log=2 reopens the file for every line and appends (slower). Runs are
  separated by a "==========" line, several instances running at the same
  time are logged as well. The file keeps growing and should be deleted
  from time to time.
  Log=0 or removing the entry switches logging off. Open it via menu
  MultiRig -> Open log file.


9. Licence
----------
MultiRig.Net is freeware and licensed under the GNU General Public License v3 
(GPL-3.0-or-later) (see LICENSE or https://www.gnu.org/licenses/gpl-3.0.txt).
It is based on OmniRig by Alex Shovkoplyas, VE3NEA, and OmniRig 2.1 by 
Stephan Andratsch (sponsored by HB9RYZ).

The software is provided "as is", without warranty of any kind. Use at your
own risk.

===============================================================================
 DEUTSCH
===============================================================================
1. Was ist MultiRig.Net?
------------------------
MultiRig.Net ist eine Neu-Implementierung basierend auf OmniRig 2.1 in C# 
(.NET Framework 4.8). Es steuert bis zu vier Transceiver über CAT (seriell / USB) 
und stellt sie anderen Programmen über die COM-Schnittstelle von OmniRig 2.1 
zur Verfügung.

MultiRig.Net ist funktional identisch mit OmniRig 2.1 und verwendet dieselben
COM-Kennungen. Programme, die mit OmniRig 2.1 arbeiten (z. B. HDSDR), arbeiten
ohne Änderung auch mit MultiRig.Net.

OmniRig 1.x ist davon unabhängig und kann parallel installiert bleiben.

Voraussetzungen: Windows 10 oder 11 (64 Bit), .NET Framework 4.8
(ist in Windows 10 ab Version 1903 und in Windows 11 enthalten).


2. Installation
---------------
WICHTIG: Eine vorhandene Installation von OmniRig 2.1 (omnirig2.exe) bitte
vorher deinstallieren. Beide Programme verwenden dieselbe COM-Schnittstelle
und würden sich gegenseitig die Registrierung überschreiben.

Das Setup kopiert MultiRig.Net nach
    C:\Program Files\MultiRig.Net\
und registriert es als COM-Server. Dafür sind Administratorrechte nötig.

Manuelle Registrierung (nur falls nötig, Eingabeaufforderung als Administrator,
im Programmordner):
    MultiRig.exe /regserver       registrieren
    MultiRig.exe /unregserver     Registrierung entfernen
    Zusatz /s                     ohne Meldungen

Wird der Programmordner verschoben, muss /regserver erneut ausgeführt werden.
Die Datei MultiRig.Net.tlb muss immer neben MultiRig.exe liegen.


3. Deinstallation
-----------------
MultiRig.Net vorher beenden (auch alle Programme, die es verwenden), dann über
"Apps und Features" deinstallieren. Einstellungen und Rig-Dateien in
%APPDATA%\MultiRig.Net bleiben erhalten.


4. Dateien und Ordner
---------------------
Programm         C:\Program Files\MultiRig.Net\
                   MultiRig.exe, MultiRig.Net.tlb, LICENSE, Languages\, Rigs\
Einstellungen    %APPDATA%\MultiRig.Net\MultiRig.Net.ini
Rig-Dateien      %APPDATA%\MultiRig.Net\Rigs\
  nicht geladen  %APPDATA%\MultiRig.Net\Rigs\Unused\
Eigene Sprachen  %APPDATA%\MultiRig.Net\Languages\
Log-Datei        %APPDATA%\MultiRig.Net\MultiRig.Net.log

%APPDATA% ist normalerweise C:\Users\<Name>\AppData\Roaming.
Die Ordner lassen sich auch über das Menü "MultiRig" öffnen.

Beim ersten Start legt MultiRig.Net diese Ordner an und kopiert die
mitgelieferten Rig-Dateien aus dem Programmordner nach Rigs\. Eigene oder
geänderte Rig-Dateien werden nie überschrieben.


5. Erster Start und Konfiguration
---------------------------------
MultiRig.Net startet automatisch, sobald ein Programm wie HDSDR darauf
zugreift. Man kann es auch direkt über das Startmenü starten.

Im Fenster gibt es für jedes Gerät einen Reiter "Rig 1" bis "Rig 4":
  Name              frei wählbar, erscheint auf dem Reiter
  Rig-Typ           Gerätebeschreibung (Rig-Datei), NONE = nicht verwendet
  Port              COM-Port des Geräts; nicht vorhandene Ports sind markiert
  Abfrageintervall  wie oft das Gerät abgefragt wird (Standard 500 ms)
  Timeout           Wartezeit auf eine Antwort (Standard 4000 ms)
  Baudrate, Datenbits, Parität, Stoppbits, RTS, DTR
                    müssen mit den CAT-Einstellungen am Gerät übereinstimmen

"Übernehmen" aktiviert die Änderungen sofort, "OK" übernimmt und schließt das
Fenster. Neu gestartet werden nur Geräte, deren Einstellungen sich geändert
haben.

Die Liste unter den Reitern zeigt Status, Frequenz, Mode und Split aller
Geräte. Die Status-LED erscheint auch auf den Reitern: grün = online,
rot = konfiguriert, aber nicht verbunden, grau = nicht konfiguriert (NONE).
Die Statusleiste zeigt die aktiven Rigs und die Anzahl der geladenen
Rig-Dateien, als Tooltip auch die Anzahl der verbundenen Programme (Clients).

Menü MultiRig -> Rig-Dateien verwalten: verschiebt nicht benötigte Rig-Dateien
in den Ordner Unused und zurück. Beim Start werden nur die aktiven Rig-Dateien
geladen, je weniger es sind, desto schneller startet MultiRig.Net. Von einem
Rig benutzte Dateien bleiben aktiv.

Schließen des Fensters: Solange noch Programme verbunden sind, wird das
Fenster nur ausgeblendet und MultiRig.Net läuft weiter. Es beendet sich
selbst, wenn das letzte Programm die Verbindung trennt.


6. Sprache
----------
Menü MultiRig -> Sprache. Mitgeliefert werden Englisch (eingebaut), Deutsch,
Französisch, Italienisch, Spanisch, Niederländisch und Polnisch.

Eigene Übersetzung:
  1. Menü MultiRig -> Sprache -> Sprachvorlage exportieren...
  2. In der Zeile <Language ...> code (z. B. "sv") und name (z. B. "Svenska")
     eintragen, die Texte übersetzen. Die Anleitung steht im Kopf der Datei.
  3. Die Datei als UTF-8 im Ordner für eigene Sprachen speichern (siehe 4.)
     und MultiRig.Net neu starten.

Fehlende Texte werden auf Englisch angezeigt. Eine fehlerhafte Sprachdatei
wird nicht geladen: MultiRig.Net meldet die Zeile mit dem Fehler und verwendet
Englisch. Korrekturen und neue Sprachen sind willkommen!


7. Darstellung (Dark Mode)
--------------------------
Menü MultiRig -> Darstellung: Hell, Dunkel oder Windows-Einstellung.
Bei "Windows-Einstellung" folgt MultiRig.Net dem hellen bzw. dunklen App-Modus
von Windows. Meldungsfenster bleiben aus technischen Gründen hell.


8. Fehlersuche
--------------
Status "Rig is not responding"
  - Richtigen COM-Port, Baudrate usw. prüfen, mit den Einstellungen am Gerät
    vergleichen. Bei Icom auch die CI-V-Adresse in der Rig-Datei.
  - Belegt ein anderes Programm den COM-Port (z. B. ein Logbuch mit eigener
    CAT-Steuerung)?

Rig-Datei fehlt in der Liste
  - Fehlerhafte Rig-Dateien werden nicht geladen. Die Schaltfläche
    "Fehlerliste..." zeigt die Gründe.

Ein Programm kann keine Verbindung herstellen (Fehler CO_E_SERVER_EXEC_FAILURE
oder 0x80080005)
  - Programm und MultiRig.Net müssen mit denselben Rechten laufen. Läuft das
    Programm "als Administrator", MultiRig.Net aber nicht (oder umgekehrt),
    lässt Windows die Verbindung nicht zu. Beide normal starten.
  - Registrierung prüfen bzw. /regserver erneut ausführen (siehe 2.).

Frequenz oder Split werden nicht angezeigt
  - MultiRig.Net zeigt nur Werte an, die die Rig-Datei auslesen kann.

Log-Datei
  In MultiRig.Net.ini eintragen und MultiRig.Net neu starten:
      [Debug]
      Log=1
  Log=1 schreibt laufend in die Log-Datei. Sie wird bei jedem Start neu
  angelegt, das vorherige Log geht dabei verloren.
  Log=2 öffnet die Datei für jede Zeile neu und hängt an (langsamer). Die
  Läufe sind durch eine Linie "==========" getrennt, auch mehrere
  gleichzeitig laufende Instanzen werden protokolliert. Die Datei wächst
  dabei ständig und sollte gelegentlich gelöscht werden.
  Log=0 oder Eintrag löschen schaltet das Log ab. Anzeigen über Menü
  MultiRig -> Log-Datei öffnen.


9. Lizenz
---------
MultiRig.Net ist Freeware und steht unter der GNU General Public License v3 
(GPL-3.0-or-later) (siehe LICENSE bzw. https://www.gnu.org/licenses/gpl-3.0.txt. 
Es basiert auf OmniRig von Alex Shovkoplyas, VE3NEA, und OmniRig 2.1 von 
Stephan Andratsch (gesponsert von HB9RYZ).

Die Software wird ohne Gewähr bereitgestellt. Die Verwendung erfolgt auf
eigene Verantwortung.
