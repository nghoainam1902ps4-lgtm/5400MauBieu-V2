# Thiết kế tính năng: Phương án / Dự án tính toán trong app

> Trạng thái: bản thiết kế để thảo luận (03/12/2026). Chưa có mã.
> Mã nguồn tham chiếu nằm ở solution `D:\Project C\5491MauBieu` (BUS, Daos, GiaoDien, Models, MSeL, Control).

---

## 1. Bối cảnh và mục tiêu

**Hiện trạng**
- Cán bộ tính hiệu quả phương án trong Excel (`Trung hạn đã sửa.xlsx`: 24 sheet, mỗi sheet là một phương án: cà phê, bò, heo, cửa hàng phở, nhà kính…).
- Sau đó copy tay hai thứ sang app/Word:
  - các bảng (vùng "ĐOẠN NÀY COPY VÀO WORD (dòng nào trống thì hide đi)");
  - 18 chỉ tiêu (vùng "Nhập số liệu vào APC").
- Nút "Dự án" hiện có trong form Tạo hồ sơ (`IsShowProjectButton`) chỉ mở trình chọn file trong thư mục "Dự án", tức là đang lưu file Excel như một file mẫu bình thường.

**Mục tiêu**
1. Tính toán phương án ngay trong app: nhập tham số và danh mục, tự tính các bảng theo năm và các chỉ tiêu.
2. Người dùng tự thêm, bớt, sửa **mẫu phương án** (bảng, cột, dòng, tham số, công thức, chỉ tiêu), không bó cứng trong mã.
3. Kết quả điền vào Word bằng placeholder dạng `[...]`, gồm cả **bảng nhiều dòng**, và tự bỏ dòng trống.
4. Đồng bộ (Tạo / Nhận bản cập nhật) mang theo các mẫu phương án.

---

## 2. Phân tích file Excel hiện tại

Cả 24 sheet dùng **cùng một khung** (cột A–O, 190–440 dòng, 630–1.800 công thức). Chỉ khác ở số dòng danh mục và vài tham số.

| Vùng | Nội dung | Bản chất |
|---|---|---|
| **A. Bảng thông số** (dòng 1–23) | Danh mục đầu tư (tên, ĐVT, đơn giá, số lượng); danh mục chi phí (số lượng thường là công thức theo tham số, ví dụ `=DT*625`); tham số ở cột G–N (diện tích, số con, tỷ lệ thu hoạch/đẻ, sản lượng, tiền vay, lãi suất, thời gian vay, lạm phát, số năm khấu hao từng nhóm, lịch trả nợ năm 1–5) | **Đầu vào** |
| **B. Bảng copy vào Word** | 1. Đối tượng đầu tư · 2. Khấu hao theo năm · 2. Chi phí SXKD bình quân (I trực tiếp, II gián tiếp) · 3. Doanh thu bình quân · 4. Doanh thu theo năm (có lạm phát) · 5. Chi phí theo năm · 6. Nguồn trả nợ · bảng tổng hợp A/B/C | **Bảng tính ra**, phần lớn chép lại vùng A rồi nhân lạm phát theo năm |
| **C. Nhập số liệu vào APC** | 18 chỉ tiêu: Tổng nhu cầu vốn TH, Vốn đối ứng TH, Tỷ lệ vốn đối ứng TH, Tỷ lệ cam kết trả nợ TH, Khấu hao năm 1, Lợi nhuận năm 1, Nguồn trả nợ hàng năm, Thời gian hoàn vốn T, Tổng DT/CP/LN dự kiến TH, Tỷ suất LN TH… | **Kết quả đơn trị**, chính là các `[...]` trong Word |

**Hàm Excel được dùng** (rất ít): `ROUND`, `SUM`, `IF`, `AND`, `TEXT`, `RIGHT` (chỉ để lấy số năm từ chữ "Năm 1") và `AGGREGATE` (chỉ để đánh STT bỏ qua dòng ẩn). Phép tính đặc trưng:
- `ROUND(X*(1+LạmPhát)^(Năm-1)/1000;0)*1000`
- lãi vay theo dư nợ giảm dần: `(TiềnVay − trả nợ các năm trước) × LãiSuất`
- tổng theo số năm vay: `IF(ThờiGianVay>=5; N1+…+N5; …)`

**Lỗi do copy tay** (đây là lý do nên dùng mô hình có cấu trúc thay vì ô tự do):
- Sheet `CNBoSS`, ô F36 là `=D37*D36` thay vì đơn giá × số lượng. Dòng "Bò giống" (1.215.000.000) vì thế ra 0, Tổng đầu tư chỉ còn 290 triệu và "Vốn đối ứng TH" bị âm (−710 triệu). *Nên kiểm tra lại với người lập.*
- 2 sheet có `#REF!` (`xây dựng cửa hàng kinh ca phe` ô H81, `xây dựng cửa hàng kinh VLXD`).
- Khoảng 450 công thức trỏ sang **workbook ngoài** (`[1]Phân bón`, `[1]Dịch vụ ăn uống`, `[2]KD văn phòng phẩm`…). Đây là danh mục hàng hoá và đơn giá; sang máy khác sẽ mất liên kết.
- Vùng tổng không đồng nhất (ví dụ `G98=SUM(G93:G95)` trong khi các cột khác là `93:97`). Nhãn "Tỷ lệ thu hoạch cà phê" xuất hiện cả trong phương án cửa hàng.
- "Dòng nào trống thì hide đi" đang làm bằng tay (sheet CNBoSS có 31 dòng bị ẩn).

