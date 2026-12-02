# Checklist tích hợp Switch Grid

## Trước khi bắt đầu

### ✅ Kiểm tra dependencies
- [ ] Sunny.UI đã được reference trong project
- [ ] CBase.Controls đã được reference
- [ ] Shared.Enums và Shared.Helpers đã được reference

### ✅ Kiểm tra using statements
- [ ] `using CBase.Controls;`
- [ ] `using CBase.Forms;`
- [ ] `using Shared.Enums;`
- [ ] `using Shared.Helpers;`

## Khai báo biến

### ✅ Khai báo các biến cần thiết
- [ ] `private CBase.Controls.DataGridViewSwitchColumn _col_Show;`
- [ ] `private Grid5491 _grid;`
- [ ] `private bool _suppressSwitchSave = false;`

## Khởi tạo Switch Column

### ✅ Cách 1: Sử dụng Helper (Khuyến nghị)
- [ ] Gọi `DataGridViewSwitchHelper.AddSwitchColumn<T>()`
- [ ] Truyền đúng parameters: grid, columnIndex, headerText, width
- [ ] Định nghĩa save action function
- [ ] Định nghĩa reload action
- [ ] Định nghĩa refresh menu action (nếu cần)

### ✅ Cách 2: Tự xử lý (Manual)
- [ ] Khởi tạo `new CBase.Controls.DataGridViewSwitchColumn()`
- [ ] Cấu hình properties: HeaderText, Name, Width, SortMode
- [ ] Thêm column vào grid: `_grid.Columns.Insert(index, _col_Show)`
- [ ] Đăng ký event handler: `_grid.CellValueChanged += _grid_CellValueChanged_SaveShow`

## Load Data

### ✅ Cấu hình LoadData method
- [ ] Sử dụng `_suppressSwitchSave = true` ở đầu method
- [ ] Sử dụng try-finally để đảm bảo `_suppressSwitchSave = false`
- [ ] Gán model vào `row.Tag` cho mỗi row
- [ ] Set boolean value cho switch column: `row.Cells[_col_Show.Index].Value = item.Show`

## Event Handler (Cách 2)

### ✅ Cấu hình CellValueChanged event handler
- [ ] Kiểm tra `_suppressSwitchSave` flag
- [ ] Kiểm tra row index và column index hợp lệ
- [ ] Lấy model từ `row.Tag`
- [ ] Parse boolean value từ cell
- [ ] Tạo edit model với giá trị mới
- [ ] Gọi service để cập nhật
- [ ] Reload data nếu thành công
- [ ] Refresh menu nếu cần
- [ ] Xử lý lỗi với try-catch

## Model Requirements

### ✅ Kiểm tra Model
- [ ] Model có property boolean (Show, IsShow, Visible, Active)
- [ ] Model được gán vào `row.Tag` khi load data
- [ ] Edit model có property tương ứng để cập nhật

## Service Requirements

### ✅ Kiểm tra Service
- [ ] Service có method Update với signature phù hợp
- [ ] Response có property `Status` để kiểm tra kết quả
- [ ] Service method trả về `ResponseModel`

## Testing

### ✅ Kiểm tra chức năng
- [ ] Switch hiển thị đúng trạng thái khi load data
- [ ] Click vào switch toggle được giá trị
- [ ] Giá trị được lưu vào database
- [ ] Data được reload sau khi lưu
- [ ] Menu được refresh (nếu cần)
- [ ] Không có lỗi khi thao tác

### ✅ Kiểm tra performance
- [ ] Không có recursion khi load data
- [ ] Chỉ reload data khi cần thiết
- [ ] Không có memory leak

### ✅ Kiểm tra error handling
- [ ] Xử lý lỗi khi service call fail
- [ ] Hiển thị thông báo lỗi phù hợp
- [ ] Log lỗi để debug

## Troubleshooting

### ❌ Switch không hiển thị
- [ ] Kiểm tra Sunny.UI reference
- [ ] Kiểm tra column được thêm vào grid
- [ ] Kiểm tra boolean value được set đúng

### ❌ Switch không lưu được
- [ ] Kiểm tra event handler đã đăng ký
- [ ] Kiểm tra service method signature
- [ ] Kiểm tra model được gán vào Tag
- [ ] Kiểm tra `_suppressSwitchSave` flag

### ❌ Performance issues
- [ ] Sử dụng `_suppressSwitchSave` flag
- [ ] Tránh reload data không cần thiết
- [ ] Sử dụng helper methods

## Best Practices

### ✅ Tuân thủ best practices
- [ ] Sử dụng helper method thay vì tự xử lý khi có thể
- [ ] Luôn wrap code trong try-catch
- [ ] Sử dụng meaningful variable names
- [ ] Comment code phức tạp
- [ ] Follow naming conventions

### ✅ Code organization
- [ ] Tách logic thành các method riêng biệt
- [ ] Sử dụng constants cho magic numbers
- [ ] Validate input parameters
- [ ] Handle edge cases

## Documentation

### ✅ Cập nhật documentation
- [ ] Comment code quan trọng
- [ ] Cập nhật README nếu cần
- [ ] Ghi chú về dependencies
- [ ] Hướng dẫn sử dụng cho team

## Deployment

### ✅ Kiểm tra deployment
- [ ] Build thành công
- [ ] Không có lỗi runtime
- [ ] Test trên môi trường production
- [ ] Backup trước khi deploy

---

## Ghi chú

- **Khuyến nghị**: Sử dụng `DataGridViewSwitchHelper.AddSwitchColumn()` thay vì tự xử lý
- **Quan trọng**: Luôn sử dụng `_suppressSwitchSave` flag để tránh recursion
- **Lưu ý**: Model phải được gán vào `row.Tag` để có thể truy xuất khi switch thay đổi
- **Performance**: Chỉ reload data khi thực sự cần thiết
- **Error handling**: Luôn wrap code trong try-catch và log lỗi 