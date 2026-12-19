namespace MiniSupermarket.WinForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitializeNavigationMenu();
        }

        private void InitializeNavigationMenu()
        {
            var menuStrip = new MenuStrip();
            var managementMenu = new ToolStripMenuItem("Quản lý");
            var customersMenuItem = new ToolStripMenuItem("Quản lý khách hàng");
            var categoriesMenuItem = new ToolStripMenuItem("Quản lý danh mục");

            customersMenuItem.Click += (_, _) => OpenCustomerManagement();
            categoriesMenuItem.Click += (_, _) => OpenCategoryManagement();
            managementMenu.DropDownItems.Add(customersMenuItem);
            managementMenu.DropDownItems.Add(categoriesMenuItem);
            menuStrip.Items.Add(managementMenu);

            MainMenuStrip = menuStrip;
            Controls.Add(menuStrip);
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            OpenCustomerManagement();
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            OpenCategoryManagement();
        }

        private void OpenCustomerManagement()
        {
            var form = Application.OpenForms.OfType<FormCustomerManagement>().FirstOrDefault();
            if (form is null)
            {
                form = new FormCustomerManagement();
                form.Show(this);
                return;
            }

            form.WindowState = FormWindowState.Normal;
            form.Activate();
        }

        private void OpenCategoryManagement()
        {
            var form = Application.OpenForms.OfType<FormCategoryManagement>().FirstOrDefault();
            if (form is null)
            {
                form = new FormCategoryManagement();
                form.Show(this);
                return;
            }

            form.WindowState = FormWindowState.Normal;
            form.Activate();
        }
    }
}
