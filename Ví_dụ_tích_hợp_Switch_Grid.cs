using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CBase.Controls;
using CBase.Forms;
using CBase.Interfaces;
using Ninject;
using Ninject.Parameters;
using Shared.Enums;
using Shared.Helpers;
using Shared.Interfaces.Core;
using Shared.Models.Core;
using Sunny.UI;

namespace Forms.Example
{
    /// <summary>
    /// Ví dụ form sử dụng Switch Grid
    /// Form này minh họa cách tích hợp DataGridViewSwitchColumn vào form mới
    /// </summary>
    public partial class f_example_switch_grid : BaseForm
    {
        private IExampleService _exampleService;
        private Grid5491 _grid;
        private DataGridViewTextBoxColumn _col_Title;
        private DataGridViewTextBoxColumn _col_Description;
        private CBase.Controls.DataGridViewSwitchColumn _col_Active;
        private DataGridViewTextBoxColumn _col_CreatedDate;
        
        // Flag để ngăn recursion khi load data
        private bool _suppressSwitchSave = false;

        public f_example_switch_grid(IExampleService exampleService)
        {
            InitializeComponent();
            _exampleService = exampleService;
        }

        private void f_example_switch_grid_Load(object sender, EventArgs e)
        {
            // Cách 1: Sử dụng helper method (Khuyến nghị)
            InitializeSwitchColumnWithHelper();
            
            // Cách 2: Tự xử lý (Manual)
            // InitializeSwitchColumnManual();
            
            LoadData();
        }

        /// <summary>
        /// Cách 1: Sử dụng helper method - Đơn giản và an toàn
        /// </summary>
        private void InitializeSwitchColumnWithHelper()
        {
            _col_Active = DataGridViewSwitchHelper.AddSwitchColumn<ExampleModel>(
                _grid,
                2, // column index
                "Trạng thái", // header text
                80, // width
                (model, newValue) => {
                    // Save action - trả về true nếu thành công
                    var editModel = new ExampleEditModel
                    {
                        Id = model.Id,
                        Title = model.Title,
                        Description = model.Description,
                        IsActive = newValue,
                        CreatedDate = model.CreatedDate
                    };
                    
                    var response = _exampleService.UpdateItem(GetUser(), editModel);
                    return response.Status == Status.Success;
                },
                LoadData, // reload action
                () => GetMain()?.ReloadMenu() // refresh menu action (optional)
            );
        }

        /// <summary>
        /// Cách 2: Tự xử lý - Linh hoạt hơn nhưng phức tạp
        /// </summary>
        private void InitializeSwitchColumnManual()
        {
            // Khởi tạo switch column
            _col_Active = new CBase.Controls.DataGridViewSwitchColumn
            {
                HeaderText = "Trạng thái",
                Name = "_col_Active",
                ReadOnly = true,
                Resizable = DataGridViewTriState.True,
                SortMode = DataGridViewColumnSortMode.Automatic,
                Width = 80
            };

            // Thêm column vào grid
            _grid.Columns.Insert(2, _col_Active);

            // Đăng ký event handler
            _grid.CellValueChanged += _grid_CellValueChanged_SaveActive;
        }

        private void LoadData()
        {
            _suppressSwitchSave = true;
            try
            {
                _grid.ClearRows();
                var items = _exampleService.GetItems(GetUser());
                
                foreach (var item in items)
                {
                    DataGridViewRow row = _grid.AddRow(item);
                    row.Tag = item; // Quan trọng: gán model vào Tag
                    
                    // Set giá trị cho các column
                    row.Cells[_col_Title.Index].Value = item.Title;
                    row.Cells[_col_Description.Index].Value = item.Description;
                    row.Cells[_col_Active.Index].Value = item.IsActive; // Boolean value cho switch
                    row.Cells[_col_CreatedDate.Index].Value = item.CreatedDate.ToString("dd/MM/yyyy");
                }
            }
            finally
            {
                _suppressSwitchSave = false;
            }
        }

        /// <summary>
        /// Event handler cho cách 2 (Manual)
        /// </summary>
        private void _grid_CellValueChanged_SaveActive(object sender, DataGridViewCellEventArgs e)
        {
            if (_suppressSwitchSave) return;
            if (e.RowIndex < 0 || e.ColumnIndex != _col_Active.Index) return;
            
            try
            {
                var row = _grid.Rows[e.RowIndex];
                var model = row?.Tag as ExampleModel;
                if (model == null) return;

                // Lấy giá trị mới từ switch
                bool newValue = false;
                var cellVal = row.Cells[_col_Active.Index].Value;
                if (cellVal != null && cellVal != DBNull.Value)
                {
                    bool.TryParse(cellVal.ToString(), out newValue);
                }

                // Tạo edit model
                var editModel = new ExampleEditModel
                {
                    Id = model.Id,
                    Title = model.Title,
                    Description = model.Description,
                    IsActive = newValue,
                    CreatedDate = model.CreatedDate
                };

                // Gọi service để cập nhật
                var response = _exampleService.UpdateItem(GetUser(), editModel);
                if (response.Status == Status.Success)
                {
                    LoadData(); // Reload data
                    GetMain()?.ReloadMenu(); // Refresh menu nếu cần
                }
                else
                {
                    // Hiển thị thông báo lỗi
                    this.ShowErrorDialog("Lỗi", response.Message, UIStyle.Red, true, 3000);
                }
            }
            catch (Exception ex)
            {
                // Log lỗi
                System.Diagnostics.Debug.WriteLine("Switch save error: " + ex.Message);
                this.ShowErrorDialog("Lỗi", "Có lỗi xảy ra khi cập nhật trạng thái", UIStyle.Red, true, 3000);
            }
        }

