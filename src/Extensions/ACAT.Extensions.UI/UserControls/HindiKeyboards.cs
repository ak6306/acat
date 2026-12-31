using ACAT.Core.Utility;
using ACAT.Scanners.UserControls;

namespace ACAT.Extensions.UI.UserControls
{
    [ClassDescriptor("5F51CE01-346B-4EF8-A3FC-176CE3A15FA6", nameof(HindiMainKeyboard), "Main Devanagari keyboard")]
    public sealed class HindiMainKeyboard : KeyboardAbcUserControl
    {
    }

    [ClassDescriptor("8B7C3969-8587-409D-85E3-042A045E2231", nameof(HindiMoreKeyboard), "Additional Devanagari consonants")]
    public sealed class HindiMoreKeyboard : KeyboardAbcUserControl
    {
    }

    [ClassDescriptor("E76496CB-85D9-471D-B1C0-A8DD667A1E45", nameof(HindiVowelsKeyboard), "Devanagari vowels and symbols")]
    public sealed class HindiVowelsKeyboard : KeyboardAbcUserControl
    {
    }

    [ClassDescriptor("7439B6EF-A80C-4959-870C-2A7290B0A903", nameof(HindiNumberKeyboard), "Hindi numbers and punctuation")]
    public sealed class HindiNumberKeyboard : KeyboardNumberUserControl
    {
    }

    [ClassDescriptor("27E8EAAD-8109-4D09-BDF7-09D5B8023131", nameof(HindiDevanagariNumberKeyboard), "Devanagari digits number keyboard")]
    public sealed class HindiDevanagariNumberKeyboard : KeyboardNumberUserControl
    {
    }
}
