using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tetris
{
    internal class J_Block : Block
    {
        public static readonly string TYPE_J_BLOCK = "TYPE_J_BLOCK";

        public J_Block()
        {
            rectList = new List<Rectangle>
        {
            new Rectangle(0, 10, 10, 10),
            new Rectangle(10, 10, 10, 10),
            new Rectangle(20, 0, 10, 10),
            new Rectangle(20, 10, 10, 10)
        };

            width = 30;
            height = 20;
            color = Color.DarkBlue;

            blockType = TYPE_J_BLOCK;
        }
    }
}
