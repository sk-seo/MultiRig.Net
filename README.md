# MultiRig.Net

MultiRig.Net is a CAT control server for Windows. It controls up to four amateur radio transceivers via serial or USB ports and makes them available to other programs through the COM interface of OmniRig 2.1.

It is a port of OmniRig 2.1 to C# (.NET Framework 4.8, WinForms) and uses the same COM identifiers. Programs written for OmniRig 2.1 can use it without changes.

## Features

- Up to four rigs at the same time
- Rig description files in the OmniRig format
- Import of existing rig settings from OmniRig 1.x or 2.1 on first start
- Status LEDs for all rigs in the table and on the tabs
- Rig file manager to deactivate unused rig files for a faster start
- Light and dark appearance
- User interface in English, Dutch, French, German, Italian, Japanese, Polish, Portuguese, Spanish and Ukrainian

## Requirements

- Windows 10 or 11, 64 bit
- .NET Framework 4.8

## Installation

1. Uninstall OmniRig 2.1 if it is installed. Both programs use the same COM identifiers and cannot be installed side by side. OmniRig 1.x is independent and can stay.
2. Download the setup file from the **Releases** page of this repository and run it.

The setup file is not digitally signed, so Windows may show a warning when you start it. Official versions are published only on the Releases page of this repository.

## Getting started

Start MultiRig.Net, choose the rig type and COM port on one of the tabs *Rig 1* to *Rig 4*, and set the serial parameters to match the CAT settings of your transceiver. After that, MultiRig.Net starts automatically whenever a program accesses it.

Settings, rig files and the log file are stored in `%APPDATA%\MultiRig.Net`. They are kept when you update or uninstall the program.

## Troubleshooting

**The rig is not responding.** Compare the COM port and serial parameters with the settings of the transceiver. Make sure no other program is using the same COM port.

**A program cannot connect to MultiRig.Net.** Both programs must run with the same rights. If one of them runs as administrator and the other does not, Windows refuses the connection.

**Log file.** Close MultiRig.Net, set `Log=1` in the `[Debug]` section of `%APPDATA%\MultiRig.Net\MultiRig.Net.ini` and start it again.

## Building from source

1. Open `MultiRig.Net.sln` in Visual Studio 2019 or 2022 with the .NET Framework 4.8 developer pack installed.
2. Build the configuration *Release | x64*.
3. To use your own build, open a command prompt as administrator in the output folder and register the COM server:

   ```
   MultiRig.exe /regserver
   ```

   `MultiRig.exe /unregserver` removes the registration.

The projects that create the setup file are not part of this repository.

## Contributing

Bug reports, corrections to translations and rig files are welcome. Please open an issue.

If you publish a modified version, please use a different name so that users can tell it apart from this one.

## Licence and credits

MultiRig.Net is free software, licensed under the GNU General Public License, version 3 or (at your option) any later version. See [LICENSE](LICENSE). It comes without any warranty.

- OmniRig: Alex Shovkoplyas, VE3NEA
- OmniRig 2.1: Stephan Andratsch, sponsored by HB9RYZ
- MultiRig.Net (C# port): Klaus Schrödl, DF6NP
