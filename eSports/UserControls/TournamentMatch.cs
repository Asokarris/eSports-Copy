using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace eSports.UserControls
{
    public partial class TournamentMatch : UserControl
    {
        public TournamentMatch()
        {
            InitializeComponent();
        }

        private void TournamentMatch_Load(object sender, EventArgs e)
        {
            splitContainer1.SplitterDistance = splitContainer1.Height / 2;
        }
    }
}
