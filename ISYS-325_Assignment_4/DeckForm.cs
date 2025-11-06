using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ISYS_325_Assignment_4
{
    public partial class DeckForm : Form
    {
        private Deck _deck;
        public DeckForm(Deck d)
        {
            _deck = d;
            InitializeComponent();
        }

        public void UpdateListbox()
        {
            lstDeck.Items.Clear();
            for (int i = 0; i < _deck.Count; i++)
            {
                lstDeck.Items.Add(_deck.getCard(i));
            }
        }

        private void lstDeck_SelectedIndexChanged(object sender, EventArgs e)
        {
            Card displayCard = (Card)lstDeck.SelectedItem;
            picDeckForm.Image = displayCard.CardImage;
        }

        private void DeckForm_Load(object sender, EventArgs e)
        {
            UpdateListbox();
        }

        private void btnUp_Click(object sender, EventArgs e)
        {
            int index = lstDeck.SelectedIndex;
            if (_deck.SwapCard(index, index - 1))
            {
                UpdateListbox();
                lstDeck.SetSelected((index - 1), true);
            }
        }

        private void btnDown_Click(object sender, EventArgs e)
        {
            int index = lstDeck.SelectedIndex;
            if (_deck.SwapCard(index, index + 1))
            {
                UpdateListbox();
                lstDeck.SetSelected((index + 1), true);

            }
        }

        private void lblCards_Click(object sender, EventArgs e)
        {

        }
    }
}
