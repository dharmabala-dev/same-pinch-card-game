using System;
namespace SamePinch
{

	class Card
	{
        private string name;
        private string suit;
        private string color;

        public string Suit
        {
            get { return suit; }
            set { suit = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public string Color
        {
            get { return color; }
            set { color = value; }
        }
        public override string ToString()//Used to display the card
        {
            if (Suit == "J")
            {
                return Name;
            }
            else
            {
                return Suit + "_" + Name;
            }
        }
    }
}
