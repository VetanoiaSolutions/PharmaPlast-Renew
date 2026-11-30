namespace Pharmaplast.Application.Helpers
{
    /// <summary>
    /// Identifies an image from its first bytes (never trust the file name or the browser's Content-Type) and reads its
    /// size. Supports JPEG, PNG, GIF and WebP. SVG is deliberately NOT accepted: it can carry scripts.
    /// </summary>
    public static class ImageInspector
    {
        public record ImageInfo(string ContentType, string Extension, int? Width, int? Height);

        public static ImageInfo? Inspect(byte[] b)
        {
            if (b.Length >= 24 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47)
                return new("image/png", ".png", BigEndian32(b, 16), BigEndian32(b, 20));

            if (b.Length >= 10 && b[0] == 'G' && b[1] == 'I' && b[2] == 'F')
                return new("image/gif", ".gif", b[6] | b[7] << 8, b[8] | b[9] << 8);

            if (b.Length >= 3 && b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF)
            {
                var (w, h) = JpegSize(b);
                return new("image/jpeg", ".jpg", w, h);
            }

            if (b.Length >= 30 && b[0] == 'R' && b[1] == 'I' && b[2] == 'F' && b[3] == 'F'
                && b[8] == 'W' && b[9] == 'E' && b[10] == 'B' && b[11] == 'P')
            {
                var (w, h) = WebpSize(b);
                return new("image/webp", ".webp", w, h);
            }

            return null;
        }

        private static int BigEndian32(byte[] b, int i) => b[i] << 24 | b[i + 1] << 16 | b[i + 2] << 8 | b[i + 3];

        private static (int?, int?) JpegSize(byte[] b)
        {
            var i = 2;
            while (i + 9 < b.Length)
            {
                if (b[i] != 0xFF) { i++; continue; }
                var marker = b[i + 1];
                if (marker == 0xD8 || marker == 0x01 || (marker >= 0xD0 && marker <= 0xD7)) { i += 2; continue; }
                var length = b[i + 2] << 8 | b[i + 3];
                // SOF0..SOF15 except DHT(C4), JPG(C8), DAC(CC) carry the frame size
                if (marker >= 0xC0 && marker <= 0xCF && marker != 0xC4 && marker != 0xC8 && marker != 0xCC)
                    return (b[i + 7] << 8 | b[i + 8], b[i + 5] << 8 | b[i + 6]);
                i += 2 + length;
            }
            return (null, null);
        }

        private static (int?, int?) WebpSize(byte[] b)
        {
            var chunk = System.Text.Encoding.ASCII.GetString(b, 12, 4);
            return chunk switch
            {
                "VP8 " => (b[26] | (b[27] & 0x3F) << 8, b[28] | (b[29] & 0x3F) << 8),
                "VP8L" => (1 + (b[21] | (b[22] & 0x3F) << 8), 1 + ((b[22] >> 6) | b[23] << 2 | (b[24] & 0x0F) << 10)),
                "VP8X" => (1 + (b[24] | b[25] << 8 | b[26] << 16), 1 + (b[27] | b[28] << 8 | b[29] << 16)),
                _ => (null, null)
            };
        }
    }
}
