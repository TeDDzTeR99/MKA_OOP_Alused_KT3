namespace MKA_OOP_Alused_KT3
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MKA_btnPlayer1_Plays.Enabled = false;
            MKA_btnPlayer2_Plays.Enabled = false;
        }

        private void MKA_btnStartNewGame_Click(object sender, EventArgs e)
        {
            MKA_lblWinner.Text = "";
            MKA_lblPlayer1_NR1.Text = "";
            MKA_lblPlayer1_NR2.Text = "";
            MKA_lblPlayer1_Sum.Text = "";
            MKA_lblPlayer2_NR1.Text = "";
            MKA_lblPlayer2_NR2.Text = "";
            MKA_lblPlayer2_Sum.Text = "";
            MKA_btnPlayer1_Plays.Enabled = true;
            MKA_btnStartNewGame.Enabled = false;
        }

        private void MKA_btnPlayer1_Plays_Click(object sender, EventArgs e)
        {
            Random rand = new Random();
            Label[] player1_numbers = { MKA_lblPlayer1_NR1, MKA_lblPlayer1_NR2 };
            for (int i = 0; i < player1_numbers.Length; i++)
            {
                player1_numbers[i].Text = rand.Next(1, 7).ToString();
            }
            MKA_lblPlayer1_Sum.Text = (int.Parse(MKA_lblPlayer1_NR1.Text) + int.Parse(MKA_lblPlayer1_NR2.Text)).ToString();
            MKA_btnPlayer1_Plays.Enabled = false;
            MKA_btnPlayer2_Plays.Enabled = true;
        }

        private void MKA_btnPlayer2_Plays_Click(object sender, EventArgs e)
        {
            Random rand = new Random();
            Label[] player2_numbers = { MKA_lblPlayer2_NR1, MKA_lblPlayer2_NR2 };
            for (int i = 0; i < player2_numbers.Length; i++)
            {
                player2_numbers[i].Text = rand.Next(1, 7).ToString();
            }
            MKA_lblPlayer2_Sum.Text = (int.Parse(MKA_lblPlayer2_NR1.Text) + int.Parse(MKA_lblPlayer2_NR2.Text)).ToString();
            MKA_btnPlayer2_Plays.Enabled = false;
            if (Convert.ToInt32(MKA_lblPlayer1_Sum.Text) > Convert.ToInt32(MKA_lblPlayer2_Sum.Text))
            {
                MKA_lblWinner.Text = "Võitis Juku";
            }
            else if (Convert.ToInt32(MKA_lblPlayer1_Sum.Text) < Convert.ToInt32(MKA_lblPlayer2_Sum.Text))
            {
                MKA_lblWinner.Text = "Võitis Peeter";
            }
            else
            {
                MKA_lblWinner.Text = "Viik";
            }
            MKA_btnStartNewGame.Enabled = true;
        }
    }
}
