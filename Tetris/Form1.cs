using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tetris
{
    public partial class Form1 : Form
    {

        List<Block> blockList;

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        public Form1()
        {
            InitializeComponent();
        }

        // フォームロード時のイベント
        private void Form1_Load(object sender, EventArgs e)
        {
            blockList = new List<Block>();
            AddBlock();
        }

        // フィールド表示時のイベント
        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            foreach (Block block in blockList)
            {
                block.Draw(e.Graphics);
            }
        }

        // updateTimer動作時のイベント
        // ブロックを下降させる
        private void timer1_Tick(object sender, EventArgs e)
        {
            if(blockList.Count > 0)
            {
                Block lastBlock = blockList.Last();

                if (!GetTochBlock(lastBlock)[0])
                {
                    lastBlock.Update(pictureBox1.Height);
                }
                else
                {
                    lastBlock.isFalled = true;
                }

                if (lastBlock.isFalled)
                {
                    AddBlock();
                }
            }
        }

        // drawTimer動作時のイベント
        // フィールドをリフレッシュしてブロックを再表示させる
        private void drawTimer_Tick(object sender, EventArgs e)
        {
            pictureBox1.Refresh();
        }

        // ランダムなブロッククラスをブロックリストに追加する
        private void AddBlock()
        {
            Block newBlock = null;
            Random rand = new Random();
            switch (rand.Next(7))
            {
                case 0:
                    newBlock = new I_Block();
                    break;

                case 1:
                    newBlock = new J_Block();
                    break;

                case 2:
                    newBlock = new L_Block();
                    break;

                case 3:
                    newBlock = new O_Block();
                    break;

                case 4:
                    newBlock = new S_Block();
                    break;

                case 5:
                    newBlock = new Z_Block();
                    break;

                case 6:
                    newBlock = new T_Block();
                    break;
            }

            blockList.Add(newBlock);
        }

        // キー入力を受け付けるためのオーバーライド
        [System.Security.Permissions.UIPermission(
        System.Security.Permissions.SecurityAction.Demand,
        Window = System.Security.Permissions.UIPermissionWindow.AllWindows)]

        // キー入力に応じてブロックを移動させる
        protected override bool ProcessDialogKey(Keys keyData)
        {
            Block lastBlock = blockList.Last();

            // ブロックの接触がないなら移動
            if (!GetTochBlock(lastBlock).ToList().Exists(f => f == true))
            {
                if (blockList.Count > 0)
                {
                    Block lastblock = blockList.Last();
                    if ((keyData & Keys.KeyCode) == Keys.Down)
                    {
                        lastblock.Move(new Point(0, 10), pictureBox1.Size, lastblock);
                    }
                    else if ((keyData & Keys.KeyCode) == Keys.Left)
                    {
                        lastblock.Move(new Point(-10, 0), pictureBox1.Size, lastblock);
                    }
                    else if ((keyData & Keys.KeyCode) == Keys.Right)
                    {
                        lastblock.Move(new Point(10, 0), pictureBox1.Size, lastblock);
                    }
                    else if ((keyData & Keys.KeyCode) == Keys.Q)
                    {
                        lastblock.Rotate(lastblock, pictureBox1.Size, 1);
                    }
                    else if ((keyData & Keys.KeyCode) == Keys.E)
                    {
                        lastblock.Rotate(lastblock, pictureBox1.Size, -1);
                    }
                }
            }

            return base.ProcessDialogKey(keyData);
        }

        private bool[] GetTochBlock(Block block)
        {
            bool[] isTouchArray = new bool[] { false, false, false };
            List<Rectangle> rectList1 = block.GetRectList();

            foreach (Block b in blockList)
            {
                if (b != block)
                {
                    List<Rectangle> rectList2 = b.GetRectList();

                    foreach (Rectangle rect in rectList1)
                    {
                        // 下側隣接の判定
                        // leftが一致 かつ 矩形1のBottomと矩形2のTopが一致するペアが存在する場合
                        if (rectList2.Exists(r => rect.Left == r.Left && rect.Bottom == r.Top))
                        {
                            isTouchArray[0] = true;
                        }

                        // 左側隣接の判定
                        // Topが一致 かつ 矩形1のLeftと矩形2のRightが一致するペアが存在する場合
                        if (rectList2.Exists(r => rect.Top == r.Top && rect.Left == r.Right))
                        {
                            isTouchArray[1] = true;
                        }

                        // 右側隣接の判定
                        // Topが一致 かつ 矩形1のRightと矩形2のLeftが一致するペアが存在する場合
                        if (rectList2.Exists(r => rect.Top == r.Top && rect.Right == r.Left))
                        {
                            isTouchArray[2] = true;
                        }
                    }
                }
            }

            return isTouchArray;
        }
    }
}
