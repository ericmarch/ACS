using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ACS
{
    public partial class FormPerson : Form
    {
        public FormPerson()
        {
            InitializeComponent();
        }

        private void FormPerson_Load(object sender, EventArgs e)
        {
            GridVarClass.InitGridVarClass();
            InitDisplay();
        }

               private void InitDisplay()
        {
            GridVarClass.GridSelectStr = GridVarClass.SelectPeopleStr + ComboBox1.Text;
            DgvPerson.DataSource = null;        // Clear current binding (optional)
            GridVarClass.DtableDGV = DB.MySelection(GridVarClass.GridSelectStr);
            DgvPerson.DataSource = GridVarClass.DtableDGV;
            DgvPerson = InitDgvPerson.SetGridColumns(DgvPerson);
            DgvPerson.BringToFront();
        }

        private void ClearInputTextBoxes()
        {
            TextBoxLNameFrom.Text    = string.Empty;
            TextBoxLNameTo.Text      = string.Empty;
            TextBoxPrefNameFrom.Text = string.Empty;
            TextBoxPrefNameTo.Text   = string.Empty;
            TextBoxTownFrom.Text     = string.Empty;
            TextBoxTownTo.Text       = string.Empty;
            TextBoxEmailFrom.Text    = string.Empty;
            TextBoxEmailTo.Text      = string.Empty;
            TextBoxMobileFrom.Text   = string.Empty;
            TextBoxMobileTo.Text     = string.Empty;
        }

        private void ComboBox1_DropDownClosed(object sender, EventArgs e)
        {
            ComboBox1.Text = ComboBox1.SelectedItem.ToString();
            PeopleOrderBy();
        }

        private void PeopleNewWhere(string ColumnStr, string ModStr, string ValueStr)
        {
            ValueStr = $" Where {ColumnStr}{ModStr} '{ValueStr}'";
            GridVarClass.GridSelectStr = GridVarClass.SelectPeopleStr + ValueStr;
            PeopleOrderBy();
        }

        private void PeopleOrderBy()
        {
            // Check each Input bax and build the Where clause for the SQL statement
            GridVarClass.GridSelectStr += " " + ComboBox1.GetItemText(ComboBox1.SelectedItem);
            GridVarClass.DtableDGV = DB.MySelection(GridVarClass.GridSelectStr);
            DgvPerson.DataSource = null;        // Clear current binding (optional)
            DgvPerson.DataSource = GridVarClass.DtableDGV;
        }


        private void TextBoxLNameFrom_KeyUp(object sender, KeyEventArgs e)
        {
//            if (e.KeyCode == Keys.Enter)
//            {
//                ShowSelectedRecord();
//            }
//            else
//            {
//                PeopleNewWhere();
//            }
        }
         
               private void ShowSelectedRecord()
        {
            if (DgvPerson == null ||                        // IF Invalid Info
                DgvPerson.CurrentRow == null ||             // Show error message
                DgvPerson.CurrentRow.Cells == null ||
                DgvPerson.CurrentRow.Cells.Count == 0)
            {
                // Initializes the variables to pass to the MessageBox.Show method.
                string message = "No Information Found";
                string caption = "Error Detected";
                MessageBox.Show(message, caption,
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);
            }
            else
            {
                GridVarClass.IDintPerson = Convert.ToInt32(DgvPerson.CurrentRow.Cells["Num"].Value);
            }
        }

        private void AddPerson()
        {
            GridVarClass.CRUDint = 0;
            Form FormPersonEdit = new FormPersonEdit();
            FormPersonEdit.Show();
            StartOver();
        }
        private void UpdatePerson()
        {
            GridVarClass.CRUDint = 3;
            GridVarClass.IDintPerson = Convert.ToInt32(DgvPerson.CurrentRow.Cells["Num"].Value);
            PersonClass.FillPerson(GridVarClass.IDintPerson);
            Form FormPersonEdit = new FormPersonEdit();
            FormPersonEdit.Show();
            StartOver();
        }

        private void ButtonUpdate_Click(object sender, EventArgs e)
        {
            UpdatePerson();
        }

        private void ButtonAdd_Click(object sender, EventArgs e)
        {
            AddPerson();
        }


        private void DgvPerson_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            UpdatePerson();
        }

        private void StartOver()
        {
            GridVarClass.InitGridVarClass();
            ClearInputTextBoxes();
            InitDisplay();
        }

        private void ButtonExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void BtnStartOver_Click(object sender, EventArgs e)
        {
            StartOver();
        }

        private void TextBoxLNameFrom_TextChanged(object sender, EventArgs e)
        {
            PeopleNewWhere("LastName ", ">= ", TextBoxLNameFrom.Text);
        }
    }
}
