# Hindi support tasks

[Implementation plan](HINDI_LANGUAGE_SUPPORT_PLAN.md) · [Model test results](HINDI_GPT2_COMPATIBILITY.md)

Next, finish the live Talk checks in **HI-02**, **HI-04** and **HI-06**. **HI-09** can proceed independently. Complete sections 1–5 for the first ACAT Talk keyboard release. Keep model downloads optional.

## Completed groundwork

- [x] Verify Git LFS, build Debug x64 and run the 317 configuration tests.
- [x] Trace Spanish resources, keyboard overrides and predictor configuration.
- [x] Run three Hindi checkpoints through packaged ConvAssist and measure response times.
- [x] Reproduce Devanagari mark loss in the compiled ACAT response filter.

## 1. Baseline and startup

- [x] **HI-01** Test English and Spanish resource discovery and keyboard override order.
- [ ] **HI-02** Record switch and mouse behavior in Talk with fresh and existing profiles.
- [x] **HI-03** Add Hindi onboarding and Talk strings. Verify English fallback for missing keys.
- [ ] **HI-04** Apply the selected culture before initializing panels. Verify Hindi survives restart.
- [x] **HI-05** Package Hindi punctuation settings and test spacing around `।` and `॥`.
- [ ] **HI-06** Open Hindi Talk offline without starting ConvAssist or requiring a Hindi voice.

The [startup tests](../src/Libraries/ACATCore.Tests.Configuration/HindiStartupTests.cs) exercise the picker, profile reload, missing voice and offline predictor in isolation. To complete HI-04 and HI-06, start Talk with a fresh Hindi profile, close and reopen the application, check for a ConvAssist process on both launches and verify the keyboard remains usable with no Hindi voice installed.

## 2. Shared text handling

- [x] **HI-07** Preserve Hindi marks and conjuncts in `TextUtils`. Test previous-word deletion.
- [x] **HI-08** Fix mark loss in both prediction handlers. Verify `आप कैसे हैं` survives filtering.
- [ ] **HI-09** Insert or replace Unicode text at the caret with one undo step and no extra space.
- [ ] **HI-10** Route switch and mouse actions through one Talk input session. Reject stale selections.

## 3. Direct Devanagari

- [ ] **HI-11** Register the three Hindi pages and verify all 69 text positions against the plan.
- [ ] **HI-12** Implement page switching and skip unavailable keys during scanning.
- [ ] **HI-13** Compose matras, halant, nukta and nasal marks. Test Backspace on `कि` and `क्ष`.
- [ ] **HI-14** Support both digit sets and restore the previous page after Numbers or Edit.
- [ ] **HI-15** Verify fonts and labels at 100%, 150% and 200% display scaling.

## 4. Phonetic input

- [ ] **HI-16** Review spelling fixtures with Hindi speakers and document lexicon redistribution rights.
- [ ] **HI-17** Implement offline transliteration. Test `namaste`, `pani`, `paani`, `ki` and unknown names.
- [ ] **HI-18** Show up to three distinct Hindi choices, the original Latin text and Cancel.
- [ ] **HI-19** Test preview correction, separator handling, timeout, pause and focus changes.
- [ ] **HI-20** Switch keyboards without losing committed text. Restore the saved method per language.

## 5. Keyboard release

- [ ] **HI-21** Enter and correct `मुझे पानी चाहिए।` with each keyboard using one switch, then a mouse.
- [ ] **HI-22** Run Debug and Release tests, including English and Spanish regressions.
- [ ] **HI-23** Verify a clean installation and an upgrade that retains existing user settings.
- [ ] **HI-24** Review completion time, switch activations and corrections with Hindi-speaking users.

## 6. Prediction and follow-up work

- [ ] **HI-25** Prepare a licensed Hindi conversational corpus and reserve unseen evaluation prompts.
- [ ] **HI-26** Build and validate Hindi n-gram databases against the ConvAssist SQLite schema.
- [ ] **HI-27** Verify weight licenses and tokenizer IDs before selecting a sentence model.
- [ ] **HI-28** Test Hindi ranking, danda termination, truncated output and UTF-8 logs.
- [ ] **HI-29** Compare phrase retrieval and generation for useful suggestions, negations and latency.
- [ ] **HI-30** Verify cached inference and fallback after a failed model download in Talk.
- [ ] **HI-31** Test a Hindi voice and finish the remaining screen translations.
- [ ] **HI-32** Validate editing in other Windows applications before planning BCI support.
