using App.Core.Contracts;
using App.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace App.WindowsApp.Forms
{
    public partial class CustomerPicker : Form
    {
        private readonly ICustomerService _customerService;
        private BindingSource _bindingSource;
        public Customer _selectedCustomer { get; private set; }
        public CustomerPicker(ICustomerService service)
        {
            InitializeComponent();
            _bindingSource = new BindingSource();
            lsCustomer.DataSource = _bindingSource;
            _customerService = service;
            LoadCustomer(string.Empty);
        }

        private void LoadCustomer(string query)
        {
            var customer = string.IsNullOrWhiteSpace(query) ? _customerService.GetAll() : _customerService.Search(query);
            _bindingSource.DataSource = customer;
            lsCustomer.DisplayMember = "FullName";
            lsCustomer.ValueMember = "Id";
        }

        private void tblCustomerPicker_Paint(object sender, PaintEventArgs e)
        {
            // Optional: Add custom painting logic for the main panel
            // Leave empty if no custom painting needed
        }

        private void flpSearchBar_Paint(object sender, PaintEventArgs e)
        {
            // Optional: Add custom painting logic for search bar panel
        }

        private void flpButtons_Paint(object sender, PaintEventArgs e)
        {
            // Optional: Add custom painting logic for buttons panel
        }
        private void lsCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Your selection logic here
        }

        private void txtSearchQuery_TextChanged(object sender, EventArgs e)
        {
            LoadCustomer(txtSearchQuery.Text);
        }


        private void SelectedCustomer()
        {
            if (lsCustomer.SelectedItem != null && lsCustomer.SelectedItem is Customer)
            {
                _selectedCustomer = (Customer)lsCustomer.SelectedItem;
                this.DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Please select a customer", "Customer Select", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void btnSelect_Click(object sender, EventArgs e)
        {
            SelectedCustomer();
        }
        private void lsCustomer_DoubleClick(object sender, EventArgs e)
        {
            SelectedCustomer();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
