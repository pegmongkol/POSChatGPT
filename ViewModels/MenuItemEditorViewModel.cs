using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using POSChatGPT.Models;
using POSChatGPT.Services;

namespace POSChatGPT.ViewModels
{
    public partial class MenuItemEditorViewModel : ObservableObject, IQueryAttributable
    {
        private readonly DatabaseService _databaseService;
        private readonly ImageStorageService _imageStorageService;

        private string _oldImageSource = string.Empty;


        [ObservableProperty]
        private int id;

        [ObservableProperty]
        private int categoryId;

        [ObservableProperty]
        private string name = string.Empty;

        [ObservableProperty]
        private string imageSource = string.Empty;

        [ObservableProperty]
        private decimal price;

        [ObservableProperty]
        private string pageTitle = "เพิ่มเมนู";

        public bool HasImage => !string.IsNullOrWhiteSpace(ImageSource);

        public MenuItemEditorViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }
        public MenuItemEditorViewModel(DatabaseService databaseService, ImageStorageService imageStorageService)
        {
            _databaseService = databaseService;
            _imageStorageService = imageStorageService;
        }
        partial void OnImageSourceChanged(string value)
        {
            OnPropertyChanged(nameof(HasImage));
        }
        /*
        public async void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("CategoryId", out var categoryObj) &&
                int.TryParse(categoryObj?.ToString(), out int categoryIdValue))
            {
                CategoryId = categoryIdValue;
            }
            if (query.TryGetValue("MenuItemId", out var menuObj) &&
           int.TryParse(menuObj?.ToString(), out int menuId) &&
           menuId > 0)
            {
                var item = await _databaseService.GetMenuItemByIdAsync(menuId);
                if (item is not null)
                {
                    Id = item.Id;
                    CategoryId = item.CategoryId;
                    Name = item.Name;
                    ImageSource = item.ImageSource;
                    Price = item.Price;
                    PageTitle = "แก้ไขเมนู";
                }
                else
                {
                    PageTitle = "เพิ่มเมนู";
                }
            }
            else
            {
                Id = 0;
                Name = string.Empty;
                ImageSource = string.Empty;
                Price = 0;
                PageTitle = "เพิ่มเมนู";
            }

        }
        */

        public async void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("CategoryId", out var categoryObj) &&
                int.TryParse(categoryObj?.ToString(), out int categoryIdValue))
            {
                CategoryId = categoryIdValue;
            }

            if (query.TryGetValue("MenuItemId", out var menuObj) &&
                int.TryParse(menuObj?.ToString(), out int menuId) &&
                menuId > 0)
            {
                var item = await _databaseService.GetMenuItemByIdAsync(menuId);
                if (item is not null)
                {
                    Id = item.Id;
                    CategoryId = item.CategoryId;
                    Name = item.Name;
                    ImageSource = item.ImageSource;
                    Price = item.Price;
                    _oldImageSource = item.ImageSource;
                    PageTitle = "แก้ไขเมนู";
                }
            }
            else
            {
                PageTitle = "เพิ่มเมนู";
            }
        }

        [RelayCommand]
        private async Task PickImageAsync()
        {
            try
            {
                var file = await MediaPicker.Default.PickPhotoAsync();
                if (file is null)
                    return;

                var savedPath = await _imageStorageService.SaveImageAsync(file);
                ImageSource = savedPath;
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("เลือกรูปไม่สำเร็จ", ex.Message, "ตกลง");
            }
        }

        [RelayCommand]
        private async Task CapturePhotoAsync()
        {
            try
            {
                if (!MediaPicker.Default.IsCaptureSupported)
                {
                    await Shell.Current.DisplayAlert("แจ้งเตือน", "อุปกรณ์นี้ไม่รองรับการถ่ายภาพ", "ตกลง");
                    return;
                }

                var file = await MediaPicker.Default.CapturePhotoAsync();
                if (file is null)
                    return;

                var savedPath = await _imageStorageService.SaveImageAsync(file);
                ImageSource = savedPath;
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("ถ่ายรูปไม่สำเร็จ", ex.Message, "ตกลง");
            }
        }

        [RelayCommand]
        private void ClearImage()
        {
            ImageSource = string.Empty;
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                await Shell.Current.DisplayAlert("แจ้งเตือน", "กรุณากรอกชื่อเมนู", "ตกลง");
                return;
            }

            if (CategoryId <= 0)
            {
                await Shell.Current.DisplayAlert("แจ้งเตือน", "ไม่พบหมวดหมู่", "ตกลง");
                return;
            }

            if (Id == 0)
            {
                var nextSort = await _databaseService.GetNextMenuSortOrderAsync(CategoryId);

                await _databaseService.AddMenuItemAsync(new MenuItemEntity
                {
                    CategoryId = CategoryId,
                    Name = Name.Trim(),
                    ImageSource = ImageSource?.Trim() ?? string.Empty,
                    Price = Price,
                    SortOrder = nextSort,
                    IsActive = true
                });
            }
            else
            {
                var entity = await _databaseService.GetMenuItemByIdAsync(Id);
                if (entity is null)
                    return;

                entity.Name = Name.Trim();
                entity.ImageSource = ImageSource?.Trim() ?? string.Empty;
                entity.Price = Price;

                await _databaseService.UpdateMenuItemAsync(entity);

                if (!string.IsNullOrWhiteSpace(_oldImageSource) &&
                    _oldImageSource != entity.ImageSource)
                {
                    _imageStorageService.DeleteImageIfExists(_oldImageSource);
                }
            }

            await Shell.Current.GoToAsync("..");
        }

        /*
        [RelayCommand]
        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                await Shell.Current.DisplayAlert("แจ้งเตือน", "กรุณากรอกชื่อเมนู", "ตกลง");
                return;
            }

            if (CategoryId <= 0)
            {
                await Shell.Current.DisplayAlert("แจ้งเตือน", "ไม่พบหมวดหมู่", "ตกลง");
                return;
            }

            if (Id == 0)
            {
                var nextSort = await _databaseService.GetNextMenuSortOrderAsync(CategoryId);

                await _databaseService.AddMenuItemAsync(new MenuItemEntity
                {
                    CategoryId = CategoryId,
                    Name = Name.Trim(),
                    ImageSource = ImageSource?.Trim() ?? string.Empty,
                    Price = Price,
                    SortOrder = nextSort,
                    IsActive = true
                });
            }
            else
            {
                await _databaseService.UpdateMenuItemAsync(new MenuItemEntity
                {
                    Id = Id,
                    CategoryId = CategoryId,
                    Name = Name.Trim(),
                    ImageSource = ImageSource?.Trim() ?? string.Empty,
                    Price = Price,
                    SortOrder = 1,
                    IsActive = true
                });
            }

            await Shell.Current.GoToAsync("..");


        }
        */

    }
}
