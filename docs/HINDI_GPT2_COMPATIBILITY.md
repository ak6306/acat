# Hindi GPT-2 compatibility with ACAT Talk

**Decision.** Use [surajp/gpt2-hindi](https://huggingface.co/surajp/gpt2-hindi) as an engineering baseline for local sentence completion and [Ssid7647/hindi_chat_gpt](https://huggingface.co/Ssid7647/hindi_chat_gpt) as a small, fast comparison. Both generated Devanagari in the packaged ConvAssist executable. Neither is ready to ship. ACAT's response filter removes essential Hindi marks, the generated suggestions were often poor, and neither repository declared a weight license in the metadata or files inspected.

This investigation concerns **sentence completions**. [Word prediction](../src/Applications/Install/Users/DefaultUser/es/WordPredictors/ConvAssist/Settings/wordPredMode.ini) has its own n-gram databases. The [Hindi keyboards](HINDI_LANGUAGE_SUPPORT_PLAN.md) can be developed independently.

## What ran locally

ACAT revision `8bd6f6da`, Windows x64 Debug output, packaged ConvAssist 0.2.0, CPU inference on an AMD Ryzen 7 7700X. The test used a local client for the ACAT named pipe, not the Talk UI. Every checkpoint below logged a successful model load and returned sentence responses. Times measure from request to response after startup. They include generation and ranking. Download, launch, first-time index creation and UI rendering are excluded.

| Hugging Face checkpoint, pinned to the tested revision | Parameters | Weights | Median of five requests | Result in packaged ConvAssist |
| --- | ---: | ---: | ---: | --- |
| [surajp/gpt2-hindi](https://huggingface.co/surajp/gpt2-hindi/tree/6cd8d84edae1b247b8a2f446421de8f5b9208f18) | 81.9M | 334 MB | 708 ms | Readable Hindi, often irrelevant or cut off. A separate run measured 785 ms. Special-token mismatch below. |
| [Ssid7647/hindi_chat_gpt](https://huggingface.co/Ssid7647/hindi_chat_gpt/tree/d3b78dfaefcf360c3f6b499cdada1a79cc426460) | 5.43M | 21.7 MB | 342 ms | Readable Hindi. A 331-entry tokenizer and a short generation budget yielded many incomplete phrases. |
| [NebulaByte/hindi_gpt2](https://huggingface.co/NebulaByte/hindi_gpt2/tree/1f62b2244fbc94ae10d06776d840984e57605d20) | 126.9M | 508 MB | 901 ms | All five generation probes returned garbled text with the stock tokenizer. The [model card](https://huggingface.co/NebulaByte/hindi_gpt2) lists MIT. |

Weight sizes are decimal file sizes, not runtime memory estimates. The test is small. It distinguishes loader, encoding and integration issues. It cannot establish comparative language quality or a performance guarantee on assistive hardware.

### Raw measurements

The first request, `नमस्ते `, deliberately matched a retrieval fixture. It is excluded from timing summaries. Each subsequent prompt ended with a space and matched no fixture. These are milliseconds for the comparison run.

| Prompt | surajp | Ssid7647 | NebulaByte |
| --- | ---: | ---: | ---: |
| मुझे पानी | 703 | 331 | 928 |
| मुझे मदद | 708 | 342 | 901 |
| कृपया मुझे | 710 | 345 | 914 |
| मेरे सिर में | 719 | 334 | 872 |
| मैं घर जाना | 686 | 352 | 899 |

For `मुझे पानी`, neither readable model offered `चाहिए` among the returned suggestions. The smaller model's first continuation was `की आवश्यकता है कि य`. For `मैं घर जाना`, the larger model's first continuation started with `नहीं चाहता था`. An unintended negation could reverse a user's meaning. Keep selections explicit and measure whether suggestions preserve intent before deployment.

## Integration issues

1. **ACAT strips combining marks.** Tested the built [ConvAssistUtils.CleanText](../src/Extensions/Default/WordPredictors/ConvAssist/ConvAssistUtils.cs) with the flags used by [SentencePredictionsRequestHandler](../src/Extensions/Default/WordPredictors/ConvAssist/SentencePredictionsRequestHandler.cs). It converted the retrieved `आप कैसे हैं` to `आप कस ह`, and `मुझे पानी चाहिए।` to `मझ पन चहए`. [WordPredictionsRequestHandler](../src/Extensions/Default/WordPredictors/ConvAssist/WordPredictionsRequestHandler.cs) calls the same filter. Preserve valid Devanagari marks and conjuncts through parsing, display and insertion. Test both handlers alongside [TextUtils](../src/Libraries/ACATCore/Utility/TextUtils.cs). Check punctuation separately. The pipe itself preserved Hindi.
2. **The leading candidate has incompatible special-token IDs.** The [surajp model config](https://huggingface.co/surajp/gpt2-hindi/blob/main/config.json) specifies EOS 50256 and 50,257 embedding rows. Its [added token](https://huggingface.co/surajp/gpt2-hindi/blob/main/added_tokens.json) resolves to 50257, outside the valid input range, and ConvAssist aliases padding to the tokenizer's EOS. Ordinary unpadded prompts worked. Validate padding, stopping and special-token inputs against the training convention before adoption. Do not blindly remap to 50256, which the vocabulary uses for a regular token.
3. **The loader matters.** Intel's [sentence predictor](https://github.com/IntelLabs/ConvAssist/blob/7ffde82d72e0069cc790d3a022faf2d6a93bd075/convassist/predictor/sentence_completion_predictor.py#L129-L160) explicitly selects `GPT2Tokenizer` and `GPT2LMHeadModel`. NebulaByte failed five of five Hindi encode/decode round trips with that tokenizer. A separate Python experiment with the fast tokenizer restored those round trips, but 23 of 50 generated strings still contained a replacement character. That experiment changed the loader outside the packaged application.
4. **Generation and ranking need Hindi evaluation.** The [generation path](https://github.com/IntelLabs/ConvAssist/blob/7ffde82d72e0069cc790d3a022faf2d6a93bd075/convassist/predictor/sentence_completion_predictor.py#L298-L454) adds a literal `<bos>`, limits output to 20 new tokens and uses ASCII sentence punctuation when `<eos>` is absent. Check Hindi danda, incomplete words, stray markers and empty suggestions. Ranking also uses an embedding model, Porter stemming and an [English spaCy pipeline](https://github.com/IntelLabs/ConvAssist/blob/7ffde82d72e0069cc790d3a022faf2d6a93bd075/convassist/predictor/utilities/nlp.py). Hindi ranking and filtering merit separate tests. Redirected logs raised Windows character-encoding errors even when replies arrived correctly.

## Other candidates

| Checkpoint | What was verified | Disposition |
| --- | --- | --- |
| [ai-forever/mGPT](https://huggingface.co/ai-forever/mGPT) | Multilingual GPT-2 including Hindi. Apache-2.0 listed. The stock tokenizer round-tripped all five prompts. | Plausible heavier alternative. The 3.45 GB weight file was not downloaded or benchmarked. |
| [l3cube-pune/hing-gpt-devanagari](https://huggingface.co/l3cube-pune/hing-gpt-devanagari) | Code-mixed Hindi and English. Stock tokenizer failed to load. The alternative fast tokenizer had no EOS and mapped `।` to `[UNK]` in a test. | Requires tokenizer and generation adaptation. |
| [sushant-iit/hindi_gpt2](https://huggingface.co/sushant-iit/hindi_gpt2/tree/main) and [gagan0116/hindi_gpt2](https://huggingface.co/gagan0116/hindi_gpt2/tree/main) | The model repos lacked tokenizer assets. Local loading failed. Their configured vocabulary sizes are 54,912 and 54,400 respectively. | Obtain the exact training tokenizers before testing. A generic GPT-2 vocabulary could assign different meanings to token IDs. |
| [guldasta/indic-gpt2-Hindi_Gen](https://huggingface.co/guldasta/indic-gpt2-Hindi_Gen/blob/main/config.json) | The published architecture is `MBartForCausalLM`. | Outside the current GPT-2 loader. |
| [ace-1/mgpt2-pretrain](https://huggingface.co/ace-1/mgpt2-pretrain) | Custom GPT class and tokenizer assets. | Requires a separate integration. |

## Reproducing the checks

- Use an isolated profile and a fresh copy of the [default ConvAssist settings](../src/Applications/Install/Users/DefaultUser/en/WordPredictors/ConvAssist/Settings) and English static resources. Keep the non-sentence modes as fixtures. Point both `modelname` and `tokenizer` at the same local checkpoint folder. Keep `use_onnx_model`, `retrieveaac` and `test_generalsentenceprediction` false. Set both the sentence and canned embedding paths to a local copy of [multi-qa-MiniLM-L6-cos-v1](https://huggingface.co/sentence-transformers/multi-qa-MiniLM-L6-cos-v1/tree/b207367332321f8e44f96e224ef15bc607f4dbf0). Verify checkpoint hashes against the published LFS metadata.
- Set the test copy of `all_aac.txt` to four UTF-8 lines, `नमस्ते आप कैसे हैं`, `आज मौसम अच्छा है`, `मेरा नाम रोहित है` and `शुक्रिया आपका दिन अच्छा हो`. Keep each run's personalized database and index independent. Configure the local paths before starting ConvAssist. Set `HF_HUB_OFFLINE=1`, `TRANSFORMERS_OFFLINE=1` and both OpenMP and MKL thread limits to four.
- Use ACAT's [named-pipe protocol](../src/Extensions/Default/WordPredictors/ConvAssist/NamedPipeServerConvAssist.cs). Send the control and five prompts as UTF-8 JSON with message type 4 and prediction type 1. Time until the type 5 reply, inspect `PredictedSentence` and check that the model load succeeded. A retrieval hit alone does not prove inference.
- For independent tokenizer tests, use Transformers 4.55.4, tokenizers 0.21.4 and PyTorch 2.9.1 CPU. The standalone tests used Python 3.12 and the packaged application includes Python 3.13. No remote model code was enabled. Only the downloaded weights and tokenizer files were used.
- This test did not exercise a full Hindi installation, UI scanning, word prediction quality, voice output, automatic first-run downloads or a physical network disconnect. The next release gate is a Talk test with a Hindi profile and a reviewed set of conversational prompts. Track top-five useful completions, intent reversals, incomplete strings, switch activations saved and response time on the target device.
