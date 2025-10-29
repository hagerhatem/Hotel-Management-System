using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AMRConnector;

namespace try_1_project.User_Control
{
    public partial class UserControCustomer : UserControl
    {
        DbConnector db;
        private string ID = "";

        public UserControCustomer()
        {
            InitializeComponent();
            db = new DbConnector(); 
        }
        public void Clear()
        {
            textBoxFirstName.Clear();
            textBoxLastName.Clear();
            textBoxPhone.Clear();
            textBoxEmailAddress.Clear();
            tabControlCustomer.SelectedTab = tabPageAddCustomer;
        }

        private void Clear1()
        {
            textBoxFirstName1.Clear();
            textBoxLastName1.Clear();
            textBoxPhone1.Clear();
            textBoxEmailAddress1.Clear();
            ID = "";
        }
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            bool check;
            if (textBoxFirstName.Text.Trim() == string.Empty || textBoxLastName.Text.Trim() == string.Empty
                || textBoxPhone.Text.Trim() == string.Empty || textBoxEmailAddress.Text.Trim() == string.Empty)
                MessageBox.Show("please fill out all fields.", "Require All Fields.", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
            {
                check = db.AddClient(textBoxFirstName.Text.Trim(), textBoxLastName.Text.Trim(),
                  textBoxPhone.Text.Trim(), textBoxEmailAddress.Text.Trim());
                if (check)
                    Clear();
            }
        }
        private void tabPageAddCustomer_Leave(object sender, EventArgs e)
        {
            Clear();
            Clear1();
        }
        private void tabPageSearchCustomer_Enter(object sender, EventArgs e)
        {
            db.DisplayAndSearch("SELECT * FROM Client_Table", dataGridViewCustomer);
        }

        private void tabPageSearchCustomer_Leave(object sender, EventArgs e)
        {
            textBoxSearchPhoneNo.Clear();
        }
        private void textBoxSearchPhoneNo_TextChanged(object sender, EventArgs e)
        {
            db.DisplayAndSearch("SELECT * FROM Client_Table WHERE Client_Phone Like '%" + textBoxSearchPhoneNo.Text + "%'", dataGridViewCustomer);

        }

       private void buttonUpdate_Click(object sender, EventArgs e)
        {
            bool check;
            if (ID != "")
            {
                if (textBoxFirstName1.Text.Trim() == string.Empty || textBoxLastName1.Text.Trim() == string.Empty
                || textBoxPhone1.Text.Trim() == string.Empty || textBoxEmailAddress1.Text.Trim() == string.Empty)
                    MessageBox.Show("please fill out all fields.", "Require all field.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                {
                    check = db.UpdateClient(ID, textBoxFirstName1.Text.Trim(),
                        textBoxLastName1.Text.Trim(), textBoxPhone1.Text.Trim(), textBoxEmailAddress1.Text.Trim());
                    if (check)
                        Clear1();
                }
            }
            else
                MessageBox.Show("please, First Select a row from the table.", "Selection of row.", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void buttonDelete_Click(object sender, EventArgs e)
        {
            bool check;
            if (ID != "")
            {
                if (textBoxFirstName1.Text.Trim() == string.Empty || textBoxLastName1.Text.Trim() == string.Empty
                || textBoxPhone1.Text.Trim() == string.Empty || textBoxEmailAddress1.Text.Trim() == string.Empty)
                    MessageBox.Show("please fill out all fields.", "Require all field.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                {
                    DialogResult result = MessageBox.Show("Are You Sure, you want to delet this customer?", "Customer Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (DialogResult.Yes == result)
                    {
                        check = db.DeleteClient(ID);
                        if (check)
                            Clear1();
                    }
                }
            }
            else
                MessageBox.Show("please, First Select a row from the table.", "Selection of row.", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void tabPageEditAndDeleteUser_Leave(object sender, EventArgs e)
        {
            Clear1();
        }
        private void dataGridViewCustomer_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dataGridViewCustomer.Rows[e.RowIndex];
                ID = row.Cells[0].Value.ToString();
                textBoxFirstName1.Text = row.Cells[1].Value.ToString();
                textBoxLastName1.Text = row.Cells[2].Value.ToString();
                textBoxPhone1.Text = row.Cells[3].Value.ToString();
                textBoxEmailAddress1.Text = row.Cells[4].Value.ToString();
            }
        }

        private void tabPageAddCustomer_Click(object sender, EventArgs e)
        {

        }
        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
        private void label8_Click(object sender, EventArgs e)
        {

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void label5_Click(object sender, EventArgs e)
        {

        }
        private void label9_Click(object sender, EventArgs e)
        {

        }
        private void textBoxFirstName_TextChanged(object sender, EventArgs e)
        {

        }
        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void textBoxPhone_TextChanged(object sender, EventArgs e)
        {

        }
        private void dataGridViewCustomer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBoxLastName1_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBoxLastName_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxEmailAddress1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
