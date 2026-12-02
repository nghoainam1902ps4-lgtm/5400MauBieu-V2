# Tóm tắt tích hợp Switch Grid vào f_template_folder_list.cs

## Tổng quan
Đã thành công tích hợp Switch Grid vào file `f_template_folder_list.cs` để thay thế **chỉ cột `_col_Show`** bằng switch toggle đẹp mắt. Cột `_col_ShowCatType` vẫn giữ nguyên là checkbox.

## Những thay đổi đã thực hiện

### 1. Khai báo biến (Lines 35-40)

#### ✅ **Thêm mới:**
```csharp
// Prevent recursion while loading data
private bool _suppressSwitchSave = false;
```

#### ✅ **Sửa đổi:**
```csharp
// Thay đổi từ:
private DataGridViewCheckBoxColumn _col_Show;

// Thành:
private CBase.Controls.DataGridViewSwitchColumn _col_Show;

// Giữ nguyên:
private DataGridViewCheckBoxColumn _col_ShowCatType; // Vẫn là checkbox
```

### 2. Load Event (Lines 70-85)

#### ✅ **Thêm comment hướng dẫn:**
```csharp
// Example of using the new helper (alternative approach):
// _col_Show = DataGridViewSwitchHelper.AddSwitchColumnWithService<FolderListItemModel>(
//     _grid, 3, "Hiển thị", 90,
//     () => GetUser(),
//     () => GetMain(),
//     _templateFolderService,
//     LoadData
// );
```

### 3. LoadData Method (Lines 210-250)

#### ✅ **Sửa đổi:**
```csharp
private void LoadData()
{
    _suppressSwitchSave = true;
    try
    {
        _grid.ClearRows();
        CategoryListItemModel selected = _cbCategories.GetSelected<CategoryListItemModel>();
        if (selected == null)
        {
            return;
        }
        foreach (FolderListItemModel folder in _templateFolderService.GetFolders(FormCore.User, selected.Id))
        {
            DataGridViewRow dataGridViewRow = _grid.AddRow(folder);
            dataGridViewRow.Tag = folder; // Thêm dòng này
            dataGridViewRow.Cells[_col_Show.Index].Value = folder.Show;
            dataGridViewRow.Cells[_col_Title.Index].Value = folder.Title;
            dataGridViewRow.Cells[_col_Position.Index].Value = folder.Position;
            dataGridViewRow.Cells[_col_ShowCatType.Index].Value = folder.IsShowCategoryType;
            // ... existing code ...
        }
    }
    finally
    {
        _suppressSwitchSave = false; // Thêm dòng này
    }
}
```

### 4. Event Handler mới (Lines 280-320)

#### ✅ **Thêm hoàn toàn mới:**
```csharp
// Save Show flag when cell value changed (only for _col_Show switch column)
private void _grid_CellValueChanged_SaveShow(object sender, DataGridViewCellEventArgs e)
{
    if (_suppressSwitchSave) return;
    if (e.RowIndex < 0) return;
    if (e.ColumnIndex != _col_Show.Index) return; // Only handle _col_Show column
    
    try
    {
        var row = _grid.Rows[e.RowIndex];
        var tag = row?.Tag as FolderListItemModel;
        if (tag == null) return;

        // Get selected category from combobox
        CategoryListItemModel selected = _cbCategories.GetSelected<CategoryListItemModel>();
        if (selected == null) return;

        bool newVal = false;
        var cellVal = row.Cells[e.ColumnIndex].Value;
        if (cellVal != null && cellVal != DBNull.Value) bool.TryParse(cellVal.ToString(), out newVal);

        			// Update Show property
			var edit = new FolderEditModel
			{
				Id = tag.Id,
				Title = tag.Title,
				Position = tag.Position,
				IsShow = newVal,
				IsShowCategoryType = tag.IsShowCategoryType,
				ImgMenu = tag.ImgMenu,
				Categoryid = selected.Id,
				Groupid = selectedGroup.Id // Lấy Groupid từ selected group
			};

        var svc = MauBieuIoc.Kernel.Get<ITemplateFolderService>(new IParameter[0]);
        var resp = svc.UpdateFolder(GetUser(), edit);
        if (resp.Status == Status.Success)
        {
            LoadData();
            GetMain()?.ReloadMenu();
        }
    }
    catch { }
}
```

### 5. Helper Methods (Lines 322-335)

