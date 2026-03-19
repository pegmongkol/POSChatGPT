using SQLite;

namespace POSChatGPT.Models
{
    [Table("MenuCategories")]
    public class MenuCategoryEntity
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(100), Unique]
        public string Name { get; set; } = string.Empty;

        public int SortOrder { get; set; }

    }
}
