using POSChatGPT.Models;

namespace POSChatGPT.Services
{
    public class SeedDataService
    {
        private readonly DatabaseService _databaseService;

        public SeedDataService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        public async Task SeedAsync()
        {
            if (!await _databaseService.HasAnyCategoryAsync())
            {
                await _databaseService.AddCategoryAsync(new MenuCategoryEntity { Name = "ระบบออกแบบเมนู", SortOrder = 1 });
                await _databaseService.AddCategoryAsync(new MenuCategoryEntity { Name = "ระบบจัดการโต๊ะ", SortOrder = 2 });
                await _databaseService.AddCategoryAsync(new MenuCategoryEntity { Name = "ระบบจัดการออเดอร์", SortOrder = 3 });
                await _databaseService.AddCategoryAsync(new MenuCategoryEntity { Name = "ระบบชำระเงิน", SortOrder = 4 });
                await _databaseService.AddCategoryAsync(new MenuCategoryEntity { Name = "ระบบรายงานการขาย", SortOrder = 5 });
                await _databaseService.AddCategoryAsync(new MenuCategoryEntity { Name = "ระบบจัดการสินค้าคงคลัง", SortOrder = 6 });
                await _databaseService.AddCategoryAsync(new MenuCategoryEntity { Name = "ระบบจัดการพนักงาน", SortOrder = 7 });
                await _databaseService.AddCategoryAsync(new MenuCategoryEntity { Name = "ระบบจัดการสาขา", SortOrder = 8 });
            }

            if (!await _databaseService.HasAnyMenuItemAsync())
            {
                var categories = await _databaseService.GetCategoriesAsync();
                var firstCategoryId = categories.First().Id;

                await _databaseService.AddMenuItemAsync(new MenuItemEntity
                {
                    CategoryId = firstCategoryId,
                    Name = "ข้าวผัดหมู",
                    ImageSource = "food_01.jpg",
                    Price = 59,
                    SortOrder = 1,
                    IsActive = true
                });

                await _databaseService.AddMenuItemAsync(new MenuItemEntity
                {
                    CategoryId = firstCategoryId,
                    Name = "ข้าวกระเพราหมู",
                    ImageSource = "food_02.jpg",
                    Price = 65,
                    SortOrder = 2,
                    IsActive = true
                });

                await _databaseService.AddMenuItemAsync(new MenuItemEntity
                {
                    CategoryId = firstCategoryId,
                    Name = "ผัดคะน้าหมูกรอบ",
                    ImageSource = "food_03.jpg",
                    Price = 79,
                    SortOrder = 3,
                    IsActive = true
                });

                await _databaseService.AddMenuItemAsync(new MenuItemEntity
                {
                    CategoryId = firstCategoryId,
                    Name = "ข้าวกะเพราทะเล",
                    ImageSource = "food_04.jpg",
                    Price = 89,
                    SortOrder = 4,
                    IsActive = true
                });
            }

        }
    }
}
