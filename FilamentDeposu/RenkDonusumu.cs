namespace FilamentDeposu
{
    /// <summary>RGB ↔ HSV (ton, doygunluk, parlaklık) dönüşümleri; hex renk seçicide kullanılır.</summary>
    public static class RenkDonusumu
    {
        /// <param name="ton">0–360</param>
        /// <param name="doygunluk">0–1</param>
        /// <param name="parlaklik">0–1</param>
        public static Color HsvRenk(float ton, float doygunluk, float parlaklik)
        {
            ton = ((ton % 360) + 360) % 360;
            float c = parlaklik * doygunluk;
            float x = c * (1 - Math.Abs(ton / 60f % 2 - 1));
            float m = parlaklik - c;
            (float r, float g, float b) = ton switch
            {
                < 60 => (c, x, 0f),
                < 120 => (x, c, 0f),
                < 180 => (0f, c, x),
                < 240 => (0f, x, c),
                < 300 => (x, 0f, c),
                _ => (c, 0f, x)
            };
            return Color.FromArgb(
                Math.Clamp((int)Math.Round((r + m) * 255), 0, 255),
                Math.Clamp((int)Math.Round((g + m) * 255), 0, 255),
                Math.Clamp((int)Math.Round((b + m) * 255), 0, 255));
        }

        /// <summary>Rengi ton (0–360), doygunluk (0–1), parlaklık (0–1) olarak verir. Gri tonlarda ton null döner.</summary>
        public static (float? Ton, float Doygunluk, float Parlaklik) RenkHsv(Color c)
        {
            float r = c.R / 255f, g = c.G / 255f, b = c.B / 255f;
            float max = Math.Max(r, Math.Max(g, b));
            float min = Math.Min(r, Math.Min(g, b));
            float doygunluk = max <= 0 ? 0 : (max - min) / max;
            float? ton = max - min > 0 ? c.GetHue() : null;
            return (ton, doygunluk, max);
        }
    }
}
