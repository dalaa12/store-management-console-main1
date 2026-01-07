using System;

namespace StoreManagement.Models
{
    public class Category
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }

        public Category()
        {
            Id = Guid.NewGuid().ToString();
            CreatedAt = DateTime.Now;
            IsActive = true;
        }
    }
}
