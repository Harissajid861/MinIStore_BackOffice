using App.Core.Contracts;
using App.Core.Models;
using App.Core.Utilities;
using App.WindowsApp.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace App.WindowsApp.Views
{
    public partial class Productview : UserControl
    {
        private readonly IProductService _service;
        private readonly BindingSource _bindingSource = new BindingSource();

        public Productview(IProductService service)
        {
            InitializeComponent();
            _service = service ?? throw new ArgumentNullException(nameof(service));

            // Setup DataGridView
            dgvProducts.AutoGenerateColumns = false;
            Colid.DataPropertyName = "Id";
            Colname.DataPropertyName = "Name";
            Colcategory.DataPropertyName = "Category";
            Colprice.DataPropertyName = "Price";
            Colstock.DataPropertyName = "Stock";
            Colstatus.DataPropertyName = "Status";

            dgvProducts.DataSource = _bindingSource;
        }

        private void ProductsView_Load(object sender, EventArgs e)
        {
            LoadComboBoxes();
            LoadProducts();
        }

        private void LoadComboBoxes()
        {
            // Category ComboBox - Use strings only
            var categories = new List<string> { "--ALL--" };
            categories.AddRange(Enum.GetNames(typeof(ProductCategoryEnum)));
            cmbCategory.DataSource = categories;
            cmbCategory.SelectedIndex = 0;

            // Stock Status ComboBox - Use strings only
            var statuses = new List<string> { "--ALL--" };
            statuses.AddRange(Enum.GetNames(typeof(ProductStatusEnum)));
            cmbStockStatus.DataSource = statuses;
            cmbStockStatus.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            try
            {
                var products = _service.GetAll();
                if (products == null)
                    products = new List<Product>();

                _bindingSource.DataSource = products;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsbAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (var form = new ProductForm(ProductFormModeEnum.Add, null, _service))
                {
                    DialogResult result = form.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        MessageBox.Show("Product added successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadProducts();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding product: {ex.Message}\n\n{ex.InnerException?.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsbEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (_bindingSource.Current is Product selectedProduct)
                {
                    using (var form = new ProductForm(ProductFormModeEnum.Edit, selectedProduct, _service))
                    {
                        DialogResult result = form.ShowDialog();

                        if (result == DialogResult.OK)
                        {
                            MessageBox.Show("Product updated successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadProducts();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please select a product to edit.", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error editing product: {ex.Message}\n\n{ex.InnerException?.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsbView_Click(object sender, EventArgs e)
        {
            try
            {
                if (_bindingSource.Current is Product selectedProduct)
                {
                    using (var form = new ProductForm(ProductFormModeEnum.View, selectedProduct, _service))
                    {
                        form.ShowDialog();
                    }
                }
                else
                {
                    MessageBox.Show("Please select a product to view.", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error viewing product: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsbdel_Click(object sender, EventArgs e)
        {
            try
            {
                if (_bindingSource.Current is Product selectedProduct)
                {
                    var confirmResult = MessageBox.Show(
                        $"Are you sure you want to delete '{selectedProduct.Name}'?",
                        "Confirm Delete",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirmResult == DialogResult.Yes)
                    {
                        bool deleted = _service.Delete(selectedProduct.Id);

                        if (deleted)
                        {
                            MessageBox.Show("Product deleted successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadProducts();
                        }
                        else
                        {
                            MessageBox.Show("Failed to delete product.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please select a product to delete.", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting product: {ex.Message}\n\n{ex.InnerException?.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsbrefresh_Click(object sender, EventArgs e)
        {
            LoadProducts();
            cmbSearch.Clear();
            cmbCategory.SelectedIndex = 0;
            cmbStockStatus.SelectedIndex = 0;
        }

        private void RefreshGrid()
        {
            try
            {
                // Get search text
                string searchText = cmbSearch.Text.Trim();
                if (string.IsNullOrEmpty(searchText))
                    searchText = null;

                // Get category - FIX THE CASTING ISSUE
                ProductCategoryEnum? selectedCategory = null;
                string selectedCategoryText = cmbCategory.SelectedItem?.ToString();

                if (!string.IsNullOrEmpty(selectedCategoryText) && selectedCategoryText != "--ALL--")
                {
                    if (Enum.TryParse<ProductCategoryEnum>(selectedCategoryText, out var category))
                    {
                        selectedCategory = category;
                    }
                }

                // Get status - FIX THE CASTING ISSUE
                ProductStatusEnum? selectedStatus = null;
                string selectedStatusText = cmbStockStatus.SelectedItem?.ToString();

                if (!string.IsNullOrEmpty(selectedStatusText) && selectedStatusText != "--ALL--")
                {
                    if (Enum.TryParse<ProductStatusEnum>(selectedStatusText, out var status))
                    {
                        selectedStatus = status;
                    }
                }

                // Call search
                var results = _service.Search(searchText, selectedCategory, selectedStatus);

                if (results == null)
                    results = new List<Product>();

                _bindingSource.DataSource = results;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error filtering products: {ex.Message}\n\n{ex.InnerException?.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.IsHandleCreated)
                RefreshGrid();
        }

        private void cmbStockStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.IsHandleCreated)
                RefreshGrid();
        }

        private void tblfilter_Paint(object sender, PaintEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e) { }
    }
}