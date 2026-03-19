using SQLite;

namespace POSChatGPT.Models
{
    [Table("MenuItems")]
    public class MenuItemEntity
    {

        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        public int CategoryId { get; set; }

        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(255)]
        public string ImageSource { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int SortOrder { get; set; }

        public bool IsActive { get; set; } = true;

    }
}