---

## 3. Lựa chọn kiến trúc

| | **A. Mô hình có cấu trúc** (khuyến nghị) | B. Bảng tính ô tự do (kiểu Excel nhúng) |
|---|---|---|
| Cách định nghĩa | Phương án gồm Tham số, Bảng danh mục, Bảng theo năm và Chỉ tiêu. Công thức tham chiếu **theo tên** (`[Tiền vay]`, `SUM([DauTu.ThanhTien])`) | Lưới ô A1…, công thức `=E3*C3`, đặt tên vùng |
| Thêm/bớt dòng | Tự nhân bản, công thức theo cột áp cho mọi dòng | Phải kéo công thức tay, dễ sai như F36 ở trên |
| Ra Word | Khớp sẵn cơ chế `[Mã.STT]` nhân bản dòng đang có; dòng rỗng tự bỏ | Phải đánh dấu vùng, ánh xạ ô sang khoá, tự ẩn dòng |
| Năm vay 3/4/5 | Cột năm sinh theo `[Thời gian vay]` | Cột cố định |
| Đồng bộ, so sánh phiên bản | JSON nhỏ, dễ đọc | Cả workbook, khó trộn |
| Mức quen thuộc với cán bộ | Cần làm quen với "cột có công thức" | Rất quen |
| Công sức | Vừa: tự viết bộ tính và giao diện lưới | Lớn: cần thư viện spreadsheet cho .NET 4.0 (ví dụ ReoGrid; chưa kiểm chứng `AGGREGATE`, `TEXT`), vẫn phải tự làm phần ánh xạ ra Word |

**Khuyến nghị chọn A.** Giao diện vẫn trình bày dạng lưới như Excel. Kèm công cụ **nhập số liệu từ Excel cũ** (giai đoạn 2) để không phải gõ lại 24 phương án.

---

## 4. Mô hình khái niệm

```
Mẫu phương án (PA Template)          ← người dùng thiết kế, được đồng bộ
 ├─ Thông tin: Mã, Tên, Nhóm (Trồng trọt / Chăn nuôi / Kinh doanh / Nhà kính…), Số năm tối đa (5)
 ├─ Tham số[]       : Mã, Tên, Kiểu, Đơn vị, Giá trị mặc định hoặc Công thức, Nhóm hiển thị, Xuất Word?
 ├─ Bảng[]
 │   ├─ Loại: DanhMuc (dòng do người dùng nhập/thêm) | TheoNam (cột Năm 1..N) | CoDinh (dòng cố định)
 │   ├─ Cột[]       : Mã, Tên, Kiểu/Định dạng, Nhập tay? hoặc Công thức cột, Có dòng tổng?
 │   ├─ Dòng mẫu[]  : các dòng có sẵn (ví dụ Phân NPK, Phân SA…) kèm giá trị/công thức mặc định từng ô
 │   ├─ Nguồn dòng  : (bảng TheoNam) "mỗi dòng của bảng X sinh 1 dòng"
 │   └─ Quy tắc ẩn dòng: ví dụ ẩn khi [ThanhTien] = 0
 └─ Chỉ tiêu[]      : Tên khoá Word, Công thức, Định dạng, Tạo khoá "bằng chữ"?, Gán vào Tên dữ liệu hồ sơ

Phương án của hồ sơ (PA Instance)    ← dữ liệu khách hàng, KHÔNG đồng bộ
 ├─ Hồ sơ (ClientId), Mẫu (TemplateId)
 ├─ Bản chụp định nghĩa mẫu tại thời điểm lập (để số cũ không đổi khi mẫu bị sửa)
 └─ Giá trị: tham số + các dòng người dùng nhập; kết quả tính được cache để in nhanh
```

**Áp file Excel vào mô hình (sheet CNBoSS):**

