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
        private readonly ReceiptHtmlBuilder _receiptHtmlBuilder;
        private readonly IReceiptPrinterService _receiptPrinterService;

        private readonly PrinterSettingsService _printerSettingsService;
        private readonly IEscPosPrinterService _escPosPrinterService;


        [ObservableProperty]
        private string? pageTitle = "ฟีเจอร์การใช้งานของ Pos";

        [ObservableProperty]
        private int? selectedBottomIndex = 3;

        [ObservableProperty]
        private FeatureCategory? selectedCategory;

        public ObservableCollection<FeatureCategory> Categories { get; } = new();
        public ObservableCollection<FoodMenuItem> FoodItems { get; } = new();
        public ObservableCollection<QuickActionItem> QuickActions { get; } = new();
        public ObservableCollection<OrderLineItem> CurrentOrderItems { get; } = new();

        public decimal OrderTotal => CurrentOrderItems.Sum(x => x.LineTotal);
        public string OrderTotalText => $"฿ {OrderTotal:N2}";
        public bool HasOrderItems => CurrentOrderItems.Count > 0;

        public PosDesignerViewModel(
     DatabaseService databaseService,
     SeedDataService seedDataService,
     ReceiptHtmlBuilder receiptHtmlBuilder,
     IReceiptPrinterService receiptPrinterService,
     PrinterSettingsService printerSettingsService,
     IEscPosPrinterService escPosPrinterService)
        {
            _databaseService = databaseService;
            _seedDataService = seedDataService;
            _receiptHtmlBuilder = receiptHtmlBuilder;
            _receiptPrinterService = receiptPrinterService;
            _printerSettingsService = printerSettingsService;
            _escPosPrinterService = escPosPrinterService;

            CurrentOrderItems.CollectionChanged += (_, __) =>
            {
                OnPropertyChanged(nameof(OrderTotal));
                OnPropertyChanged(nameof(OrderTotalText));
                OnPropertyChanged(nameof(HasOrderItems));
            };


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
                    SortOrder = item.SortOrder,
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
                    SortOrder = 9999,
                    IsRemovable = false,
                    IsPlaceholder = true
                });
            }
        }



        private void LoadQuickActions()
        {
            QuickActions.Clear();

            QuickActions.Add(new QuickActionItem { Title = "เพิ่มเมนู", IconGlyph = "＋", IsEnabled = true });
            QuickActions.Add(new QuickActionItem { Title = "พิมพ์ใบเสร็จ", IconGlyph = "🖨", IsEnabled = true });
            QuickActions.Add(new QuickActionItem { Title = "จัดเรียงเมนู", IconGlyph = "↕", IsEnabled = true });
            QuickActions.Add(new QuickActionItem { Title = "เพิ่มช่องเมนู", IconGlyph = "◉", SubTitle = "จัดวางเมนูให้เหมาะกับหน้าจอ", IsEnabled = true });
        }

        [RelayCommand]        private async Task OpenPrinterSettingsAsync()
        {
            await Shell.Current.GoToAsync(nameof(Views.PrinterSettingsPage));
        }

        [RelayCommand]
        private async Task PrintEscPosReceiptAsync()
        {
            if (CurrentOrderItems.Count == 0)
            {
                await Shell.Current.DisplayAlert("แจ้งเตือน", "ยังไม่มีรายการในบิล", "ตกลง");
                return;
            }

            var settings = _printerSettingsService.Load();
            if (string.IsNullOrWhiteSpace(settings.BluetoothAddress))
            {
                await Shell.Current.DisplayAlert("แจ้งเตือน", "กรุณาตั้งค่าเครื่องพิมพ์ก่อน", "ตกลง");
                return;
            }

            string orderNo = $"POS{DateTime.Now:yyyyMMddHHmmss}";

            try
            {
                await _escPosPrinterService.PrintReceiptAsync(
                    settings.BluetoothAddress,
                    "Ocha Demo Restaurant",
                    orderNo,
                    DateTime.Now,
                    CurrentOrderItems.ToList(),
                    settings.CharsPerLine);

                await Shell.Current.DisplayAlert("สำเร็จ", "ส่งงานพิมพ์ไปยังเครื่องพิมพ์แล้ว", "ตกลง");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("พิมพ์ไม่สำเร็จ", ex.Message, "ตกลง");
            }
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

            AddToOrder(item);
        }

        private void AddToOrder(FoodMenuItem item)
        {
            var existing = CurrentOrderItems.FirstOrDefault(x => x.MenuItemId == item.Id);
            if (existing is null)
            {
                var line = new OrderLineItem
                {
                    MenuItemId = item.Id,
                    Name = item.Name,
                    UnitPrice = item.Price,
                    Quantity = 1
                };

                line.PropertyChanged += (_, __) =>
                {
                    OnPropertyChanged(nameof(OrderTotal));
                    OnPropertyChanged(nameof(OrderTotalText));
                };

                CurrentOrderItems.Add(line);
            }
            else
            {
                existing.Quantity++;
            }

            OnPropertyChanged(nameof(OrderTotal));
            OnPropertyChanged(nameof(OrderTotalText));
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
        private async Task MoveUpMenuAsync(FoodMenuItem? item)
        {
            if (item is null || item.IsPlaceholder || SelectedCategory is null)
                return;

            await _databaseService.MoveMenuItemAsync(item.Id, SelectedCategory.Id, -1);
            await LoadMenuItemsAsync(SelectedCategory.Id);
        }

        [RelayCommand]
        private async Task MoveDownMenuAsync(FoodMenuItem? item)
        {
            if (item is null || item.IsPlaceholder || SelectedCategory is null)
                return;

            await _databaseService.MoveMenuItemAsync(item.Id, SelectedCategory.Id, 1);
            await LoadMenuItemsAsync(SelectedCategory.Id);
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
        private void IncreaseQty(OrderLineItem? line)
        {
            if (line is null) return;
            line.Quantity++;
            OnPropertyChanged(nameof(OrderTotal));
            OnPropertyChanged(nameof(OrderTotalText));
        }

        [RelayCommand]
        private void DecreaseQty(OrderLineItem? line)
        {
            if (line is null) return;

            line.Quantity--;
            if (line.Quantity <= 0)
                CurrentOrderItems.Remove(line);

            OnPropertyChanged(nameof(OrderTotal));
            OnPropertyChanged(nameof(OrderTotalText));
            OnPropertyChanged(nameof(HasOrderItems));
        }

        [RelayCommand]
        private void ClearOrder()
        {
            CurrentOrderItems.Clear();
            OnPropertyChanged(nameof(OrderTotal));
            OnPropertyChanged(nameof(OrderTotalText));
            OnPropertyChanged(nameof(HasOrderItems));
        }

        [RelayCommand]
        private async Task PrintReceiptAsync()
        {
            if (CurrentOrderItems.Count == 0)
            {
                await Shell.Current.DisplayAlert("แจ้งเตือน", "ยังไม่มีรายการในบิล", "ตกลง");
                return;
            }

            string orderNo = $"POS{DateTime.Now:yyyyMMddHHmmss}";
            string html = _receiptHtmlBuilder.BuildReceiptHtml(
                "Pos ChatGPT Restaurant",
                orderNo,
                DateTime.Now,
                CurrentOrderItems.ToList());

            string htmlPath = await _receiptHtmlBuilder.SaveReceiptHtmlAsync(html, orderNo);

            await _receiptPrinterService.PrintHtmlAsync("ใบเสร็จ", htmlPath);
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
