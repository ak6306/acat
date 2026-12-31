using ACAT.Core.PreferencesManagement.Interfaces;
using ACAT.Core.WordPredictorManagement;
using ACAT.Extension;
using ACAT.Extensions.WordPredictors.ConvAssist;
using System;
using Xunit;

namespace ACATExtension.Tests
{
    public class ConvAssistResponseTests
    {
        [Fact]
        public void SentenceResponse_RetainsHindiSuggestions()
        {
            const string response = "{\"PredictedSentence\":\"[('आप कैसे हैं', 2), ('मुझे पानी चाहिए।', 1)]\",\"NextCharactersSentence\":\"[]\"}";
            var results = SentencePredictionsRequestHandler.ProcessSentencesPredictions(response, null);

            Assert.Equal(new[] { "&SENTENCES", "आप कैसे हैं", "मुझे पानी चाहिए", "&SENTENCESLETTERS" }, results);
        }

        [Fact]
        public void WordResponse_RetainsHindiSuggestions()
        {
            const string response = "{\"PredictedWords\":\"[('पानी', 3), ('चाहिए', 2), ('हैं', 1)]\",\"NextCharacters\":\"[]\"}";
            var previousPreferences = Common.AppPreferences;
            try
            {
                Common.AppPreferences = ACATPreferences.LoadDefaultSettings();
                using var predictor = new ResponsePredictor();
                var results = WordPredictionsRequestHandler.ProcessWordPredictions(predictor, response, string.Empty, null);

                Assert.Equal(new[] { "&WORDS", "पानी", "चाहिए", "हैं", "&LETTERS" }, results);
            }
            finally
            {
                Common.AppPreferences = previousPreferences;
            }
        }

        private sealed class ResponsePredictor : ConvAssistWordPredictorBase
        {
            public override bool SupportsPredictSync => false;

            public override IPreferences GetPreferences() => new Settings();

            public override WordPredictionResponse Predict(WordPredictionRequest req) => throw new InvalidOperationException();

            public override bool PredictAsync(WordPredictionRequest req) => throw new InvalidOperationException();
        }
    }
}