| Excel | Mô hình |
|---|---|
| G3:N10, G15:H19 | Tham số: `DienTich`, `TyLeThuHoach`, `SanLuongHa`, `SoBo`, `TyLeDe`, `TienVay`, `LaiSuat`, `ThoiGianVay`, `LamPhat`, `KH_MayMoc`, `KH_ChuongTrai`… Lịch trả nợ là một bảng `TraNo` loại TheoNam (1 dòng) |
| B2:F10 | Bảng `DauTu` (DanhMuc): `TenKM`, `DVT`, `SoLuong`, `DonGia`, `ThanhTien = [SoLuong]*[DonGia]`, `NhomKH` (chọn: Máy móc / Nhà kho / Chuồng trại / Giống…) |
| B11:F23 | Bảng `CPTT` (DanhMuc), cột `SoLuong` cho phép công thức từng ô (ví dụ `=[DienTich]*625`) |
| (dòng 70–75) | Bảng `CPGT` (CoDinh): Lãi vay, khấu hao từng nhóm |
| B80:F88 | Bảng `DoanhThu` (DanhMuc) |
| B40:G46 | Bảng `KhauHao` (TheoNam), dòng theo `NhomKH`: `= SUMIF([DauTu.NhomKH];"MayMoc";[DauTu.ThanhTien]) / [KH_MayMoc]` (thứ tự đối số như Excel) |
| B92:G98 | Bảng `DoanhThuNam` (TheoNam, nguồn dòng `DoanhThu`): `= ROUND([Nguon.ThanhTien]*(1+[LamPhat])^(NAM-1); -3)` |
| B101:G122 | Bảng `ChiPhiNam` (TheoNam, nguồn `CPTT` và `CPGT`). Lãi vay: `= ([TienVay] - TONGTRUOC([TraNo.SoTien])) * [LaiSuat]` |
| A126:G132 | Bảng `NguonTraNo` (CoDinh, TheoNam): Tổng DT, Tổng CP, LN, Nguồn trả nợ = LN + KH, Số trả nợ, Còn lại |
| C167:E184 | Chỉ tiêu: `[Tổng nhu cầu vốn TH] = SUM([DauTu.ThanhTien])`, `[Tổng doanh thu dự kiến TH] = TONGNAM([DoanhThuNam.Tong]; [ThoiGianVay])`… |

---

## 5. Ngôn ngữ công thức

`FormulaHelper` hiện có là bộ viết lại chuỗi bằng regex. Nó không có `SUM`, `ROUND`, `^`, không có dải ô, nuốt lỗi vòng lặp và tính trên chuỗi đã định dạng vi-VN. **Không mở rộng nó.** Viết một bộ tính riêng, nhỏ, độc lập giao diện (`Models/Models.Helpers/PhuongAn/`):
- Tokenizer, Parser, AST, Evaluator trên `decimal`.
- Đồ thị phụ thuộc, tính theo thứ tự topo; **báo lỗi vòng lặp kèm đường đi** (A → B → A).
- Lỗi theo ô: `#LỖI`, `#CHIA0`, `#THAMCHIEU`, hiển thị đỏ kèm tooltip.
- `ROUND` làm tròn **xa số 0** giống Excel (`MidpointRounding.AwayFromZero`; mặc định của .NET là làm tròn ngân hàng, sẽ lệch số so với Excel).

**Cú pháp đề xuất** (giữ dấu `;` phân cách tham số như app hiện tại):

| Dạng | Ý nghĩa |
|---|---|
| `[TienVay]` | Tham số hoặc chỉ tiêu |
| `[SoLuong]` | Cột cùng dòng (trong công thức cột) |
| `[Nguon.ThanhTien]` | Cột của dòng nguồn (bảng TheoNam sinh từ bảng danh mục) |
| `[DauTu.ThanhTien]` | Cả cột, dùng trong hàm gộp |
| `[NguonTraNo.LoiNhuan.N1]` | Ô cụ thể: Bảng.MãDòng.Cột/Năm |
| `NAM` | Chỉ số năm của cột đang tính (1..N) |
| `+ - * / ^ %`, `& ` (nối chuỗi), `= <> > < >= <=` | Toán tử |
| `SUM`, `SUMIF`, `ROUND`, `ROUNDUP`, `ROUNDDOWN`, `IF`, `AND`, `OR`, `NOT`, `MIN`, `MAX`, `ABS` | Tên hàm theo Excel cho cán bộ quen tay |
| `TONGNAM(x; n)` | Tổng năm 1..n (thay cho chuỗi `IF(H7>=5;…)`) |
| `TONGTRUOC(x)` | Tổng các năm trước năm đang tính (dư nợ giảm dần) |
| `NAMTRUOC(x)` | Giá trị năm trước |
| `TEXT(x; "0,0%")`, `DOCSO(x)` | Định dạng; đọc số bằng chữ (dùng lại `NumberHelper.ReadNumber`) |

STT tự đánh trên các dòng hiển thị (thay cho `AGGREGATE`).

---

## 6. Quy ước placeholder trong Word

Tận dụng nguyên cơ chế `DocxHelper.Generate` đang có (nhân bản dòng `[Mã.STT]`). Khoá phương án đi cùng luồng với khoá hồ sơ.

| Placeholder | Kết quả |
|---|---|
| `[Tổng nhu cầu vốn TH]` | Chỉ tiêu. **Tên tự đặt**; giữ đúng tên đang dùng trong file Word hiện có để mẫu cũ chạy được ngay |
| `[Tổng nhu cầu vốn TH bằng chữ]` | Nếu chỉ tiêu bật "Tạo khoá bằng chữ" (giống `[Tổng X bằng chữ]` của danh sách) |
| `[PA.LaiSuat]` | Tham số có bật "Xuất Word" (tiền tố `PA.` để không trùng tên dữ liệu hồ sơ) |
| `[PA.TenPhuongAn]`, `[PA.ThoiGianVay]` | Thông tin chung |
| `[DauTu.STT]` đặt ở **ô đầu** của dòng mẫu trong bảng Word, cùng `[DauTu.TenKM]`, `[DauTu.DVT]`, `[DauTu.SoLuong]`, `[DauTu.DonGia]`, `[DauTu.ThanhTien]` | Dòng được nhân theo số dòng **không bị ẩn** của bảng: tự bỏ dòng trống |
| `[KhauHao.N1]` … `[KhauHao.N5]` | Cột năm của bảng TheoNam (trong dòng mẫu) |
| `[DauTu.Tong.ThanhTien]`, `[KhauHao.Tong.N1]` | Dòng tổng |
| `[NguonTraNo.LoiNhuan.N3]` | Một ô bất kỳ, dùng ngoài bảng |
| Năm vượt quá `[Thời gian vay]` | Trả về chuỗi rỗng (hoặc "-", cấu hình theo mẫu) |

