using App.Core.Contracts;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using App.WindowsApp.Forms;
using App.Core.Models;


namespace App.WindowsApp.Views
{
    public partial class CustomerForm : Form
    {
        private ICustomerService _customerService;
        private CustomerFormModeEnum _mode;
        private Customer _customer;
        public CustomerForm(ICustomerService service, CustomerFormModeEnum mode, Customer customer = null)
        {
            InitializeComponent();

            _customerService = service;
            _mode = mode;
            _customer = customer ?? new Customer();

            PopularFields();
            SetupMode();


        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void PopularFields()
        {
            textBox1.Text = _customer.FullName;
            textBox2.Text = _customer.Phone;
            textBox3.Text = _customer.Email;
            textBox4.Text = _customer.Address;
            textBox5.Text = _customer.Id;
        }

        private void SetupMode()
        {
            switch (_mode)
            {
                case CustomerFormModeEnum.Add:
                    this.Text = "Add Customer";
                    textBox5.Visible = false;
                    
                    break;
                case CustomerFormModeEnum.Edit:
                    this.Text = "Edit Customer";
                    break;
                case CustomerFormModeEnum.View:
                    this.Text = "View Customer";
                    // If these are Labels, use Enabled = false; if they are TextBoxes, keep ReadOnly = true
                    textBox1.ReadOnly = true;
                    textBox2.ReadOnly = true;
                    textBox3.ReadOnly = true;
                    textBox4.ReadOnly = true;
                    textBox5.ReadOnly = true;
                    btnSave.Visible = false;
                    break;
            }
        }

        private bool validateData()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Name cannot be empty", "Validating data", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show(" Phone cannot be empty", "Validating data", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return false;
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (validateData())
                {
                    _customer.FullName = textBox1.Text;
                    _customer.Phone = textBox2.Text;
                    _customer.Email = textBox3.Text;
                    _customer.Address = textBox4.Text;

                    if (_mode == CustomerFormModeEnum.Add)
                    {
                        _customerService.Add(_customer);
                    }
                    else
                    {
                        _customerService.Update(_customer);
                    }

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while saving the customer: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}