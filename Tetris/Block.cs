using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tetris
{

    abstract class Block
    {
        public List<Rectangle> rectList;
        public Point pos;
        public int width;
        public int height;
        public bool isFalled = false;
        public Color color;

        public string blockType;

        public Block()
        {
        }

        // ブロックの座標をupdateTimerのIntervalごとに10下降させる
        public void Update(int fieldHeight)
        {
            if (!isFalled)
            {
                // posはブロックの左上頂点の座標
                Point newPos = new Point(pos.X, pos.Y + 10);

                // ブロックの描画がフィールド外になる場合は下降処理をキャンセル
                if (newPos.Y + height > fieldHeight)
                {
                    newPos.Y = fieldHeight - height;
                    isFalled = true;
                }

                pos = newPos;
            }
        }

        // 矩形リスト分描画
        public void Draw(Graphics g)
        {
            using (SolidBrush sb = new SolidBrush(color))
            {
                foreach (Rectangle rect in GetRectList())
                {
                    // ブロックの座標を基準に矩形を描画
                    g.FillRectangle(sb, rect.X, rect.Y, rect.Width - 1, rect.Height - 1);
                }
            }
        }

        // 受け付けたキー入力に応じてブロックを移動
        public void Move(Point offset, Size fieldSize, Block lastblock)
        {
            // キー入力分座標を加減算
            Point newPos = new Point(pos.X + offset.X, pos.Y + offset.Y);

            // フィールド外へのブロックの移動を制限
            if (newPos.X < 0)
            {
                newPos.X = 0;
            }
            else if (newPos.X + width > fieldSize.Width)
            {
                newPos.X = fieldSize.Width - width;
            }

            if (newPos.Y + height > fieldSize.Height)
            {
                newPos.Y = fieldSize.Height - height;
            }

            pos = newPos;
        }

        // ブロックの回転
        // directionは1が半時計周り、-1が時計回り
        public void Rotate(Block block, Size fieldSize, int direction)
        {
            List<Rectangle> newRectList = new List<Rectangle>();

            int oldWidth = width;
            int oldHeight = height;

            foreach (Rectangle rect in block.rectList)
            {
                newRectList.Add(new Rectangle(rect.Y * direction, -1 * rect.X * direction, rect.Width, rect.Height));
            }

            if (newRectList.Min(x => x.X) < 0)
            {
                List<Rectangle> adjustRectList = new List<Rectangle>();

                foreach (Rectangle rect in newRectList)
                {
                    adjustRectList.Add(new Rectangle(rect.X + newRectList.Min(x =>x.X) * -1, rect.Y, rect.Width, rect.Height));
                }

                newRectList = adjustRectList;
            }

            if (newRectList.Min(x => x.Y) < 0)
            {
                List<Rectangle> adjustRectList = new List<Rectangle>();

                foreach (Rectangle rect in newRectList)
                {
                    adjustRectList.Add(new Rectangle(rect.X, rect.Y + newRectList.Min(x => x.Y) * -1, rect.Width, rect.Height));
                }

                newRectList = adjustRectList;
            }

            block.rectList = newRectList;
            width = oldHeight;
            height = oldWidth;

            // フィールド外へのブロックの移動を制限
            if (pos.X < 0)
            {
                pos.X = 0;
            }
            else if (pos.X + width > fieldSize.Width)
            {
                pos.X = fieldSize.Width - width;
            }

            if (pos.Y + height > fieldSize.Height)
            {
                pos.Y = fieldSize.Height - height;
            }
        }

        public List<Rectangle> GetRectList()
        {
            List<Rectangle> drawRectList = new List<Rectangle>();

            foreach (Rectangle r in rectList)
            {
                drawRectList.Add(new Rectangle(pos.X + r.Left, pos.Y + r.Top, r.Width, r.Height));
            }

            return drawRectList;
        }
    }
}
