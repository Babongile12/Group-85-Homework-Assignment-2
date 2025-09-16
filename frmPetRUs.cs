using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Group_85_Homework_Assignment_2
{
    public partial class frmPetRUs : Form
    {
        public frmPetRUs()
        {
            InitializeComponent();
        }

        private void frmPetRUs_Load(object sender, EventArgs e)
        {

        }
        
        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmAddClient AddClient = new frmAddClient();
            AddClient.ShowDialog();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void gbxPurchase_Enter(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmAddPet AddPet = new frmAddPet();
            AddPet.ShowDialog();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            frmEditClient EditClient = new frmEditClient();
            EditClient.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            frmEditPet editPet = new frmEditPet();
            editPet.ShowDialog();
        }

        private void btnAddAppointment_Click(object sender, EventArgs e)
        {
            frmAddAppointments addAppointments = new frmAddAppointments();
            addAppointments.ShowDialog();
            
        }

        private void btnEditAppointment_Click(object sender, EventArgs e)
        {
            frmEditAppointments editAppointments = new frmEditAppointments();
            editAppointments.ShowDialog();
        }
    }
}
