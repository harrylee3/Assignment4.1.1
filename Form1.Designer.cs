namespace Assignment4._1._1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            firstNameTextBox = new TextBox();
            lastNameTextBox = new TextBox();
            mobileNumTextBox = new TextBox();
            workNumTextBox = new TextBox();
            addressTextBox = new TextBox();
            searchTextBox = new TextBox();
            firstNameLabel = new Label();
            lastNameLabel = new Label();
            mobileNumberLabel = new Label();
            workNumberLabel = new Label();
            addressLabel = new Label();
            searchLabel = new Label();
            addPersonButton = new Button();
            deletePersonButton = new Button();
            searchPersonButton = new Button();
            resultLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 82;
            dataGridView1.Size = new Size(878, 1276);
            dataGridView1.TabIndex = 0;
            // 
            // firstNameTextBox
            // 
            firstNameTextBox.Location = new Point(896, 104);
            firstNameTextBox.Name = "firstNameTextBox";
            firstNameTextBox.Size = new Size(565, 39);
            firstNameTextBox.TabIndex = 1;
            // 
            // lastNameTextBox
            // 
            lastNameTextBox.Location = new Point(896, 234);
            lastNameTextBox.Name = "lastNameTextBox";
            lastNameTextBox.Size = new Size(565, 39);
            lastNameTextBox.TabIndex = 2;
            // 
            // mobileNumTextBox
            // 
            mobileNumTextBox.Location = new Point(896, 468);
            mobileNumTextBox.Name = "mobileNumTextBox";
            mobileNumTextBox.Size = new Size(565, 39);
            mobileNumTextBox.TabIndex = 3;
            // 
            // workNumTextBox
            // 
            workNumTextBox.Location = new Point(896, 594);
            workNumTextBox.Name = "workNumTextBox";
            workNumTextBox.Size = new Size(567, 39);
            workNumTextBox.TabIndex = 4;
            // 
            // addressTextBox
            // 
            addressTextBox.Location = new Point(896, 353);
            addressTextBox.Name = "addressTextBox";
            addressTextBox.Size = new Size(565, 39);
            addressTextBox.TabIndex = 5;
            // 
            // searchTextBox
            // 
            searchTextBox.Location = new Point(896, 1154);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.Size = new Size(565, 39);
            searchTextBox.TabIndex = 6;
            // 
            // firstNameLabel
            // 
            firstNameLabel.AutoSize = true;
            firstNameLabel.Location = new Point(1101, 56);
            firstNameLabel.Name = "firstNameLabel";
            firstNameLabel.Size = new Size(129, 32);
            firstNameLabel.TabIndex = 7;
            firstNameLabel.Text = "First Name";
            // 
            // lastNameLabel
            // 
            lastNameLabel.AutoSize = true;
            lastNameLabel.Location = new Point(1101, 178);
            lastNameLabel.Name = "lastNameLabel";
            lastNameLabel.Size = new Size(126, 32);
            lastNameLabel.TabIndex = 8;
            lastNameLabel.Text = "Last Name";
            // 
            // mobileNumberLabel
            // 
            mobileNumberLabel.AutoSize = true;
            mobileNumberLabel.Location = new Point(1037, 412);
            mobileNumberLabel.Name = "mobileNumberLabel";
            mobileNumberLabel.Size = new Size(259, 32);
            mobileNumberLabel.TabIndex = 9;
            mobileNumberLabel.Text = "Mobile Phone Number";
            // 
            // workNumberLabel
            // 
            workNumberLabel.AutoSize = true;
            workNumberLabel.Location = new Point(1046, 529);
            workNumberLabel.Name = "workNumberLabel";
            workNumberLabel.Size = new Size(239, 32);
            workNumberLabel.TabIndex = 10;
            workNumberLabel.Text = "Work Phone Number";
            // 
            // addressLabel
            // 
            addressLabel.AutoSize = true;
            addressLabel.Location = new Point(1119, 295);
            addressLabel.Name = "addressLabel";
            addressLabel.Size = new Size(98, 32);
            addressLabel.TabIndex = 11;
            addressLabel.Text = "Address";
            // 
            // searchLabel
            // 
            searchLabel.AutoSize = true;
            searchLabel.Location = new Point(1119, 1095);
            searchLabel.Name = "searchLabel";
            searchLabel.Size = new Size(85, 32);
            searchLabel.TabIndex = 12;
            searchLabel.Text = "Search";
            // 
            // addPersonButton
            // 
            addPersonButton.Location = new Point(941, 689);
            addPersonButton.Name = "addPersonButton";
            addPersonButton.Size = new Size(150, 46);
            addPersonButton.TabIndex = 13;
            addPersonButton.Text = "Add";
            addPersonButton.UseVisualStyleBackColor = true;
            addPersonButton.Click += addPersonButton_Click;
            // 
            // deletePersonButton
            // 
            deletePersonButton.Location = new Point(1256, 689);
            deletePersonButton.Name = "deletePersonButton";
            deletePersonButton.Size = new Size(150, 46);
            deletePersonButton.TabIndex = 14;
            deletePersonButton.Text = "Delete";
            deletePersonButton.UseVisualStyleBackColor = true;
            deletePersonButton.Click += deletePersonButton_Click;
            // 
            // searchPersonButton
            // 
            searchPersonButton.Location = new Point(1091, 1222);
            searchPersonButton.Name = "searchPersonButton";
            searchPersonButton.Size = new Size(150, 46);
            searchPersonButton.TabIndex = 15;
            searchPersonButton.Text = "Search";
            searchPersonButton.UseVisualStyleBackColor = true;
            searchPersonButton.Click += searchPersonButton_Click;
            // 
            // resultLabel
            // 
            resultLabel.AutoSize = true;
            resultLabel.Location = new Point(998, 901);
            resultLabel.Name = "resultLabel";
            resultLabel.Size = new Size(0, 32);
            resultLabel.TabIndex = 16;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1473, 1300);
            Controls.Add(resultLabel);
            Controls.Add(searchPersonButton);
            Controls.Add(deletePersonButton);
            Controls.Add(addPersonButton);
            Controls.Add(searchLabel);
            Controls.Add(addressLabel);
            Controls.Add(workNumberLabel);
            Controls.Add(mobileNumberLabel);
            Controls.Add(lastNameLabel);
            Controls.Add(firstNameLabel);
            Controls.Add(searchTextBox);
            Controls.Add(addressTextBox);
            Controls.Add(workNumTextBox);
            Controls.Add(mobileNumTextBox);
            Controls.Add(lastNameTextBox);
            Controls.Add(firstNameTextBox);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private TextBox firstNameTextBox;
        private TextBox lastNameTextBox;
        private TextBox mobileNumTextBox;
        private TextBox workNumTextBox;
        private TextBox addressTextBox;
        private TextBox searchTextBox;
        private Label firstNameLabel;
        private Label lastNameLabel;
        private Label mobileNumberLabel;
        private Label workNumberLabel;
        private Label addressLabel;
        private Label searchLabel;
        private Button addPersonButton;
        private Button deletePersonButton;
        private Button searchPersonButton;
        private Label resultLabel;
    }
}
