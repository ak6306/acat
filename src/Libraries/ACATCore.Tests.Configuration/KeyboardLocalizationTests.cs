using ACAT.Core.UserControlManagement;
using ACAT.Scanners.UserControls;
using ACATResources;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

namespace ACATCore.Tests.Configuration
{
    [TestClass]
    [DoNotParallelize]
    public class KeyboardLocalizationTests
    {
        [DataTestMethod]
        [DataRow("en-US", "Language")]
        [DataRow("es-ES", "Idioma")]
        [DataRow("es-MX", "Idioma")]
        [DataRow("hi-IN", "भाषा")]
        public void AvailableResources_IncludeParentLanguage(string locale, string expected)
        {
            var culture = CultureInfo.GetCultureInfo(locale);
            var cultures = ResourceHelper.GetAvailableResourceCultures(typeof(StringResources).Assembly);

            Assert.IsTrue(cultures.Any(item => item.Name == culture.TwoLetterISOLanguageName));
            Assert.AreEqual(expected, StringResources.ResourceManager.GetString("Language", culture));
        }

        [DataTestMethod]
        [DataRow("en-US", "common")]
        [DataRow("es-ES", "es")]
        [DataRow("es-MX", "es")]
        public void KeyboardConfigs_UseLanguageOverrideThenCommon(string locale, string directory)
        {
            var previousCulture = CultureInfo.CurrentUICulture;
            var root = Path.Combine(AppContext.BaseDirectory, "panelconfigs");
            try
            {
                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(locale);
                Assert.IsTrue(UserControlConfigMap.Load(Array.Empty<string>(), root));
                var keyboards = new[] { typeof(KeyboardAbcUserControl), typeof(KeyboardQwertyUserControl), typeof(KeyboardEditUserControl) };
                foreach (var type in keyboards)
                {
                    UserControlConfigMap.AddUserControlToCache(UserControlConfigMap.GetUserControlId(type), type);
                }

                UserControlConfigMap.CleanupOrphans();
                foreach (var type in keyboards)
                {
                    bool edit = type == typeof(KeyboardEditUserControl);
                    string path = UserControlConfigMap.GetConfigFileForUserControl(type.Name);
                    Assert.AreEqual(Path.Combine(root, edit ? "common" : directory, type.Name + ".xml"), path, true);
                    if (!edit)
                    {
                        AssertLetterKeyboard(path, type == typeof(KeyboardAbcUserControl));
                    }
                }
            }
            finally
            {
                CultureInfo.CurrentUICulture = previousCulture;
                UserControlConfigMap.Reset();
            }
        }

        private static void AssertLetterKeyboard(string path, bool alphabetical)
        {
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Parse, XmlResolver = null, MaxCharactersFromEntities = 65536 };
            using var reader = XmlReader.Create(path, settings);
            var root = XElement.Load(reader);
            var buttons = root.Element("WidgetAttributes").Elements("WidgetAttribute")
                .ToDictionary(item => (string)item.Attribute("name"), item => (string)item.Attribute("value"));
            var layout = root.Element("Layout").Descendants("Widget");
            var keys = layout.Where(item => (string)item.Attribute("class") == "ScannerButton")
                .Select(item => (string)item.Attribute("name")).ToArray();
            var scanned = root.Element("Animations").Descendants("Widget")
                .Select(item => (string)item.Attribute("name")).Where(name => name != "@SelectedWidget").ToArray();

            Assert.AreEqual(40, buttons.Count, path);
            CollectionAssert.AreEquivalent(buttons.Keys.ToArray(), keys, path);
            CollectionAssert.IsSubsetOf(keys, scanned, path);
            CollectionAssert.IsSubsetOf(scanned, layout.Select(item => (string)item.Attribute("name")).ToArray(), path);
            string[] values = Enumerable.Range(1, 40).Select(number => buttons["B" + number]).ToArray();
            string text = string.Concat(values.Where(value => !value.StartsWith("@", StringComparison.Ordinal)));
            Assert.AreEqual(alphabetical ? "abcdefghijklmnopqrstuvwxyz ." : "qwertasdfzxc .yuiopghjklvbnm", text, path);
            Assert.AreEqual("@CmdEditScanner", buttons[alphabetical ? "B10" : "B39"]);
            Assert.AreEqual("@CmdNumberScanner", buttons[alphabetical ? "B11" : "B40"]);
        }
    }
}
