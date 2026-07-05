using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BluesoftTest.Tests
{
    class LinkShortenerTest
    {
        public long ID { get; set; }
        public string Encoded { get; set; }

        public LinkShortenerTest(long id, string encoded)
        {
            ID = id;
            Encoded = encoded;
        }

        public static void Test()
        {
            List<LinkShortenerTest> tests = new List<LinkShortenerTest>();
            tests.Add(new LinkShortenerTest(187621, "9OM"));
            tests.Add(new LinkShortenerTest(237860461, "3n26g"));
            tests.Add(new LinkShortenerTest(2187521, "B4b9"));
            tests.Add(new LinkShortenerTest(18752, "sS4"));
            tests.Add(new LinkShortenerTest(7891548, "2X6x"));

            tests.ForEach(test =>
            {
                var encoded = LinkShortener.ShortLink(test.ID);
                Console.WriteLine($"ID {test.ID} se zkrátí na {encoded} - {(IsOk(encoded, test.Encoded) ? "správně" : "špatně (správně je: " + test.Encoded + ")")}");
            });
        }

        // Je tezke prijit na to, ze je výsledný string při výpočtu obráceně, takže pro to je tu tolerance
        private static bool IsOk(string result, string testValue)
        {
            var reversed = result.ToCharArray();
            Array.Reverse(reversed);

            return result.Equals(testValue)
                || new String(reversed).Equals(testValue);
        }
    }
}
