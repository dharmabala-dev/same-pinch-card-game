using System;
namespace SamePinch
{
    class Game
    {
        private Card us = new Card();
        private int np,nc;
        public void check()//Checks the no. of players 
        {
            np=int.TryParse(Console.ReadLine(),out int x)? x: -1;
            if(np==-1)
            {
                Console.WriteLine("Invalid Input...Please select the number of players (2-9): ");
                check();
            }
            else if((np<2)||(np>9))
            {
                Console.WriteLine("Please select the number of players (2-9): ");
                check();
            }
            else 
            {
                nc = np <= 4 ? 10 : 5;
            }
        }
        public void check(List<Card> l)//Checks the user card is present within the given list
        {
            int i = 0;
            string x;
            x = Console.ReadLine();
            if (x.Length < 3)
            {
                Console.WriteLine("Invalid Input");
                check(l);
            }
            else
            {
                if (x == "JOKER")
                {
                    us.Suit = "J";
                    us.Name = "JOKER";
                    us.Color = "Joker";
                }
                else
                {
                    us.Suit = x.Substring(0, 1);//Gets the card suit from the user given string 
                    us.Name = x.Remove(0, 2);//Gets the card value from the user given string
                    if (us.Suit == "H" || us.Suit == "D")
                    {
                        us.Color = "Red";
                    }
                    else if (us.Suit == "S" || us.Suit == "C")
                    {
                        us.Color = "Black";
                    }
                    else
                    {
                        us.Color = "";
                    }
                }
                for (int n = 0; n < l.Count(); n++)
                {
                    if ((us.Name == l[n].Name) && (us.Suit == l[n].Suit))//To check the given card is within the list
                    {
                        i++;
                    }
                }
                if (i == 0)//Invalid user card
                {
                    Console.WriteLine("Please enter the card from the list: ");
                    check(l);
                }
            }
        }
        public List<Card> drop(Card x, List<Card> l)//Removes the card from the given list
        {
            for (int n = 0; n < l.Count(); n++)
            {
                if ((x.Name == l[n].Name) && (x.Suit == l[n].Suit))
                {
                    l.RemoveAt(n);
                }
            }
            return l;
        }
        public int point(Card x, Card y)//Point calculation
        {
            int k = 0;
            if ((x.Suit == "J") || (y.Suit == "J"))
            {
                if ((x.Suit == "J") && (y.Suit == "J"))
                {
                    k += 10;
                }
                else if (x.Suit == "J")
                {
                    k += 5;
                }
            }
            else
            {
                if ((x.Name == y.Name)&&(x.Color == y.Color))
                {
                    k += 4;
                }
                else if (x.Name == y.Name)
                {
                    k += 3;
                }
                else if (x.Suit == y.Suit)
                {
                    k += 2;
                }
                else if (x.Color == y.Color)
                {
                    k += 1;
                }
            }
            return k;
        }
        public void play()//Code for the game
        {
            Deck deck = new Deck();
            deck.CardDeck = deck.BuildCardDeck();//Create the playing deck
            Console.WriteLine("\nSingle player mode - 1 || Multi-player mode - 2");//Ask the user for the player mode
            string p = Console.ReadLine();
            List<Card> OpenCard = new List<Card>();//Open Card list is been instantiated
            Console.WriteLine();
            if (p == "1")
            {
                int u = 0, c = 0;
                List<Card> list1 = deck.ShuffleDeck(10, deck.CardDeck);//10 cards is been randomly given to the user hand
                List<Card> list2 = deck.ShuffleDeck(10, deck.CardDeck);//10 cards is been randomly given to the computer hand
                OpenCard = deck.ShuffleDeck(deck.CardDeck);//Remaining cards are been shuffled and kept in the Open Card list
                for (int i = 0; i < 10; i++)//10 rounds will be played as the user is having 10 cards at the start of the game
                {
                    for (int v = 0; v < list1.Count(); v++)
                    {
                        Console.WriteLine("\t" + list1[v].ToString());//displays the user set of cards
                    }
                    Console.WriteLine("Choose the card:");
                    check(list1);//Checks the user card is valid or not
                    Console.WriteLine("Computer Card: " + list2[i].ToString());//displays the computer card
                    Console.WriteLine("Open Card: " + OpenCard[i].ToString());//displays the open card
                    u += point(us, OpenCard[i]);//User point is calculated
                    c += point(list2[i], OpenCard[i]);//Computer point is calculated
                    list1 = drop(us, list1);//Removes the selected card from the user list
                    Console.WriteLine("\nUser points: " + u);
                    Console.WriteLine("Computer points: " + c + "\n\n");
                }
                if (u > c)
                {
                    Console.WriteLine("User WINS!!! ");
                }
                else if (c > u)
                {
                    Console.WriteLine("Computer WINS!!! ");
                }
                else
                {
                    Console.WriteLine("DRAWWWW...");
                }
                Console.WriteLine("Want to play again?");
                exit();
            }
            else if (p == "2")
            {
                List<Player> player = new List<Player>();//Instantiates a list of players
                List<int> pointstable = new List<int>();//Instantiates a list of player's points
                Console.WriteLine("Enter the number of players:");
                check();//Checks no. of players are in the specified range
                for (int i = 0; i < np; i++)//gets details of 'np' number of players 
                {
                    Player ply = new Player();//Instantiates a player
                    Console.WriteLine("\nPlayer_" + (i + 1) + " Name:");
                    ply.Name = Console.ReadLine();//gets player's name
                    ply.hand = deck.ShuffleDeck(nc, deck.CardDeck);//players card is been distributed
                    ply.Point = 0;
                    player.Add(ply);//Player details is added to the player list
                }
                Console.WriteLine();
                OpenCard = deck.ShuffleDeck(deck.CardDeck);//remaining cards are shuffled and kept in the open card list
                for (int i = 0; i < nc; i++)
                {
                    foreach (Player pl in player)
                    {
                        Console.WriteLine(pl.Name + "'s Cards:");
                        foreach (Card c in pl.hand)
                        {
                            Console.WriteLine("\t" + c.ToString());//Displays the player's set of cards
                        }
                        Console.WriteLine(pl.Name + " choose a card:");
                        check(pl.hand);//Checks the player card is valid or not
                        pl.Point += point(us, OpenCard[i]);//player point is calculated
                        pl.hand = drop(us, pl.hand);//chosen card is removed from the player's set of cards
                        Console.WriteLine();
                    }
                    Console.WriteLine("Open Card: " + OpenCard[i].ToString() + "\n");//Displays the Open card
                    foreach (Player pl in player)
                    {
                        Console.WriteLine(pl.Name + "'s points: " + pl.Point);//Displays each player's points
                    }
                    Console.WriteLine();
                }
                foreach (Player pl in player)
                {
                    pointstable.Add(pl.Point);//Each player's point is added to the pointstable list
                }
                int max = pointstable.Max();//Gets the maximum point from the pointstable list
                Console.WriteLine("\nWINNER:");
                foreach (Player pl in player)
                {
                    if (pl.Point == max)
                    {
                        Console.WriteLine(pl.Name);//Displays the players name having the 'max' points
                    }
                }
                Console.WriteLine("Want to play again?");
                exit();
            }
            else
            {
                Console.WriteLine("OOPPSSS...Invalid Input");
                Console.WriteLine("Want to return to the game?");
                exit();
            }
        }
        public void exit()//exit program
        {
            string returngame = Console.ReadLine().ToUpper();
            if (returngame == "YES" || returngame == "S" || returngame == "Y" || returngame == "1")
            {
                play();
            }
            else
            {
                Console.WriteLine("\nGame Exit..\nThank You!!!");
            }
        }
    }
}
