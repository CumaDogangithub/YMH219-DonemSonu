using System.Runtime.InteropServices;

namespace FilamentDeposu.Services
{
    /// <summary>
    /// Uygulamanın tek kopya çalışmasını sağlar. Uygulama zaten çalışıyorsa (ör. sistem tepsisinde) yeni açılan kopya
    /// çalışana haber verip kapanır, çalışanın penceresi açılır. İki kopya aynı baskıyı iki kez kaydeder, gramlar iki kez
    /// düşerdi.
    /// </summary>
    public sealed class TekKopya : IDisposable
    {
        public const string UygulamaAdi = "FilamentDeposu";

        private readonly Mutex _kilit;
        private readonly EventWaitHandle _haber;
        private RegisteredWaitHandle? _bekleme;

        /// <summary>Bu kopya ilk mi (uygulama başka bir yerde çalışmıyor mu)?</summary>
        public bool Ilk { get; }

        /// <param name="ad">Testler kendi adını verir; çalışan uygulamayla karışmaz.</param>
        public TekKopya(string ad = UygulamaAdi)
        {
            // "Local\": yalnızca bu Windows oturumu; başka bir kullanıcının açtığı kopya engellemez.
            _kilit = new Mutex(initiallyOwned: true, $@"Local\{ad}.TekKopya", out bool yeni);
            Ilk = yeni;
            try
            {
                _haber = new EventWaitHandle(false, EventResetMode.AutoReset, $@"Local\{ad}.PencereyiAc");
            }
            catch
            {
                if (Ilk)
                    _kilit.ReleaseMutex();
                _kilit.Dispose();
                throw;
            }
        }

        /// <summary>Çalışan kopyaya "pencereni aç" der (yeni kopya kapanmadan önce çağırır).</summary>
        public void IlkKopyayaHaberVer()
        {
            // Yeni açılan program pencereyi öne getirme hakkını çalışan kopyaya devreder; yoksa Windows
            // pencereyi öne getirmez, yalnızca görev çubuğunda yanıp söndürür.
            if (OperatingSystem.IsWindows())
                AllowSetForegroundWindow(HerhangiBirSurec);
            _haber.Set();
        }

        /// <summary>Başka bir kopya açılmaya çalışınca <paramref name="is"/> çağrılır (arayüz iş parçacığında değil).</summary>
        public void HaberGelince(Action @is)
        {
            _bekleme?.Unregister(null);
            _bekleme = ThreadPool.RegisterWaitForSingleObject(_haber, (_, _) => @is(), null, Timeout.Infinite, executeOnlyOnce: false);
        }

        /// <summary>Kilit, onu alan iş parçacığında bırakılır (uygulamada Main'in sonunda).</summary>
        public void Dispose()
        {
            _bekleme?.Unregister(null);
            _haber.Dispose();
            if (Ilk)
                _kilit.ReleaseMutex();
            _kilit.Dispose();
        }

        private const int HerhangiBirSurec = -1;   // ASFW_ANY

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool AllowSetForegroundWindow(int surecNo);
    }
}
