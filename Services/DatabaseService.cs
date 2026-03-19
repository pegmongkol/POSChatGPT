using POSChatGPT.Models;
using SQLite;

namespace POSChatGPT.Services
{
    public class DatabaseService
    {

        private SQLiteAsyncConnection? _connection;
        private bool _initialized;

        private async Task InitAsync()
        {
            if (_initialized && _connection is not null)
                return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, DatabaseConstants.DatabaseFileName);
            _connection = new SQLiteAsyncConnection(dbPath);

            await _connection.CreateTableAsync<MenuCategoryEntity>();
            await _connection.CreateTableAsync<MenuItemEntity>();

            _initialized = true;
        }
        public async Task<List<MenuCategoryEntity>> GetCategoriesAsync()
        {
            await InitAsync();
            return await _connection!
                .Table<MenuCategoryEntity>()
                .OrderBy(x => x.SortOrder)
                .ToListAsync();
        }
        public async Task<int> AddCategoryAsync(MenuCategoryEntity entity)
        {
            await InitAsync();
            return await _connection!.InsertAsync(entity);
        }

        public async Task<List<MenuItemEntity>> GetMenuItemsByCategoryAsync(int categoryId)
        {
            await InitAsync();
            return await _connection!
                .Table<MenuItemEntity>()
                .Where(x => x.CategoryId == categoryId && x.IsActive)
                .OrderBy(x => x.SortOrder)
                .ToListAsync();
        }
        public async Task<MenuItemEntity?> GetMenuItemByIdAsync(int id)
        {
            await InitAsync();
            return await _connection!
                .Table<MenuItemEntity>()
                .FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<int> AddMenuItemAsync(MenuItemEntity entity)
        {
            await InitAsync();
            return await _connection!.InsertAsync(entity);
        }

        public async Task<int> UpdateMenuItemAsync(MenuItemEntity entity)
        {
            await InitAsync();
            return await _connection!.UpdateAsync(entity);
        }

        public async Task<int> DeleteMenuItemAsync(MenuItemEntity entity)
        {
            await InitAsync();
            return await _connection!.DeleteAsync(entity);
        }

        public async Task<int> GetNextMenuSortOrderAsync(int categoryId)
        {
            await InitAsync();

            var items = await _connection!
                .Table<MenuItemEntity>()
                .Where(x => x.CategoryId == categoryId)
                .ToListAsync();

            return items.Count == 0 ? 1 : items.Max(x => x.SortOrder) + 1;
        }
        public async Task<bool> HasAnyCategoryAsync()
        {
            await InitAsync();
            return await _connection!.Table<MenuCategoryEntity>().CountAsync() > 0;
        }

        public async Task<bool> HasAnyMenuItemAsync()
        {
            await InitAsync();
            return await _connection!.Table<MenuItemEntity>().CountAsync() > 0;
        }
        // Tab 2
        public async Task UpdateMenuSortOrdersAsync(IEnumerable<MenuItemEntity> items)
        {
            await InitAsync();

            foreach (var item in items)
            {
                await _connection!.ExecuteAsync(
                    "UPDATE MenuItems SET SortOrder = ? WHERE Id = ?",
                    item.SortOrder,
                    item.Id);
            }
        }
        public async Task MoveMenuItemAsync(int menuItemId, int categoryId, int direction)
        {
            await InitAsync();

            var items = await _connection!
                .Table<MenuItemEntity>()
                .Where(x => x.CategoryId == categoryId && x.IsActive)
                .OrderBy(x => x.SortOrder)
                .ToListAsync();

            int currentIndex = items.FindIndex(x => x.Id == menuItemId);
            if (currentIndex < 0)
                return;

            int targetIndex = currentIndex + direction;
            if (targetIndex < 0 || targetIndex >= items.Count)
                return;

            (items[currentIndex], items[targetIndex]) = (items[targetIndex], items[currentIndex]);

            for (int i = 0; i < items.Count; i++)
                items[i].SortOrder = i + 1;

            await UpdateMenuSortOrdersAsync(items);
        }

    }
}
