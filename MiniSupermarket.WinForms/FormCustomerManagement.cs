using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        public FormCustomerManagement()
        {
            InitializeComponent();
        }

        private HttpClient GetAuthenticatedClient()
        {
            return ApiClientService.GetAuthenticatedClient();
        }

        private async void FormCustomerManagement_Load(object sender, EventArgs e)
        {
            await LoadCustomersAsync();
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadCustomersAsync();
        }

        private async Task LoadCustomersAsync()
        {
            await RunApiRequestAsync(async () =>
            {
                var customers = await GetAuthenticatedClient().GetFromJsonAsync<List<CustomerDto>>("customers");
                if (customers is null)
                {
                    throw new JsonException("API không trả về danh sách khách hàng.");
                }

                dgvCustomers.DataSource = customers;
                SetCustomerColumnHeaders();
            }, "tải danh sách khách hàng");
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            var keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                await LoadCustomersAsync();
                return;
            }

            await RunApiRequestAsync(async () =>
            {
                var path = $"customers/search?keyword={Uri.EscapeDataString(keyword)}";
                var customers = await GetAuthenticatedClient().GetFromJsonAsync<List<CustomerDto>>(path);
                if (customers is null)
                {
                    throw new JsonException("API không trả về kết quả tìm kiếm.");
                }

                dgvCustomers.DataSource = customers;
                SetCustomerColumnHeaders();
            }, "tìm khách hàng");
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text) || string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                MessageBox.Show(this, "Vui lòng nhập tên khách hàng và số điện thoại.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var customer = new CustomerDto
            {
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = NullIfEmpty(txtAddress.Text),
                RewardPoints = (int)numRewardPoints.Value
            };

            await RunApiRequestAsync(async () =>
            {
                using var response = await GetAuthenticatedClient().PostAsJsonAsync("customers", customer);
                await ApiClient.EnsureSuccessAsync(response);
                MessageBox.Show(this, "Đã thêm khách hàng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearCustomerFields();
                await LoadCustomersAsync();
            }, "thêm khách hàng");
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out var customerId))
            {
                MessageBox.Show(this, "Vui lòng chọn khách hàng cần sửa trong bảng.", "Chưa chọn khách hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCustomerName.Text) || string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                MessageBox.Show(this, "Vui lòng nhập tên khách hàng và số điện thoại.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var customer = new CustomerDto
            {
                CustomerId = customerId,
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = NullIfEmpty(txtAddress.Text),
                RewardPoints = (int)numRewardPoints.Value,
                MembershipRank = txtMembershipRank.Text
            };

            await RunApiRequestAsync(async () =>
            {
                using var response = await GetAuthenticatedClient().PutAsJsonAsync($"customers/{customerId}", customer);
                await ApiClient.EnsureSuccessAsync(response);
                MessageBox.Show(this, "Đã cập nhật khách hàng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadCustomersAsync();
            }, "cập nhật khách hàng");
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out var customerId))
            {
                MessageBox.Show(this, "Vui lòng chọn khách hàng cần xóa trong bảng.", "Chưa chọn khách hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmation = MessageBox.Show(this, "Bạn có chắc muốn xóa khách hàng này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            await RunApiRequestAsync(async () =>
            {
                using var response = await GetAuthenticatedClient().DeleteAsync($"customers/{customerId}");
                await ApiClient.EnsureSuccessAsync(response);
                MessageBox.Show(this, "Đã xóa khách hàng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearCustomerFields();
                await LoadCustomersAsync();
            }, "xóa khách hàng");
        }

        private void dgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow?.DataBoundItem is not CustomerDto customer)
            {
                return;
            }

            txtId.Text = customer.CustomerId.ToString();
            txtCustomerName.Text = customer.CustomerName;
            txtPhoneNumber.Text = customer.PhoneNumber;
            txtAddress.Text = customer.Address ?? string.Empty;
            txtMembershipRank.Text = customer.MembershipRank;
            numRewardPoints.Value = Math.Clamp(customer.RewardPoints, (int)numRewardPoints.Minimum, (int)numRewardPoints.Maximum);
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

        private void SetCustomerColumnHeaders()
        {
            SetColumnHeader("CustomerId", "Mã khách hàng");
            SetColumnHeader("CustomerName", "Tên khách hàng");
            SetColumnHeader("PhoneNumber", "Số điện thoại");
            SetColumnHeader("Address", "Địa chỉ");
            SetColumnHeader("RewardPoints", "Điểm thưởng");
            SetColumnHeader("MembershipRank", "Hạng thành viên");
        }

        private void SetColumnHeader(string columnName, string headerText)
        {
            if (dgvCustomers.Columns.Contains(columnName))
            {
                dgvCustomers.Columns[columnName].HeaderText = headerText;
            }
        }

        private void ClearCustomerFields()
        {
            txtId.Clear();
            txtCustomerName.Clear();
            txtPhoneNumber.Clear();
            txtAddress.Clear();
            txtMembershipRank.Clear();
            numRewardPoints.Value = 0;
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