        private void _btAdd_Click(object sender, EventArgs e)
        {
            // Logic thêm mới
            var addForm = MauBieuIoc.Kernel.Get<f_example_add>();
            addForm.SuccessCallBack = LoadData;
            addForm.ShowDialog();
        }

        private void _btEdit_Click(object sender, EventArgs e)
        {
            var selectedRow = _grid.GetSelectedRow<ExampleModel>();
            if (selectedRow != null)
            {
                var editForm = MauBieuIoc.Kernel.Get<f_example_edit>();
                editForm.Init(selectedRow.Id);
                editForm.SuccessCallBack = LoadData;
                editForm.ShowDialog();
            }
            else
            {
                this.ShowWarningDialog("Cảnh báo", "Vui lòng chọn một mục để sửa", UIStyle.Orange, true, 3000);
            }
        }

        private void _btDelete_Click(object sender, EventArgs e)
        {
            var selectedRows = _grid.GetSelectedRows<ExampleModel>();
            if (selectedRows != null && selectedRows.Count > 0)
            {
                if (this.ShowAskDialog("Xác nhận", "Bạn có chắc chắn muốn xóa các mục đã chọn?", UIStyle.Orange, false))
                {
                    var response = _exampleService.DeleteItems(GetUser(), selectedRows.Select(m => m.Id));
                    if (response.Status == Status.Success)
                    {
                        LoadData();
                        this.ShowSuccessTip("Xóa thành công");
                    }
                    else
                    {
                        this.ShowErrorDialog("Lỗi", response.Message, UIStyle.Red, true, 3000);
                    }
                }
            }
            else
            {
                this.ShowWarningDialog("Cảnh báo", "Vui lòng chọn ít nhất một mục để xóa", UIStyle.Orange, true, 3000);
            }
        }

        private void _btClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Helper methods để truy cập FormCore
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

        private void InitializeComponent()
        {
            // Khởi tạo các controls
            this._grid = new CBase.Controls.Grid5491();
            this._col_Title = new DataGridViewTextBoxColumn();
            this._col_Description = new DataGridViewTextBoxColumn();
            this._col_CreatedDate = new DataGridViewTextBoxColumn();
            
            // Cấu hình grid
            this._grid.AllowUserToAddRows = false;
            this._grid.AllowUserToDeleteRows = false;
            this._grid.ReadOnly = true;
            this._grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            this._grid.BackgroundColor = Color.White;
            this._grid.Location = new Point(10, 37);
            this._grid.Size = new Size(742, 330);
            this._grid.TabIndex = 4;
            
            // Cấu hình columns
            this._col_Title.HeaderText = "Tiêu đề";
            this._col_Title.Name = "_col_Title";
            this._col_Title.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            
            this._col_Description.HeaderText = "Mô tả";
            this._col_Description.Name = "_col_Description";
            this._col_Description.Width = 200;
            
            this._col_CreatedDate.HeaderText = "Ngày tạo";
            this._col_CreatedDate.Name = "_col_CreatedDate";
            this._col_CreatedDate.Width = 100;
            
            // Thêm columns vào grid
            this._grid.Columns.AddRange(this._col_Title, this._col_Description, this._col_CreatedDate);
            
            // Cấu hình form
            this.ClientSize = new Size(764, 423);
            this.Controls.Add(this._grid);
            this.Text = "Ví dụ Switch Grid";
        }
    }

    /// <summary>
    /// Model ví dụ
    /// </summary>
    public class ExampleModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    /// <summary>
    /// Edit model ví dụ
    /// </summary>
    public class ExampleEditModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    /// <summary>
    /// Service interface ví dụ
    /// </summary>
    public interface IExampleService
    {
        List<ExampleModel> GetItems(Shared.Models.Core.UserModel user);
        ResponseModel UpdateItem(Shared.Models.Core.UserModel user, ExampleEditModel model);
        ResponseModel DeleteItems(Shared.Models.Core.UserModel user, IEnumerable<int> ids);
    }
} 