namespace ACS
{
    partial class FormPersonEdit
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.Label labelStreetName;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPersonEdit));
            this.ButtonSave = new System.Windows.Forms.Button();
            this.TextBoxLastName = new System.Windows.Forms.TextBox();
            this.LabelLastName = new System.Windows.Forms.Label();
            this.LabelPreferredName = new System.Windows.Forms.Label();
            this.TextBoxPreferredName = new System.Windows.Forms.TextBox();
            this.TextBoxFirstName = new System.Windows.Forms.TextBox();
            this.LabelFirstNames = new System.Windows.Forms.Label();
            this.TextBoxTown = new System.Windows.Forms.TextBox();
            this.labelTown = new System.Windows.Forms.Label();
            this.labelFlat_Floor = new System.Windows.Forms.Label();
            this.TextBoxFlat_Floor = new System.Windows.Forms.TextBox();
            this.TextBoxStreetName = new System.Windows.Forms.TextBox();
            this.TextBoxStateCode = new System.Windows.Forms.TextBox();
            this.TextBoxPostCode = new System.Windows.Forms.TextBox();
            this.ButtonDelete = new System.Windows.Forms.Button();
            this.ButtonExit = new System.Windows.Forms.Button();
            this.TextBoxEmail = new System.Windows.Forms.TextBox();
            this.LabelFMobile = new System.Windows.Forms.Label();
            this.LabelEmail = new System.Windows.Forms.Label();
            this.LabelGender = new System.Windows.Forms.Label();
            this.ListBoxGender = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Label_PClass = new System.Windows.Forms.Label();
            this.LabelDOB = new System.Windows.Forms.Label();
            this.TextBoxDOB = new System.Windows.Forms.TextBox();
            this.TextBoxCreated = new System.Windows.Forms.TextBox();
            this.LabelCreated = new System.Windows.Forms.Label();
            this.TextBoxInactivated = new System.Windows.Forms.TextBox();
            this.LabelInactive = new System.Windows.Forms.Label();
            this.TextBoxStreetType = new System.Windows.Forms.TextBox();
            this.TextBoxNumberOnStreet = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.ComboBoxCategory = new System.Windows.Forms.ComboBox();
            this.TextBoxMobile = new System.Windows.Forms.TextBox();
            labelStreetName = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // labelStreetName
            // 
            labelStreetName.Location = new System.Drawing.Point(101, 404);
            labelStreetName.Name = "labelStreetName";
            labelStreetName.Size = new System.Drawing.Size(60, 20);
            labelStreetName.TabIndex = 0;
            labelStreetName.Text = "Street";
            // 
            // ButtonSave
            // 
            this.ButtonSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ButtonSave.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.ButtonSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ButtonSave.Location = new System.Drawing.Point(26, 12);
            this.ButtonSave.Name = "ButtonSave";
            this.ButtonSave.Size = new System.Drawing.Size(60, 28);
            this.ButtonSave.TabIndex = 15;
            this.ButtonSave.Text = "Save";
            this.ButtonSave.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.ButtonSave.UseVisualStyleBackColor = false;
            this.ButtonSave.Click += new System.EventHandler(this.ButtonSave_Click);
            // 
            // TextBoxLastName
            // 
            this.TextBoxLastName.Location = new System.Drawing.Point(170, 60);
            this.TextBoxLastName.Name = "TextBoxLastName";
            this.TextBoxLastName.Size = new System.Drawing.Size(300, 30);
            this.TextBoxLastName.TabIndex = 2;
            this.TextBoxLastName.TextChanged += new System.EventHandler(this.TextBoxLastName_TextChanged);
            // 
            // LabelLastName
            // 
            this.LabelLastName.Location = new System.Drawing.Point(35, 63);
            this.LabelLastName.Name = "LabelLastName";
            this.LabelLastName.Size = new System.Drawing.Size(86, 20);
            this.LabelLastName.TabIndex = 0;
            this.LabelLastName.Text = "Last Name";
            // 
            // LabelPreferredName
            // 
            this.LabelPreferredName.Location = new System.Drawing.Point(35, 113);
            this.LabelPreferredName.Name = "LabelPreferredName";
            this.LabelPreferredName.Size = new System.Drawing.Size(121, 20);
            this.LabelPreferredName.TabIndex = 0;
            this.LabelPreferredName.Text = "Preferred Name";
            // 
            // TextBoxPreferredName
            // 
            this.TextBoxPreferredName.Location = new System.Drawing.Point(170, 110);
            this.TextBoxPreferredName.Name = "TextBoxPreferredName";
            this.TextBoxPreferredName.Size = new System.Drawing.Size(300, 30);
            this.TextBoxPreferredName.TabIndex = 3;
            this.TextBoxPreferredName.TextChanged += new System.EventHandler(this.TextBoxPreferredName_TextChanged);
            // 
            // TextBoxFirstName
            // 
            this.TextBoxFirstName.Location = new System.Drawing.Point(170, 160);
            this.TextBoxFirstName.Name = "TextBoxFirstName";
            this.TextBoxFirstName.Size = new System.Drawing.Size(300, 30);
            this.TextBoxFirstName.TabIndex = 2;
            this.TextBoxFirstName.TextChanged += new System.EventHandler(this.TextBoxFirstName_TextChanged_1);
            // 
            // LabelFirstNames
            // 
            this.LabelFirstNames.Location = new System.Drawing.Point(35, 163);
            this.LabelFirstNames.Name = "LabelFirstNames";
            this.LabelFirstNames.Size = new System.Drawing.Size(94, 20);
            this.LabelFirstNames.TabIndex = 0;
            this.LabelFirstNames.Text = "First Names";
            // 
            // TextBoxTown
            // 
            this.TextBoxTown.Location = new System.Drawing.Point(170, 454);
            this.TextBoxTown.Name = "TextBoxTown";
            this.TextBoxTown.Size = new System.Drawing.Size(348, 30);
            this.TextBoxTown.TabIndex = 8;
            // 
            // labelTown
            // 
            this.labelTown.Location = new System.Drawing.Point(53, 457);
            this.labelTown.Name = "labelTown";
            this.labelTown.Size = new System.Drawing.Size(103, 20);
            this.labelTown.TabIndex = 0;
            this.labelTown.Text = "Town Suburb";
            // 
            // labelFlat_Floor
            // 
            this.labelFlat_Floor.AutoSize = true;
            this.labelFlat_Floor.Location = new System.Drawing.Point(266, 357);
            this.labelFlat_Floor.Name = "labelFlat_Floor";
            this.labelFlat_Floor.Size = new System.Drawing.Size(115, 25);
            this.labelFlat_Floor.TabIndex = 0;
            this.labelFlat_Floor.Text = "Flat or Floor";
            // 
            // TextBoxFlat_Floor
            // 
            this.TextBoxFlat_Floor.Location = new System.Drawing.Point(390, 354);
            this.TextBoxFlat_Floor.Name = "TextBoxFlat_Floor";
            this.TextBoxFlat_Floor.Size = new System.Drawing.Size(114, 30);
            this.TextBoxFlat_Floor.TabIndex = 3;
            // 
            // TextBoxStreetName
            // 
            this.TextBoxStreetName.Location = new System.Drawing.Point(170, 404);
            this.TextBoxStreetName.Name = "TextBoxStreetName";
            this.TextBoxStreetName.Size = new System.Drawing.Size(190, 30);
            this.TextBoxStreetName.TabIndex = 9;
            // 
            // TextBoxStateCode
            // 
            this.TextBoxStateCode.Location = new System.Drawing.Point(170, 502);
            this.TextBoxStateCode.Name = "TextBoxStateCode";
            this.TextBoxStateCode.Size = new System.Drawing.Size(72, 30);
            this.TextBoxStateCode.TabIndex = 7;
            // 
            // TextBoxPostCode
            // 
            this.TextBoxPostCode.Location = new System.Drawing.Point(270, 502);
            this.TextBoxPostCode.Name = "TextBoxPostCode";
            this.TextBoxPostCode.ReadOnly = true;
            this.TextBoxPostCode.Size = new System.Drawing.Size(72, 30);
            this.TextBoxPostCode.TabIndex = 0;
            // 
            // ButtonDelete
            // 
            this.ButtonDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ButtonDelete.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.ButtonDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ButtonDelete.Location = new System.Drawing.Point(92, 12);
            this.ButtonDelete.Name = "ButtonDelete";
            this.ButtonDelete.Size = new System.Drawing.Size(72, 28);
            this.ButtonDelete.TabIndex = 17;
            this.ButtonDelete.Text = "Delete";
            this.ButtonDelete.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.ButtonDelete.UseVisualStyleBackColor = false;
            // 
            // ButtonExit
            // 
            this.ButtonExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ButtonExit.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.ButtonExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ButtonExit.ForeColor = System.Drawing.Color.Red;
            this.ButtonExit.Location = new System.Drawing.Point(187, 12);
            this.ButtonExit.Name = "ButtonExit";
            this.ButtonExit.Size = new System.Drawing.Size(80, 28);
            this.ButtonExit.TabIndex = 16;
            this.ButtonExit.Text = "Exit";
            this.ButtonExit.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.ButtonExit.UseVisualStyleBackColor = false;
            this.ButtonExit.Click += new System.EventHandler(this.ButtonExit_Click_1);
            // 
            // TextBoxEmail
            // 
            this.TextBoxEmail.Location = new System.Drawing.Point(170, 255);
            this.TextBoxEmail.Name = "TextBoxEmail";
            this.TextBoxEmail.Size = new System.Drawing.Size(561, 30);
            this.TextBoxEmail.TabIndex = 6;
            this.TextBoxEmail.TextChanged += new System.EventHandler(this.TextBoxEmail_TextChanged);
            // 
            // LabelFMobile
            // 
            this.LabelFMobile.Location = new System.Drawing.Point(35, 214);
            this.LabelFMobile.Name = "LabelFMobile";
            this.LabelFMobile.Size = new System.Drawing.Size(55, 20);
            this.LabelFMobile.TabIndex = 0;
            this.LabelFMobile.Text = "Mobile";
            // 
            // LabelEmail
            // 
            this.LabelEmail.Location = new System.Drawing.Point(35, 258);
            this.LabelEmail.Name = "LabelEmail";
            this.LabelEmail.Size = new System.Drawing.Size(48, 20);
            this.LabelEmail.TabIndex = 0;
            this.LabelEmail.Text = "Email";
            // 
            // LabelGender
            // 
            this.LabelGender.Location = new System.Drawing.Point(634, 351);
            this.LabelGender.Name = "LabelGender";
            this.LabelGender.Size = new System.Drawing.Size(63, 20);
            this.LabelGender.TabIndex = 0;
            this.LabelGender.Text = "Gender";
            // 
            // ListBoxGender
            // 
            this.ListBoxGender.FormattingEnabled = true;
            this.ListBoxGender.IntegralHeight = false;
            this.ListBoxGender.ItemHeight = 25;
            this.ListBoxGender.Items.AddRange(new object[] {
            "M",
            "F",
            "N"});
            this.ListBoxGender.Location = new System.Drawing.Point(767, 351);
            this.ListBoxGender.MinimumSize = new System.Drawing.Size(4, 27);
            this.ListBoxGender.Name = "ListBoxGender";
            this.ListBoxGender.Size = new System.Drawing.Size(65, 27);
            this.ListBoxGender.TabIndex = 10;
            this.ListBoxGender.SelectedIndexChanged += new System.EventHandler(this.ListBoxGender_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(863, 351);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(255, 25);
            this.label1.TabIndex = 65;
            this.label1.Text = "Female, Male, Not Available";
            // 
            // Label_PClass
            // 
            this.Label_PClass.AutoSize = true;
            this.Label_PClass.Location = new System.Drawing.Point(535, 16);
            this.Label_PClass.Name = "Label_PClass";
            this.Label_PClass.Size = new System.Drawing.Size(92, 25);
            this.Label_PClass.TabIndex = 66;
            this.Label_PClass.Text = "Category";
            // 
            // LabelDOB
            // 
            this.LabelDOB.Location = new System.Drawing.Point(634, 401);
            this.LabelDOB.Name = "LabelDOB";
            this.LabelDOB.Size = new System.Drawing.Size(107, 20);
            this.LabelDOB.TabIndex = 0;
            this.LabelDOB.Text = "Date of birth";
            // 
            // TextBoxDOB
            // 
            this.TextBoxDOB.Location = new System.Drawing.Point(767, 398);
            this.TextBoxDOB.Name = "TextBoxDOB";
            this.TextBoxDOB.Size = new System.Drawing.Size(152, 30);
            this.TextBoxDOB.TabIndex = 11;
            this.TextBoxDOB.TextChanged += new System.EventHandler(this.TextBoxDOB_TextChanged);
            // 
            // TextBoxCreated
            // 
            this.TextBoxCreated.Location = new System.Drawing.Point(767, 448);
            this.TextBoxCreated.Name = "TextBoxCreated";
            this.TextBoxCreated.Size = new System.Drawing.Size(152, 30);
            this.TextBoxCreated.TabIndex = 12;
            this.TextBoxCreated.TextChanged += new System.EventHandler(this.TextBoxCreated_TextChanged);
            // 
            // LabelCreated
            // 
            this.LabelCreated.Location = new System.Drawing.Point(634, 451);
            this.LabelCreated.Name = "LabelCreated";
            this.LabelCreated.Size = new System.Drawing.Size(97, 20);
            this.LabelCreated.TabIndex = 0;
            this.LabelCreated.Text = "Created";
            // 
            // TextBoxInactivated
            // 
            this.TextBoxInactivated.Location = new System.Drawing.Point(767, 498);
            this.TextBoxInactivated.Name = "TextBoxInactivated";
            this.TextBoxInactivated.Size = new System.Drawing.Size(152, 30);
            this.TextBoxInactivated.TabIndex = 13;
            this.TextBoxInactivated.TextChanged += new System.EventHandler(this.TextBoxInactivated_TextChanged);
            // 
            // LabelInactive
            // 
            this.LabelInactive.Location = new System.Drawing.Point(634, 501);
            this.LabelInactive.Name = "LabelInactive";
            this.LabelInactive.Size = new System.Drawing.Size(107, 20);
            this.LabelInactive.TabIndex = 0;
            this.LabelInactive.Text = "Inactivated";
            // 
            // TextBoxStreetType
            // 
            this.TextBoxStreetType.Location = new System.Drawing.Point(390, 401);
            this.TextBoxStreetType.Name = "TextBoxStreetType";
            this.TextBoxStreetType.ReadOnly = true;
            this.TextBoxStreetType.Size = new System.Drawing.Size(114, 30);
            this.TextBoxStreetType.TabIndex = 0;
            // 
            // TextBoxNumberOnStreet
            // 
            this.TextBoxNumberOnStreet.Location = new System.Drawing.Point(170, 354);
            this.TextBoxNumberOnStreet.Name = "TextBoxNumberOnStreet";
            this.TextBoxNumberOnStreet.Size = new System.Drawing.Size(56, 30);
            this.TextBoxNumberOnStreet.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(114, 357);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 25);
            this.label2.TabIndex = 74;
            this.label2.Text = "Num";
            // 
            // ComboBoxCategory
            // 
            this.ComboBoxCategory.FormattingEnabled = true;
            this.ComboBoxCategory.Location = new System.Drawing.Point(520, 63);
            this.ComboBoxCategory.Name = "ComboBoxCategory";
            this.ComboBoxCategory.Size = new System.Drawing.Size(125, 33);
            this.ComboBoxCategory.TabIndex = 76;
            this.ComboBoxCategory.DropDownClosed += new System.EventHandler(this.ComboBoxCategory_DropDownClosed);
            // 
            // TextBoxMobile
            // 
            this.TextBoxMobile.Location = new System.Drawing.Point(170, 209);
            this.TextBoxMobile.Name = "TextBoxMobile";
            this.TextBoxMobile.Size = new System.Drawing.Size(114, 30);
            this.TextBoxMobile.TabIndex = 77;
            this.TextBoxMobile.TextChanged += new System.EventHandler(this.TextBoxMobile_TextChanged_1);
            // 
            // FormPersonEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1284, 701);
            this.Controls.Add(this.TextBoxMobile);
            this.Controls.Add(this.ComboBoxCategory);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.TextBoxStreetType);
            this.Controls.Add(this.TextBoxInactivated);
            this.Controls.Add(this.LabelInactive);
            this.Controls.Add(this.TextBoxCreated);
            this.Controls.Add(this.LabelCreated);
            this.Controls.Add(this.TextBoxDOB);
            this.Controls.Add(this.LabelDOB);
            this.Controls.Add(this.Label_PClass);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ListBoxGender);
            this.Controls.Add(this.LabelGender);
            this.Controls.Add(this.LabelEmail);
            this.Controls.Add(this.TextBoxEmail);
            this.Controls.Add(this.LabelFMobile);
            this.Controls.Add(this.ButtonExit);
            this.Controls.Add(this.ButtonDelete);
            this.Controls.Add(this.TextBoxPostCode);
            this.Controls.Add(this.TextBoxStateCode);
            this.Controls.Add(labelStreetName);
            this.Controls.Add(this.TextBoxStreetName);
            this.Controls.Add(this.TextBoxTown);
            this.Controls.Add(this.labelTown);
            this.Controls.Add(this.TextBoxNumberOnStreet);
            this.Controls.Add(this.labelFlat_Floor);
            this.Controls.Add(this.TextBoxFlat_Floor);
            this.Controls.Add(this.TextBoxFirstName);
            this.Controls.Add(this.LabelFirstNames);
            this.Controls.Add(this.TextBoxPreferredName);
            this.Controls.Add(this.LabelPreferredName);
            this.Controls.Add(this.LabelLastName);
            this.Controls.Add(this.TextBoxLastName);
            this.Controls.Add(this.ButtonSave);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = new System.Drawing.Point(100, 100);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1278, 678);
            this.Name = "FormPersonEdit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Num";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button ButtonSave;
        private System.Windows.Forms.TextBox TextBoxLastName;
        private System.Windows.Forms.Label LabelLastName;
        private System.Windows.Forms.Label LabelPreferredName;
        private System.Windows.Forms.TextBox TextBoxPreferredName;
        private System.Windows.Forms.TextBox TextBoxFirstName;
        private System.Windows.Forms.Label LabelFirstNames;
        private System.Windows.Forms.TextBox TextBoxTown;
        private System.Windows.Forms.Label labelTown;
        private System.Windows.Forms.Label labelFlat_Floor;
        private System.Windows.Forms.TextBox TextBoxFlat_Floor;
        private System.Windows.Forms.TextBox TextBoxStreetName;
        private System.Windows.Forms.TextBox TextBoxStateCode;
        private System.Windows.Forms.TextBox TextBoxPostCode;
        private System.Windows.Forms.Button ButtonDelete;
        private System.Windows.Forms.Button ButtonExit;
        private System.Windows.Forms.TextBox TextBoxEmail;
        private System.Windows.Forms.Label LabelFMobile;
        private System.Windows.Forms.Label LabelEmail;
        private System.Windows.Forms.Label LabelGender;
        private System.Windows.Forms.ListBox ListBoxGender;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label Label_PClass;
        private System.Windows.Forms.Label LabelDOB;
        private System.Windows.Forms.TextBox TextBoxDOB;
        private System.Windows.Forms.TextBox TextBoxCreated;
        private System.Windows.Forms.Label LabelCreated;
        private System.Windows.Forms.TextBox TextBoxInactivated;
        private System.Windows.Forms.Label LabelInactive;
        protected System.Windows.Forms.TextBox TextBoxStreetType;
        private System.Windows.Forms.TextBox TextBoxNumberOnStreet;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox ComboBoxCategory;
        private System.Windows.Forms.TextBox TextBoxMobile;
    }
}