using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using _3_4.Models;
using Microsoft.EntityFrameworkCore;


namespace _3_4
{
    public partial class Form2 : Form
    {
        Ispr2525KazadaevNvModulContext context;
        public Form2()
        {
            InitializeComponent();
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            context = new Ispr2525KazadaevNvModulContext();
            context.Products.Load();
            context.Database.EnsureCreated();
            context.Products.Include(x => x.ProductType).Load();
            context.ProductTypes.Load();
            context.Database.EnsureCreated();
            bindingSource1.DataSource = context.Products.Local.ToBindingList();
            categorySource.DataSource = context.ProductTypes.Local.ToBindingList();
        }
        private void Form2_Load(object sender, EventArgs e)
        {
            

        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            context.SaveChanges();
            dataGridView1.Refresh();
        }
    }
}