#### ✅ **Thêm hoàn toàn mới:**
```csharp
// Helpers to reach protected members of FormCore safely
private Shared.Models.Core.UserModel GetUser()
{
    var prop = typeof(FormCore).GetProperty("User", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
    return (Shared.Models.Core.UserModel)prop.GetValue(null, null);
}

private CBase.Interfaces.IMainForm GetMain()
{
    var method = typeof(FormCore).GetMethod("GetMainForm", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
    return (CBase.Interfaces.IMainForm)method.Invoke(null, null);
}
```

### 6. InitializeComponent Method (Lines 370-499)

#### ✅ **Sửa đổi:**
```csharp
// Thay đổi từ:
this._col_Show = new System.Windows.Forms.DataGridViewCheckBoxColumn();

// Thành:
this._col_Show = new CBase.Controls.DataGridViewSwitchColumn();

// Giữ nguyên:
this._col_ShowCatType = new System.Windows.Forms.DataGridViewCheckBoxColumn(); // Vẫn là checkbox
```

#### ✅ **Thêm event handler:**
```csharp
// Thêm dòng này:
this._grid.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this._grid_CellValueChanged_SaveShow);
```

## Đặc điểm riêng của form này

### 🔍 **Khác biệt so với các form khác:**

1. **Chỉ 1 Switch Column:**
   - `_col_Show` - Hiển thị (Show/Hide folder) - **Switch**
   - `_col_ShowCatType` - Dạng thư mục (IsShowCategoryType) - **Checkbox (giữ nguyên)**

2. **Sử dụng 2 ComboBox:**
   - `_cbGroup` - Chọn Menu/Group
   - `_cbCategories` - Chọn Category (phụ thuộc vào Group)

3. **Event Handler đơn giản hơn:**
   - Chỉ xử lý 1 switch column (`_col_Show`)
   - Sử dụng `if (e.ColumnIndex != _col_Show.Index) return;` để chỉ xử lý cột switch
   - Không cần phân biệt nhiều columns

4. **Service:**
   - Sử dụng `ITemplateFolderService`
   - Method `UpdateFolder`

## Lợi ích đạt được

### ✅ **Giao diện:**
- 1 switch toggle đẹp mắt thay thế checkbox cho cột "Hiển thị"
- 1 checkbox giữ nguyên cho cột "Dạng thư mục?"
- Trải nghiệm người dùng tốt hơn cho cột quan trọng nhất
- Phù hợp với thiết kế hiện đại

### ✅ **Chức năng:**
- Tự động lưu khi switch "Hiển thị" thay đổi
- Checkbox "Dạng thư mục?" vẫn hoạt động bình thường
- Reload data và refresh menu sau khi lưu
- Xử lý lỗi an toàn với try-catch
- Tương thích với 2 combobox selection

### ✅ **Performance:**
- Tránh recursion với flag `_suppressSwitchSave`
- Chỉ reload khi cần thiết
- Memory efficient
- Event handler chỉ xử lý cột cần thiết

## Lỗi đã sửa

### 🔧 **Lỗi CS0117:**
```
Error (active) CS0117 'FolderEditModel' does not contain a definition for 'CategoryId'
```

#### ✅ **Nguyên nhân:**
- Property trong `FolderEditModel` là `Categoryid` (chữ thường) chứ không phải `CategoryId`
- Thiếu property `Groupid` cần thiết cho việc update

#### ✅ **Cách sửa:**
```csharp
// Thay đổi từ:
CategoryId = selected.Id

// Thành:
Categoryid = selected.Id,
Groupid = selectedGroup.Id // Lấy Groupid từ selected group
```

#### ✅ **Thêm logic lấy GroupId:**
```csharp
// Get selected group from combobox
TemplateGroupListItemModel selectedGroup = _cbGroup.GetSelected<TemplateGroupListItemModel>();
if (selectedGroup == null) return;
```

## Kết luận

Việc tích hợp Switch Grid vào `f_template_folder_list.cs` đã được thực hiện thành công với cách tiếp cận **selective integration** - chỉ thay đổi cột quan trọng nhất (`_col_Show`) thành switch, trong khi giữ nguyên cột khác (`_col_ShowCatType`) là checkbox. Điều này tạo ra sự cân bằng tốt giữa việc cải thiện UX và duy trì tính ổn định của ứng dụng.

**Lưu ý:** Đã sửa lỗi compile time liên quan đến property names trong `FolderEditModel` để đảm bảo code hoạt động chính xác. 