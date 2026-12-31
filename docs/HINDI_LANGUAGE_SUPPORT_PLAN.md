# Hindi support in ACAT

**Implementation plan · ACAT Talk first · baseline `8bd6f6da`**

[Task checklist](HINDI_TASKS.md) · [ConvAssist benchmark and model comparison](HINDI_GPT2_COMPATIBILITY.md)

The first release lets a person select Hindi, type and correct a message in ACAT Talk using either direct Devanagari or phonetic Latin input, and move between the two with one switch or a mouse. Both methods work offline without a Hindi Windows keyboard or a prediction model. A phonetic spelling offers a short, scannable choice of Hindi words and the original Latin text.

The agreed scope is Talk first and other Windows applications later. The layouts, ranking rules and editing behavior below are proposals for testing with Hindi-speaking switch users. The [task checklist](HINDI_TASKS.md) tracks implementation progress.

## 1. What Spanish localization actually provides

Intel's [4.0 developer preview](https://github.com/intel/acat/releases/tag/v4.0.0-beta-1) describes Spanish as an example with unfinished keyboard and screen translation. In this checkout the relevant files are spread across the following projects. There is no `src/language/spanish` directory.

| Area | Observed behavior at the original baseline | Consequence for Hindi |
| --- | --- | --- |
| Shared strings | [ACATResources.csproj](../src/ACATResources/ACATResources.csproj) builds [StringResources.es.resx](../src/ACATResources/StringResources.es.resx) into `es/ACATResources.resources.dll`. Each of the neutral, English and Spanish files contains 600 entries. A lookup against the Debug build returned *Idioma* and *Editar* for `es-ES`, and *Language* and *Edit* for `hi-IN`. | Add a neutral `hi` satellite. Start with reviewed Talk and onboarding strings. Inventory missing keys, including form-specific resources, and test English fallback. |
| Discovery | [Onboarding.cs](../src/Applications/AppCommon/Onboarding.cs) includes language selection before keyboard configuration. [ResourceHelper](../src/ACATResources/ResourceHelper.cs) looks for satellite DLLs. [OnboardingLanguageSelect](../src/Extensions/ACAT.Extensions.Onboarding/Onboarding/OnboardingLanguageSelect.cs) saves the two-letter language code. | Use `hi` on disk and in preferences. Accept `hi-IN` as a runtime culture. A keyboard directory alone cannot make Hindi appear. |
| Startup | [ACAT Talk](../src/Applications/ACATTalk/Program.cs) calls [AppCommon.SetCulture](../src/Applications/AppCommon/AppCommon.cs) before onboarding. The [language picker](../src/Extensions/ACAT.Extensions.Onboarding/UI/UserControls/UserControlLanguageSelect.cs) changes the current thread. [ResourceUtils](../src/Libraries/ACATCore/Utility/ResourceUtils.cs) sets default thread cultures, falls back to English without a satellite and installs per-user files. | Reconcile the final selection before panel and predictor initialization. Verify a new profile works on the first run and after restart. |
| Scanners | [PanelClassConfig.xml](../src/ACATResources/panelconfigs/PanelClassConfig.xml) offers ABC and QWERTY. [PanelConfigMap.xml](../src/ACATResources/panelconfigs/PanelConfigMap.xml) resolves both to the same Talk form and different keyboard controls. [UserControlConfigMap](../src/Libraries/ACATCore/UserControlManagement/UserControlConfigMap.cs) loads common XML first, then replaces matching filenames from the two-letter language folder. | Reuse the existing geometry, actuator support and scan groups. Keep Hindi behavior scoped to Talk. The dashboard also uses QWERTY. |
| Spanish keys | Parsed the active widgets in [Spanish ABC](../src/ACATResources/panelconfigs/es/KeyboardAbcUserControl.xml) and [Spanish QWERTY](../src/ACATResources/panelconfigs/es/KeyboardQwertyUserControl.xml). Each has 40 keys, with the same 26 Latin letter values as its common counterpart. The separate letter popup files are not invoked by either active keyboard. | Copying the Spanish XML and changing labels would still type Latin text. Test the value produced by every key through both actuation paths. |
| Punctuation | The [Spanish settings](../src/ACATResources/panelconfigs/es/LanguageSettings.xml) ship under `panelconfigs/es`. [ResourceUtils.LanguageSettings](../src/Libraries/ACATCore/Utility/ResourceUtils.cs) reads `<app>/<language>/LanguageSettings.xml`, then `<app>/en`, and caches the result. The Spanish settings were absent from the first location in the Debug build. | Package Hindi settings at the actual lookup path. Cover the cache and the fallback with tests. Handle any Spanish path repair as a separately reviewed behavior change. |
| Prediction | [Static data](../src/Applications/Install/es/WordPredictors/ConvAssist) includes conversation and shorthand SQLite databases. Both contain unigram, bigram and trigram tables. [Per-user settings](../src/Applications/Install/Users/DefaultUser/es/WordPredictors/ConvAssist/Settings) separately select word, sentence, shorthand and canned-phrase predictors. Spanish sentence mode names `DeepESP/gpt2-spanish`. [English](../src/Applications/Install/Users/DefaultUser/en/WordPredictors/ConvAssist/Settings/sentenceMode.ini) names `IntelLabs/aac_gpt2`. | Transliteration, contextual word prediction and sentence generation are separate deliverables. The checkout supplies ConvAssist as a ZIP. Model identifiers do not prove a cached model or Hindi compatibility. |

