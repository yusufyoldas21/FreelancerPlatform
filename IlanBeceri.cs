namespace IsPlatformu.Models
{
    public class IlanBeceri
    {
        public int IlanId { get; set; }
        public Ilan Ilan { get; set; } = default!;

        public int BeceriId { get; set; }
        public Beceri Beceri { get; set; } = default!;
    }
}