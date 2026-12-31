using ACAT.Core.CoreInterfaces;
using ACAT.Core.Utility;
using ACAT.Core.WordPredictorManagement;
using ACAT.Core.WordPredictorManagement.Interfaces;
using ACAT.Extension;
using ACAT.Extensions.Onboarding.Onboarding;
using ACAT.Extensions.Onboarding.UI;
using ACAT.Extensions.Onboarding.UI.UserControls;
using ACAT.Extensions.TTSEngines.SAPIEngine;
using ACATResources;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ACATCore.Tests.Configuration
{
    [TestClass]
    [DoNotParallelize]
    public class HindiStartupTests
    {
        private CultureInfo _culture;
        private CultureInfo _uiCulture;
        private CultureInfo _defaultCulture;
        private CultureInfo _defaultUICulture;
        private string _preferencesPath;
        private string _root;

        [TestInitialize]
        public void Initialize()
        {
            _culture = CultureInfo.CurrentCulture;
            _uiCulture = CultureInfo.CurrentUICulture;
            _defaultCulture = CultureInfo.DefaultThreadCurrentCulture;
            _defaultUICulture = CultureInfo.DefaultThreadCurrentUICulture;
            _preferencesPath = ACATPreferences.PreferencesFilePath;
            _root = Path.Combine(Path.GetTempPath(), "ACATLanguage_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_root);
            ACATPreferences.PreferencesFilePath = Path.Combine(_root, "Settings.xml");
            ResourceUtils.SetCulture("en");
        }

        [TestCleanup]
        public void Cleanup()
        {
            CultureInfo.CurrentCulture = _culture;
            CultureInfo.CurrentUICulture = _uiCulture;
            CultureInfo.DefaultThreadCurrentCulture = _defaultCulture;
            CultureInfo.DefaultThreadCurrentUICulture = _defaultUICulture;
            ACATPreferences.PreferencesFilePath = _preferencesPath;
            Directory.Delete(_root, true);
        }

        [TestMethod]
        public void HindiResources_KeepFormatArgumentsAndFallBackToEnglish()
        {
            var resources = StringResources.ResourceManager;
            var hindi = CultureInfo.GetCultureInfo("hi");
            var translated = resources.GetResourceSet(hindi, true, false);
            Assert.IsNotNull(translated);
            foreach (DictionaryEntry entry in translated)
            {
                string key = (string)entry.Key;
                string source = resources.GetString(key, CultureInfo.InvariantCulture);
                Assert.IsFalse(string.IsNullOrWhiteSpace(source), key);
                Assert.IsFalse(string.IsNullOrWhiteSpace((string)entry.Value), key);
                CollectionAssert.AreEquivalent(FormatTokens(source), FormatTokens((string)entry.Value), key);
            }

            ResourceUtils.SetCulture("hi-IN");
            Assert.AreEqual("सीधी देवनागरी टाइपिंग", StringResources.HindiDirectKeyboard);
            Assert.AreEqual("ध्वनि के अनुसार हिंदी टाइपिंग", StringResources.HindiPhoneticKeyboard);
            Assert.AreEqual("संवाद", StringResources.TalkApp);
            Assert.IsNull(translated.GetString("WordPad"));
            Assert.AreEqual("WordPad", StringResources.WordPad);
        }

        [TestMethod]
        public void Finish_PersistsSelectedLanguageAndRestoresItAtStartup()
        {
            var preferences = ACATPreferences.LoadDefaultSettings();
            Assert.IsTrue(preferences.Save());
            var wizard = SelectHindi();
            Assert.AreEqual("en", ACATPreferences.Load().Language);
            Assert.IsTrue(wizard.Complete(preferences));

            ResourceUtils.SetCulture("es");
            var restored = ACATPreferences.Load();
            Assert.IsTrue(restored.OnboardingComplete);
            Assert.AreEqual("hi", restored.Language);
            ResourceUtils.SetCulture(restored.Language);

            Assert.AreEqual("hi-IN", CultureInfo.CurrentCulture.Name);
            Assert.AreEqual("hi-IN", CultureInfo.CurrentUICulture.Name);
            Assert.AreEqual("hi-IN", CultureInfo.DefaultThreadCurrentCulture.Name);
            Assert.AreEqual("hi-IN", CultureInfo.DefaultThreadCurrentUICulture.Name);
            Assert.IsTrue(TextUtils.IsSentenceTerminator('।'));
        }

        [TestMethod]
        public void LeavingSetupBeforeFinish_KeepsTheSavedProfile()
        {
            var original = ACATPreferences.LoadDefaultSettings();
            original.OnboardingComplete = true;
            Assert.IsTrue(original.Save());
            var saved = File.ReadAllBytes(ACATPreferences.PreferencesFilePath);
            SelectHindi();
            CollectionAssert.AreEqual(saved, File.ReadAllBytes(ACATPreferences.PreferencesFilePath));
            Assert.AreEqual("en", CultureInfo.DefaultThreadCurrentUICulture.TwoLetterISOLanguageName);
        }

        [TestMethod]
        public void ReturningToWelcome_DoesNotRestartCountdown()
        {
            var previous = Common.AppPreferences;
            try
            {
                Common.AppPreferences = ACATPreferences.LoadDefaultSettings();
                Common.AppPreferences.OnboardingComplete = true;
                var welcome = new OnboardingWelcome();
                welcome.Initialize(new OnboardingWizard());
                using var first = (UserControlWelcome)welcome.GetFirstStep();
                Assert.IsTrue(first.AllowAutoStart);
                first.OnRemoved();
                using var back = (UserControlWelcome)welcome.GetStep(first.StepId);
                Assert.IsFalse(back.AllowAutoStart);
                Assert.IsTrue(Common.AppPreferences.OnboardingComplete);
            }
            finally
            {
                Common.AppPreferences = previous;
            }
        }

        [TestMethod]
        public void MissingResources_RevertBothCurrentAndDefaultCulturesToEnglish()
        {
            ResourceUtils.SetCulture("hi");
            ResourceUtils.SetCulture("ja-JP");
            Assert.AreEqual("en", CultureInfo.CurrentCulture.TwoLetterISOLanguageName);
            Assert.AreEqual("en", CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);
            Assert.AreEqual("en", CultureInfo.DefaultThreadCurrentCulture.TwoLetterISOLanguageName);
            Assert.AreEqual("en", CultureInfo.DefaultThreadCurrentUICulture.TwoLetterISOLanguageName);
            Assert.IsFalse(TextUtils.IsSentenceTerminator('।'));
        }

        [TestMethod]
        public void FailedSave_RestoresPreviousPreferences()
        {
            var preferences = ACATPreferences.LoadDefaultSettings();
            preferences.Language = "es";
            preferences.OnboardingComplete = false;
            var wizard = SelectHindi();
            ACATPreferences.PreferencesFilePath = string.Empty;
            Assert.IsFalse(wizard.Complete(preferences));
            Assert.AreEqual("es", preferences.Language);
            Assert.IsFalse(preferences.OnboardingComplete);
        }

        [TestMethod]
        public void LanguageDefaults_PreserveExistingPersonalFiles()
        {
            ResourceUtils.SetCulture("hi");
            string install = Path.Combine(_root, "Install");
            string user = Path.Combine(_root, "User");
            Directory.CreateDirectory(Path.Combine(install, "hi"));
            string original = Path.Combine(install, "hi", "phrases.txt");
            string personal = Path.Combine(user, "hi", "phrases.txt");
            File.WriteAllText(original, "नमस्ते");
            ResourceUtils.InstallLanguageForUser(install, user);
            Assert.AreEqual("नमस्ते", File.ReadAllText(personal));
            File.WriteAllText(personal, "सुप्रभात");
            ResourceUtils.InstallLanguageForUser(install, user);
            Assert.AreEqual("सुप्रभात", File.ReadAllText(personal));
        }

        [TestMethod]
        public void HindiVoiceSelection_RequiresAMatchingVoiceAndHonorsPreference()
        {
            var hindi = CultureInfo.GetCultureInfo("hi-IN");
            var english = CultureInfo.GetCultureInfo("en-US");
            var voices = new[] { ("English", english), ("First", hindi), ("Second", hindi) };
            Assert.IsNull(SAPIEngine.FindVoiceForLanguage(voices.Take(1), hindi, "English"));
            Assert.AreEqual("First", SAPIEngine.FindVoiceForLanguage(voices, hindi, "English"));
            Assert.AreEqual("Second", SAPIEngine.FindVoiceForLanguage(voices, hindi, "Second"));
        }

        [TestMethod]
        public void HindiPrediction_InitializesWithoutAnyInstalledPredictor()
        {
            ResourceUtils.SetCulture("hi");
            using var manager = new WordPredictionManager(NullLogger<WordPredictionManager>.Instance);
            Assert.IsTrue(manager.SetActiveWordPredictor());
            Assert.IsTrue(manager.PostInit());
            Assert.IsInstanceOfType(manager.ActiveWordPredictor, typeof(NullWordPredictor));
            Assert.AreEqual(WordPredictionModes.None, manager.ActiveWordPredictor.GetMode());
            Assert.IsFalse(manager.ActiveWordPredictor.SupportsLearning);
            foreach (var type in new[] { PredictionTypes.Words, PredictionTypes.Sentences })
            {
                var request = new WordPredictionRequest("मुझे", "पानी", type, WordPredictionModes.None);
                var response = manager.ActiveWordPredictor.Predict(request);
                Assert.IsTrue(response.Success);
                Assert.IsFalse(response.Results.Any());
            }
        }

        private static string[] FormatTokens(string value)
        {
            return Regex.Matches(value, @"\{\d+\}|xxx|&").Cast<Match>().Select(match => match.Value).ToArray();
        }

        private static OnboardingWizard SelectHindi()
        {
            var wizard = new OnboardingWizard();
            var sequence = new OnboardingSequence();
            var descriptor = new OnboardingLanguageSelect().Descriptor;
            sequence.OnboardingSequenceItems.Add(new OnboardingSequenceItem(descriptor.Id));
            Assert.IsTrue(wizard.Initialize(sequence));
            var step = wizard.GetNextOnboardingExtension();
            using var page = (UserControlLanguageSelect)step.GetFirstStep();
            var languages = (ListBox)page.Controls.Find("listBoxLanguages", true).Single();
            Assert.AreEqual("en", ((LanguageItem)languages.SelectedItem).CultureInfo.Name);
            languages.SelectedItem = languages.Items.Cast<LanguageItem>().Single(item => item.CultureInfo.Name == "hi");
            Assert.AreEqual("अपनी भाषा चुनें", page.Controls.Find("label1", true).Single().Text);
            Assert.AreEqual("आगे", StringResources.buttonNext);
            step.OnEndStep(page, Reason.GotoNext);
            return wizard;
        }
    }
}
