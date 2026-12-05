namespace FilamentDeposu.Models
{
    /// <summary>
    /// Kullanıcının listeye kendisi eklediği marka veya malzeme
    /// (hazır katalogda olmayanlar). Material boşsa yalnızca marka eklenmiştir.
    /// </summary>
    public class CatalogEntry
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Material { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
