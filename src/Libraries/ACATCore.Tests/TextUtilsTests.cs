using ACAT.Core.AgentManagement.TextControlAgents;
using ACAT.Core.Utility;
using Xunit;

namespace ACATCore.Tests
{
    public class TextUtilsTests
    {
        [Theory]
        [InlineData("पानी")]
        [InlineData("हैं")]
        [InlineData("चाँद")]
        [InlineData("क़लम")]
        [InlineData("क़लम")]
        [InlineData("हिन्दी")]
        [InlineData("क्षेत्र")]
        [InlineData("क्\u200Dष")]
        [InlineData("क्\u200Cष")]
        [InlineData("can't")]
        [InlineData("don’t")]
        [InlineData("mañana")]
        public void WordRanges_PreserveOriginalTextAndOffsets(string word)
        {
            const string prefix = "ACAT ";
            string text = prefix + word + " next";
            int end = prefix.Length + word.Length;
            for (int caret = prefix.Length + 1; caret <= end; caret++)
            {
                Assert.Equal(prefix.Length, TextUtils.GetWordAtCaret(text, caret, out string current));
                Assert.Equal(word, current);
                TextUtils.GetPrefixAndWordAtCaret(text, caret, out string context, out string partial);
                Assert.Equal(prefix, context);
                Assert.Equal(word.Substring(0, caret - prefix.Length), partial);
            }

            Assert.True(TextUtils.GetPrevWordOffset(text, end, out int offset, out int count));
            Assert.Equal(prefix + " next", text.Remove(offset, count));
            Assert.True(TextUtils.GetPrevWordOffsetAutoComplete(text, end, out offset, out count));
            Assert.Equal(prefix.Length, offset);
            Assert.Equal(word.Length, count);
        }

        [Theory]
        [InlineData("मुझे पानी ", "मुझे ")]
        [InlineData("आप कैसे हैं", "आप कैसे ")]
        [InlineData("क्षेत्र", "")]
        [InlineData("   ", "")]
        [InlineData("...", "")]
        public void PreviousWordDeletion_RemovesCompleteWord(string input, string expected)
        {
            Assert.True(TextUtils.GetPrevWordOffset(input, input.Length, out int offset, out int count));
            Assert.Equal(expected, input.Remove(offset, count));
        }

        [Fact]
        public void TextAgent_ReturnsTheSameWordForDeletionAndCompletion()
        {
            using var agent = new HindiTextAgent();
            agent.GetWordAtCaret(out string word);
            Assert.Equal("चाहिए", word);
            agent.GetPrefixAndWordAtCaret(out string prefix, out string current);
            Assert.Equal("मुझे पानी ", prefix);
            Assert.Equal(word, current);
            Assert.True(agent.GetPrevWordOffset(out int start, out int length));
            Assert.Equal(prefix, agent.GetText().Remove(start, length));
            Assert.True(agent.GetPrevWordOffsetAutoComplete(out int offset, out int count));
            Assert.Equal(start, offset);
            Assert.Equal(length, count);
        }

        [Theory]
        [InlineData("िपानी", "पानी")]
        [InlineData("a\u200Dपानी", "पानी")]
        [InlineData("a\u200Cb", "b")]
        public void WordAtCaret_ExcludesDetachedMarksAndJoinControls(string input, string expected)
        {
            Assert.Equal(input.Length - expected.Length, TextUtils.GetWordAtCaret(input, input.Length, out string word));
            Assert.Equal(expected, word);
        }

        private sealed class HindiTextAgent : TextControlAgentBase
        {
            public override string GetText() => "मुझे पानी चाहिए";

            public override int GetCaretPos() => GetText().Length;
        }
    }
}
