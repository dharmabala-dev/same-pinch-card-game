using System;
using System.Diagnostics.Metrics;
using System.Text;

namespace SamePinch
{
    class Deck:MyEnums
    {
        private List<Card> cardDeck = new List<Card>();

        public List<Card> CardDeck { get => cardDeck; set => cardDeck = value; }

        public List<Card> BuildCardDeck()//For creating the playing deck
        {
            Deck deck = new Deck();

            foreach (Suit suit in Enum.GetValues(typeof(Suit)))//adds the card of each suit and values to the playing deck
            {
                if ((int)suit >= 4)
                {
                    Card jk = new Card();
                    jk.Suit = "J";
                    jk.Name = "JOKER";
                    jk.Color = "Joker";
                    deck.CardDeck.Add(jk);
                }
                else
                {
                    foreach (Rank rank in Enum.GetValues(typeof(Rank)))
                    {
                        Card card = new Card();
                        card.Suit = suit.ToString();
                        if ((int)suit > 1)
                        {
                            card.Color = "Red";
                        }
                        else
                        {
                            card.Color = "Black";
                        }
                        if ((int)rank <= 10)
                        {
                            int temp = (int)rank;
                            card.Name = temp.ToString();
                        }
                        else
                        {
                            card.Name = rank.ToString();
                        }

                        deck.CardDeck.Add(card);
                    }
                }
            }
            return deck.CardDeck;
        }
        public List<Card> ShuffleDeck(int i, List<Card> cardDeck)//Randomly returns 'i' cards from the 'cardDeck' (list of cards)
        {
            Random r = new Random();
            List<Card> shuffle = new List<Card>();//Instantiates a list of cards
            for (int j = 0; j < i; j++)
            {
                int k = r.Next(cardDeck.Count());//randomly gets a number from the given indexes range
                shuffle.Add(cardDeck[k]);//adds the chosen card to the list
                cardDeck.RemoveAt(k);//removes the chosen card from the dck
            }
            return shuffle;//returns the list
        }
        public List<Card> ShuffleDeck(List<Card> cardDeck)//Shuffles all the cards in the list
        {
            Random r = new Random();
            List<Card> shuffle = new List<Card>();
            for (int j = 0; j < cardDeck.Count(); j++)
            {
                int k = r.Next(cardDeck.Count());
                shuffle.Add(cardDeck[k]);
                cardDeck.RemoveAt(k);
            }
            return shuffle;
        }
    }
}
