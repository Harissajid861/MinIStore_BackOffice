using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using App.Core.Services;
using App.WindowsApp.View;
using App.WindowsApp.Views;
using App.Core.Contracts;
using System.Configuration;

namespace App.Windows.Forms
{
    public partial class MainForm : Form
    {
        private Button _activeNavButton;
        private readonly Color NavNormalBack = Color.FromArgb(244, 244, 246);
        private readonly Color NavActiveBack = Color.FromArgb(153, 153, 161);

        private readonly Color NavNormalFore = Color.Black;
        private readonly Color NavActiveFore = Color.Black;

        String connString;

        //InMemoryProductService _productService = new InMemoryProductService();

        IProductService _productService;

        ICustomerService _customerService;
        private readonly Dictionary<Type, UserControl> _views = new Dictionary<Type, UserControl>();
        public MainForm()
        {
            InitializeComponent();
            connString = ConfigurationManager.ConnectionStrings["MiniStoreDB"].ConnectionString;
            _productService = new DBProductService(connString);
            _customerService = new DBCustomerService(connString);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ShowView(() => new DashboardView());
             SetActiveNavButton(btndashbord);
        }


        private void SetActiveNavButton(Button btn)
        {
            if (btn == null) return;

            if (_activeNavButton != null)
            {
                _activeNavButton.BackColor = NavNormalBack;
                _activeNavButton.ForeColor = NavNormalFore;
                _activeNavButton.Font = new Font(_activeNavButton.Font, FontStyle.Regular);
            }

            _activeNavButton = btn;
            _activeNavButton.BackColor = NavActiveBack;
            _activeNavButton.ForeColor = NavActiveFore;
            _activeNavButton.Font = new Font(_activeNavButton.Font, FontStyle.Bold);


        }

        private void btndashbord_Click(object sender, EventArgs e)
        {

            ShowView(() => new DashboardView());

        }

        private void btnproducts_Click(object sender, EventArgs e)
        {
            ShowView(() => new Productview(_productService));

        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            ShowView(() => new CustomerView(_customerService));
        }

        private void ShowView<T>(Func<T> factory) where T : UserControl

        {
            var key = typeof(T);
            if (!_views.TryGetValue(key, out var view))
            {
                view = factory();
                _views[key] = view;
                view.Dock = DockStyle.Fill;

            }
            pnlContainer.Controls.Clear();
            pnlContainer.Controls.Add(view);
        }
    }
}