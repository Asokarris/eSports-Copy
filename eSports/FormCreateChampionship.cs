using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.Json;
using System.Xml;

namespace eSports
{
    public partial class FormCreateChampionship : Form
    {
        public FormCreateChampionship()
        {
            InitializeComponent();
        }

        private void FormCreateChampionship_Load(object sender, EventArgs e)
        {
            cbbListOfTourments.Items.Clear();
            cbbListOfTourments.DataSource = DataBase.TournamentsIDs;
            cbbListOfTourments.DisplayMember = "Name";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
