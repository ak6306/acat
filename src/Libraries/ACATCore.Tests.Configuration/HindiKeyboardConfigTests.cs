using ACAT.Core.UserControlManagement;
using ACAT.Extensions.UI.UserControls;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

namespace ACATCore.Tests.Configuration
{
    [TestClass]
    [DoNotParallelize]
    public class HindiKeyboardConfigTests
    {
        private static readonly Type[] HindiControls =
        {
            typeof(HindiMainKeyboard),
            typeof(HindiMoreKeyboard),
            typeof(HindiVowelsKeyboard),
            typeof(HindiNumberKeyboard),
            typeof(HindiDevanagariNumberKeyboard),
        };

        private static readonly (string Name, string Text, string DisabledSelector)[] PlannedPages =
        {
            ("HindiMainKeyboard", "क ग च ज त द न प ब म य र ल स ा ि ी ु ू े ो ् ं", "B36"),
            ("HindiMoreKeyboard", "ख घ ङ छ झ ञ ट ठ ड ढ ण थ ध फ भ व श ष ह ळ ़ ँ ः", "B37"),
            ("HindiVowelsKeyboard", "अ आ इ ई उ ऊ ऋ ए ऐ ओ औ ऑ ऍ ृ ै ौ ॉ ॅ ऽ ? ! , .", "B38"),
        };

        [TestMethod]
        public void HindiKeyboardConfigs_ResolveUnderHiCulture()
        {
            var previousCulture = CultureInfo.CurrentUICulture;
            var root = Path.Combine(AppContext.BaseDirectory, "panelconfigs");
            try
            {
                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("hi-IN");
                Assert.IsTrue(UserControlConfigMap.Load(Array.Empty<string>(), root));
                foreach (var control in HindiControls)
                {
                    UserControlConfigMap.AddUserControlToCache(UserControlConfigMap.GetUserControlId(control), control);
                }

                UserControlConfigMap.CleanupOrphans();
                foreach (var control in HindiControls)
                {
                    string path = UserControlConfigMap.GetConfigFileForUserControl(control.Name);
                    Assert.AreEqual(Path.Combine(root, "hi", control.Name + ".xml"), path, true);
                    Assert.IsTrue(File.Exists(path), path);
                }
            }
            finally
            {
                CultureInfo.CurrentUICulture = previousCulture;
                UserControlConfigMap.Reset();
            }
        }

