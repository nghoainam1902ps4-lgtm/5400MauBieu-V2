# Hướng dẫn tích hợp Switch Grid vào các Form khác

## Tổng quan

Switch Grid là một component tùy chỉnh cho DataGridView cho phép hiển thị và tương tác với các switch toggle thay vì checkbox thông thường. Component này sử dụng Sunny.UI UISwitch để tạo giao diện đẹp mắt và dễ sử dụng.

## Các thành phần chính

### 1. DataGridViewSwitchCell
- Cell tùy chỉnh hiển thị switch toggle
- Sử dụng Sunny.UI UISwitch để render
- Hỗ trợ click để toggle giá trị
- Có fallback drawing khi không thể sử dụng UISwitch

### 2. DataGridViewSwitchColumn
- Column tùy chỉnh sử dụng DataGridViewSwitchCell
- Cấu hình mặc định: width=60, header="Hiển thị"
- Hỗ trợ sorting và resizing

### 3. DataGridViewSwitchHelper
- Helper class cung cấp các phương thức tiện ích
- Tự động xử lý việc lưu dữ liệu khi switch thay đổi
- Hỗ trợ reload data và refresh menu

## Cách tích hợp vào Form mới

### Bước 1: Thêm using statements

```csharp
using CBase.Controls;
using CBase.Forms;
using CBase.Interfaces;
using Shared.Enums;
using Shared.Helpers;
```

### Bước 2: Khai báo biến

```csharp
private CBase.Controls.DataGridViewSwitchColumn _col_Show;
private Grid5491 _grid;
private bool _suppressSwitchSave = false; // Ngăn recursion khi load data
```

### Bước 3: Khởi tạo trong InitializeComponent

```csharp
private void InitializeComponent()
{
    // ... existing code ...
    
    this._col_Show = new CBase.Controls.DataGridViewSwitchColumn();
    
    // Thêm column vào grid
    this._grid.Columns.AddRange(this._col_Title, this._col_Show, this._col_Position);
    
    // Cấu hình column
    this._col_Show.HeaderText = "Hiển thị";
    this._col_Show.Name = "_col_Show";
    this._col_Show.ReadOnly = true;
    this._col_Show.Resizable = System.Windows.Forms.DataGridViewTriState.True;
    this._col_Show.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
    this._col_Show.Width = 60;
    
    // Đăng ký event handler
    this._grid.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this._grid_CellValueChanged_SaveShow);
}
```

### Bước 4: Load data với switch values

```csharp
private void LoadData()
{
    _suppressSwitchSave = true;
    try
    {
        _grid.ClearRows();
        foreach (var item in GetDataFromService())
        {
            DataGridViewRow row = _grid.AddRow(item);
            row.Tag = item;
            
            // Set các giá trị cho các column
            row.Cells[_col_Title.Index].Value = item.Title;
            row.Cells[_col_Show.Index].Value = item.Show; // Boolean value cho switch
            row.Cells[_col_Position.Index].Value = item.Position;
        }
    }
    finally
    {
        _suppressSwitchSave = false;
    }
}
```

### Bước 5: Xử lý sự kiện khi switch thay đổi

```csharp
private void _grid_CellValueChanged_SaveShow(object sender, DataGridViewCellEventArgs e)
{
    if (_suppressSwitchSave) return;
    if (e.RowIndex < 0 || e.ColumnIndex != _col_Show.Index) return;
    
    try
    {
        var row = _grid.Rows[e.RowIndex];
        var model = row?.Tag as YourModelType;
        if (model == null) return;

        bool newValue = false;
        var cellVal = row.Cells[_col_Show.Index].Value;
        if (cellVal != null && cellVal != DBNull.Value) 
            bool.TryParse(cellVal.ToString(), out newValue);

        // Gọi service để cập nhật
        var editModel = new YourEditModel
        {
            Id = model.Id,
            Title = model.Title,
            IsShow = newValue,
            // ... other properties
        };

        var response = YourService.UpdateItem(GetUser(), editModel);
        if (response.Status == Status.Success)
        {
            LoadData(); // Reload data
            GetMain()?.ReloadMenu(); // Refresh menu nếu cần
        }
    }
    catch (Exception ex)
    {
        // Handle error
        System.Diagnostics.Debug.WriteLine("Switch save error: " + ex.Message);
    }
}
```

