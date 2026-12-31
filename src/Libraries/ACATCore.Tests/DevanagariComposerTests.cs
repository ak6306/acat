using ACAT.Core.Utility;
using Xunit;

namespace ACATCore.Tests
{
    public class DevanagariComposerTests
    {
        [Theory]
        [InlineData('क')]
        [InlineData('क़')]
        [InlineData('अ')]
        [InlineData('ऑ')]
        [InlineData('ि')]
        [InlineData('ॉ')]
        [InlineData('्')]
        [InlineData('ं')]
        [InlineData('ँ')]
        [InlineData('ः')]
        [InlineData('़')]
        [InlineData('ऽ')]
        public void IsComposableChar_AcceptsComposingCharacters(char value)
        {
            Assert.True(DevanagariComposer.IsComposableChar(value));
        }

        [Theory]
        [InlineData('।')]
        [InlineData('०')]
        [InlineData('५')]
        [InlineData('a')]
        [InlineData(' ')]
        [InlineData('\n')]
        public void IsComposableChar_RejectsNonComposingCharacters(char value)
        {
            Assert.False(DevanagariComposer.IsComposableChar(value));
        }

        [Theory]
        [InlineData("कि")]
        [InlineData("क्ष")]
        [InlineData("त्र")]
        [InlineData("ज्ञ")]
        [InlineData("श्र")]
        [InlineData("ड़")]
        [InlineData("फ़")]
        [InlineData("क़ि")]
        [InlineData("क़लम")]
        [InlineData("ज़ी")]
        [InlineData("कम")]
        [InlineData("किम")]
        [InlineData("गए")]
        [InlineData("लिए")]
        [InlineData("एक")]
        [InlineData("लेआउट")]
        [InlineData("अंग")]
        [InlineData("संकट")]
        [InlineData("माँ")]
        [InlineData("मनः")]
        [InlineData("कां")]
        [InlineData("किं")]
        [InlineData("मुझे")]
        [InlineData("पानी")]
        [InlineData("चाहिए")]
        [InlineData("कृपया")]
        [InlineData("मेरी")]
        [InlineData("मदद")]
        [InlineData("करें")]
        [InlineData("हिंदी")]
        [InlineData("क्षमा")]
        [InlineData("पढ़ना")]
        [InlineData("नमस्ते")]
        [InlineData("इन्द्र")]
        [InlineData("न्")]
        [InlineData("अऽ")]
        public void TryAppend_AcceptsValidSequences(string sequence)
        {
            for (int i = 1; i < sequence.Length; i++)
            {
                Assert.True(DevanagariComposer.TryAppend(sequence.Substring(0, i), sequence[i], out string result));
                Assert.Equal(sequence.Substring(0, i + 1), result);
            }
        }

        [Theory]
        [InlineData("ा")]
        [InlineData("ि")]
        [InlineData("्")]
        [InlineData("ं")]
        [InlineData("ँ")]
        [InlineData("ः")]
        [InlineData("़")]
        [InlineData("ऽ")]
        public void TryAppend_RejectsSequencesThatDoNotStartWithConsonantOrIndependentVowel(string value)
        {
            Assert.False(DevanagariComposer.TryAppend("", value[0], out string result));
            Assert.Equal("", result);
        }

        [Theory]
        [InlineData("किू")]
        [InlineData("कि्")]
        [InlineData("कि़")]
        [InlineData("किऽ")]
        [InlineData("क्ा")]
        [InlineData("क्ि")]
        [InlineData("क्ं")]
        [InlineData("क्अ")]
        [InlineData("क््")]
        [InlineData("क़्")]
        [InlineData("क्ऽ")]
        [InlineData("फ़़")]
        [InlineData("म़")]
        [InlineData("ऱ")]
        [InlineData("स़")]
        [InlineData("ऩ")]
        [InlineData("ल़")]
        [InlineData("व़")]
        [InlineData("क़़")]
        [InlineData("अा")]
        [InlineData("अ्")]
        [InlineData("अ़")]
        [InlineData("एि")]
        [InlineData("ए्")]
        [InlineData("संा")]
        [InlineData("क।")]
        [InlineData("क०")]
        public void TryAppend_RejectsInvalidCharacters(string sequence)
        {
            string prefix = sequence.Substring(0, sequence.Length - 1);
            char value = sequence[sequence.Length - 1];
            Assert.False(DevanagariComposer.TryAppend(prefix, value, out string result));
            Assert.Equal(prefix, result);
        }

        [Theory]
        [InlineData("कि", "क")]
        [InlineData("क्ष", "क")]
        [InlineData("त्र", "त")]
        [InlineData("ज्ञ", "ज")]
        [InlineData("श्र", "श")]
        [InlineData("ड़", "ड")]
        [InlineData("फ़", "फ")]
        [InlineData("क़", "क")]
        [InlineData("क्", "क")]
        [InlineData("कं", "क")]
        [InlineData("कम", "क")]
        [InlineData("कमल", "कम")]
        [InlineData("किम", "कि")]
        [InlineData("क़ि", "क़")]
        [InlineData("मुझे", "मुझ")]
        [InlineData("पानी", "पान")]
        [InlineData("चाहिए", "चाहि")]
        [InlineData("अ", "")]
        [InlineData("अऽ", "अ")]
        public void TryRemoveLastComponent_RemovesLastComponent(string input, string expected)
        {
            Assert.True(DevanagariComposer.TryRemoveLastComponent(input, out string result));
            Assert.Equal(expected, result);
        }

        [Fact]
        public void TryRemoveLastComponent_RemovesConsonantWithPrecedingHalant()
        {
            Assert.True(DevanagariComposer.TryRemoveLastComponent("इन्द्र", out string result));
            Assert.Equal("इन्द", result);
            Assert.True(DevanagariComposer.TryRemoveLastComponent(result, out result));
            Assert.Equal("इन", result);
        }

        [Fact]
        public void TryRemoveLastComponent_RemovesNuktaAfterConsonantWithHalantIsRemoved()
        {
            Assert.True(DevanagariComposer.TryRemoveLastComponent("फ़्र", out string result));
            Assert.Equal("फ़", result);
            Assert.True(DevanagariComposer.TryRemoveLastComponent(result, out result));
            Assert.Equal("फ", result);
        }

        [Fact]
        public void TryRemoveLastComponent_ReturnsFalseForEmptySequence()
        {
            Assert.False(DevanagariComposer.TryRemoveLastComponent("", out string result));
            Assert.Equal("", result);
        }
    }
}