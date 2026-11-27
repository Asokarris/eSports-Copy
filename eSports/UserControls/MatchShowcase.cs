using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace eSports
{
    public partial class MatchShowcase : UserControl
    {
        private static Match MatchData;
        public MatchShowcase(Match match)
        {
            MatchData = match;
            InitializeComponent();
        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void MatchShowcase_Load(object sender, EventArgs e)
        {
            lblTeamA.Text = MatchData.TeamHouse.Name;
            lblTeamB.Text = MatchData.TeamVisitor.Name;

            Point startPosition = new Point(6, 28);
            int ctrls = splitContainer1.Panel1.Controls.Count;
            foreach (Player player in MatchData.TeamHouse.Players)
            {
                MatchPlayer control = new MatchPlayer();
                control.InsetPlayerInfo(player.NickName, 9, "Role");
                Point position = startPosition;
                position.Y += 64 * (splitContainer1.Panel1.Controls.Count - ctrls);
                control.Location = position;
                if(control.Bottom > this.Height - splitContainer1.Location.Y)
                {
                    this.Height = control.Bottom + 20 + splitContainer1.Location.Y;
                }
                splitContainer1.Panel1.Controls.Add(control);
            }

            ctrls = splitContainer1.Panel2.Controls.Count;
            foreach (Player player in MatchData.TeamVisitor.Players)
            {
                MatchPlayer control = new MatchPlayer();
                control.InsetPlayerInfo(player.NickName, 9, "Role");
                Point position = startPosition;
                position.Y += 64 * (splitContainer1.Panel2.Controls.Count - ctrls);
                control.Location = position;
                if (control.Bottom > this.Height - splitContainer1.Location.Y)
                {
                    this.Height = control.Bottom + 20 + splitContainer1.Location.Y;
                }
                splitContainer1.Panel2.Controls.Add(control);
            }
        }
    }
}
