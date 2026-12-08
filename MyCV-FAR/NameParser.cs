using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace MyCVToolkit
{
    /// <summary>Result of parsing a name into first / last.</summary>
    public sealed class ParsedName
    {
        public string First { get; }
        public string Last { get; }

        public ParsedName(string first, string last)
        {
            First = (first ?? string.Empty).Trim();
            Last = (last ?? string.Empty).Trim();
        }

        public bool IsEmpty => First.Length == 0 && Last.Length == 0;

        public static readonly ParsedName Empty = new ParsedName("", "");
    }

    /// <summary>
    /// Turns free-text names into first / last name search terms.
    ///   "Smith, John A."        -> John / Smith
    ///   "John A. Smith Jr."     -> John / Smith
    ///   "Dr. Ludwig van Beethoven" -> Ludwig / van Beethoven
    ///   "Smith Jr., John"       -> John / Smith
    ///   "John Smith, PhD"       -> John / Smith
    ///   "Robert (Bob) Jones"    -> Robert / Jones
    ///   "john.smith@bu.edu"     -> john / smith
    ///   "Smith"                 -> (blank) / Smith
    /// </summary>
    public static class NameParser
    {
        private static readonly HashSet<string> Prefixes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "mr", "mrs", "ms", "miss", "mx", "dr", "prof", "professor", "rev", "sir", "madam"
        };

        // Only removed from the END of a name. Ambiguous ones that are also real
        // surnames (e.g. "Do", "Pa", "V") are left out on purpose.
        private static readonly HashSet<string> Suffixes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "jr", "sr", "ii", "iii", "iv", "md", "phd", "dds", "dmd", "dvm", "rn", "esq",
            "mba", "mph", "msc", "facs", "cpa", "jd", "edd", "psyd"
        };

        // Surname particles: "van Beethoven", "de la Cruz", "St. James"...
        private static readonly HashSet<string> Particles = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "van", "von", "der", "den", "de", "del", "della", "dela", "da", "di", "du",
            "dos", "das", "la", "le", "st", "ste", "bin", "ibn", "al", "el", "ten", "ter"
        };

        private static readonly Regex Initial = new Regex(@"^[A-Za-z]\.?$", RegexOptions.Compiled);
        private static readonly Regex Nicknames = new Regex(@"\([^)]*\)|""[^""]*""|“[^”]*”", RegexOptions.Compiled);
        private static readonly Regex Email = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
        private static readonly Regex Whitespace = new Regex(@"\s+", RegexOptions.Compiled);

        /// <summary>Parse one cell containing a full name.</summary>
        public static ParsedName Parse(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return ParsedName.Empty;

            string s = raw.Trim().Trim('\'', '"');

            // john.smith@bu.edu -> "john smith"
            if (Email.IsMatch(s))
            {
                s = s.Substring(0, s.IndexOf('@')).Replace('.', ' ').Replace('_', ' ');
            }

            // Drop nicknames: Robert (Bob) Jones, Robert "Bob" Jones
            s = Nicknames.Replace(s, " ");
            s = Whitespace.Replace(s, " ").Trim();
            if (s.Length == 0) return ParsedName.Empty;

            // Comma rules. Pieces that are only suffixes ("Jr.", "PhD") are thrown away,
            // so "John Smith, Jr." is treated as having no real comma.
            List<string> parts = s.Split(',')
                                  .Select(p => p.Trim())
                                  .Where(p => p.Length > 0 && !IsAllSuffixes(p))
                                  .ToList();

            if (parts.Count >= 2)
            {
                // "Last, First Middle"
                return new ParsedName(PickFirstName(Tokens(parts[1])), CleanLastName(parts[0]));
            }

            string body = parts.Count == 1 ? parts[0] : s.Replace(",", " ");
            return ParseBySpaces(body);
        }

        /// <summary>Two cells: first cell = first name, second cell = last name.</summary>
        public static ParsedName FromParts(string firstCell, string lastCell)
        {
            string first = PickFirstName(Tokens(Nicknames.Replace(firstCell ?? "", " ")));
            string last = CleanLastName(lastCell ?? "");

            // If one of the two came out blank, fall back to parsing the other as a full name.
            if (first.Length == 0 && last.Length == 0) return ParsedName.Empty;
            if (first.Length == 0) return Parse(lastCell);
            return new ParsedName(first, last);
        }

        // ---------- helpers ----------

        private static ParsedName ParseBySpaces(string text)
        {
            List<string> t = Tokens(text);
            StripPrefixes(t);
            StripSuffixes(t);

            if (t.Count == 0) return ParsedName.Empty;
            if (t.Count == 1) return new ParsedName("", t[0]);          // a lone word is most useful as a last name
            if (t.Count == 2) return new ParsedName(Bare(t[0]), t[1]);

            // 3+ words: last name starts at the first particle after the first word,
            // otherwise it's just the final word (middle names/initials are dropped).
            int lastStart = t.Count - 1;
            for (int i = 1; i < t.Count - 1; i++)
            {
                if (Particles.Contains(Key(t[i]))) { lastStart = i; break; }
            }

            string last = string.Join(" ", t.Skip(lastStart));
            string first = PickFirstName(t.Take(lastStart).ToList());
            return new ParsedName(first, last);
        }

        private static string CleanLastName(string text)
        {
            List<string> t = Tokens(text);
            StripPrefixes(t);
            StripSuffixes(t);
            return string.Join(" ", t);
        }

        /// <summary>First word that isn't a title or a lone initial ("J. Robert" -> Robert).</summary>
        private static string PickFirstName(List<string> tokens)
        {
            var t = new List<string>(tokens);
            StripPrefixes(t);
            StripSuffixes(t);
            if (t.Count == 0) return "";

            string real = t.FirstOrDefault(x => !Initial.IsMatch(x));
            return Bare(real ?? t[0]);
        }

        private static List<string> Tokens(string text) =>
            Whitespace.Split(text ?? "")
                      .Select(x => x.Trim(',', ';'))
                      .Where(x => x.Length > 0)
                      .ToList();

        private static void StripPrefixes(List<string> t)
        {
            while (t.Count > 1 && Prefixes.Contains(Key(t[0]))) t.RemoveAt(0);
        }

        private static void StripSuffixes(List<string> t)
        {
            while (t.Count > 1 && Suffixes.Contains(Key(t[t.Count - 1]))) t.RemoveAt(t.Count - 1);
        }

        private static bool IsAllSuffixes(string part) =>
            Tokens(part).All(x => Suffixes.Contains(Key(x)));

        private static string Key(string token) => token.Replace(".", "").Trim().ToLowerInvariant();

        private static string Bare(string token) => token.TrimEnd('.');
    }
}