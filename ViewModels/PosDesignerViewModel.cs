using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using POSChatGPT.Models;
using System.Collections.ObjectModel;


namespace POSChatGPT.ViewModels
{
    public partial class PosDesignerViewModel : ObservableObject
    {
        [ObservableProperty]
        private string? pageTitle;// { get; set; } = "ฟีเจอร์การใช้งานของ Pos";

        [ObservableProperty]
        private int? selectedBottomIndex; //{ get; set; } = 3;
        public ObservableCollection<FeatureCategory> Categories { get; } = new();
        public ObservableCollection<FoodMenuItem> FoodItems { get; } = new();
        public ObservableCollection<QuickActionItem> QuickActions { get; } = new();


        public PosDesignerViewModel()
        {
            PageTitle = "ฟีเจอร์การใช้งานของ Pos";
            SelectedBottomIndex = 3;
            LoadCategories();
            LoadFoodItems();
            LoadQuickActions();

        }

        private void LoadCategories()
        {
            Categories.Clear();

            Categories.Add(new FeatureCategory { Title = "ระบบออกแบบเมนู", IsSelected = true });
            Categories.Add(new FeatureCategory { Title = "ระบบจัดการโต๊ะ" });
            Categories.Add(new FeatureCategory { Title = "ระบบจัดการออเดอร์" });
            Categories.Add(new FeatureCategory { Title = "ระบบชำระเงิน" });
            Categories.Add(new FeatureCategory { Title = "ระบบรายงานการขาย" });
            Categories.Add(new FeatureCategory { Title = "ระบบจัดการสินค้าคงคลัง" });
            Categories.Add(new FeatureCategory { Title = "ระบบจัดการพนักงาน" });
            Categories.Add(new FeatureCategory { Title = "ระบบจัดการสาขา" });
        }
        private void LoadFoodItems()
        {
            FoodItems.Clear();

            FoodItems.Add(new FoodMenuItem { Name = "ส้มตำ", ImageSource = "food_01.jpg" });
            FoodItems.Add(new FoodMenuItem { Name = "ข้าวผัดหมู", ImageSource = "food_02.jpg" });
            FoodItems.Add(new FoodMenuItem { Name = "ผัดไทย", ImageSource = "food_03.jpg" });
            FoodItems.Add(new FoodMenuItem { Name = "ต้มยำกุ้ง", ImageSource = "food_04.jpg" });
            FoodItems.Add(new FoodMenuItem { Name = "ไก่ย่าง", ImageSource = "food_05.jpg" });
            FoodItems.Add(new FoodMenuItem { Name = "ผัดพักบุ้งไฟแดง", ImageSource = "food_06.jpg" });
            FoodItems.Add(new FoodMenuItem { Name = "ข้าวหน้าปลาไหล", ImageSource = "food_07.jpg" });
            FoodItems.Add(new FoodMenuItem { Name = "ข้าวหมูทอด", ImageSource = "food_08.jpg" });
            FoodItems.Add(new FoodMenuItem { Name = "แกงเขียวหวาน", ImageSource = "food_09.jpg" });
            FoodItems.Add(new FoodMenuItem { Name = "สปาเก็ตติ้", ImageSource = "food_10.jpg" });
            FoodItems.Add(new FoodMenuItem { Name = "สาคูลำใย", ImageSource = "food_11.jpg" });
            FoodItems.Add(new FoodMenuItem { Name = "ข้าวเหนียวมะม่วง", ImageSource = "food_12.jpg" });

            for (int i = 0; i < 13; i++)
            {
                FoodItems.Add(new FoodMenuItem
                {
                    Name = string.Empty,
                    ImageSource = string.Empty,
                    IsRemovable = false
                });
            }
        }

        private void LoadQuickActions()
        {
            QuickActions.Clear();

            QuickActions.Add(new QuickActionItem
            {
                Title = "เพิ่มรายการ",
                IconGlyph = "⚙",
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
                SubTitle = "ซ่อนเมนูที่ไม่สะดุดสายตา",
                IsEnabled = true
            });
        }

        [RelayCommand]
        private void SelectCategory(FeatureCategory? category)
        {
            if (category is null)
                return;

            foreach (var item in Categories)
                item.IsSelected = false;

            category.IsSelected = true;
        }

        [RelayCommand]
        private async Task SelectFoodItem(FoodMenuItem? item)
        {
            if (item is null || !item.HasImage)
                return;

            if (Application.Current?.MainPage is Page page)
            {
                await page.DisplayAlert("เมนูอาหาร", $"คุณเลือก: {item.Name}", "ตกลง");
            }
        }

        [RelayCommand]
        private async Task RemoveFoodItem(FoodMenuItem? item)
        {
            if (item is null || !item.HasImage)
                return;

            bool confirmed = false;

            if (Application.Current?.MainPage is Page page)
            {
                confirmed = await page.DisplayAlert("ยืนยัน", $"ลบเมนู {item.Name} ?", "ลบ", "ยกเลิก");
            }

            if (!confirmed)
                return;

            item.Name = string.Empty;
            item.ImageSource = string.Empty;
            item.IsRemovable = false;
        }

        [RelayCommand]
        private async Task StartTrial()
        {
            if (Application.Current?.MainPage is Page page)
            {
                await page.DisplayAlert("ทดลองใช้ฟรี", "เริ่มขั้นตอนทดลองใช้ฟรี", "ตกลง");
            }
        }

        [RelayCommand]
        private void SelectBottomMenu(int index)
        {
            SelectedBottomIndex = index;
        }

    }
}
