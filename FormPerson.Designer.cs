namespace ACS
{
    partial class FormPerson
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPerson));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.TextBoxLNameFrom = new System.Windows.Forms.TextBox();
            this.TextBoxPrefNameFrom = new System.Windows.Forms.TextBox();
            this.TextBoxMobileFrom = new System.Windows.Forms.TextBox();
            this.TextBoxEmailFrom = new System.Windows.Forms.TextBox();
            this.TextBoxTownFrom = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.TextBoxTownTo = new System.Windows.Forms.TextBox();
            this.TextBoxEmailTo = new System.Windows.Forms.TextBox();
            this.TextBoxMobileTo = new System.Windows.Forms.TextBox();
            this.TextBoxPrefNameTo = new System.Windows.Forms.TextBox();
            this.TextBoxLNameTo = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.DgvPerson = new System.Windows.Forms.DataGridView();
            this.buttonExit = new System.Windows.Forms.Button();
            this.ComboBox1 = new System.Windows.Forms.ComboBox();
            this.buttonUpdate = new System.Windows.Forms.Button();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.BtnStartOver = new System.Windows.Forms.Button();
            this.checkBoxNoInactivated = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.DgvPerson)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(94, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "LastName";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(401, 49);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(191, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "Preferred First Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(1003, 50);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 25);
            this.label3.TabIndex = 4;
            this.label3.Text = "Email";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(1323, 49);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "Mobile";
            // 
            // TextBoxLNameFrom
            // 
            this.TextBoxLNameFrom.Location = new System.Drawing.Point(59, 76);
            this.TextBoxLNameFrom.Name = "TextBoxLNameFrom";
            this.TextBoxLNameFrom.Size = new System.Drawing.Size(316, 30);
            this.TextBoxLNameFrom.TabIndex = 5;
            this.TextBoxLNameFrom.TextChanged += new System.EventHandler(this.TextBoxLNameFrom_TextChanged);
            this.TextBoxLNameFrom.KeyUp += new System.Windows.Forms.KeyEventHandler(this.TextBoxLNameFrom_KeyUp);
            // 
            // TextBoxPrefNameFrom
            // 
            this.TextBoxPrefNameFrom.Location = new System.Drawing.Point(381, 76);
            this.TextBoxPrefNameFrom.Name = "TextBoxPrefNameFrom";
            this.TextBoxPrefNameFrom.Size = new System.Drawing.Size(210, 30);
            this.TextBoxPrefNameFrom.TabIndex = 6;
            // 
            // TextBoxMobileFrom
            // 
            this.TextBoxMobileFrom.Location = new System.Drawing.Point(1301, 76);
            this.TextBoxMobileFrom.Name = "TextBoxMobileFrom";
            this.TextBoxMobileFrom.Size = new System.Drawing.Size(120, 30);
            this.TextBoxMobileFrom.TabIndex = 7;
            // 
            // TextBoxEmailFrom
            // 
            this.TextBoxEmailFrom.Location = new System.Drawing.Point(924, 76);
            this.TextBoxEmailFrom.Name = "TextBoxEmailFrom";
            this.TextBoxEmailFrom.Size = new System.Drawing.Size(365, 30);
            this.TextBoxEmailFrom.TabIndex = 8;
            // 
            // TextBoxTownFrom
            // 
            this.TextBoxTownFrom.Location = new System.Drawing.Point(599, 76);
            this.TextBoxTownFrom.Name = "TextBoxTownFrom";
            this.TextBoxTownFrom.Size = new System.Drawing.Size(315, 30);
            this.TextBoxTownFrom.TabIndex = 10;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(642, 49);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(61, 25);
            this.label5.TabIndex = 9;
            this.label5.Text = "Town";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(2, 76);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 25);
            this.label6.TabIndex = 11;
            this.label6.Text = "From";
            // 
            // TextBoxTownTo
            // 
            this.TextBoxTownTo.Location = new System.Drawing.Point(599, 116);
            this.TextBoxTownTo.Name = "TextBoxTownTo";
            this.TextBoxTownTo.Size = new System.Drawing.Size(315, 30);
            this.TextBoxTownTo.TabIndex = 16;
            // 
            // TextBoxEmailTo
            // 
            this.TextBoxEmailTo.Location = new System.Drawing.Point(924, 116);
            this.TextBoxEmailTo.Name = "TextBoxEmailTo";
            this.TextBoxEmailTo.Size = new System.Drawing.Size(365, 30);
            this.TextBoxEmailTo.TabIndex = 15;
            // 
            // TextBoxMobileTo
            // 
            this.TextBoxMobileTo.Location = new System.Drawing.Point(1301, 116);
            this.TextBoxMobileTo.Name = "TextBoxMobileTo";
            this.TextBoxMobileTo.Size = new System.Drawing.Size(120, 30);
            this.TextBoxMobileTo.TabIndex = 14;
            // 
            // TextBoxPrefNameTo
            // 
            this.TextBoxPrefNameTo.Location = new System.Drawing.Point(381, 116);
            this.TextBoxPrefNameTo.Name = "TextBoxPrefNameTo";
            this.TextBoxPrefNameTo.Size = new System.Drawing.Size(210, 30);
            this.TextBoxPrefNameTo.TabIndex = 13;
            // 
            // TextBoxLNameTo
            // 
            this.TextBoxLNameTo.Location = new System.Drawing.Point(59, 116);
            this.TextBoxLNameTo.Name = "TextBoxLNameTo";
            this.TextBoxLNameTo.Size = new System.Drawing.Size(316, 30);
            this.TextBoxLNameTo.TabIndex = 12;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(2, 116);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(36, 25);
            this.label16.TabIndex = 17;
            this.label16.Text = "To";
            // 
            // DgvPerson
            // 
            this.DgvPerson.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvPerson.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.DgvPerson.Location = new System.Drawing.Point(0, 224);
            this.DgvPerson.MultiSelect = false;
            this.DgvPerson.Name = "DgvPerson";
            this.DgvPerson.RowHeadersVisible = false;
            this.DgvPerson.RowHeadersWidth = 51;
            this.DgvPerson.Size = new System.Drawing.Size(1584, 550);
            this.DgvPerson.TabIndex = 19;
            this.DgvPerson.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvPerson_CellDoubleClick);
            // 
            // buttonExit
            // 
            this.buttonExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.buttonExit.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.buttonExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonExit.ForeColor = System.Drawing.Color.Red;
            this.buttonExit.Location = new System.Drawing.Point(393, 14);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(80, 28);
            this.buttonExit.TabIndex = 36;
            this.buttonExit.Text = "Exit";
            this.buttonExit.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.buttonExit.UseVisualStyleBackColor = false;
            this.buttonExit.Click += new System.EventHandler(this.ButtonExit_Click);
            // 
            // ComboBox1
            // 
            this.ComboBox1.FormattingEnabled = true;
            this.ComboBox1.Items.AddRange(new object[] {
            "Order By LastName, PreferredName",
            "Order By LastName, PreferredName desc",
            "Order By Town, LastName, PreferredName",
            "Order By Town, LastName, PreferredName desc",
            "Order By CREATED_YYYYMMDD",
            "Order By CREATED_YYYYMMDD desc",
            "Order By DOB_YYYYMMDD",
            "Order By DOB_YYYYMMDD desc"});
            this.ComboBox1.Location = new System.Drawing.Point(59, 155);
            this.ComboBox1.Name = "ComboBox1";
            this.ComboBox1.Size = new System.Drawing.Size(595, 33);
            this.ComboBox1.TabIndex = 37;
            this.ComboBox1.Text = "Order By LastName, PreferredName";
            this.ComboBox1.DropDownClosed += new System.EventHandler(this.ComboBox1_DropDownClosed);
            // 
            // buttonUpdate
            // 
            this.buttonUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.buttonUpdate.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.buttonUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonUpdate.Location = new System.Drawing.Point(156, 14);
            this.buttonUpdate.Name = "buttonUpdate";
            this.buttonUpdate.Size = new System.Drawing.Size(80, 28);
            this.buttonUpdate.TabIndex = 38;
            this.buttonUpdate.Text = "Update";
            this.buttonUpdate.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.buttonUpdate.UseVisualStyleBackColor = false;
            this.buttonUpdate.Click += new System.EventHandler(this.ButtonUpdate_Click);
            // 
            // buttonAdd
            // 
            this.buttonAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.buttonAdd.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.buttonAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonAdd.Location = new System.Drawing.Point(59, 14);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(80, 28);
            this.buttonAdd.TabIndex = 39;
            this.buttonAdd.Text = "Add";
            this.buttonAdd.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.buttonAdd.UseVisualStyleBackColor = false;
            this.buttonAdd.Click += new System.EventHandler(this.ButtonAdd_Click);
            // 
            // BtnStartOver
            // 
            this.BtnStartOver.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.BtnStartOver.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.BtnStartOver.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnStartOver.Location = new System.Drawing.Point(265, 14);
            this.BtnStartOver.Name = "BtnStartOver";
            this.BtnStartOver.Size = new System.Drawing.Size(110, 28);
            this.BtnStartOver.TabIndex = 41;
            this.BtnStartOver.Text = "StartOver";
            this.BtnStartOver.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.BtnStartOver.UseVisualStyleBackColor = false;
            this.BtnStartOver.Click += new System.EventHandler(this.BtnStartOver_Click);
            // 
            // checkBoxNoInactivated
            // 
            this.checkBoxNoInactivated.AutoSize = true;
            this.checkBoxNoInactivated.Location = new System.Drawing.Point(711, 157);
            this.checkBoxNoInactivated.Name = "checkBoxNoInactivated";
            this.checkBoxNoInactivated.Size = new System.Drawing.Size(203, 29);
            this.checkBoxNoInactivated.TabIndex = 42;
            this.checkBoxNoInactivated.Text = "Exclude Inactivated";
            this.checkBoxNoInactivated.UseVisualStyleBackColor = true;
            // 
            // FormPerson
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1584, 774);
            this.Controls.Add(this.checkBoxNoInactivated);
            this.Controls.Add(this.BtnStartOver);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.buttonUpdate);
            this.Controls.Add(this.ComboBox1);
            this.Controls.Add(this.buttonExit);
            this.Controls.Add(this.DgvPerson);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.TextBoxTownTo);
            this.Controls.Add(this.TextBoxEmailTo);
            this.Controls.Add(this.TextBoxMobileTo);
            this.Controls.Add(this.TextBoxPrefNameTo);
            this.Controls.Add(this.TextBoxLNameTo);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.TextBoxTownFrom);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.TextBoxEmailFrom);
            this.Controls.Add(this.TextBoxMobileFrom);
            this.Controls.Add(this.TextBoxPrefNameFrom);
            this.Controls.Add(this.TextBoxLNameFrom);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = new System.Drawing.Point(100, 100);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1600, 700);
            this.Name = "FormPerson";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Person Information";
            this.Load += new System.EventHandler(this.FormPerson_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DgvPerson)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox TextBoxLNameFrom;
        private System.Windows.Forms.TextBox TextBoxPrefNameFrom;
        private System.Windows.Forms.TextBox TextBoxMobileFrom;
        private System.Windows.Forms.TextBox TextBoxEmailFrom;
        private System.Windows.Forms.TextBox TextBoxTownFrom;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox TextBoxTownTo;
        private System.Windows.Forms.TextBox TextBoxEmailTo;
        private System.Windows.Forms.TextBox TextBoxMobileTo;
        private System.Windows.Forms.TextBox TextBoxPrefNameTo;
        private System.Windows.Forms.TextBox TextBoxLNameTo;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.DataGridView DgvPerson;
        private System.Windows.Forms.Button buttonExit;
        private System.Windows.Forms.ComboBox ComboBox1;
        private System.Windows.Forms.Button buttonUpdate;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Button BtnStartOver;
        private System.Windows.Forms.CheckBox checkBoxNoInactivated;
    }
}