### Bước 6: Sử dụng Helper method (Khuyến nghị)

Thay vì tự xử lý, bạn có thể sử dụng helper method có sẵn:

```csharp
private void f_your_form_Load(object sender, EventArgs e)
{
    // Sử dụng helper để tạo switch column với auto-save
    _col_Show = DataGridViewSwitchHelper.AddSwitchColumn<YourModelType>(
        _grid, 
        2, // column index
        "Hiển thị", // header text
        60, // width
        (model, newValue) => {
            // Save action
            var editModel = new YourEditModel
            {
                Id = model.Id,
                IsShow = newValue,
                // ... other properties
            };
            var response = YourService.UpdateItem(GetUser(), editModel);
            return response.Status == Status.Success;
        },
        LoadData, // reload action
        () => GetMain()?.ReloadMenu() // refresh menu action
    );
    
    LoadData();
}
```

## Ví dụ hoàn chỉnh

### Form đơn giản với Switch Grid

```csharp
public partial class f_example_list : BaseForm
{
    private IYourService _yourService;
    private Grid5491 _grid;
    private DataGridViewTextBoxColumn _col_Title;
    private CBase.Controls.DataGridViewSwitchColumn _col_Show;
    private bool _suppressSwitchSave = false;

    public f_example_list(IYourService yourService)
    {
        InitializeComponent();
        _yourService = yourService;
    }

    private void f_example_list_Load(object sender, EventArgs e)
    {
        LoadData();
    }

    private void LoadData()
    {
        _suppressSwitchSave = true;
        try
        {
            _grid.ClearRows();
            foreach (var item in _yourService.GetItems(GetUser()))
            {
                DataGridViewRow row = _grid.AddRow(item);
                row.Tag = item;
                row.Cells[_col_Title.Index].Value = item.Title;
                row.Cells[_col_Show.Index].Value = item.IsShow;
            }
        }
        finally
        {
            _suppressSwitchSave = false;
        }
    }

    private void _grid_CellValueChanged_SaveShow(object sender, DataGridViewCellEventArgs e)
    {
        if (_suppressSwitchSave) return;
        if (e.RowIndex < 0 || e.ColumnIndex != _col_Show.Index) return;
        
        try
        {
            var row = _grid.Rows[e.RowIndex];
            var model = row?.Tag as YourModel;
            if (model == null) return;

            bool newValue = Convert.ToBoolean(row.Cells[_col_Show.Index].Value);
            
            var editModel = new YourEditModel
            {
                Id = model.Id,
                Title = model.Title,
                IsShow = newValue
            };

            var response = _yourService.UpdateItem(GetUser(), editModel);
            if (response.Status == Status.Success)
            {
                LoadData();
            }
        }
        catch { }
    }
}
```

## Lưu ý quan trọng

### 1. Model requirements
- Model phải có property boolean để lưu trạng thái switch (ví dụ: `Show`, `IsShow`, `Visible`, `Active`)
- Model phải được gán vào `row.Tag` để có thể truy xuất khi switch thay đổi

### 2. Service requirements
- Service phải có method Update với signature phù hợp
- Response phải có property `Status` để kiểm tra kết quả

### 3. Performance
- Sử dụng `_suppressSwitchSave` để tránh recursion khi load data
- Chỉ reload data khi thực sự cần thiết

### 4. Error handling
- Luôn wrap code trong try-catch để tránh crash
- Log lỗi để debug

## Troubleshooting

### Switch không hiển thị
- Kiểm tra Sunny.UI đã được reference
- Đảm bảo column được thêm vào grid đúng cách

### Switch không lưu được
- Kiểm tra event handler đã được đăng ký
- Kiểm tra service method có đúng signature không
- Kiểm tra model có được gán vào Tag không

### Performance issues
- Sử dụng `_suppressSwitchSave` flag
- Tránh reload data không cần thiết
- Sử dụng helper methods có sẵn

## Kết luận

Switch Grid là một component mạnh mẽ và dễ sử dụng. Với hướng dẫn này, bạn có thể dễ dàng tích hợp vào bất kỳ form nào cần chức năng toggle switch. Component này cung cấp giao diện đẹp mắt và trải nghiệm người dùng tốt hơn so với checkbox thông thường. 