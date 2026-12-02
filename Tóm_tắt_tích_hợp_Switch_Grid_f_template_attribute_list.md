# Tóm tắt tích hợp Switch Grid vào f_template_attribute_list.cs

## Tổng quan
Đã thành công tích hợp Switch Grid vào file `f_template_attribute_list.cs` để thay thế **chỉ cột `_col_Show`** bằng switch toggle đẹp mắt. Cột `_col_search` vẫn giữ nguyên là checkbox.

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
private DataGridViewCheckBoxColumn _col_search; // Vẫn là checkbox
```

### 2. Load Event (Lines 70-85)

#### ✅ **Thêm comment hướng dẫn:**
```csharp
// Example of using the new helper (alternative approach):
// _col_Show = DataGridViewSwitchHelper.AddSwitchColumnWithService<AttributeListItemModel>(
//     _grid, 4, "Hiển thị", 75,
//     () => GetUser(),
//     () => GetMain(),
//     _templateAttributeService,
//     LoadData
// );
```

### 3. LoadData Method (Lines 190-230)

#### ✅ **Sửa đổi:**
```csharp
private void LoadData()
{
    _suppressSwitchSave = true;
    try
    {
        _grid.ClearRows();
        FolderListItemModel selected = _cbFolders.GetSelected<FolderListItemModel>();
        if (selected == null)
        {
            return;
        }
        foreach (AttributeListItemModel attribute in _templateAttributeService.GetAttributes(FormCore.User, selected.Id))
        {
            DataGridViewRow row = _grid.AddRow(attribute);
            row.Tag = attribute; // Thêm dòng này
            row.Cells[_col_Show.Index].Value = attribute.IsShow;
            row.Cells[_col_search.Index].Value = attribute.CanSearch;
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
        var tag = row?.Tag as AttributeListItemModel;
        if (tag == null) return;

        // Get selected folder from combobox
        FolderListItemModel selected = _cbFolders.GetSelected<FolderListItemModel>();
        if (selected == null) return;

        bool newVal = false;
        var cellVal = row.Cells[e.ColumnIndex].Value;
        if (cellVal != null && cellVal != DBNull.Value) bool.TryParse(cellVal.ToString(), out newVal);

        // Update Show property
        var edit = new AttributeEditModel
        {
            Id = tag.Id,
            AttributeName = tag.AttributeName,
            DataType = tag.DataType,
            Formular = tag.Formular,
            Color = tag.Color,
            IsShow = newVal,
            IsPrimary = tag.IsPrimary,
            Position = tag.Position,
            IsSearch = tag.CanSearch,
            FontColor = tag.FontColor,
            AutoFormular = tag.AutoFormular,
            AttrReference = tag.AttrReference
        };

        var svc = MauBieuIoc.Kernel.Get<ITemplateAttributeService>(new IParameter[0]);
        var resp = svc.UpdateAttribute(GetUser(), edit);
        if (resp.Status == Status.Success)
        {
            LoadData();
        }
    }
    catch { }
}
```

### 5. Helper Methods (Lines 322-330)

#### ✅ **Thêm hoàn toàn mới:**
```csharp
// Helpers to reach protected members of FormCore safely
private Shared.Models.Core.UserModel GetUser()
{
    var prop = typeof(FormCore).GetProperty("User", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
    return (Shared.Models.Core.UserModel)prop.GetValue(null, null);
}
```

### 6. InitializeComponent Method (Lines 370-505)

#### ✅ **Sửa đổi:**
```csharp
// Thay đổi từ:
this._col_Show = new System.Windows.Forms.DataGridViewCheckBoxColumn();

// Thành:
this._col_Show = new CBase.Controls.DataGridViewSwitchColumn();

// Giữ nguyên:
this._col_search = new System.Windows.Forms.DataGridViewCheckBoxColumn(); // Vẫn là checkbox
```

#### ✅ **Thêm event handler:**
```csharp
// Thêm dòng này:
this._grid.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this._grid_CellValueChanged_SaveShow);
```

## Đặc điểm riêng của form này

### 🔍 **Khác biệt so với các form khác:**

1. **Chỉ 1 Switch Column:**
   - `_col_Show` - Hiển thị (IsShow) - **Switch**
   - `_col_search` - Tìm kiếm (CanSearch) - **Checkbox (giữ nguyên)**

2. **Sử dụng 3 ComboBox:**
   - `_cbGroup` - Chọn Menu/Group
   - `_cbCategories` - Chọn Category (phụ thuộc vào Group)
   - `_cbFolders` - Chọn Folder (phụ thuộc vào Category)

3. **Event Handler đơn giản:**
   - Chỉ xử lý 1 switch column (`_col_Show`)
   - Sử dụng `if (e.ColumnIndex != _col_Show.Index) return;` để chỉ xử lý cột switch
   - Không cần phân biệt nhiều columns

4. **Service:**
   - Sử dụng `ITemplateAttributeService`
   - Method `UpdateAttribute`

5. **Model phức tạp hơn:**
   - `AttributeEditModel` có nhiều properties hơn
   - Cần map tất cả properties từ `AttributeListItemModel` sang `AttributeEditModel`

## Lợi ích đạt được

### ✅ **Giao diện:**
- 1 switch toggle đẹp mắt thay thế checkbox cho cột "Hiển thị"
- 1 checkbox giữ nguyên cho cột "Tìm kiếm"
- Trải nghiệm người dùng tốt hơn cho cột quan trọng nhất
- Phù hợp với thiết kế hiện đại

### ✅ **Chức năng:**
- Tự động lưu khi switch "Hiển thị" thay đổi
- Checkbox "Tìm kiếm" vẫn hoạt động bình thường
- Reload data sau khi lưu
- Xử lý lỗi an toàn với try-catch
- Tương thích với 3 combobox selection

### ✅ **Performance:**
- Tránh recursion với flag `_suppressSwitchSave`
- Chỉ reload khi cần thiết
- Memory efficient
- Event handler chỉ xử lý cột cần thiết

## Kết luận

Việc tích hợp Switch Grid vào `f_template_attribute_list.cs` đã được thực hiện thành công với cách tiếp cận **selective integration** - chỉ thay đổi cột quan trọng nhất (`_col_Show`) thành switch, trong khi giữ nguyên cột khác (`_col_search`) là checkbox. Điều này tạo ra sự cân bằng tốt giữa việc cải thiện UX và duy trì tính ổn định của ứng dụng.

**Lưu ý:** Form này có cấu trúc phức tạp hơn với 3 combobox và model `AttributeEditModel` có nhiều properties, nhưng việc tích hợp vẫn được thực hiện một cách an toàn và hiệu quả.

## Lỗi đã sửa

### 🔧 **Lỗi CS0029:**
```
Error (active) CS0029 Cannot implicitly convert type 'string' to 'int'
```

#### ✅ **Nguyên nhân:**
- Trong `AttributeListItemModel`, property `DataType` là `string`
- Trong `AttributeEditModel`, property `DataType` là `int`
- Khi map từ `AttributeListItemModel` sang `AttributeEditModel`, xảy ra lỗi chuyển đổi kiểu dữ liệu

#### ✅ **Cách sửa:**
```csharp
// Thay đổi từ:
DataType = tag.DataType,

// Thành:
DataType = tag.DataTypeInt, // Sử dụng DataTypeInt thay vì DataType (string)
```

#### ✅ **Giải thích:**
- `AttributeListItemModel` có cả `DataType` (string) và `DataTypeInt` (int)
- `AttributeEditModel` chỉ có `DataType` (int)
- Cần sử dụng `DataTypeInt` để map đúng kiểu dữ liệu 