**Quy tắc đặt mã**
- Mã bảng, mã cột, mã dòng, mã tham số: chữ không dấu, không khoảng trắng, không dấu chấm, bắt đầu bằng chữ.
- **Mã bảng không được trùng mã Danh sách** (`Template_AssetCategories.Code`), vì cả hai cùng cú pháp `[Mã.…]`. Màn hình thiết kế kiểm tra việc này.
- Tên chỉ tiêu theo quy ước "Tên dữ liệu" hiện tại. Có thể **gán vào một Tên dữ liệu** của loại hồ sơ: khi lưu phương án, giá trị được đẩy vào lưới hồ sơ (lưu luôn vào `Client_AttributeValues`, dùng được cho tìm kiếm và công thức `hs(...)`).

**Định dạng số** theo cột/chỉ tiêu:
- Tiền: `1.215.000.000`
- Số lượng: tối đa 2 số lẻ
- Tỷ lệ: `9,5%`
- Ngày, Văn bản

Dùng lại `ConvertHelper.GroupDecimal` (vi-VN).

**Màn hình "Danh sách khoá"** trong trình thiết kế liệt kê toàn bộ khoá `[...]` của mẫu để copy sang Word. Màn hình **Kiểm tra file mẫu biểu** hiện có (`gd_Template_FileMauBieu_check_invalid`) được mở rộng để nhận các khoá này là hợp lệ.

---

## 7. Lưu trữ (SQLite `Data\DuLieu.db`)

Định nghĩa mẫu là một cây (bảng → cột → dòng → ô). Lưu **JSON trong một cột** thay vì 6–7 bảng chuẩn hoá. Lý do: mỗi mẫu là một dòng nên dễ đồng bộ, dễ chụp phiên bản, và app đã có tiền lệ (`App_Settings`, `Export_Templates` lưu JSON qua `JsonHelper`).

```sql
CREATE TABLE PA_Templates (            -- mẫu phương án (được đồng bộ)
  Id uniqueidentifier PRIMARY KEY, SiteId int,
  Code TEXT(100), Title TEXT(500), GroupName TEXT(200), Description TEXT(4000),
  Definition TEXT,                     -- JSON định nghĩa
  SchemaVersion int, Revision int,     -- phiên bản cấu trúc JSON / số lần sửa
  Origin int,                          -- 0 = tạo tại máy, 1 = nhận từ đồng bộ
  IsShow bit, Position int,
  CreatedTime datetime, UpdatedTime datetime, CreatedBy uniqueidentifier);

CREATE TABLE PA_TemplateFolders (      -- mẫu PA nào dùng cho loại hồ sơ nào (được đồng bộ)
  Id uniqueidentifier PRIMARY KEY, TemplateId uniqueidentifier, FolderId uniqueidentifier, Position int);

CREATE TABLE PA_Catalogs (             -- danh mục hàng hoá/đơn giá, thay workbook ngoài [1]… (GĐ2, được đồng bộ)
  Id uniqueidentifier PRIMARY KEY, SiteId int, Title TEXT(500), Items TEXT /*JSON*/, ...);

CREATE TABLE Client_PhuongAn (         -- phương án của hồ sơ (KHÔNG đồng bộ)
  Id uniqueidentifier PRIMARY KEY, ClientId uniqueidentifier, TemplateId uniqueidentifier,
  Title TEXT(500), DefinitionSnapshot TEXT, TemplateRevision int,
  Data TEXT,                           -- JSON giá trị nhập
  Result TEXT,                         -- JSON kết quả đã tính (cache)
  IsActive bit,                        -- phương án được dùng khi in Word
  CreatedTime datetime, UpdatedTime datetime, CreatedBy uniqueidentifier);
```

- Migration: thêm `if (!HasTable(...)) CREATE TABLE` vào `UpdateRepository.UpdateColumnsAndTables`, cộng index theo `ClientId` và `TemplateId`.
- Sau mỗi lần ghi mẫu, `Revision` tăng 1. Instance giữ `DefinitionSnapshot` và `TemplateRevision`. Khi mẫu có bản mới, app hiện thông báo "Mẫu đã cập nhật – áp dụng?" để người dùng chủ động tính lại.
- Kiến trúc theo chuỗi sẵn có:
  - `IPhuongAnRepository` (Daos) → `IPhuongAnService` (MSeL) → `PhuongAnBusiness` (BUS);
  - bind inline trong `GD_Homes_Main` như các module khác.

