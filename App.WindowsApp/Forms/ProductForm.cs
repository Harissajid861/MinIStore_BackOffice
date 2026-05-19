using App.Core.Contracts;
using App.Core.Models;
using App.Core.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace App.WindowsApp.Forms
{
    public partial class ProductForm : Form
    {
        ProductFormModeEnum _mode;
        Product _product;
        IProductService _service;
        public ProductForm(ProductFormModeEnum mode, Product? p, IProductService service)

        {
            InitializeComponent();

            nudprice.Maximum = Decimal.MaxValue;
            nudstock.Maximum = Int32.MaxValue;

            cmbcategory.Items.Clear();
            cmbcategory.DataSource = Enum.GetValues(typeof(ProductCategoryEnum));
            cmbcategory.SelectedIndex = 0;

            cmbstatus.Items.Clear();
            cmbstatus.DataSource = Enum.GetValues(typeof(ProductStatusEnum));
            cmbstatus.SelectedIndex = 0;

            _mode = mode;
            _product = p;
            _service = service;



            if (mode == ProductFormModeEnum.Edit)
            {
                btnsave.Text = "Update";
            }
            else if (mode == ProductFormModeEnum.View)

            {
                btnsave.Visible = false;
            }

            //if (mode == ProductFormModeEnum.Edit || mode == ProductFormModeEnum.View)
            //{
            //    txtid.Text = p.Id;
            //    txtname.Text = p.Name;
            //    cmbcategory.SelectedItem = p.Category;
            //    cmbstatus.SelectedItem = p.Status;
            //    nudprice.Value = p.Price;
            //    nudstock.Value = p.Stock;
            //}



            //if ((mode == ProductFormModeEnum.Edit || mode == ProductFormModeEnum.View) && p != null)
            //{
            //    txtid.Text = p.Id;
            //    txtname.Text = p.Name;
            //    //cmbcategory.SelectedItem = p.Category;
            //    //cmbstatus.SelectedItem = p.Status;

            //    cmbcategory.SelectedItem = (ProductCategoryEnum)p.Category;
            //    cmbstatus.SelectedItem = (ProductStatusEnum)p.Status;

            //    nudprice.Value = p.Price;
            //    nudstock.Value = p.Stock;
            //}

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_mode == ProductFormModeEnum.Add)
            {
                Product newProduct = new Product();
                newProduct.Name = txtname.Text;
                newProduct.Category = (ProductCategoryEnum)cmbcategory.SelectedItem;
                newProduct.Status = (ProductStatusEnum)cmbstatus.SelectedItem;
                newProduct.Price = nudprice.Value;
                newProduct.Stock = (int)nudstock.Value;



                //_product = _service.Add(newProduct);
                // txtid.Text = _product.Id;

                Product temp = _service.Add(newProduct);
                txtid.Text = temp?.Id ?? "";


            }
            else if (_mode == ProductFormModeEnum.Edit)
            {
                _product.Name = txtname.Text;
                _product.Category = (ProductCategoryEnum)cmbcategory.SelectedItem;
                _product.Status = (ProductStatusEnum)cmbstatus.SelectedItem;
                _product.Price = nudprice.Value;
                _product.Stock = (int)nudstock.Value;


                bool isUpdated = _service.Update(_product);


            }

            this.Close();

        }

        private void ProductForm_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void btncancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pnlContainer_Paint(object sender, PaintEventArgs e)
        {

        }
        // load func added
        private void ProductForm_Load(object sender, EventArgs e)
        {
            if ((_mode == ProductFormModeEnum.Edit || _mode == ProductFormModeEnum.View) && _product != null)
            {
                txtid.Text = _product.Id;
                txtname.Text = _product.Name;
                cmbcategory.SelectedItem = _product.Category;
                cmbstatus.SelectedItem = _product.Status;
                nudprice.Value = _product.Price;
                nudstock.Value = _product.Stock;
            }
        }

        private void cmbcategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
