using System;

namespace ACAT.Core.Utility
{
    /// <summary>
    /// Validates and edits sequences of uncommitted Devanagari characters.
    /// </summary>
    public static class DevanagariComposer
    {
        private const char Chandrabindu = '\u0901';

        private const char Anusvara = '\u0902';

        private const char Visarga = '\u0903';

        private const char Nukta = '\u093C';

        private const char Avagraha = '\u093D';

        private const char Halant = '\u094D';

        /// <summary>
        /// Checks whether the character can take part in a Devanagari composing sequence
        /// </summary>
        /// <param name="value">the character to check</param>
        /// <returns>true for Devanagari consonants, independent vowels, matras and composing marks</returns>
        public static bool IsComposableChar(char value)
        {
            return IsConsonant(value) || IsIndependentVowel(value) || IsMatra(value) || value == Halant
                || value is Chandrabindu or Anusvara or Visarga or Nukta or Avagraha;
        }

        /// <summary>
        /// Appends the character to the sequence when the result is a valid Devanagari sequence
        /// </summary>
        /// <param name="sequence">the current sequence</param>
        /// <param name="value">the character to append</param>
        /// <param name="result">the sequence after appending the character</param>
        /// <returns>true when the character composes with the sequence</returns>
        public static bool TryAppend(string sequence, char value, out string result)
        {
            result = sequence;
            if (!IsComposableChar(value))
            {
                return false;
            }

            if (String.IsNullOrEmpty(sequence))
            {
                if (!IsConsonant(value) && !IsIndependentVowel(value))
                {
                    return false;
                }

                result = value.ToString();
                return true;
            }

            if (!CanComposeAfter(sequence[sequence.Length - 1], value))
            {
                return false;
            }

            result = sequence + value;
            return true;
        }

        /// <summary>
        /// Removes the last component from the sequence.  A consonant that follows a halant is
        /// removed together with the halant so that the sequence never ends with a dangling halant.
        /// </summary>
        /// <param name="sequence">the current sequence</param>
        /// <param name="result">the sequence after removing the last component</param>
        /// <returns>true when the sequence contained at least one component</returns>
        public static bool TryRemoveLastComponent(string sequence, out string result)
        {
            result = sequence;
            if (String.IsNullOrEmpty(sequence))
            {
                return false;
            }

            int removeCount = sequence.Length >= 2
                && IsConsonant(sequence[sequence.Length - 1])
                && sequence[sequence.Length - 2] == Halant
                ? 2
                : 1;

            result = sequence.Substring(0, sequence.Length - removeCount);
            return true;
        }

        private static bool CanComposeAfter(char last, char value)
        {
            if (IsConsonant(last))
            {
                return IsMatra(value)
                    || value == Halant
                    || IsNuktaBase(last) && value == Nukta
                    || value is Chandrabindu or Anusvara or Visarga or Avagraha
                    || IsConsonant(value)
                    || IsIndependentVowel(value);
            }

            if (IsIndependentVowel(last))
            {
                return IsConsonant(value)
                    || IsIndependentVowel(value)
                    || value is Chandrabindu or Anusvara or Visarga or Avagraha;
            }

            if (IsMatra(last))
            {
                return IsConsonant(value)
                    || IsIndependentVowel(value)
                    || value is Chandrabindu or Anusvara or Visarga;
            }

            if (last == Halant)
            {
                return IsConsonant(value);
            }

            if (last == Nukta)
            {
                return IsMatra(value)
                    || value == Halant
                    || value is Chandrabindu or Anusvara or Visarga or Avagraha
                    || IsConsonant(value)
                    || IsIndependentVowel(value);
            }

            if (last is Chandrabindu or Anusvara or Visarga)
            {
                return IsConsonant(value);
            }

            return false;
        }

        private static bool IsConsonant(char c)
        {
            return c >= '\u0915' && c <= '\u0939' || c >= '\u0958' && c <= '\u095F';
        }

        private static bool IsIndependentVowel(char c)
        {
            return c >= '\u0905' && c <= '\u0914';
        }

        private static bool IsMatra(char c)
        {
            return c >= '\u093E' && c <= '\u094C';
        }

        private static bool IsNuktaBase(char c)
        {
            return c is '\u0915' or '\u0916' or '\u0917' or '\u091C' or '\u0921' or '\u0922' or '\u092B';
        }
    }
}