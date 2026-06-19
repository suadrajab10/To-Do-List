using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace To_Do_List
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            checkedListBox1.Items.Add(textBox1.Text);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
           for(int i = 0;  i < checkedListBox1.CheckedItems.Count; i++)
            {
                checkedListBox1.Items.Remove(checkedListBox1.CheckedItems[i]);
            }
        }

        private void btnCheckAllItems_Click(object sender, EventArgs e)
        {
            for(int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                checkedListBox1.SetItemChecked(i, true);
            }
        }

        private void btnUnCheckAllItems_Click(object sender, EventArgs e)
        {

            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                checkedListBox1.SetItemChecked(i, false);
            }
        }

        private void btnDeleteAllItems_Click(object sender, EventArgs e)
        {
            checkedListBox1.Items.Clear();
        }
    }
}
