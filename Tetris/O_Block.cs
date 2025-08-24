using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tetris
{
    internal class O_Block : Block
    {
        public O_Block()
        {
            rectList = new List<Rectangle>
        {
            new Rectangle(0, 0, 10, 10),
            new Rectangle(0, 10, 10, 10),
            new Rectangle(10, 0, 10, 10),
            new Rectangle(10, 10, 10, 10)
        };

            width = 20;
            height = 20;
            color = Color.Yellow;
        }
    }
}
