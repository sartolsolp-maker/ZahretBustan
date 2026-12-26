using System.Collections.Generic;
using System.Text;

namespace Zahret.Logic
{
    /// <summary>uGUI Text لا يشكّل العربية ولا يرتبها؛ هذه الأداة تحوّل النص المنطقي إلى نص مرئي.</summary>
    public static class ArabicText
    {
        // عدد أشكال كل حرف من U+0621 إلى U+064A (0 = خارج الجدول المتسلسل)
        const string Counts = "122224242444442222444444440000004444444224";
        static readonly Dictionary<char, int[]> Forms = Build(); // [أول شكل، العدد]

        static Dictionary<char, int[]> Build()
        {
            var d = new Dictionary<char, int[]>();
            int next = 0xFE80;
            for (int i = 0; i < Counts.Length; i++)
            {
                int n = Counts[i] - '0';
                if (n == 0) continue;
                d[(char)(0x0621 + i)] = new[] { next, n };
                next += n;
            }
            return d;
        }

        static bool JoinsNext(char c) { return c == 'ـ' || (Forms.ContainsKey(c) && Forms[c][1] == 4); }
        static bool JoinsPrev(char c) { return c == 'ـ' || (Forms.ContainsKey(c) && Forms[c][1] >= 2); }
        static int LamAlef(char a)
        {
            switch (a) { case 'آ': return 0xFEF5; case 'أ': return 0xFEF7; case 'إ': return 0xFEF9; case 'ا': return 0xFEFB; }
            return 0;
        }

        public static string Shape(string s)
        {
            var clean = new StringBuilder();
            foreach (char c in s) if (c < '\u064B' || c > '\u065F') clean.Append(c);
            s = clean.ToString();
            var o = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                bool prev = i > 0 && JoinsNext(s[i - 1]) && JoinsPrev(c);
                if (c == 'ل' && i + 1 < s.Length && LamAlef(s[i + 1]) != 0)
                {
                    o.Append((char)(LamAlef(s[i + 1]) + (prev ? 1 : 0)));
                    i++;
                    continue;
                }
                int[] f;
                if (!Forms.TryGetValue(c, out f)) { o.Append(c); continue; }
                bool next = i + 1 < s.Length && JoinsNext(c) && JoinsPrev(s[i + 1]);
                int form = prev && next ? 3 : next ? 2 : prev ? 1 : 0; // منفصل، نهائي، ابتدائي، وسطي
                o.Append((char)(f[0] + form));
            }
            return o.ToString();
        }

        static bool IsArabic(char c) { return (c >= '\u0600' && c <= '\u06FF') || (c >= '\uFB50' && c <= '\uFEFF'); }
        static bool IsLtr(char c) { return char.IsLetterOrDigit(c) && !IsArabic(c); }
        static char Mirror(char c)
        {
            switch (c) { case '(': return ')'; case ')': return '('; case '«': return '»'; case '»': return '«'; }
            return c;
        }

        static string Reorder(string s)
        {
            bool hasArabic = false;
            foreach (char c in s) if (IsArabic(c)) hasArabic = true;
            if (!hasArabic) return s;
            var runs = new List<string>();
            for (int i = 0; i < s.Length;)
            {
                bool money = s[i] == '$' && i + 1 < s.Length && char.IsDigit(s[i + 1]);
                if (IsLtr(s[i]) || money)
                {
                    int end = i;
                    for (int j = i + 1; j < s.Length && !IsArabic(s[j]); j++)
                        if (IsLtr(s[j]) || s[j] == '%') end = j;
                    runs.Add(s.Substring(i, end - i + 1));
                    i = end + 1;
                }
                else { runs.Add(Mirror(s[i]).ToString()); i++; }
            }
            runs.Reverse();
            return string.Concat(runs.ToArray());
        }

        public static string Fix(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            var lines = text.Split('\n');
            for (int i = 0; i < lines.Length; i++) lines[i] = Reorder(Shape(lines[i]));
            return string.Join("\n", lines);
        }
    }
}
