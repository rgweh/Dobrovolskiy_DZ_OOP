using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace DZ6Dobrovolskiy
{
    public partial class Form1 : Form
    {
        private const int BlockSize = 48;
        private readonly Block[] blocks =
        {
            new Block(Color.Blue, 400, 400),
            new Block(Color.Green, 400, 400),
            new Block(Color.Orange, 400, 400)
        };
        private readonly Thread[] movementThreads = new Thread[3];
        private readonly Panel[] blockPanels = new Panel[3];
        private volatile bool moving;

        public Form1()
        {
            InitializeComponent();
            Text = "Движение блоков";
            // Создаём по одной панели на блок и размещаем её в начале маршрута.
            for (int i = 0; i < blocks.Length; i++)
            {
                blockPanels[i] = new Panel
                {
                    BackColor = blocks[i].Color,
                    Size = new Size(BlockSize, BlockSize),
                    Location = blocks[i].Points[0]
                };
                Controls.Add(blockPanels[i]);
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            moving = true;

            for (int i = 0; i < blocks.Length; i++)
            {
                int blockIndex = i;
                movementThreads[i] = new Thread(() => MoveBlock(blockIndex));
                movementThreads[i].Start();
            }
        }

        private void MoveBlock(int blockIndex)
        {
            Block block = blocks[blockIndex];
            Point position = block.Points[0];
            Point target = block.NextPoint();

            while (moving)
            {
                int dx = target.X - position.X;
                int dy = target.Y - position.Y;
                position.X += Math.Sign(dx) * Math.Min(Math.Abs(dx), block.Speed);
                position.Y += Math.Sign(dy) * Math.Min(Math.Abs(dy), block.Speed);

                if (position == target)
                {
                    target = block.NextPoint();
                }

                BeginInvoke(new Action(() => blockPanels[blockIndex].Location = position));
                Thread.Sleep(10);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (!e.Cancel)
            {
                moving = false;
                foreach (Thread thread in movementThreads)
                {
                    thread?.Join();
                }
            }
        }
    }
}
