namespace FilamentDeposu.Services
{
    /// <summary>Konuşmadaki bir mesaj: kullanıcının yazdığı ya da modelin yanıtı.</summary>
    public sealed record YapayZekaMesaji(bool Kullanicidan, string Metin);

    /// <summary>
    /// Modele gönderilecek istek: modelin rolü ve kuralları (<see cref="Talimat"/>) ile sırasıyla mesajlar.
    /// Son mesaj kullanıcınındır; öncekiler konuşmanın geçmişidir.
    /// </summary>
    public sealed record YapayZekaIstegi(string Talimat, IReadOnlyList<YapayZekaMesaji> Mesajlar);

    /// <summary>Yapay zekadan yanıt alınamadı; mesajı kullanıcıya olduğu gibi gösterilir.</summary>
    public sealed class YapayZekaHatasi : Exception
    {
        public YapayZekaHatasi(string mesaj, Exception? icHata = null) : base(mesaj, icHata)
        {
        }
    }

    /// <summary>
    /// Bir yapay zeka servisi (Gemini, başka bir bulut servisi, bilgisayarda çalışan bir model…).
    /// Uygulamanın geri kalanı yalnızca bu arayüzü bilir: servis değişse de pencereler ve görevler değişmez,
    /// testlerde de internete çıkmayan sahte bir sağlayıcı kullanılır.
    /// </summary>
    public interface IYapayZekaSaglayici
    {
        /// <summary>Kullanıcıya gösterilen ad, ör. "Gemini (gemini-3.8-flash)".</summary>
        string Ad { get; }

        /// <summary>
        /// İsteği gönderir ve modelin yanıt metnini döner. Yanıt alınamazsa (anahtar yok, internet yok,
        /// kota doldu…) <see cref="YapayZekaHatasi"/> fırlatır.
        /// </summary>
        Task<string> YanitlaAsync(YapayZekaIstegi istek, CancellationToken iptal = default);
    }
}
