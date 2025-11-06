using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISYS_325_Assignment_4
{
    public class Deck
    {

        public int Count { get => deck.Count; }

        private List<Card> deck;
        private ImageList cardPictures;
        private Random shuffleLogic = new Random();
        private Card dealtCard;
        private Card loadCard;
        private StreamWriter fileWrite;
        private StreamReader fileRead;
        private String fileVal;

        public Deck(ImageList imageList)
        {
            deck = new List<Card>();
            cardPictures = imageList;
            Shuffle();
        }

        public Card getCard(int index)
        {
            return deck[index];
        }

        public void Shuffle()
        {
            deck.Clear();
            for(int i = 0; i < cardPictures.Images.Count; i++)
            {
                Card shuffleCard = new Card(i, cardPictures.Images[i], cardPictures.Images.Keys[i]);
                deck.Add(shuffleCard);
            }
            deck = deck.OrderBy(x => shuffleLogic.Next()).ToList();
        }

        public Card DealCard()
        {
            if (deck.Count == 0)
            {
                MessageBox.Show("Out of cards...reshuffling");
                Shuffle();
                dealtCard = deck[0];
                deck.RemoveAt(0);
                return dealtCard;
            }
            else
            {
                dealtCard = deck[0];
                deck.RemoveAt(0); 
                return dealtCard;
            }
           
        }


        public bool SwapCard(int index1, int index2)
        {
            if((index1 >= 0 && index1 < deck.Count) && (index2 >= 0 && index2 < deck.Count))
            {
                Card temp = deck[index1];
                deck[index1] = deck[index2];
                deck[index2] = temp;
                return true;
            }
            else
            {
                MessageBox.Show("Improper indexes...no swap occured");
                return false;
            }
        }

        public bool SaveHand(String filePath, Card[] hand)
        {
            try
            {
                if(hand.Length == 0)
                {
                    MessageBox.Show("You cannot save an empty hand");
                    return false;
                }
                using( fileWrite = new StreamWriter(filePath)) 
                {
                    for(int i = 0; i < hand.Length; i++)
                    {
                        fileVal = hand[i].Id.ToString();
                        fileWrite.WriteLine(fileVal);

                    }
                    return true;
                }
            }
            catch(Exception e)
            {
                MessageBox.Show("There was an issue saving the hand: " + e);
                return false;
            }
        }

        public bool LoadHand(String file_path, Card[] hand)
        {
            try
            {
                using(fileRead = new StreamReader(file_path))
                {
                    for (int i = 0; i < hand.Length; i++)
                    {
                        if (fileRead.EndOfStream)
                            break;
                        fileVal = fileRead.ReadLine();
                        int temp = int.Parse(fileVal);
                        loadCard = new Card(temp, cardPictures.Images[temp], cardPictures.Images.Keys[temp]);
                        //MessageBox.Show(temp.ToString());
                        hand[i] = loadCard;

                    }
                    return true;
                }

            }
            catch (Exception e)
            {
                MessageBox.Show("There was an issue loading the hand: " + e);
                return false;
            }
        }


    }
}
