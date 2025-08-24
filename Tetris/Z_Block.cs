using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tetris
{
    class Z_Block :Block
    {
        public static readonly string TYPE_Z_BLOCK  = "TYPE_Z_BLOCK";

        public Z_Block()
        {
            rectList = new List<Rectangle>
        {
            new Rectangle(0, 0, 10, 10),
            new Rectangle(10, 0, 10, 10),
            new Rectangle(10, 10, 10, 10),
            new Rectangle(20, 10, 10, 10)
        };

            width = 30;
            height = 20;
            color = Color.Red;

            blockType = TYPE_Z_BLOCK;
        }
    }
}