---

## 8. Đồng bộ (Tạo / Nhận bản cập nhật)

**Cơ chế hiện tại:**
- Gửi: chép `DuLieu.db` sang thư mục chia sẻ (`<Link>\Update\Update.db`), chỉ giữ các bảng trong whitelist, kèm toàn bộ `MauHoSo\`.
- Nhận: ở lần khởi động sau, `InternalUpdate` **xoá sạch bảng rồi chèn lại** theo từng nhóm bật/tắt (7 công tắc).
- Dữ liệu khách hàng không được đồng bộ.

**Bổ sung**
1. **Nhóm mới "Phương án, dự án"**:
   - cờ `PhuongAn` / `PhuongAnCanEdit` trong `CreateUpdateModel`, `CustomUpdateModel`, `UpdateCreateViewModel`;
   - công tắc trong `GD_CapNhat_Create` và `GD_CapNhat_Check`;
   - nhãn `UpdateRes.UpdatePhuongAn`;
   - nhánh trong `CreateUpdatePackage` và `InternalUpdate`, cùng phần `*CanEdit`/mask trong `GetInternalUpdateInfo`.
2. **Whitelist**: thêm `PA_Templates`, `PA_TemplateFolders`, `PA_Catalogs` vào `GetUpdateDbAllowedTables` **và** `UpdatableTables`. `Client_PhuongAn` **không** đưa vào.
3. **Trộn thay vì xoá sạch.** Viết `UpdateDataForPhuongAn` (theo mẫu của `UpdateDataForPersonal`):
   - dòng đến: upsert theo `Id`, gán `Origin = 1`;
   - dòng `Origin = 1` có ở máy nhận nhưng không còn trong gói: xoá (máy gửi đã xoá);
   - dòng `Origin = 0` (máy nhận tự tạo): **giữ nguyên**. Nếu dùng cơ chế xoá sạch mặc định, mẫu do máy nhận tự tạo sẽ mất sau mỗi lần nhận.
   - Mẫu nhận từ đồng bộ hiển thị **chỉ đọc** ở máy nhận. Người dùng muốn sửa thì bấm "Sao chép thành mẫu riêng". Cách này tránh xung đột hai chiều.
   - `PA_TemplateFolders`: bỏ qua dòng có `FolderId` không tồn tại (khi người nhận không bật nhóm "Hồ sơ mẫu biểu").
4. **Giữ nguyên Guid khi đồng bộ.** Instance trỏ `TemplateId` nên vẫn khớp sau khi nhận.
5. (GĐ2) Thêm phương án vào gói **xuất/nhập Loại hồ sơ dạng .zip** (`TemplateProfileExportModel`, `ImportFolder`). Lưu ý luồng này luôn tạo Guid mới, nên cần ánh xạ lại `TemplateId`.

**Phải sửa trước khi thêm công tắc mới** (đã đọc lại mã, `GD_CapNhat_Check.btnUpdate_Click`):
- **Đã xác nhận.** Nhánh *cùng phiên bản* (dòng 212–222) không ghi `CustomUpdateModel` ra `UpdateCustom.5491`. Công tắc người dùng tắt bị bỏ qua, và `GetInternalUpdateInfo` (`UpdateBusiness.cs:852`) lại áp file cũ của lần nhận trước (nếu có). Công tắc "Phương án" mới sẽ dính cùng lỗi.
- **Có vẻ là lỗi.** Dòng 214–216 kiểm tra `UpdateVersion.5491` tồn tại rồi mới xoá `UpdateInternal.5491`. Nếu file phiên bản không có, marker không bị xoá, nên khởi động lại sẽ không nhận dữ liệu.

---

## 9. Giao diện

### 9.1. Quản lý mẫu phương án
Đặt trong nhóm menu Quản lý mẫu biểu.
- Danh sách nhóm theo `GroupName`.
- Thao tác: Thêm, Sửa, Sao chép, Xoá, Ẩn/hiện, Nhập từ Excel (GĐ2), Xuất/Nhập file mẫu `.pa` (JSON).
- Gán mẫu cho loại hồ sơ, tận dụng ý nghĩa của cờ `IsShowProjectButton`.

### 9.2. Trình thiết kế mẫu
Gồm các tab:
1. **Thông tin chung**: mã, tên, nhóm, số năm tối đa.
2. **Tham số**: lưới gồm Mã | Tên | Kiểu | Đơn vị | Mặc định/Công thức | Nhóm | Xuất Word.
3. **Bảng biểu**:
   - bên trái là danh sách bảng (loại, thứ tự);
   - bên phải là lưới cột (Mã | Tên | Định dạng | Nhập tay/Công thức | Tổng) và lưới dòng mẫu;
   - với bảng TheoNam: chọn nguồn dòng; quy tắc ẩn dòng.
4. **Chỉ tiêu**: Tên khoá | Công thức | Định dạng | Bằng chữ | Gán vào Tên dữ liệu.
5. **Kiểm tra**: nhập số liệu thử, bấm Tính, xem bảng kết quả, lỗi và **danh sách khoá `[...]`** (nút Copy).

Ô công thức có gợi ý tên (autocomplete các `[...]` hợp lệ).

### 9.3. Lập phương án cho hồ sơ
Nút "Dự án/Phương án" trên form Tạo hồ sơ (thay hành vi hiện tại của `buttonOpenProjects_Click`, hoặc thêm nút mới).
- Chọn mẫu. Nếu hồ sơ đã có phương án thì mở lại.
- **Trái:** tham số, dạng lưới hai cột giống `Grid5491`.
- **Giữa:** mỗi bảng một tab, lưới dạng ma trận (`UIDataGridView`, cột = cột của bảng hoặc Năm 1..N). Thêm, xoá, kéo thứ tự dòng; chọn dòng từ danh mục hàng hoá (GĐ2). Ô tính ra có nền xám và chỉ đọc; ô lỗi màu đỏ.
- **Dưới/phải:** chỉ tiêu cập nhật ngay khi sửa. Tính lại theo phụ thuộc nên đủ nhanh, quy mô chỉ vài nghìn ô.
- Nút: Lưu · Lưu và đẩy chỉ tiêu vào hồ sơ · Xuất Excel để kiểm tra (GĐ2, dùng COM Excel đã có, ghi giá trị) · In thử.

---

## 10. Tích hợp xuất Word

Trong `gd_HoSo_TaoHoSo.GenerateFile`:
1. **Chụp dữ liệu trên luồng UI** gồm cả phương án đang dùng. Đồng thời sửa lỗi sẵn có: `GetGenerateProperties()` đang đọc `_grid` từ luồng nền.
2. `PhuongAnDocxBuilder.Build(instance)` trả về:
   - `List<DocxKeyValue>`: chỉ tiêu, tham số `PA.*`, ô lẻ, dòng tổng;
   - `List<FileTableInfo<DocxKeyValue>>`: mỗi bảng một mục, `Names = ["[Ma.STT]"]`, `Rows` = các dòng không bị ẩn, `NeedToKeep = Rows.Count > 0`.
3. Gộp vào `FileGenerateInfo` trước khi gọi `DocxHelper.Generate`. Mã bảng phương án cũng phải được đưa vào `DocxHelper.ExistsTables` (hiện chỉ quét mã danh sách).
4. Ưu tiên khoá: nếu tên chỉ tiêu trùng Tên dữ liệu hồ sơ thì lấy giá trị phương án (đã đồng nhất khi "đẩy vào hồ sơ").
5. (GĐ3) Tuỳ chọn `[BANG:DauTu]`: chèn cả bảng Word tự sinh bằng `ReplaceTextWithObject` của DocxLibrary, cho người không muốn tự kẻ bảng trong mẫu.

---

## 11. Nhập từ Excel cũ (GĐ2)

- `ExcelHelper.Read` (ExcelDataReader) chỉ đọc **giá trị đã tính**, không đọc công thức. Điều này đủ cho việc nhập **số liệu**, vì công thức đã nằm trong mẫu phương án.
- Do 24 sheet cùng khung, trình nhập nhận diện theo tiêu đề: "Danh mục đầu tư", "Danh mục chi phí", các ô tham số ở cột G–H, "Nhập số liệu vào APC"…
- Kết quả: tạo một **phương án cho hồ sơ** từ một sheet, hoặc tạo **dòng mẫu** cho một mẫu phương án.
- Sau khi nhập, hiện bảng đối chiếu: chỉ tiêu app tính ra so với giá trị Excel, lệch thì tô đỏ. Bảng này cũng là cách phát hiện lỗi như F36.

---

## 12. Phân giai đoạn

| GĐ | Phạm vi | Kết quả nghiệm thu |
|---|---|---|
| **0 – POC** | Bộ tính công thức và một mẫu dựng sẵn bằng JSON (CNBoSS), tính ra đủ 18 chỉ tiêu | Số khớp Excel (sau khi sửa F36) đến từng đồng |
| **1 – MVP** | Bảng DB và migration; trình thiết kế mẫu (tham số, bảng, chỉ tiêu); form lập phương án; lưu theo hồ sơ; xuất Word (đơn trị và bảng nhiều dòng, bỏ dòng trống); kiểm tra khoá trong file mẫu; **đồng bộ** nhóm Phương án (trộn, chỉ đọc ở máy nhận) cùng 2 lỗi luồng nhận | Lập phương án bò/heo/cửa hàng trong app, in ra Word đúng bảng; máy B nhận mẫu từ máy A |
| **2** | Nhập từ Excel cũ và bảng đối chiếu; danh mục hàng hoá/đơn giá; xuất Excel kiểm tra; xuất/nhập file `.pa` và gói Loại hồ sơ .zip | Chuyển xong 24 phương án hiện có |
| **3** | Chèn bảng tự sinh `[BANG:…]`; chỉ số NPV/IRR, phân tích độ nhạy (lãi suất, giá bán ±%) | Tuỳ nhu cầu |

---

## 12a. Kết quả POC (03/12/2026)

**Vị trí mã:** repo `D:\Project C\5491MauBieu`, nhánh `feature/phuong-an-poc` (commit 50a6f61).
- `Models/Models.PhuongAn/`:
  - `PaDefinition.cs`: định nghĩa mẫu (JSON);
  - `PaValue.cs`: giá trị và định dạng kiểu Việt Nam;
  - `PaFormula.cs`: bộ phân tích công thức;
  - `PaCalculator.cs`: bộ tính theo phụ thuộc, báo vòng lặp và lỗi;
  - `PaDocxBuilder.cs`: chuyển kết quả sang khoá Word cho `DocxHelper.Generate`.
- `PhuongAn.Poc/`:
  - chương trình kiểm tra (console net40);
  - `Data/CNBoSS.pa.json`: mẫu dựng từ sheet CNBoSS;
  - `Data/CNBoSS.expected.json`: 270 ô và 18 chỉ tiêu trích từ Excel.

**Chạy lại:**
```
dotnet build PhuongAn.Poc/PhuongAn.Poc.csproj
PhuongAn.Poc\bin\Debug\net40\PhuongAn.Poc.exe
```
Chương trình in báo cáo ra màn hình và ghi `poc-report.txt`.

**Kết quả: 46/46 bài đạt.**
- Khớp Excel nguyên trạng: **270/270 ô và 18/18 chỉ tiêu**. Để so từng ô, lỗi F36 được tái hiện bằng cách ghi đè đúng một ô.
- Sau khi sửa lỗi F36:
  - Tổng nhu cầu vốn TH: 290 triệu → 1.505 triệu;
  - Vốn đối ứng: −710 triệu → 505 triệu;
  - Thời gian hoàn vốn: 0,82 → 4,26 năm;
  - Tỷ suất lợi nhuận: 39,82% → 18,35%.
- Tuỳ biến (sửa định nghĩa rồi tính lại, không sửa mã):
  - thêm dòng chi phí;
  - xoá dòng;
  - ghi đè công thức một ô;
  - thêm cột "Số vụ/năm" có giá trị mặc định;
  - đổi công thức lãi vay, thêm tham số;
  - đổi 5 → 7 năm.
  Bảng theo năm tự sinh, tự bỏ dòng theo bảng nguồn.
- Lỗi:
  - vòng lặp báo kèm đường đi;
  - lỗi cú pháp và tham chiếu sai báo đúng ô gốc;
  - ô phụ thuộc nhận lỗi lan truyền, không ra số sai;
  - phần không liên quan vẫn tính.
- Word đầu–cuối qua `DocxHelper.Generate` hiện có:
  - bảng chỉ nhân các dòng có giá trị, STT liên tục, có dòng tổng;
  - số theo kiểu Việt Nam (`1.505.000.000`, `9,5%`), có đọc số bằng chữ;
  - không còn placeholder sót.

**Ghi nhận cho giai đoạn MVP**
- Ô năm trống (ví dụ trả nợ năm 4–5) đang ra chuỗi rỗng trong Word. Cần chọn hiển thị "0", "-" hay để trống (cấu hình theo cột).
- `Thời gian hoàn vốn T` có kiểu `number`, hiện ra 2 số lẻ (4,26). Cần thống nhất số lẻ cho từng chỉ tiêu.
- Hàm `TEXT` mới hỗ trợ các mẫu định dạng thường gặp (`0`, `0,0`, `#.##0`, `%`).
- Chưa làm: giao diện thiết kế mẫu, form lập phương án, lưu DB, đồng bộ, tích hợp vào `gd_HoSo_TaoHoSo` (xem mục 12, giai đoạn 1).

