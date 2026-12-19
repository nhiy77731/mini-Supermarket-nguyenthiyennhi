using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {
        public FormCategoryManagement()
        {
            InitializeComponent();
        }

        private async void FormCategoryManagement_Load(object sender, EventArgs e)
        {
            await LoadCategoriesAsync();
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadCategoriesAsync();
        }

        private async Task LoadCategoriesAsync()
        {
            await RunApiRequestAsync(async () =>
            {
                var categories = await GetAuthenticatedClient().GetFromJsonAsync<List<CategoryDto>>("categories");
                if (categories is null)
                {
                    throw new JsonException("API không trả về danh sách danh mục.");
                }

                dgvCategories.DataSource = categories;
                SetCategoryColumnHeaders();
            }, "tải danh sách danh mục");
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            var keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                await LoadCategoriesAsync();
                return;
            }

            await RunApiRequestAsync(async () =>
            {
                var path = $"categories/search?keyword={Uri.EscapeDataString(keyword)}";
                var categories = await GetAuthenticatedClient().GetFromJsonAsync<List<CategoryDto>>(path);
                if (categories is null)
                {
                    throw new JsonException("API không trả về kết quả tìm kiếm.");
                }

                dgvCategories.DataSource = categories;
                SetCategoryColumnHeaders();
            }, "tìm danh mục");
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show(this, "Vui lòng nhập tên danh mục.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var category = new CategoryDto
            {
                CategoryName = txtCategoryName.Text.Trim(),
                Description = NullIfEmpty(txtDescription.Text)
            };

            await RunApiRequestAsync(async () =>
            {
                using var response = await GetAuthenticatedClient().PostAsJsonAsync("categories", category);
                await ApiClient.EnsureSuccessAsync(response);
                MessageBox.Show(this, "Đã thêm danh mục.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearCategoryFields();
                await LoadCategoriesAsync();
            }, "thêm danh mục");
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out var categoryId))
            {
                MessageBox.Show(this, "Vui lòng chọn danh mục cần sửa trong bảng.", "Chưa chọn danh mục", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show(this, "Vui lòng nhập tên danh mục.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var category = new CategoryDto
            {
                CategoryId = categoryId,
                CategoryName = txtCategoryName.Text.Trim(),
                Description = NullIfEmpty(txtDescription.Text)
            };

            await RunApiRequestAsync(async () =>
            {
                using var response = await GetAuthenticatedClient().PutAsJsonAsync($"categories/{categoryId}", category);
                await ApiClient.EnsureSuccessAsync(response);
                MessageBox.Show(this, "Đã cập nhật danh mục.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadCategoriesAsync();
            }, "cập nhật danh mục");
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out var categoryId))
            {
                MessageBox.Show(this, "Vui lòng chọn danh mục cần xóa trong bảng.", "Chưa chọn danh mục", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmation = MessageBox.Show(this, "Bạn có chắc muốn xóa danh mục này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            await RunApiRequestAsync(async () =>
            {
                using var response = await GetAuthenticatedClient().DeleteAsync($"categories/{categoryId}");
                await ApiClient.EnsureSuccessAsync(response);
                MessageBox.Show(this, "Đã xóa danh mục.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearCategoryFields();
                await LoadCategoriesAsync();
            }, "xóa danh mục");
        }

        private HttpClient GetAuthenticatedClient()
        {
            return ApiClientService.GetAuthenticatedClient();
        }

        private void dgvCategories_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCategories.CurrentRow?.DataBoundItem is not CategoryDto category)
            {
                return;
            }

            txtId.Text = category.CategoryId.ToString();
            txtCategoryName.Text = category.CategoryName;
            txtDescription.Text = category.Description ?? string.Empty;
        }

        private async Task RunApiRequestAsync(Func<Task> request, string operation)
        {
            try
            {
                await request();
            }
            catch (HttpRequestException ex)
            {
                ShowApiError(operation, ex.Message);
            }
            catch (TaskCanceledException ex)
            {
                ShowApiError(operation, $"Yêu cầu hết thời gian chờ hoặc đã bị hủy. {ex.Message}");
            }
            catch (JsonException ex)
            {
                ShowApiError(operation, $"Dữ liệu API không hợp lệ. {ex.Message}");
            }
        }

        private void SetCategoryColumnHeaders()
        {
            SetColumnHeader("CategoryId", "Mã danh mục");
            SetColumnHeader("CategoryName", "Tên danh mục");
            SetColumnHeader("Description", "Mô tả");
        }

        private void SetColumnHeader(string columnName, string headerText)
        {
            if (dgvCategories.Columns.Contains(columnName))
            {
                dgvCategories.Columns[columnName].HeaderText = headerText;
            }
        }

        private void ClearCategoryFields()
        {
            txtId.Clear();
            txtCategoryName.Clear();
            txtDescription.Clear();
        }

        private static string? NullIfEmpty(string value)
        {
            var trimmedValue = value.Trim();
            return trimmedValue.Length == 0 ? null : trimmedValue;
        }

        private void ShowApiError(string operation, string details)
        {
            MessageBox.Show(this, $"Không thể {operation}.\n{details}", "Lỗi API", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
