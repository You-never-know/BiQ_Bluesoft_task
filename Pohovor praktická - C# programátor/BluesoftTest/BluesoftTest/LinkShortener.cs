using System;
using System.Collections.Generic;

namespace BluesoftTest
{
    /// <summary>
    /// Při zkracování odazů (např. youtube, imgur) se často využívá zakódování ID videa nebo obrázku do Base62
    /// Bez použití standartních funkcí pro převod do base62 převeď dané ID do base 62
    /// 
    /// Jako vstup dostaneš ID pro zakódování (např. 7026425611433322325) a výstupem bude zakodované ID v Base62 (bDcRfbr63n8)
    /// </summary>
    class LinkShortener
    {
        /// <summary>
        /// Abeceda používaná v Base62
        /// </summary>
        const string Base62Alphabet = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";


        public static string ShortLink(long id)
        {
            // Validate input and return easy to understand explanation of the error
            if (id < 0) throw new ArgumentOutOfRangeException(nameof(id), "ID must be non-negative.");
            if (id == 0) return "0";

            var chars = new List<char>();
            while (id > 0)
            {
                chars.Add(Base62Alphabet[(int)(id % 62)]);
                id /= 62;
            }
            chars.Reverse();
            return new string(chars.ToArray());
        }
    }
}
