using ACAT.Extensions.WordPredictors.ConvAssist;
using Xunit;

namespace ACATExtension.Tests
{
    public class ConvAssistUtilsTests
    {
        [Theory]
        [InlineData("आप कैसे हैं", "आप कैसे हैं")]
        [InlineData("मुझे पानी चाहिए।", "मुझे पानी चाहिए")]
        [InlineData("क़लम और चाँद", "क़लम और चाँद")]
        [InlineData("¿Cómo estás?", "Cómo estás")]
        [InlineData("I'm here!", "Im here")]
        public void CleanText_SentenceResponse_PreservesWords(string response, string expected)
        {
            Assert.Equal(expected, ConvAssistUtils.CleanText(response, true, false));
        }

        [Theory]
        [InlineData("हिन्दी", "हिन्दी")]
        [InlineData("माँ", "माँ")]
        [InlineData("क़लम", "क़लम")]
        [InlineData("क्षेत्र", "क्षेत्र")]
        [InlineData("क्\u200Dष", "क्\u200Dष")]
        [InlineData("क्\u200Cष", "क्\u200Cष")]
        [InlineData("कि १२३॥", "कि१२३")]
        [InlineData("a\u200Db", "ab")]
        [InlineData("िपानी", "पानी")]
        [InlineData("क\u200Dष", "कष")]
        [InlineData("क्\u200D", "क्")]
        [InlineData("्\u200Dष", "ष")]
        [InlineData("días!", "días")]
        [InlineData("can't", "cant")]
        public void CleanText_WordResponse_PreservesWordElements(string response, string expected)
        {
            Assert.Equal(expected, ConvAssistUtils.CleanText(response, false, false));
        }

        [Fact]
        public void CleanText_DefaultOptions_KeepApostrophesAndSpaces()
        {
            Assert.Equal("I'm ठीक", ConvAssistUtils.CleanText("I'm ठीक!"));
        }
    }
}
