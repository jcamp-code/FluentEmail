using System.Text.Encodings.Web;

namespace FluentEmail.Shared
{
    /// <summary>
    /// Escapes JSON strings the way Newtonsoft.Json does by default, so moving to System.Text.Json leaves the bytes sent unchanged:
    /// only control characters, quote, backslash, U+0085, U+2028 and U+2029 are escaped, everything else is written as is.
    /// </summary>
    internal sealed class NewtonsoftCompatibleJsonEncoder : JavaScriptEncoder
    {
        public static NewtonsoftCompatibleJsonEncoder Instance { get; } = new NewtonsoftCompatibleJsonEncoder();

        private NewtonsoftCompatibleJsonEncoder()
        {
        }

        public override int MaxOutputCharactersPerInputCharacter => 6;

        public override bool WillEncode(int unicodeScalar)
        {
            return unicodeScalar < 0x20 || unicodeScalar == '"' || unicodeScalar == '\\'
                || unicodeScalar == 0x85 || unicodeScalar == 0x2028 || unicodeScalar == 0x2029;
        }

        public override unsafe int FindFirstCharacterToEncode(char* text, int textLength)
        {
            for (var i = 0; i < textLength; i++)
            {
                if (WillEncode(text[i]))
                {
                    return i;
                }
            }

            return -1;
        }

        public override unsafe bool TryEncodeUnicodeScalar(int unicodeScalar, char* buffer, int bufferLength, out int numberOfCharactersWritten)
        {
            if (!WillEncode(unicodeScalar))
            {
                return TryWrite(buffer, bufferLength, out numberOfCharactersWritten, char.ConvertFromUtf32(unicodeScalar).ToCharArray());
            }

            switch (unicodeScalar)
            {
                case '"': return TryWrite(buffer, bufferLength, out numberOfCharactersWritten, '\\', '"');
                case '\\': return TryWrite(buffer, bufferLength, out numberOfCharactersWritten, '\\', '\\');
                case '\b': return TryWrite(buffer, bufferLength, out numberOfCharactersWritten, '\\', 'b');
                case '\t': return TryWrite(buffer, bufferLength, out numberOfCharactersWritten, '\\', 't');
                case '\n': return TryWrite(buffer, bufferLength, out numberOfCharactersWritten, '\\', 'n');
                case '\f': return TryWrite(buffer, bufferLength, out numberOfCharactersWritten, '\\', 'f');
                case '\r': return TryWrite(buffer, bufferLength, out numberOfCharactersWritten, '\\', 'r');
                default:
                    return TryWrite(buffer, bufferLength, out numberOfCharactersWritten,
                        '\\', 'u', Hex(unicodeScalar >> 12), Hex(unicodeScalar >> 8), Hex(unicodeScalar >> 4), Hex(unicodeScalar));
            }
        }

        // Newtonsoft writes \u escapes in lower case
        private static char Hex(int value)
        {
            value &= 0xF;
            return (char)(value < 10 ? '0' + value : 'a' + value - 10);
        }

        private static unsafe bool TryWrite(char* buffer, int bufferLength, out int numberOfCharactersWritten, params char[] chars)
        {
            if (bufferLength < chars.Length)
            {
                numberOfCharactersWritten = 0;
                return false;
            }

            for (var i = 0; i < chars.Length; i++)
            {
                buffer[i] = chars[i];
            }

            numberOfCharactersWritten = chars.Length;
            return true;
        }
    }
}
