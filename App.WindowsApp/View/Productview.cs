using App.Core.Contracts;
using App.Core.Utilities;
using App.WindowsApp.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using App.Core.Models;


namespace App.WindowsApp.Views
{
    public partial class Productview : UserControl
    {
        IProductService service;
        BindingSource dgvBindingSource = new BindingSource();


        public Productview(IProductService _ser)
        {
            service = _ser;
            InitializeComponent();

            dgvProducts.AutoGenerateColumns = false;


            dgvProducts.DataSource = dgvBindingSource;
        }

        private void tblfilter_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void ProductsView_Load(object sender, EventArgs e)
        {
            cmbCategory.Items.Clear();
            var Categories = new List<object> { "--ALL--" };
            Categories.AddRange(Enum.GetValues(typeof(ProductCategoryEnum)).Cast<object>());
            cmbCategory.DataSource = Categories;
            cmbCategory.SelectedIndex = 0;


            cmbStockStatus.Items.Clear();
            var StockStatus = new List<object> { "--ALL--" };
            StockStatus.AddRange(Enum.GetValues(typeof(ProductStatusEnum)).Cast<object>());
            cmbStockStatus.DataSource = StockStatus;
            cmbStockStatus.SelectedIndex = 0;


            if (service == null)
                return;

            //service.GetAll();
            dgvBindingSource.DataSource = service.GetAll();

        }

        private void tsbEdit_Click(object sender, EventArgs e)

        {
            Product? selectedProduct = dgvBindingSource.Current as Product;

            if (selectedProduct != null)
            {


                ProductForm prodForm = new ProductForm(ProductFormModeEnum.Edit, selectedProduct, service);
                prodForm.ShowDialog();

                RefreshGrid();
            }
        }


        private void tsbAdd_Click(object sender, EventArgs e)
        {
            ProductForm prodForm = new ProductForm(ProductFormModeEnum.Add, null, service);
            prodForm.ShowDialog();
            RefreshGrid();
        }

        private void tsbView_Click(object sender, EventArgs e)
        {
            Product? selectedProduct = dgvBindingSource.Current as Product;

            if (selectedProduct != null)
            {


                ProductForm prodForm = new ProductForm(ProductFormModeEnum.View, selectedProduct, service);
                prodForm.ShowDialog();
            }

        }

        private void RefreshGrid()
        {
            string searchText = txtSearch.Text;

            ProductCategoryEnum? selectedCategory = null;
            if (cmbCategory.SelectedItem != null)
            {
                if (cmbCategory.SelectedItem.ToString().Equals("--ALL--"))
                {
                    selectedCategory = null;
                }
                else
                {
                    selectedCategory = (ProductCategoryEnum)cmbCategory.SelectedItem;
                }
            }

            ProductStatusEnum? selectedStatus = null;
            if (cmbStockStatus.SelectedItem != null)
            {
                if (cmbStockStatus.SelectedItem.ToString().Equals("--ALL--"))
                {
                    selectedStatus = null;
                }
                else
                {
                    selectedStatus = (ProductStatusEnum)cmbStockStatus.SelectedItem;
                }
            }






            dgvBindingSource.DataSource = service.Search(searchText, selectedCategory, selectedStatus);

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void cmbStockStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }

}