## 12b. Trạng thái MVP (GĐ1, 03/12/2026)

Đã làm trên nhánh `feature/phuong-an-poc` (chưa push):
- **Lưu trữ:** bảng `PA_Templates`, `PA_TemplateFolders`, `Client_PhuongAn`; tự tạo khi đổi phiên bản hoặc lần dùng đầu. Phương án hồ sơ bị xoá cùng khách hàng/hồ sơ/người dùng và được chép khi sao chép hồ sơ.
- **Đồng bộ:** nhóm "Phương án, dự án" khi tạo và nhận bản cập nhật. Máy nhận trộn theo Id; mẫu nhận về chỉ đọc. `Client_PhuongAn` (số liệu khách hàng) không đồng bộ. Đã sửa 2 lỗi luồng nhận.
- **Giao diện:**
  - menu "Thiết lập ứng dụng → Mẫu phương án / dự án": danh sách mẫu, thêm/sửa/sao chép/ẩn/xoá, nhập/xuất file `.pa`;
  - trình thiết kế mẫu: thông tin chung và loại hồ sơ áp dụng, tham số, bảng biểu (cột, dòng mẫu, bảng theo năm), chỉ tiêu, tính thử và danh sách khoá Word, JSON nâng cao;
  - nút "Phương án / Dự án" trong Tạo hồ sơ: lập phương án, thêm/bớt dòng, áp dụng mẫu mới, đẩy chỉ tiêu sang dữ liệu hồ sơ.
