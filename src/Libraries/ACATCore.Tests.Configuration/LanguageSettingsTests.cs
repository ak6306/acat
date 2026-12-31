using ACAT.Core.Utility;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;
using System.IO;

namespace ACATCore.Tests.Configuration
{
    [TestClass]
    [DoNotParallelize]
    public class LanguageSettingsTests
    {
        [DataTestMethod]
        [DataRow('।')]
        [DataRow('॥')]
        public void SwitchingLanguage_UsesPackagedHindiPunctuationOnlyForHindi(char punctuation)
        {
            var previousCulture = CultureInfo.CurrentUICulture;
            string path = Path.Combine(AppContext.BaseDirectory, "hi", "LanguageSettings.xml");
            Assert.IsTrue(File.Exists(path), path);
            DateTime lastWrite = File.GetLastWriteTimeUtc(path);
            try
            {
                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
                Assert.IsFalse(TextUtils.IsTerminator(punctuation));

                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("hi-IN");
                var settings = ResourceUtils.LanguageSettings();
                Assert.IsTrue(TextUtils.IsTerminator(punctuation));
                Assert.IsTrue(TextUtils.IsSentenceTerminator(punctuation));
                Assert.IsTrue(TextUtils.IsSentenceTerminator('?'));
                Assert.IsTrue(settings.IsDeletePrecedingSpacesChar(punctuation));
                Assert.IsTrue(settings.ShouldInsertSpaceAfter(punctuation, '\0'));
                Assert.IsTrue(settings.ShouldInsertSpaceAfter(punctuation, 'क'));
                Assert.IsFalse(settings.ShouldInsertSpaceAfter(punctuation, ' '));
                Assert.IsFalse(settings.ShouldInsertSpaceAfter(punctuation, '\r'));
                Assert.IsFalse(settings.ShouldInsertSpaceAfter(punctuation, '\n'));

                string text = "हाँ" + punctuation + "पानी" + punctuation + " ";
                Assert.IsTrue(TextUtils.GetPrevWordOffset(text, text.Length, out int offset, out int count));
                Assert.AreEqual("हाँ" + punctuation, text.Remove(offset, count));

                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("es-MX");
                Assert.IsFalse(TextUtils.IsSentenceTerminator(punctuation));
                Assert.IsTrue(TextUtils.IsSentenceTerminator('.'));
                Assert.AreEqual(lastWrite, File.GetLastWriteTimeUtc(path));
            }
            finally
            {
                CultureInfo.CurrentUICulture = previousCulture;
            }
        }
    }
}