**Spanish verification still needed.** The checks above used source, XML, read-only SQLite inspection and the existing Debug output. Record interactive Spanish scanning, speech, installer behavior and Spanish inference in Change 1. The separate Hindi experiments below exercised the packaged predictor and the C# filter independently.

### What the Hindi tests change

Keep both keyboards usable offline with prediction disabled. Fix Hindi text handling in Change 3 so the editor and future suggestion controls share regression tests. Enable sentence prediction only after the checks in section 7 pass.

| Checkpoint | Median CPU response | Decision |
| --- | ---: | --- |
| `surajp/gpt2-hindi` | 708 ms | Use as the initial comparison. Investigate its out-of-range tokenizer end token before adoption. |
| `Ssid7647/hindi_chat_gpt` | 342 ms | Retain as a low-latency comparison. Many suggestions ended mid-phrase. |
| `NebulaByte/hindi_gpt2` | 901 ms | Exclude from the stock loader. The packaged tokenizer returned garbled text. |

These [measurements](HINDI_GPT2_COMPATIBILITY.md) cover five generation requests per model after startup, using ConvAssist 0.2.0 through its local pipe. Neither readable model suggested `चाहिए` for `मुझे पानी`. One continuation introduced an unwanted negation. Neither readable checkpoint had an explicit weight license in the material inspected. Keep the model choice open and require explicit selection before inserting or speaking a suggestion.

## 2. Establish a working Hindi baseline

### Change 1 — Characterize the existing behavior

**Live observation.** The English Release build opened Talk in Sentence mode with word and sentence suggestions. The window reported `TalkApplicationScannerQwerty` while its keyboard control was `KeyboardAbcUserControl`. Check the active control when recording the layout. Switch and mouse actuation, Spanish, profile comparisons and return from Numbers and Edit still need live verification.

- Add automated checks to [ACATCore.Tests.Configuration](../src/Libraries/ACATCore.Tests.Configuration) for resource discovery, active widget values, unique IDs, matching layout and animation references, and language override precedence. Use isolated profile directories. Restore cultures and static state after each test.
- Exercise English and Spanish in Talk with a fresh profile and an existing profile. Record the selected keyboard, actual loaded XML path, emitted text, punctuation, startup with unavailable prediction, and return from Numbers and Edit. Keep the Spanish path discrepancy visible in the test report.
- Verify how [PanelConfigMap](../src/Libraries/ACATCore/PanelManagement/PanelConfig/PanelConfigMap.cs) resolves duplicate filenames. Its form-level loader walks the panel root, while the user-control loader explicitly layers cultures. Use unique names for new Talk-specific panels so the result is independent of directory traversal order.

**Exit check:** A repeatable baseline identifies which files and controls are active. English and Spanish behavior can be compared after each change.

### Change 2 — Language selection and model-independent startup

**Implementation status.** The [Hindi resources](../src/ACATResources/StringResources.hi.resx) contain 65 initial translations. The wizard previews the selection and saves `hi` on completion. Startup applies `hi-IN` before panel initialization. The [startup tests](../src/Libraries/ACATCore.Tests.Configuration/HindiStartupTests.cs) reload an isolated profile, check resource fallback and exercise the offline predictor and speech selection. Both Hindi keyboards and a full offline application restart remain unverified. Keep these builds internal.

