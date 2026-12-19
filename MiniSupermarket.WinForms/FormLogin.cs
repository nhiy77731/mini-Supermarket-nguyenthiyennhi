namespace MiniSupermarket.WinForms;

public partial class FormLogin : Form
{
    public FormLogin()
    {
        InitializeComponent();
    }

    private async void btnLogin_Click(object sender, EventArgs e)
    {
        var username = txtUser.Text.Trim();
        var password = txtPass.Text;
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show(this, "Vui lòng nhập tên đăng nhập và mật khẩu.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnLogin.Enabled = false;
        try
        {
            await ApiClientService.LoginAsync(username, password);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (HttpRequestException ex)
        {
            MessageBox.Show(this, $"Không thể đăng nhập. {ex.Message}", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (TaskCanceledException ex)
        {
            MessageBox.Show(this, $"Yêu cầu đăng nhập hết thời gian chờ. {ex.Message}", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (System.Text.Json.JsonException ex)
        {
            MessageBox.Show(this, $"Phản hồi đăng nhập không hợp lệ. {ex.Message}", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed)
            {
                btnLogin.Enabled = true;
            }
        }
    }
}
