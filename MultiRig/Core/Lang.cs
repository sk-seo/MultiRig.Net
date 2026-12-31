//------------------------------------------------------------------------------
//                               MultiRig.Net
//
//              Copyright (c) 2026 Klaus Schrödl, DF6NP
//
//  C# port of OmniRig 2.1, Copyright (c) 2020 Stephan Andratsch,
//  sponsored by HB9RYZ, based on OmniRig, Copyright (c) 2003
//  Alex Shovkoplyas, VE3NEA. Published under the GPL with the
//  permission of HB9RYZ.
//
//  This program is free software: you can redistribute it and/or modify
//  it under the terms of the GNU General Public License as published by
//  the Free Software Foundation, either version 3 of the License, or
//  (at your option) any later version.
//
//  This program is distributed in the hope that it will be useful,
//  but WITHOUT ANY WARRANTY; without even the implied warranty of
//  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
//  GNU General Public License for more details.
//
//  You should have received a copy of the GNU General Public License
//  along with this program. If not, see <https://www.gnu.org/licenses/>.
//------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace MultiRig.Core
{
    /// <summary>
    /// User interface languages. English is built in and is the master language:
    /// every key that is missing in a language file is shown in English.
    /// Further languages are XML files in the folder "Languages" next to the EXE
    /// and in %APPDATA%\MultiRig.Net\Languages (the latter wins).
    /// A faulty file is never used: it is reported and English is used instead.
    /// The active language is stored as [Startup] Language in MultiRig.Net.ini.
    /// </summary>
    internal static class Lang
    {
        public const string EnglishCode = "en";

        private const string IniSection = "Startup";
        private const string IniKey = "Language";

        /// <summary>English master texts, in the order of the exported template.</summary>
        private static readonly KeyValuePair<string, string>[] EnglishTexts =
        {
            E("Menu.MultiRig",             "&MultiRig"),
            E("Menu.Language",             "&Language"),
            E("Menu.ExportTemplate",       "&Export language template..."),
            E("Menu.Theme",          "&Appearance"),
            E("Theme.Light",         "&Light"),
            E("Theme.Dark",          "&Dark"),
            E("Theme.System",        "&Windows setting"),
            E("Menu.RigFiles",               "&Manage rig files..."),
            E("Menu.RigFolder",            "Open &rig file folder"),
            E("Menu.SettingsFile",         "Open &settings file"),
            E("Menu.LogFile",              "Open &log file"),
            E("Menu.Close",                "&Close"),
            E("Menu.Help",                 "&Help"),
            E("Menu.About",                "&About..."),
            E("Main.RigName",              "Name"),
            E("Main.RigType",              "Rig type"),
            E("Main.Port",                 "Port"),
            E("Main.Poll",                 "Poll interval, ms"),
            E("Main.Timeout",              "Timeout, ms"),
            E("Main.BaudRate",             "Baud rate"),
            E("Main.DataBits",             "Data bits"),
            E("Main.Parity",               "Parity"),
            E("Main.StopBits",             "Stop bits"),
            E("Main.Rts",                  "RTS"),
            E("Main.Dtr",                  "DTR"),
            E("Parity.None",               "None"),
            E("Parity.Odd",                "Odd"),
            E("Parity.Even",               "Even"),
            E("Parity.Mark",               "Mark"),
            E("Parity.Space",              "Space"),
            E("Line.Low",                  "Low"),
            E("Line.High",                 "High"),
            E("Line.Handshake",            "Handshake"),
            E("Port.NotPresent",           "{0} (not present)"),
            E("Column.Rig",                "Rig"),
            E("Column.Name",               "Name"),
            E("Column.Type",               "Type"),
            E("Column.Port",               "Port"),
            E("Column.Status",             "Status"),
            E("Column.Frequency",          "Frequency"),
            E("Column.Mode",               "Mode"),
            E("Column.Split",              "Split"),
            E("Main.RigFilesLoaded",       "{0} rig files loaded"),
            E("Main.RigFilesFaulty",       ", {0} faulty"),
            E("Main.ErrorList",            "Error list..."),
            E("Main.ActiveRigs",           "Active rigs: {0} of {1}"),
            E("Main.Clients",              "Connected clients: {0}"),
            E("Button.Ok",                 "&OK"),
            E("Button.Apply",              "&Apply"),
            E("Button.Cancel",             "&Cancel"),
            E("Button.Donate",             "&Donate (PayPal)..."),
            E("Donate.Text",               "I develop and maintain MultiRig.Net in my spare time and provide it free of charge.\nIf you like the software, I would appreciate a voluntary contribution."),
            E("RigFiles.Title",              "Rig file manager"),
            E("RigFiles.Active",             "Active rig files ({0})"),
            E("RigFiles.Unused",             "Unused rig files ({0})"),
            E("RigFiles.Hint",               "Only active rig files are loaded at startup. The fewer there are, the faster MultiRig.Net starts."),
            E("RigFiles.InUse",              "These rig files are used by a rig and remain active:\n{0}"),
            E("RigFiles.MoveFailed",         "These rig files could not be moved:\n{0}"),
            E("Splash.Title",              "MultiRig.Net is starting"),
            E("Splash.Finishing",          "Finishing"),
            E("FirstRun.Title",            "MultiRig.Net - first start"),
            E("FirstRun.Import",           "No MultiRig.Net settings were found.\n\nSettings of {0} were found:\n{1}\n\nTake over the settings of Rig 1 to Rig {2}?"),
            E("About.Title",               "About MultiRig.Net"),
            E("About.Version",             "Version {0}  (64 bit)"),
            E("About.Credit1",             "OmniRig © 2003 Alex Shovkoplyas, VE3NEA"),
            E("About.Credit2",             "OmniRig 2.1 © 2020 Stephan Andratsch, sponsored by HB9RYZ"),
            E("About.Credit3",             "MultiRig.Net (C# port) © 2026 Klaus Schrödl, DF6NP"),
            E("About.License",             "GNU General Public License v3 (GPL-3.0-or-later)"),
            E("Message.ComRegisterFailed", "The COM server could not be registered:\n{0}"),
            E("Message.Registered",        "MultiRig.Net has been registered as OmniRig 2.1 COM server:\n{0}"),
            E("Message.Unregistered",      "The registration of MultiRig.Net has been removed."),
            E("Message.RegisterError",     "Registration failed:\n{0}"),
            E("Message.RunAsAdmin",        "Please start the command prompt as administrator."),
            E("Language.ErrorTitle",       "MultiRig.Net - language files"),
            E("Language.FilesWithErrors",  "The following language files contain errors and were not loaded:"),
            E("Language.Fallback",         "The language \"{0}\" is not available. English is used instead."),
            E("Language.ExportTitle",      "Export language template"),
            E("Language.TemplateSaved",    "The language template has been saved:\n{0}\n\nChange code and name in the <Language> line, translate the texts and save the file in the Languages folder. It is loaded at the next start."),
        };

        private static readonly Dictionary<string, string> English = BuildEnglish();
        private static readonly List<LanguageFile> Files = new List<LanguageFile>();
        private static Dictionary<string, string> _active = English;

        /// <summary>Code of the active language, e.g. "en" or "de".</summary>
        public static string Code { get; private set; } = EnglishCode;

        /// <summary>
        /// Error text from loading the language files, shown once by the main
        /// window (a COM-started instance without window only logs it).
        /// </summary>
        public static string PendingError { get; set; }

        /// <summary>Raised after the language has been changed at run time.</summary>
        public static event EventHandler Changed;

        /// <summary>All usable languages (English + valid files), sorted by name.</summary>
        public static IList<LanguageInfo> Available
        {
            get
            {
                var list = new List<LanguageInfo> { new LanguageInfo(EnglishCode, "English", null) };
                list.AddRange(Files.Select(f => new LanguageInfo(f.Code, f.Name, f.FileName)));
                return list.OrderBy(l => l.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
            }
        }

        // ---------------------------------------------------------------------
        // translation
        // ---------------------------------------------------------------------

        /// <summary>Text for <paramref name="key"/>: active language, else English, else the key itself.</summary>
        public static string T(string key)
        {
            string text;
            if (_active.TryGetValue(key, out text) || English.TryGetValue(key, out text))
                return text;
            return key;
        }

        /// <summary>Formatted text; falls back to English if the translation cannot be formatted.</summary>
        public static string T(string key, params object[] args)
        {
            try
            {
                return string.Format(CultureInfo.CurrentCulture, T(key), args);
            }
            catch (FormatException)
            {
                string english;
                return English.TryGetValue(key, out english)
                    ? string.Format(CultureInfo.CurrentCulture, english, args)
                    : key;
            }
        }

        // ---------------------------------------------------------------------
        // loading
        // ---------------------------------------------------------------------

        /// <summary>
        /// Loads all language files and activates the language from the INI.
        /// Never throws: any problem ends with English.
        /// </summary>
        public static void Initialize()
        {
            var report = new StringBuilder();
            try
            {
                Files.Clear();
                foreach (string folder in AppPaths.LanguageFolders)
                    LoadFolder(folder, report);
            }
            catch (Exception ex)
            {
                report.AppendLine(ex.Message);
            }

            string wanted = ReadIniCode();
            if (!Activate(wanted))
            {
                if (report.Length > 0)
                    report.AppendLine();
                report.AppendLine(T("Language.Fallback", wanted));
            }

            if (report.Length > 0)
            {
                string text = report.ToString().TrimEnd();
                Logger.Log("Language files: " + text.Replace(Environment.NewLine, " | "));
                PendingError = text;
            }
        }

        private static void LoadFolder(string folder, StringBuilder report)
        {
            if (!Directory.Exists(folder))
                return;

            foreach (string file in Directory.GetFiles(folder, "*.xml").OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
            {
                List<string> errors;
                List<string> warnings;
                LanguageFile lang = LanguageFile.Load(file, English, out errors, out warnings);

                foreach (string w in warnings)
                    Logger.Log("Language file {0}: {1}", file, w);

                if (lang == null)
                {
                    if (report.Length == 0)
                        report.AppendLine(T("Language.FilesWithErrors"));
                    report.AppendLine();
                    report.AppendLine(file);
                    foreach (string e in errors.Take(10))
                        report.AppendLine("   " + e);
                    if (errors.Count > 10)
                        report.AppendLine(string.Format("   ... ({0})", errors.Count));
                    continue;
                }

                if (string.Equals(lang.Code, EnglishCode, StringComparison.OrdinalIgnoreCase))
                {
                    Logger.Log("Language file {0}: English is built in, file ignored", file);
                    continue;
                }

                // same code in a later folder (APPDATA) replaces the earlier one
                Files.RemoveAll(f => string.Equals(f.Code, lang.Code, StringComparison.OrdinalIgnoreCase));
                Files.Add(lang);
                Logger.Log("Language file {0}: {1} ({2}), {3} texts", file, lang.Name, lang.Code, lang.Strings.Count);
            }
        }

        private static bool Activate(string code)
        {
            if (string.IsNullOrEmpty(code) || string.Equals(code, EnglishCode, StringComparison.OrdinalIgnoreCase))
            {
                _active = English;
                Code = EnglishCode;
                return true;
            }

            LanguageFile lang = Files.FirstOrDefault(f => string.Equals(f.Code, code, StringComparison.OrdinalIgnoreCase));
            if (lang == null)
            {
                _active = English;
                Code = EnglishCode;
                return false;
            }

            _active = lang.Strings;
            Code = lang.Code;
            return true;
        }

        /// <summary>Switches the language at run time and stores it in the INI.</summary>
        public static void Select(string code)
        {
            if (!Activate(code))
                return;
            WriteIniCode(Code);
            EventHandler handler = Changed;
            if (handler != null)
                handler(null, EventArgs.Empty);
        }

        // ---------------------------------------------------------------------
        // INI: [Startup] Language = language code, e.g. "de"
        // ---------------------------------------------------------------------

        private static string ReadIniCode()
        {
            try
            {
                return new IniFile(AppPaths.SettingsFile).ReadString(IniSection, IniKey, EnglishCode).Trim().ToLowerInvariant();
            }
            catch (Exception)
            {
                return EnglishCode;
            }
        }

        private static void WriteIniCode(string code)
        {
            try
            {
                AppPaths.EnsureSettingsFolder();
                new IniFile(AppPaths.SettingsFile).WriteString(IniSection, IniKey, code);
            }
            catch (Exception ex)
            {
                Logger.Log("Writing language to INI failed: {0}", ex.Message);
            }
        }

        // ---------------------------------------------------------------------
        // template
        // ---------------------------------------------------------------------

        /// <summary>Writes the English master texts as a template for a new language.</summary>
        public static void ExportTemplate(string fileName)
        {
            var settings = new XmlWriterSettings
            {
                Indent = true,
                IndentChars = "  ",
                Encoding = new UTF8Encoding(true),
                NewLineChars = "\r\n",
            };

            using (XmlWriter w = XmlWriter.Create(fileName, settings))
            {
                w.WriteStartDocument();
                w.WriteComment(TemplateHelp);
                w.WriteStartElement("Language");
                w.WriteAttributeString("code", "xx");
                w.WriteAttributeString("name", "New language");
                w.WriteAttributeString("author", "");
                w.WriteAttributeString("version", "1");
                foreach (KeyValuePair<string, string> pair in EnglishTexts)
                {
                    w.WriteStartElement("String");
                    w.WriteAttributeString("key", pair.Key);
                    w.WriteString(pair.Value);
                    w.WriteEndElement();
                }
                w.WriteEndElement();
                w.WriteEndDocument();
            }
        }

        private const string TemplateHelp = @"
  MultiRig.Net language file

  How to create a new language:
  1. Copy this file and give it any name, e.g. fr.xml.
  2. In the <Language> line set
       code    = ISO 639-1 language code, e.g. ""fr""
       name    = name of the language in that language, e.g. ""Français""
       author  = your name / call sign
  3. Translate the text between <String key=""..."">  and  </String>.
     Never change key=""..."".
  4. Keep placeholders like {0} and {1}.
  5. Special characters must be written as:  &  ->  &amp;    <  ->  &lt;
     A '&' in front of a letter marks the Alt shortcut in menus and buttons.
  6. Save the file as UTF-8 in the folder Languages next to MultiRig.exe or in
     %APPDATA%\MultiRig.Net\Languages and restart MultiRig.Net.
     Select the language in the menu MultiRig -> Language.

  Missing texts are shown in English. A faulty file is not loaded: MultiRig.Net
  shows the line with the error and uses English.
";

        // ---------------------------------------------------------------------

        private static Dictionary<string, string> BuildEnglish()
        {
            var dict = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (KeyValuePair<string, string> pair in EnglishTexts)
                dict[pair.Key] = pair.Value;
            return dict;
        }

        private static KeyValuePair<string, string> E(string key, string text)
        {
            return new KeyValuePair<string, string>(key, text);
        }
    }

    /// <summary>Entry of the language menu.</summary>
    internal sealed class LanguageInfo
    {
        public LanguageInfo(string code, string name, string fileName)
        {
            Code = code;
            Name = name;
            FileName = fileName;
        }

        public string Code { get; private set; }
        public string Name { get; private set; }
        public string FileName { get; private set; }
    }

    /// <summary>One language file, loaded and checked.</summary>
    internal sealed class LanguageFile
    {
        private static readonly Regex CodePattern = new Regex(@"^[a-zA-Z]{2,3}(-[a-zA-Z0-9]{2,8})?$");
        private static readonly Regex Placeholder = new Regex(@"\{(\d+)[^{}]*\}");

        public string FileName { get; private set; }
        public string Code { get; private set; }
        public string Name { get; private set; }
        public Dictionary<string, string> Strings { get; private set; }

        /// <summary>
        /// Loads and checks a language file. Returns null if the file contains
        /// errors; unknown keys and empty texts are only warnings.
        /// </summary>
        public static LanguageFile Load(string fileName, Dictionary<string, string> english,
            out List<string> errors, out List<string> warnings)
        {
            errors = new List<string>();
            warnings = new List<string>();

            XDocument doc;
            try
            {
                var settings = new XmlReaderSettings
                {
                    DtdProcessing = DtdProcessing.Prohibit,
                    XmlResolver = null,
                    IgnoreComments = true,
                };
                using (XmlReader reader = XmlReader.Create(fileName, settings))
                    doc = XDocument.Load(reader, LoadOptions.SetLineInfo);
            }
            catch (XmlException ex)
            {
                errors.Add(ex.Message);   // contains line and position
                return null;
            }
            catch (Exception ex)
            {
                errors.Add(ex.Message);
                return null;
            }

            XElement root = doc.Root;
            if (root == null || root.Name.LocalName != "Language")
            {
                errors.Add("The root element must be <Language>.");
                return null;
            }

            var lang = new LanguageFile
            {
                FileName = fileName,
                Code = ((string)root.Attribute("code") ?? string.Empty).Trim(),
                Name = ((string)root.Attribute("name") ?? string.Empty).Trim(),
                Strings = new Dictionary<string, string>(StringComparer.Ordinal),
            };

            if (!CodePattern.IsMatch(lang.Code))
                errors.Add(At(root) + "Attribute code=\"" + lang.Code + "\" is missing or invalid (e.g. code=\"fr\").");
            if (lang.Name.Length == 0)
                errors.Add(At(root) + "Attribute name is missing (e.g. name=\"Français\").");

            foreach (XElement element in root.Elements())
            {
                if (element.Name.LocalName != "String")
                {
                    errors.Add(At(element) + "Unknown element <" + element.Name.LocalName + ">, expected <String>.");
                    continue;
                }

                string key = ((string)element.Attribute("key") ?? string.Empty).Trim();
                if (key.Length == 0)
                {
                    errors.Add(At(element) + "Attribute key is missing.");
                    continue;
                }
                if (lang.Strings.ContainsKey(key))
                {
                    errors.Add(At(element) + "Key \"" + key + "\" occurs twice.");
                    continue;
                }

                string englishText;
                if (!english.TryGetValue(key, out englishText))
                {
                    warnings.Add(At(element) + "unknown key \"" + key + "\" ignored");
                    continue;
                }

                string text = element.Value.Replace("\r\n", "\n");
                if (text.Trim().Length == 0)
                {
                    warnings.Add(At(element) + "empty text for \"" + key + "\", English is used");
                    continue;
                }

                string problem = CheckPlaceholders(text, englishText);
                if (problem != null)
                {
                    errors.Add(At(element) + "Key \"" + key + "\": " + problem);
                    continue;
                }

                lang.Strings.Add(key, text);
            }

            return errors.Count == 0 ? lang : null;
        }

        /// <summary>The translation must use the same {n} placeholders and be formattable.</summary>
        private static string CheckPlaceholders(string text, string english)
        {
            var expected = new SortedSet<int>(Placeholder.Matches(english).Cast<Match>().Select(m => int.Parse(m.Groups[1].Value)));
            var found = new SortedSet<int>(Placeholder.Matches(text).Cast<Match>().Select(m => int.Parse(m.Groups[1].Value)));

            if (!expected.SetEquals(found))
                return string.Format("placeholders {0} expected, found {1}.", Describe(expected), Describe(found));

            try
            {
                string.Format(CultureInfo.InvariantCulture, text, Enumerable.Repeat((object)"x", 10).ToArray());
            }
            catch (FormatException)
            {
                return "invalid use of { or }.";
            }
            return null;
        }

        private static string Describe(SortedSet<int> set)
        {
            return set.Count == 0 ? "none" : string.Join(" ", set.Select(i => "{" + i + "}"));
        }

        private static string At(XObject node)
        {
            var info = (IXmlLineInfo)node;
            return info.HasLineInfo() ? string.Format("Line {0}: ", info.LineNumber) : string.Empty;
        }
    }
}