1. Add `src/ACATResources/StringResources.hi.resx` and the corresponding project entry. Include Hindi names for both input methods, navigation, editing, candidate selection, cancellation and unavailable features. Put new keys in the neutral resources too. Verify placeholder counts, accelerator keys and resource fallback.
2. Include `hi/LanguageSettings.xml` in the build output via [ACATResources.csproj](../src/ACATResources/ACATResources.csproj). Reuse the common punctuation rules and add `।` and `॥` as sentence and phrase boundaries. Remove preceding auto-space and insert at most one following space. Read packaged defaults without trying to write to the installation directory. Invalidate cached language settings when the effective culture changes.
3. Apply the saved selection to current and default cultures after successful onboarding and before `Context.Init`. Install missing per-user defaults for that selection. Preserve existing personal files. Verify cancellation does not persist an unintended language.
4. In [WordPredictionManager](../src/Libraries/ACATCore/WordPredictorManagement/WordPredictionManager.cs), select the existing [NullWordPredictor](../src/Libraries/ACATCore/WordPredictorManagement/NullWordPredictor.cs) through a successful initialization path for Hindi without a compatible predictor. [Context](../src/Libraries/ACATCore/PanelManagement/Context.cs) treats a false return as startup failure. Do this before [ConvAssist](../src/Extensions/Default/WordPredictors/ConvAssist/ConvAssistWordPredictor.cs) starts a process or waits for a pipe. Never silently route Hindi text to an English predictor. Hide or disable unsupported prediction modes and learning actions.
5. Keep partial builds internal until a usable Hindi keyboard is available. Check the Debug and Release output and a clean [installer](../src/Setup/NSIS_InstallerScript.nsi) deployment for the satellite, settings and panel files.

**Exit check:** A clean offline Hindi profile opens the Talk editor with no model cache, no ConvAssist launch or timeout, and no dependency on a Hindi voice. English and Spanish still initialize their configured predictors.

## 3. Build the shared text path

### Change 3 — One input session per Talk window

Use [TalkApplicationScanner](../src/Extensions/ACAT.Extensions.UI/Scanners/TalkApplicationScanner.cs) to own the input method, current page, phonetic buffer, candidate list and target selection. Dispose the session with the window. Keep the text rules in plain C# classes with no WinForms dependencies so tests can replay input without a live scanner.

