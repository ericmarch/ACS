using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SQLite;
using System.Deployment.Application;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using static System.Windows.Forms.AxHost;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace ACS
{
    public partial class FormPersonEdit : Form
    {
        public string NewSelectionClause { get; set; }
        public FormPersonEdit()
        {
            InitializeComponent();
            InitScreen();
        }


        public int InitScreen()
        {
            PersonClass.PersonInit();
            if (GridVarClass.CRUDint == 0)
            {
                // New person
                Text = "Add New Person";
                ButtonDelete.Enabled = false;
            }
            else
            {
                // Edit existing person
                Text = "Edit Person";
                PersonClass.FillPerson(GridVarClass.IDintPerson);
                PersonClass.FillPersonType();  // Set PersonClass.ID_Person to the current person ID,
                                               // so that it can be used as a key in subsequent calls
                                               // to fill other classes, such as AddressClass
                FillTextBoxes();
            }
                return 1;
        }

        private void ButtonExit_Click_1(object sender, EventArgs e)
        {
            Close();
        }

        //************** End of setup and close

        private void DataTableChanges(DataTable dt, 
                                      string[] ArrFld, 
                                      object[] ArrVal)
        {
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    int ii = 0;
                    foreach (DataColumn col in dt.Columns)
                    {
                        var originalValue = row[col, DataRowVersion.Original];
                        var currentValue = row[col, DataRowVersion.Current];
                        if (!Equals(originalValue, currentValue))
                        {
                            ArrFld[ii] = col.ColumnName;
                            ArrVal[ii] = currentValue;
                            ii++;
                        }
                    }
                }
            }
        }

        public void ButtonSave_Click(object sender, EventArgs e)
        {
            string[] ArrFld = new string[] { };
            object[] ArrVal = new object[] { };
            string UpdStr = string.Empty;
            if (PersonClass.ID_Person == 0)   // If creating a new person
            {
                // Add a new person
            }
            else
            {
                DataTableChanges(PersonClass.DtPerson, ArrFld, ArrVal);
                PersonClass.SelectPersonClause = NewSelectionClause;
                if (ArrFld[0] != "")
                {
                    //MessageBox.Show(PersonClass.SelectPersonClause + "\nDtPerson");
                    //SaveData(PersonClass.DtPerson);
                    UpdStr = "Update DtPerson SET ";
                    MessageBox.Show(UpdStr);
                }

                NewSelectionClause = "";
                DataTableChanges(AddressClass.DtTown, ArrFld, ArrVal);
                AddressClass.SelectTownStr = NewSelectionClause;
                if (NewSelectionClause != "")
                {
                    MessageBox.Show(AddressClass.SelectTownStr + "\nDtTown" );

                    //SaveData(AddressClass.DtTown);
                }

                NewSelectionClause = "";
                DataTableChanges(AddressClass.DtAddress, ArrFld, ArrVal);

                NewSelectionClause = "";
                DataTableChanges(AddressClass.DtStreet, ArrFld, ArrVal);
            }
            Close();
        }

        public string NewUpdStr(Array ColFldStr, Array ArrVal)
        {
            int ii = 0;
            foreach (DataRow row in dt.Rows)
            {
            string NewStr = string.Empty;
            string FldStr = string.Empty;
            string ValStr = string.Empty;
            FldStr = $"(FldStr + ArrFld[ii] + , )";
            ValStr = $"(ValStr + ArrFld[ii] + , )";
            return NewStr;
        }

        //************** End of Save Changes

        public void LoadComboBoxTypes()
        {
            PersonClass.DtPersonType = new DataTable();
            PersonClass.DtPersonType.Clear();
            string sqlText = "SELECT * FROM PersonType";
            PersonClass.DtPersonType = DB.MySelection(sqlText);
            ComboBoxCategory.DataSource = PersonClass.DtPersonType;
            ComboBoxCategory.DisplayMember = "PT_Desc";
            ComboBoxCategory.ValueMember = "ID_PersonType";
        }

        private void FillTextBoxes()
        {
            //PersonClass.FillPersonType();  // Fills PersonClass properties with records from person type table, using PersonClass.FK_ID_PersonType as the key
            TextBoxLastName.Text = PersonClass.DtPerson.Rows[0]["LastName"].ToString();
            TextBoxPreferredName.Text = PersonClass.DtPerson.Rows[0]["PreferredName"].ToString();
            TextBoxFirstName.Text = PersonClass.DtPerson.Rows[0]["FirstName"].ToString();
            TextBoxMobile.Text = PersonClass.DtPerson.Rows[0]["Mobile"].ToString();
            TextBoxEmail.Text = PersonClass.DtPerson.Rows[0]["Email"].ToString();
            ListBoxGender.SelectedItem = PersonClass.DtPerson.Rows[0]["Gender"].ToString();
            TextBoxDOB.Text = PersonClass.DtPerson.Rows[0]["DOB_YYYYMMDD"].ToString();
            TextBoxCreated.Text = PersonClass.DtPerson.Rows[0]["Created_YYYYMMDD"].ToString();
            TextBoxInactivated.Text = PersonClass.DtPerson.Rows[0]["Inactivated_YYYYMMDD"].ToString();

            //ComboBoxCategory.Text = PersonClass.DtPersonType.Rows[0]["Category"].ToString();
            LoadComboBoxTypes();
            ComboBoxCategory.SelectedValue = PersonClass.DtPerson.Rows[0]["FK_ID_PersonType"].ToString();
            PersonClass.FK_ID_PersonType = Convert.ToInt32(ComboBoxCategory.SelectedValue);

            AddressClass.InitAddress(GridVarClass.IDintPerson); // person & address are now initialised, so we can fill the screen

            AddressClass.FillAddress(GridVarClass.IDintPerson);
            TextBoxNumberOnStreet.Text = AddressClass.DtAddress.Rows[0]["NumberOnStreet"].ToString();
            TextBoxFlat_Floor.Text = AddressClass.DtAddress.Rows[0]["Flat_Floor"].ToString();

            AddressClass.FillStreet();  // Fills AddressClass properties with records from street table, using PersonClass.FK_ID_Street as the key
            TextBoxStreetName.Text = AddressClass.DtStreet.Rows[0]["StreetName"].ToString();

            AddressClass.FillStreetType();
            TextBoxStreetType.Text = AddressClass.DtStreetType.Rows[0]["SType_Abbrev"].ToString();

            AddressClass.FillTown();  // Fills AddressClass properties with records from town table, using GridVarClass.IDintTown as the key
            TextBoxTown.Text = AddressClass.DtTown.Rows[0]["name"].ToString();
            TextBoxPostCode.Text = AddressClass.DtTown.Rows[0]["Postcode"].ToString();
            TextBoxTown.Text = AddressClass.DtTown.Rows[0]["name"].ToString();
            TextBoxStateCode.Text = AddressClass.DtTown.Rows[0]["state_code"].ToString();
            TextBoxPostCode.Text = AddressClass.DtTown.Rows[0]["postcode"].ToString();
        }


        //************** Get Changes

        private void TextBoxFirstName_TextChanged(object sender, EventArgs e)
        {
            PersonClass.DtPerson.Columns["FirstName"].ReadOnly = false;  // Make the FirstName column editable, so that we can change it when we select a different category from the combo box
            PersonClass.DtPerson.Rows[0]["FirstName"] = TextBoxFirstName.Text;
            PersonClass.PersonTblChanged = 1;  // Set flag to indicate that the person table has been changed, so that we know to update it when we click the save button
        }
        
        private void TextBoxLastName_TextChanged(object sender, EventArgs e)
        {
            PersonClass.DtPerson.Columns["LastName"].ReadOnly = false;  // Make the LastName column editable, so that we can change it when we select a different category from the combo box
            PersonClass.DtPerson.Rows[0]["LastName"] = TextBoxLastName.Text;
            PersonClass.PersonTblChanged = 1;  // Set flag to indicate that the person table has been changed
        }

        private void TextBoxPreferredName_TextChanged(object sender, EventArgs e)
        {
            PersonClass.DtPerson.Columns["PreferredName"].ReadOnly = false;  // Make the PreferredName column editable
            PersonClass.DtPerson.Rows[0]["PreferredName"] = TextBoxPreferredName.Text;
            PersonClass.PersonTblChanged = 1;  // Set flag to indicate that the person table has been changed
        }

        private void TextBoxFirstName_TextChanged_1(object sender, EventArgs e)
        {
            PersonClass.DtPerson.Columns["FirstName"].ReadOnly = false;  // Make the FirstName column editable
            PersonClass.DtPerson.Rows[0]["FirstName"] = TextBoxFirstName.Text;
            PersonClass.PersonTblChanged = 1;  // Set flag to indicate that the person table has been changed
        }


        private void TextBoxMobile_TextChanged(object sender, EventArgs e)
        {
            PersonClass.DtPerson.Columns["Mobile"].ReadOnly = false;  // Make the Mobile column editable
            PersonClass.DtPerson.Rows[0]["Mobile"] = TextBoxMobile.Text;
            PersonClass.PersonTblChanged = 1;  // Set flag to indicate that the person table has been changed
        }

        private void TextBoxEmail_TextChanged(object sender, EventArgs e)
        {
            PersonClass.DtPerson.Columns["Email"].ReadOnly = false;  // Make the Email column editable
            PersonClass.DtPerson.Rows[0]["Email"] = TextBoxEmail.Text;
            PersonClass.PersonTblChanged = 1;  // Set flag to indicate that the person table has been changed
        }

        private void ListBoxGender_SelectedIndexChanged(object sender, EventArgs e)
        {
            PersonClass.DtPerson.Columns["Gender"].ReadOnly = false;  // Make the Gender column editable
            PersonClass.DtPerson.Rows[0]["Gender"] = ListBoxGender.SelectedItem.ToString();
            PersonClass.PersonTblChanged = 1;  // Set flag to indicate that the person table has been changed
        }

        private void TextBoxDOB_TextChanged(object sender, EventArgs e)
        {
            PersonClass.DtPerson.Columns["DOB_YYYYMMDD"].ReadOnly = false;  // Make the DOB column editable
            PersonClass.DtPerson.Rows[0]["DOB_YYYYMMDD"] = TextBoxDOB.Text;
            PersonClass.PersonTblChanged = 1;  // Set flag to indicate that the person table has been changed
        }

        private void TextBoxCreated_TextChanged(object sender, EventArgs e)
        {
            PersonClass.DtPerson.Columns["Created_YYYYMMDD"].ReadOnly = false;  // Make the Created column editable
            PersonClass.DtPerson.Rows[0]["Created_YYYYMMDD"] = TextBoxCreated.Text;
            PersonClass.PersonTblChanged = 1;  // Set flag to indicate that the person table has been changed
        }

        private void TextBoxInactivated_TextChanged(object sender, EventArgs e)
        {
            PersonClass.DtPerson.Columns["Inactivated_YYYYMMDD"].ReadOnly = false;  // Make the Inactivated column editable
            PersonClass.DtPerson.Rows[0]["Inactivated_YYYYMMDD"] = TextBoxInactivated.Text;
            PersonClass.PersonTblChanged = 1;  // Set flag to indicate that the person table has been changed
        }

        private void ComboBoxCategory_DropDownClosed(object sender, EventArgs e)
        {
            PersonClass.DtPerson.Columns["FK_ID_PersonType"].ReadOnly = false;  // Make the FK_ID_PersonType column editable, so that we can change it when we select a different category from the combo box
            PersonClass.DtPerson.Rows[0]["FK_ID_PersonType"] = Convert.ToInt32(ComboBoxCategory.SelectedValue);
            PersonClass.PersonTblChanged = 1;  // Set flag to indicate that the person table has been changed, so that we know to update it when we click the save button
        }

        private void TextBoxMobile_TextChanged_1(object sender, EventArgs e)
        {
            PersonClass.DtPerson.Columns["Mobile"].ReadOnly = false;  // Make the FK_ID_PersonType column editable, so that we can change it when we select a different category from the combo box
            PersonClass.DtPerson.Rows[0]["Mobile"] = TextBoxMobile.Text;
            PersonClass.PersonTblChanged = 1;  // Set flag to indicate that the person table has been changed, so that we know to update it when we click the save button
        }


        //************** END Get Changes


    }
}
