using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ACS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void companyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormCompany formCompany = new FormCompany();
            formCompany.ShowDialog();
            this.Show();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void everyoneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormPerson formPerson = new FormPerson();
            formPerson.ShowDialog();
            this.Show();
        }

    }
}
