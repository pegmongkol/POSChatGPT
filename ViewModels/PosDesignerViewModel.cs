using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using POSChatGPT.Models;
using POSChatGPT.Services;
using System.Collections.ObjectModel;


namespace POSChatGPT.ViewModels
{
    public partial class PosDesignerViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;
        private readonly SeedDataService _seedDataService;

        [ObservableProperty]
        private string? pageTitle = "ฟีเจอร์การใช้งานของ Pos";

        [ObservableProperty]
        private int? selectedBottomIndex = 3;

        [ObservableProperty]
        private FeatureCategory? selectedCategory;

        public ObservableCollection<FeatureCategory> Categories { get; } = new();
        public ObservableCollection<FoodMenuItem> FoodItems { get; } = new();
        public ObservableCollection<QuickActionItem> QuickActions { get; } = new();


        public PosDesignerViewModel(DatabaseService databaseService, SeedDataService seedDataService)
        {
            _databaseService = databaseService;
            _seedDataService = seedDataService;

            LoadQuickActions();
        }

        public async Task InitializeAsync()
        {
            await _seedDataService.SeedAsync();
            await LoadCategoriesAsync();
        }

        private async Task LoadCategoriesAsync()
        {
            Categories.Clear();

            var categories = await _databaseService.GetCategoriesAsync();

            foreach (var item in categories)
            {
                Categories.Add(new FeatureCategory
                {
                    Id = item.Id,
                    Title = item.Name,
                    IsSelected = false
                });
            }

            if (Categories.Count > 0)
            {
                Categories[0].IsSelected = true;
                SelectedCategory = Categories[0];
                await LoadMenuItemsAsync(Categories[0].Id);
            }
        }

        private async Task LoadMenuItemsAsync(int categoryId)
        {
            FoodItems.Clear();

            var items = await _databaseService.GetMenuItemsByCategoryAsync(categoryId);

            foreach (var item in items)
            {
                FoodItems.Add(new FoodMenuItem
                {
                    Id = item.Id,
                    CategoryId = item.CategoryId,
                    Name = item.Name,
                    ImageSource = item.ImageSource,
                    Price = item.Price,
                    IsRemovable = true,
                    IsPlaceholder = false
                });
            }

            int targetGridCount = 25;
            int remain = Math.Max(0, targetGridCount - FoodItems.Count);

            for (int i = 0; i < remain; i++)
            {
                FoodItems.Add(new FoodMenuItem
                {
                    Id = 0,
                    CategoryId = categoryId,
                    Name = string.Empty,
                    ImageSource = string.Empty,
                    Price = 0,
                    IsRemovable = false,
                    IsPlaceholder = true
                });
            }
        }

        private void LoadQuickActions()
        {
            QuickActions.Clear();

            QuickActions.Add(new QuickActionItem
            {
                Title = "เพิ่มรายการ",
                IconGlyph = "＋",
                IsEnabled = true
            });

            QuickActions.Add(new QuickActionItem
            {
                Title = "เพิ่มจำนวน",
                IconGlyph = "⊕",
                IsEnabled = true
            });

            QuickActions.Add(new QuickActionItem
            {
                Title = "เพิ่มค่าโปรโมชั่น",
                IconGlyph = "○",
                IsEnabled = false
            });

            QuickActions.Add(new QuickActionItem
            {
                Title = "เพิ่มช่องเมนู",
                IconGlyph = "◉",
                SubTitle = "จัดวางเมนูให้เหมาะกับหน้าจอ",
                IsEnabled = true
            });
        }


        [RelayCommand]
        private async Task RefreshAsync()
        {
            if (SelectedCategory is not null)
                await LoadMenuItemsAsync(SelectedCategory.Id);
        }

        [RelayCommand]
        private async Task SelectCategoryAsync(FeatureCategory? category)
        {
            if (category is null)
                return;

            foreach (var item in Categories)
                item.IsSelected = false;

            category.IsSelected = true;
            SelectedCategory = category;

            await LoadMenuItemsAsync(category.Id);
        }

        [RelayCommand]
        private async Task SelectFoodItemAsync(FoodMenuItem? item)
        {
            if (item is null)
                return;

            if (item.IsPlaceholder)
            {
                if (SelectedCategory is null)
                    return;

                await Shell.Current.GoToAsync($"{nameof(Views.MenuItemEditorPage)}?CategoryId={SelectedCategory.Id}");
                return;
            }

            await Shell.Current.DisplayAlert("เมนูอาหาร", $"{item.Name}\nราคา {item.Price:N2} บาท", "ตกลง");
        }

        [RelayCommand]
        private async Task AddMenuAsync()
        {
            if (SelectedCategory is null)
            {
                await Shell.Current.DisplayAlert("แจ้งเตือน", "กรุณาเลือกหมวดหมู่ก่อน", "ตกลง");
                return;
            }

            await Shell.Current.GoToAsync($"{nameof(Views.MenuItemEditorPage)}?CategoryId={SelectedCategory.Id}");
        }

        [RelayCommand]
        private async Task EditMenuAsync(FoodMenuItem? item)
        {
            if (item is null || item.IsPlaceholder)
                return;

            await Shell.Current.GoToAsync($"{nameof(Views.MenuItemEditorPage)}?CategoryId={item.CategoryId}&MenuItemId={item.Id}");
        }

        [RelayCommand]
        private async Task RemoveFoodItemAsync(FoodMenuItem? item)
        {
            if (item is null || item.IsPlaceholder)
                return;

            bool confirmed = await Shell.Current.DisplayAlert("ยืนยัน", $"ลบเมนู {item.Name} ?", "ลบ", "ยกเลิก");
            if (!confirmed)
                return;

            var entity = await _databaseService.GetMenuItemByIdAsync(item.Id);
            if (entity is null)
                return;

            await _databaseService.DeleteMenuItemAsync(entity);

            if (SelectedCategory is not null)
                await LoadMenuItemsAsync(SelectedCategory.Id);
        }

        [RelayCommand]
        private async Task StartTrialAsync()
        {
            await Shell.Current.DisplayAlert("ทดลองใช้ฟรี", "ตัวอย่างปุ่มสำหรับต่อยอด workflow จริง", "ตกลง");
        }

        [RelayCommand]
        private void SelectBottomMenu(int index)
        {
            SelectedBottomIndex = index;
        }


    }
}
