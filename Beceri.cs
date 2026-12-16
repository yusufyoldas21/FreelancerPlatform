using System.Collections.Generic;

namespace IsPlatformu.Models
{
    public class Beceri
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;

        // İlişkiler
        public ICollection<FreelancerBeceri>? FreelancerBecerileri { get; set; }
        public ICollection<IlanBeceri>? IlanBecerileri { get; set; }
    }
}