- **Word:** khoá phương án được trộn khi xuất (ghi đè khoá hồ sơ trùng tên). Màn kiểm tra file mẫu nhận diện khoá phương án.

Đã chốt theo đề xuất (đổi được sau): soạn mẫu tại máy trung tâm, máy nhận chỉ đọc; mỗi hồ sơ một phương án đang dùng; giữ 18 tên chỉ tiêu; danh mục hàng hoá để GĐ2.

Kiểm thử: POC 108/108 bài đạt. Smoke test chạy các form thật trên DB tạm. **Chưa kiểm thử trên app thật** (cần đóng app đang chạy để build lại).

Còn lại (GĐ2): nhập từ Excel cũ, danh mục hàng hoá/đơn giá, xuất Excel kiểm tra, gói Loại hồ sơ .zip kèm mẫu, cấu hình hiển thị ô năm trống và số lẻ từng chỉ tiêu.

## 12c. Bản thử "kiểu Excel" (03/12/2026)

Làm thử để so với form nhập 3 bước, vì người dùng đã quen Excel. Hai kiểu chạy song song; chưa quyết bỏ kiểu nào.

**Cách hoạt động**

- Mẫu là một file Excel, cất nguyên vẹn (base64) trong `PA_Templates.Definition` dạng `{"kind":"excel","fileName":...,"file":...}`. Không đổi cấu trúc DB, đồng bộ mẫu dùng lại như cũ.
- Mỗi hồ sơ giữ một bản riêng của file đó trong `Client_PhuongAn.DefinitionSnapshot`. Sửa trong bản của hồ sơ không ảnh hưởng mẫu.
- Nút "Phương án / Dự án" ở hồ sơ: nếu hồ sơ có cả mẫu Excel lẫn mẫu trong phần mềm thì hỏi nhập kiểu nào. Kiểu Excel mở `GD_PhuongAn_Excel`: chép file ra thư mục tạm, mở bằng Excel, theo dõi file; Excel bấm Lưu là phần mềm đọc lại và hiện số để kiểm tra. Bấm "Xong" thì cất file vào hồ sơ và đưa chỉ tiêu sang các dòng hồ sơ cùng tên.
- Khi tạo Word, khoá lấy từ file Excel của hồ sơ (đọc bằng ExcelDataReader, không cần Excel lúc in). Phương án lưu sau cùng (Excel hay trong phần mềm) là phương án được in.