        [TestMethod]
        public void HindiKeyboardConfigs_UseClassDescriptorIdentifiers()
        {
            var map = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "panelconfigs", "UserControlConfigMap.xml"));
            foreach (var control in HindiControls)
            {
                var entry = map.Descendants("UserControlConfigMapEntry")
                    .Single(item => (string)item.Attribute("name") == control.Name);
                Assert.AreEqual(UserControlConfigMap.GetUserControlId(control), Guid.Parse((string)entry.Attribute("userControlId")), control.Name);
                Assert.AreEqual(control.Name + ".xml", (string)entry.Attribute("configFile"), control.Name);
            }
        }

        [TestMethod]
        public void HindiLetterPages_MatchPlannedTextPositions()
        {
            int total = 0;
            foreach (var page in PlannedPages)
            {
                string path = Path.Combine(AppContext.BaseDirectory, "panelconfigs", "hi", page.Name + ".xml");
                var root = LoadPage(path);
                var entries = root.Element("WidgetAttributes").Elements("WidgetAttribute").ToArray();
                var values = entries.ToDictionary(item => (string)item.Attribute("name"), item => (string)item.Attribute("value"));
                var labels = entries.ToDictionary(item => (string)item.Attribute("name"), item => (string)item.Attribute("label"));
                var layout = root.Element("Layout").Descendants("Widget")
                    .Where(item => (string)item.Attribute("class") == "ScannerButton")
                    .ToDictionary(item => (string)item.Attribute("name"), item => (string)item.Attribute("enabled"));
                var scanned = root.Element("Animations").Descendants("Widget")
                    .Select(item => (string)item.Attribute("name")).Where(name => name != "@SelectedWidget").ToArray();

                Assert.AreEqual(40, values.Count, path);
                CollectionAssert.AreEquivalent(values.Keys.ToArray(), layout.Keys.ToArray(), path);
                CollectionAssert.IsSubsetOf(layout.Keys.ToArray(), scanned, path);

                string[] expected = page.Text.Split(' ');
                Assert.AreEqual(23, expected.Length, path);
                string[] positions = Enumerable.Range(13, 23).Select(number => values["B" + number]).ToArray();
                CollectionAssert.AreEqual(expected, positions, path);
                total += positions.Length;

                foreach (string name in Enumerable.Range(13, 23).Select(number => "B" + number))
                {
                    string label = labels[name];
                    string value = values[name];
                    UnicodeCategory category = value.Length == 1 ? CharUnicodeInfo.GetUnicodeCategory(value[0]) : UnicodeCategory.OtherNotAssigned;
                    if (category == UnicodeCategory.NonSpacingMark || category == UnicodeCategory.SpacingCombiningMark)
                    {
                        Assert.AreEqual("\u25CC" + value, label, path);
                    }
                    else
                    {
                        Assert.AreEqual(value, label, path);
                    }
                }

                Assert.AreEqual("@CmdHindiMain", values["B36"], path);
                Assert.AreEqual("@CmdHindiMore", values["B37"], path);
                Assert.AreEqual("@CmdHindiVowels", values["B38"], path);
                Assert.AreEqual(" ", values["B39"], path);
                Assert.AreEqual("।", values["B40"], path);

                foreach (string selector in new[] { "B36", "B37", "B38" })
                {
                    if (selector == page.DisabledSelector)
                    {
                        Assert.AreEqual("false", layout[selector], path);
                    }
                    else
                    {
                        Assert.IsNull(layout[selector], path);
                    }
                }
            }

            Assert.AreEqual(69, total);
        }

        [TestMethod]
        public void HindiNumberPages_ExposeBothDigitSetsWithVisibleToggle()
        {
            var root = Path.Combine(AppContext.BaseDirectory, "panelconfigs", "hi");
            var latin = LoadAttributes(Path.Combine(root, "HindiNumberKeyboard.xml"));
            var devanagari = LoadAttributes(Path.Combine(root, "HindiDevanagariNumberKeyboard.xml"));

            string[] latinDigits = Enumerable.Range(1, 5).Concat(Enumerable.Range(21, 5)).Select(number => latin["B" + number]).ToArray();
            CollectionAssert.AreEqual(new[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "0" }, latinDigits);

            string[] devanagariDigits = Enumerable.Range(1, 5).Concat(Enumerable.Range(21, 5)).Select(number => devanagari["B" + number]).ToArray();
            CollectionAssert.AreEqual(new[] { "\u0967", "\u0968", "\u0969", "\u096A", "\u096B", "\u096C", "\u096D", "\u096E", "\u096F", "\u0966" }, devanagariDigits);

            Assert.AreEqual("@CmdHindiDigits", latin["B16"]);
            Assert.AreEqual("@CmdHindiDigits", devanagari["B16"]);
            Assert.AreEqual("@CmdEditScanner", latin["B39"]);
            Assert.AreEqual("@CmdGoBack", latin["B40"]);
            Assert.AreEqual("@CmdEditScanner", devanagari["B39"]);
            Assert.AreEqual("@CmdGoBack", devanagari["B40"]);
        }

        private static XElement LoadPage(string path)
        {
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Parse, XmlResolver = null, MaxCharactersFromEntities = 65536 };
            using var reader = XmlReader.Create(path, settings);
            return XElement.Load(reader);
        }

        private static Dictionary<string, string> LoadAttributes(string path)
        {
            return LoadPage(path).Element("WidgetAttributes").Elements("WidgetAttribute")
                .ToDictionary(item => (string)item.Attribute("name"), item => (string)item.Attribute("value"));
        }
    }
}