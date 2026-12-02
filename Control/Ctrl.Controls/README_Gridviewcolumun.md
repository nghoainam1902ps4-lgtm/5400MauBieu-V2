# Gridviewcolumun Controls

Bộ control tái sử dụng để thêm cột switch vào DataGridView trong WinForms ứng dụng.

## Tính năng

- **DataGridViewSwitchCell**: Cell tùy chỉnh hiển thị UISwitch
- **DataGridViewSwitchColumn**: Column sử dụng DataGridViewSwitchCell
- **DataGridViewSwitchHelper**: Helper class để dễ dàng thêm switch column với các tùy chọn khác nhau

## Cách sử dụng

### 1. Sử dụng đơn giản (không tự động lưu)

```csharp
using Control.Ctrl.Controls;

// Thêm cột switch vào DataGridView
var switchColumn = DataGridViewSwitchHelper.AddSwitchColumn<MyModel>(
    grid: dataGridView1,
    columnIndex: 0,
    headerText: "Hiển thị",
    width: 60
);
```

### 2. Sử dụng với tự động lưu

```csharp
var switchColumn = DataGridViewSwitchHelper.AddSwitchColumn<MyModel>(
    grid: dataGridView1,
    columnIndex: 1,
    headerText: "Kích hoạt",
    width: 70,
    saveAction: (model, newValue) =>
    {
        // Logic lưu dữ liệu
        model.IsActive = newValue;
        return SaveToDatabase(model);
    },
    reloadAction: () => ReloadGridData(),
    refreshMenuAction: () => RefreshMainMenu()
);
```

### 3. Sử dụng với service tự động

```csharp
var switchColumn = DataGridViewSwitchHelper.AddSwitchColumnWithService<MyModel>(
    grid: dataGridView1,
    columnIndex: 2,
    headerText: "Hiển thị",
    width: 60,
    getUserFunc: () => GetCurrentUser(),
    getMainFormFunc: () => GetMainForm(),
    updateService: _myService,
    reloadAction: () => LoadData()
);
```

### 4. Tạo thủ công

```csharp
// Tạo column
var switchColumn = new DataGridViewSwitchColumn
{
    HeaderText = "Trạng thái",
    Width = 80
};

// Thêm vào grid
dataGridView1.Columns.Add(switchColumn);

// Xử lý sự kiện thay đổi giá trị
dataGridView1.CellValueChanged += (sender, e) =>
{
    if (e.RowIndex >= 0 && e.ColumnIndex == switchColumn.Index)
    {
        var row = dataGridView1.Rows[e.RowIndex];
        var model = row?.Tag as MyModel;
        if (model != null)
        {
            bool newValue = Convert.ToBoolean(row.Cells[e.ColumnIndex].Value);
            HandleValueChange(model, newValue);
        }
    }
};
```

## Yêu cầu

- .NET Framework 4.5+
- SunnyUI library
- Windows Forms

## Lưu ý

1. **Model trong row.Tag**: Đảm bảo mỗi row có model được lưu trong `row.Tag` để helper có thể truy cập dữ liệu.

2. **Boolean Property**: Helper sẽ tự động tìm property boolean (IsShow, Show, Visible, Active) để cập nhật giá trị.

3. **Service Method**: Khi sử dụng `AddSwitchColumnWithService`, service phải có method `UpdateModule` với signature tương thích.

4. **Reflection**: Helper sử dụng reflection để truy cập các member protected, đảm bảo tương thích với kiến trúc hiện tại.

## Ví dụ hoàn chỉnh

Xem file `Gridviewcolumun_Example.cs` để có ví dụ chi tiết về các trường hợp sử dụng khác nhau.

## Tích hợp vào dự án hiện tại

Để sử dụng trong form hiện tại:

1. Thêm `using Control.Ctrl.Controls;`
2. Thay thế `DataGridViewCheckBoxColumn` bằng `DataGridViewSwitchColumn`
3. Sử dụng helper để tự động xử lý lưu dữ liệu và refresh UI

## Hỗ trợ

Nếu gặp vấn đề, kiểm tra:
- Namespace và using statements
- Model trong row.Tag
- Service method signatures
- Event handling 