- **Routing.** [UserControlCommon.widgetEvtActuated](../src/Libraries/ACATCore/UserControlManagement/UserControlCommon.cs) offers events to the user control and scanner before calling the default handler. Handle Hindi actions once at this boundary. Leave unrelated commands on the existing path. Verify switch selection and mouse clicks produce the same action sequence.
- **Literal insertion.** Add an explicit text commit operation to [TextController](../src/Libraries/ACATCore/PanelManagement/Common/TextController.cs) backed by [TalkApplicationTextControlAgent](../src/Extensions/Default/AppAgents/TalkApplicationScannerAgent/TalkApplicationTextControlAgent.cs). The current [keyboard handler](../src/Libraries/ACATCore/UserControlManagement/UserControlKeyboardCommon.cs) appends a space to multi-character values. The [word suggestion handler](../src/Libraries/ACATExtension/UI/UserControlWordPredictionCommon.cs) uses autocomplete. Both have unwanted side effects for composition.
- **Editing contract.** Replace the selected range or insert at the caret. Preserve surrounding text, move the caret by the actual UTF-16 length inserted, and record one undo action per commit, including any explicitly requested separator. Capture the target before showing candidates. Reject stale commits after the target, selection or document has changed. Pair notification holds and releases even on error. Refresh predictions only after a commit.
- **Word boundaries.** [TextUtils](../src/Libraries/ACATCore/Utility/TextUtils.cs) now recognizes Devanagari spacing and nonspacing marks in context and preserves join controls inside conjuncts. [Word-range tests](../src/Libraries/ACATCore.Tests/TextUtilsTests.cs) cover caret positions, prefixes, previous-word deletion, autocomplete ranges, Latin contractions and the text agent.
- **Prediction text.** [ConvAssistUtils.CleanText](../src/Extensions/Default/WordPredictors/ConvAssist/ConvAssistUtils.cs) now preserves `आप कैसे हैं`. [Response tests](../src/Libraries/ACATExtension.Tests/ConvAssistResponseTests.cs) exercise both handlers with local JSON fixtures. Verify display and insertion in Talk when the input session is available. [Punctuation tests](../src/Libraries/ACATCore.Tests.Configuration/LanguageSettingsTests.cs) cover the packaged Hindi spacing rules separately.
- **Unicode.** Store logical order, for example `क` followed by `ि` produces **कि**. Normalize lookup keys to NFC. Keep edit offsets relative to the original document. Check canonical equivalence for `क़` and `क़`. Test actual .NET Framework 4.8.1 behavior for conjuncts before choosing a segmentation implementation. Use [Unicode's Devanagari chapter](https://www.unicode.org/versions/Unicode17.0.0/core-spec/chapter-12/), [normalization rules](https://www.unicode.org/reports/tr15/) and [grapheme boundaries](https://www.unicode.org/reports/tr29/) as references.

**Exit check:** Insert `नमस्ते` between two existing words and over a selection. Undo restores the exact text and caret. No extra space, duplicate input, split surrogate pair or stranded mark appears.

## 4. Direct Devanagari

### Change 4 — Three scannable pages

Reuse the ABC control's two boxes and row rotations for direct entry. Reuse QWERTY for phonetic entry. [Keyboard configuration](../src/Extensions/ACAT.Extensions.Onboarding/UI/UserControls/UserControlKeyboardConfigSelect.cs) filters layout names through the active actuator. [KeyboardActuator](../src/Libraries/ACATCore/ActuatorManagement/BaseActuators/KeyboardActuator.cs) already supports `TalkApplicationABC` and `TalkApplicationQwerty`. Keep those identifiers and show Hindi-specific descriptions and accurate previews in Talk. Preserve each language's last choice separately so returning to English restores its layout.

Register Hindi-specific controls or configurations in [UserControlConfigMap.xml](../src/ACATResources/panelconfigs/UserControlConfigMap.xml). Resolve them only for Hindi Talk through one selection routine used on initial load, input switch, `CmdMainKeyboard` and return from Edit or Numbers. Store the new XML in `src/ACATResources/panelconfigs/hi/`. Keep common and Spanish files unchanged. The user-level [panel class configuration](../src/ACATResources/panelconfigs/PanelClassConfig.xml) is copied on first use. Support existing profiles without replacing their configuration.

**Proposed key map.** Keep the twelve left-hand command positions. Use 23 text positions and three fixed page selectors on the right. This first layout prioritizes short paths for common messages. Measure it with users before freezing the order.

| ABC positions | मुख्य · Main | और · More consonants | स्वर · Vowels and symbols |
| --- | --- | --- | --- |
| B13–B19 | क ग च ज त द न | ख घ ङ छ झ ञ ट | अ आ इ ई उ ऊ ऋ |
| B20–B26 | प ब म य र ल स | ठ ड ढ ण थ ध फ | ए ऐ ओ औ ऑ ऍ ◌ृ |
| B27–B33 | ◌ा ◌ि ◌ी ◌ु ◌ू ◌े ◌ो | भ व श ष ह ळ ◌़ | ◌ै ◌ौ ◌ॉ ◌ॅ ऽ ? ! |
| B34–B35 | ◌् ◌ं | ◌ँ ◌ः | , . |
| B36–B38 | मुख्य · और · स्वर | मुख्य · और · स्वर | मुख्य · और · स्वर |
| B39–B40 | Space · । | Space · । | Space · । |

- Use the dotted circle only on labels. Store the actual combining mark as the key value. Keep icon fonts for commands and choose a tested Devanagari font for text, preview and candidate controls. Verify rendering at 100%, 150% and 200% scaling.
- Page changes update labels, values, enabled states and accessible names together. Keep the selected page until the user switches it. Skip the current page selector and invalid actions during scanning. Return focus to a predictable row. Keep Backspace and a route home reachable.
- Allow matras after valid bases, nukta after compatible consonants, and halant before another consonant. Support `क + ् + ष → क्ष`, `त + ् + र → त्र`, `ज + ् + ञ → ज्ञ`, `श + ् + र → श्र` and `ड + ़ → ड़`. Allow corrections without retyping the word. Reject an unattached matra with visible feedback.
- While entering a direct sequence, Backspace reverses the latest entered component, so `कि → क`. Once the caret moves or a word is committed, use tested grapheme boundaries for deletion. Delete Word uses word boundaries. Include Devanagari digits `०–९` and Western digits `0–9` on the numeric panel with a visible toggle.
- Place a dedicated scannable input selector in the sentence area, labelled `देवनागरी` and `ABC → हिंदी`. Keep `@CmdEntryModeSelect` reserved for prediction modes. Use the existing [user-control manager](../src/Libraries/ACATCore/UserControlManagement/UserControlManager.cs) to change keyboards without losing text or leaving obsolete scan targets.

**Exit check:** With one switch and then separately by mouse, enter `मुझे पानी चाहिए।`, `कृपया मेरी मदद करें।`, `माँ`, `हिंदी`, `क्षमा` and `पढ़ना`. Correct one matra, change pages, enter a number, return from Edit and switch input methods without losing text.

## 5. Phonetic Hindi

### Change 5 — Offline transliteration engine

Build a deterministic, in-process engine that accepts the current Roman spelling and returns up to three distinct Hindi candidates. Keep the exact original input as a separate selectable Latin action. The engine must work with no network, language model, system IME or training step.

1. Start with a reviewed UTF-8 lexicon of everyday communication words, names and spelling variants. Store Roman aliases, Hindi forms and ranking weights separately from UI resources. Record provenance and redistribution rights. Include a held-out set of spellings from Hindi speakers for evaluation.
2. Match normalized, case-folded aliases first. For unknown words, generate bounded alternatives from a documented Latin-to-Devanagari mapping. Recognize multi-letter units such as `kh`, `chh`, `sh`, `aa` and `ee`. Choose independent vowels or matras according to context. Model inherent vowels, consonant clusters, nasalization and dental versus retroflex ambiguity explicitly.
3. Rank exact lexicon matches ahead of generated alternatives. Use stable weights, deduplicate canonically equivalent output and apply a deterministic tie-breaker. Recompute from the whole active token after each edit so `k` can become `kh`. Limit intermediate expansions and measure worst-case input. Do not truncate the Latin fallback.
4. Bundle the reviewed rules and lexicon with the app. Test missing and corrupt data. Keep direct typing and literal Latin available and show a recoverable status when transliteration is unavailable.

| Roman input | Expected behavior |
| --- | --- |
| `namaste` | Offer नमस्ते first and retain `namaste`. |
| `pani`, `paani` | Offer पानी for both spellings. |
| `mujhe`, `chahiye` | Offer मुझे and चाहिए respectively. |
| `kal` | Offer कल. Yesterday and tomorrow share the same written word, so show it once. |
| `ki` | Offer both कि and की as distinct choices. Always include `ki`. |
| `ACAT` | Selecting Latin inserts exactly `ACAT`, including case. Verify a scannable Shift or Caps action is available for mixed-case input. |

### Change 6 — Composition and candidate selection

Use the Latin QWERTY scanner to collect an uncommitted spelling. Display it above the Talk editor, visually separate from committed text. For a concrete first design, put the method selector and preview in the unused sentence area and a Hindi candidate control in the word area. Register a dedicated scan rotation with **up to three Hindi choices → original Latin → cancel**. Hide empty slots. Keep the control independent of [WordPredictionUserControl](../src/Extensions/ACAT.Extensions.UI/UserControls/WordPredictionUserControl.cs) so its autocomplete and refresh handlers cannot overwrite choices.

| Action | Result |
| --- | --- |
| Letter | Append to the preview. Update choices without moving scan focus away from typing. |
| Backspace | Remove one Roman input character and recompute. An empty buffer returns to ordinary editor deletion on the next press. |
| Select Hindi or Latin directly | Commit the selected text once at the captured range. Add no implicit space. Return to the keyboard. |
| Space or punctuation with a pending spelling | Remember the requested separator and enter the choice rotation. After explicit selection, apply the separator once using Hindi spacing rules. Never accept a result just because scanning timed out. |
| Back from choices or scan timeout | Return to spelling with the buffer intact and clear the pending separator. Explicit Cancel discards the preview only. |
| Speak, Enter, Edit, Numbers or input switch while composing | Offer a scannable choice to finish, discard or resume. Execute the requested action only after resolving the buffer. Never speak, save or learn uncommitted Latin text. |
| Pause, focus change or external edit | Pause preserves the preview. Recheck the target before resuming. A changed target prevents insertion until the user explicitly repositions or cancels. Close disposes the session and its event subscriptions. |

Freeze candidate order during a scan pass. Associate every displayed choice with its spelling revision. Ignore stale callbacks and double activation. Keep raw spellings, candidates and composed messages out of new diagnostic logs. Preserve the existing switch speed, pause behavior and repeat settings.

**Exit check:** Type `mujhe pani chahiye`, select Hindi after each word, add danda and obtain exactly `मुझे पानी चाहिए।`. Repeat with the mouse. Verify alternate selection, no-match Latin, mixed Hindi and Latin, cancel, backspace, timeout, speech while composing and switching midway through a message.

## 6. Release checks and sequencing

| Change | Depends on | Evidence required before merge |
| --- | --- | --- |
| 1. Spanish baseline | Existing Debug build | Reproducible language, panel, scanning and prediction observations. |
| 2. Hindi startup | 1 | Fresh and upgraded profiles, offline startup, fallback without satellite, correct language after restart. |
| 3. Shared text path | 1 | Automated Unicode, prediction filtering, caret, selection, spacing, notification and undo tests. |
| 4. Direct keyboard | 2, 3 | Every symbol reachable by switch and mouse, all page transitions tested, no clipped marks or inaccessible commands. |
| 5. Transliteration | Agreed spelling fixtures | Offline unit tests, deterministic ranking, held-out top-one and top-three results, Latin preserved in every case. |
| 6. Phonetic scanner | 4, 5 | End-to-end message entry and correction with one switch and mouse, including interruption and recovery. |
| 7. Release validation | 1–6 | Clean install, existing profile upgrade, English and Spanish regression results, Hindi-speaking user review. |

**Automated checks.** Put pure text and transliteration tests in the unit test project for the owning library. Add deployment and XML checks to the configuration suite and use the integration suite for startup, control lifecycle and text-agent round trips. Include malformed layouts, incorrectly labelled marks, unavailable model and voice, and repeated opening and closing of Talk. Run the existing configuration baseline and all new tests in Debug and Release. The existing 317 passing configuration tests are a starting point. They do not establish Hindi coverage.

From the repository root in PowerShell, use the local SDK when available. Run the integration and new unit projects with the same configuration after adding coverage.

```powershell
$dotnet = if (Test-Path .\build\dotnet\dotnet.exe) { '.\build\dotnet\dotnet.exe' } else { 'dotnet' }
& $dotnet build .\src\ACAT.sln -c Debug -p:Platform=x64
& $dotnet test .\src\Libraries\ACATCore.Tests.Configuration\ACATCore.Tests.Configuration.csproj -c Debug -p:Platform=x64 --no-build
```

**Usability check.** Ask Hindi-speaking switch users to enter the same short messages with each keyboard, including an unfamiliar name and a correction. Record switch activations per completed message, scan cycles, corrections, completion time, candidate rank and missed targets. Measure input-to-preview latency on the target PC. Agree on release thresholds with testers before the pilot. Review ordering, label legibility and the effort of reaching matras or Latin fallback. Fix inaccessible actions and text loss before release.

## 7. After the two keyboards

1. **Hindi speech and UI coverage.** Finish the string inventory and dialog translations. Test [SAPIEngine](../src/Extensions/Default/TTSEngines/SAPIEngine) with an installed Hindi voice, an unavailable voice and mixed-language text. Make voice availability explicit. An unavailable voice must leave editing usable.
2. **Word prediction.** Collect a licensed, representative Hindi AAC corpus with a held-out evaluation split. Compare a small local frequency and n-gram baseline with the no-prediction keyboard. Validate tokenization, normalization and SQLite schema compatibility against the actual ConvAssist runtime before generating databases. Keep any personal data opt-in and isolated per user and language.
3. **Sentence completion.** Compare the two working prototypes with Hindi phrase retrieval using the same held-out prompts. Apply the release checks below before enabling a model. Consider fine-tuning only if a suitably licensed baseline falls short on the agreed measures.
4. **Other Windows applications, then BCI.** Reuse the tested text rules and transliterator. Verify target identity, focus, text insertion, undo and selection separately for each external text agent. BCI has separate controls, scan timing and letter-probability assumptions. Validate it independently before claiming coverage.

### Checks before enabling sentence completion

- **Model and data.** Verify redistribution rights for the checkpoint, tokenizer and corpus. Pin their revisions. Check every input, padding and stop token against the embedding table. Test Hindi danda and incomplete words at the 20-token limit.
- **Ranking.** Review the English spaCy model, stemming, embedding retrieval and filters against Hindi examples. Include requests for water, pain, help, refusal and negation. Have Hindi speakers review the top five results for meaning, completeness and usefulness. Compare switch activations saved against keyboard-only entry.
- **Deployment.** Package Hindi static data and per-user settings. Test a fresh download, cached offline use, failed downloads, UTF-8 logging and missing assets. Measure startup, memory and response latency on the intended device. Verify both keyboards remain available when prediction fails.
- **Talk integration.** Trace retrieved and generated suggestions through the C# handlers into Talk. Verify what a switch user sees, selects, inserts, undoes and speaks. The earlier pipe tests stopped before this UI path.

Begin with [the baseline tasks](HINDI_TASKS.md#1-baseline-and-startup).