**Quy ước trong file Excel** (xem `PhuongAn.Poc/Data/CNBoSS.xlsx`)

| Sheet | Nội dung |
|---|---|
| `KhoaWord` | Dòng 1 là tiêu đề. Cột A = tên khoá (trong Word viết `[Tên khoá]`), cột B = công thức trỏ tới ô kết quả, cột C gõ `x` nếu cần thêm `[Tên khoá bằng chữ]`. |
| `Bang_<Mã>` | Dòng 1 = mã cột, các dòng dưới = dòng của bảng. Trong Word viết `[Mã.STT]`, `[Mã.<mã cột>]` trên một dòng của bảng. Mã cột có `*` ở đầu: dòng nào ô đó trống hoặc bằng 0 thì không in. |

Số vào Word theo đúng định dạng ô trong Excel (số chữ số thập phân, %), dấu kiểu Việt. Mẫu `CNBoSS.xlsx` dùng cùng tên khoá và mã bảng với mẫu trong phần mềm nên một file Word mẫu dùng được cho cả hai kiểu.

**Giới hạn của bản thử**

- Máy nhập liệu phải có Excel (hoặc chương trình mở và tính được file .xlsx). Lúc in Word thì không cần.
- Chưa tự điền thông tin hồ sơ (tên khách, số tiền vay...) vào file Excel.
- Mỗi hồ sơ một phương án Excel; chưa có danh sách nhiều phương án như form 3 bước.
- File chưa được Excel tính (ví dụ tạo bằng công cụ khác) sẽ bị báo "mở Excel và bấm Lưu". Ô công thức báo lỗi (#DIV/0!...) ra trống kèm cảnh báo nêu tên khoá.
- Mẫu đồng bộ sang máy khác mang theo cả file Excel (vài chục KB mỗi mẫu).

**Kiểm tra**: POC mục 20-22 (51 kiểm tra, có đối chiếu 18 chỉ tiêu Excel tính với bộ tính trong phần mềm); thử giao diện với Excel thật (33 kiểm tra: Excel lưu → phần mềm tự lấy số, lưu vào hồ sơ, mở lại, dọn file tạm).

## 13. Câu hỏi cần chốt

1. **Kiến trúc:** đồng ý mô hình có cấu trúc (mục 3-A)?
2. **Ai được tạo/sửa mẫu:** chỉ máy "trung tâm" gửi đồng bộ (máy nhận chỉ đọc, được sao chép thành mẫu riêng), hay mọi máy đều sửa và đẩy lên?
3. **Một hồ sơ có bao nhiêu phương án:** một phương án đang dùng (đề xuất), hay in nhiều phương án vào cùng một file Word?
4. **Tên khoá chỉ tiêu:** giữ đúng 18 tên đang dùng ("Tổng nhu cầu vốn TH"…) để các file Word hiện có chạy ngay?
5. **Danh mục hàng hoá/đơn giá** (các workbook ngoài `[1]…[4]`): có cần đưa vào app ở GĐ1 không?
