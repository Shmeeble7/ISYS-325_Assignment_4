namespace ISYS_325_Assignment_4
{
    public partial class MainForm : Form
    {
        Deck deck;
        Card[] hand = new Card[5];
        DeckForm deckForm; 
        public MainForm()
        {
            InitializeComponent();
            deck = new Deck(imlCardList);
            deckForm = new DeckForm(deck);
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            btnDeal.PerformClick();
        }

        private void btnDeal_Click(object sender, EventArgs e)
        {

            if (!chkCard1.Checked)
            {
                hand[0] = deck.DealCard();
                deckForm.UpdateListbox();
                if (hand[0].Id == -1)
                {
                    picCard1.Image = null;
                }
                else
                {
                    picCard1.Image = imlCardList.Images[hand[0].Id];
                }
            }

            if (!chkCard2.Checked)
            {
                hand[1] = deck.DealCard();
                deckForm.UpdateListbox();
                if (hand[1].Id == -1)
                {
                    picCard2.Image = null;
                }
                else
                {
                    picCard2.Image = imlCardList.Images[hand[1].Id];
                }
            }
            

            if (!chkCard3.Checked)
            {
                hand[2] = deck.DealCard();
                deckForm.UpdateListbox();
                if (hand[2].Id == -1)
                {
                    picCard3.Image = null;
                }
                else
                {
                    picCard3.Image = imlCardList.Images[hand[2].Id];
                }
                
            }
            

            if (!chkCard4.Checked)
            {
                hand[3] = deck.DealCard();
                deckForm.UpdateListbox();
                if (hand[3].Id == -1)
                {
                    picCard4.Image = null;
                }
                else
                {
                    picCard4.Image = imlCardList.Images[hand[3].Id];
                }
            }
            

            if (!chkCard5.Checked)
            {
                hand[4] = deck.DealCard();
                deckForm.UpdateListbox();
                if (hand[4].Id == -1)
                {
                    picCard5.Image = null;
                }
                else
                {
                    picCard5.Image = imlCardList.Images[hand[4].Id];
                }
            }
            

        }

        private void btnShowDeck_Click(object sender, EventArgs e)
        {
            if (deckForm == null || deckForm.Visible == false)
            {
                deckForm = new DeckForm(deck);
            }
            deckForm.Show();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            ofdLoadHand.Filter = "Text Files (*.txt)|*.txt|All Files (*.*|*.*";
            ofdLoadHand.Title = "Select a file to load a hand from";
            if (ofdLoadHand.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    String filePath = ofdLoadHand.FileName;
                    deck.LoadHand(filePath, hand);
                    picCard1.Image = hand[0].CardImage;
                    picCard2.Image = hand[1].CardImage;
                    picCard3.Image = hand[2].CardImage;
                    picCard4.Image = hand[3].CardImage;
                    picCard5.Image = hand[4].CardImage;

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            sfdSaveHand.Filter = "Text Files (*.txt)|*.txt|All Files (*.*|*.*";

            if (sfdSaveHand.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    String filePath = sfdSaveHand.FileName;
                    deck.SaveHand(filePath, hand);
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void chkCard1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkCard2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkCard3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkCard4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkCard5_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void picCard1_Click(object sender, EventArgs e)
        {
            chkCard1.Checked = !chkCard1.Checked;
        }

        private void picCard2_Click(object sender, EventArgs e)
        {
            chkCard2.Checked = !chkCard2.Checked;
        }

        private void picCard3_Click(object sender, EventArgs e)
        {
            chkCard3.Checked = !chkCard3.Checked;
        }

        private void picCard4_Click(object sender, EventArgs e)
        {
            chkCard4.Checked = !chkCard4.Checked;
        }

        private void picCard5_Click(object sender, EventArgs e)
        {
            chkCard5.Checked = !chkCard5.Checked;
        }
    }
}
