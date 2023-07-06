using System;
namespace SamePinch
{
	class Player
	{
        public List<Card> hand =new List<Card>();
        private string name;
        private int point;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public int Point
        {
            get { return point; }
            set { point = value; }
        }
    }
}
