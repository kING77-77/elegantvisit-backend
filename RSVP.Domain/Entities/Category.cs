using System.Collections.Generic;

namespace RSVP.Domain.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Navigation property
        public ICollection<Template> Templates { get; set; } = new List<Template>();
    }
}
