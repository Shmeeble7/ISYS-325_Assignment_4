using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISYS_325_Assignment_4
{
    public class Card
    {

        public int Id { get; private set; }
        public Image? CardImage { get; private set; }

        public String Name { get; private set; }

        public static readonly Card NoCard = new Card(-1, null, "No Card");

        public Card(int id, Image? image, String name)
        {
            Id = id;
            CardImage = image;
            Name = name;
        }

        
        public override String ToString()
        {
            return this.Name.ToString();
        }
    }
}
