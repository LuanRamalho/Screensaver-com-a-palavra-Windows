using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsScreenSaver
{
    public partial class Form1 : Form
    {
        private readonly System.Windows.Forms.Timer timer;

        private readonly Random random = new Random();

        private float x;
        private float y;

        private float dx;
        private float dy;

        private readonly Font fonte =
            new Font("Arial", 48, FontStyle.Bold);

        private Color corTexto = Color.Cyan;

        private Point posicaoInicialMouse;

        public Form1()
        {
            // ==========================================
            // CONFIGURAÇÃO DO SCREENSAVER
            // ==========================================

            FormBorderStyle = FormBorderStyle.None;

            WindowState = FormWindowState.Maximized;

            TopMost = true;

            BackColor = Color.Black;

            DoubleBuffered = true;

            KeyPreview = true;

            // NÃO usar Cursors.None,
            // pois essa propriedade não existe no Windows Forms.
            Cursor = Cursors.Default;

            // ==========================================
            // TIMER DA ANIMAÇÃO
            // ==========================================

            timer = new System.Windows.Forms.Timer();

            timer.Interval = 16; // aproximadamente 60 FPS

            timer.Tick += Timer_Tick;

            // ==========================================
            // EVENTOS
            // ==========================================

            KeyDown += Form1_KeyDown;

            MouseMove += Form1_MouseMove;

            Load += Form1_Load;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            // Guarda a posição inicial do mouse
            posicaoInicialMouse = Cursor.Position;

            SizeF tamanho =
                TextRenderer.MeasureText("Windows", fonte);

            // ==========================================
            // POSIÇÃO INICIAL
            // ==========================================

            x = (ClientSize.Width - tamanho.Width) / 2f;

            y = (ClientSize.Height - tamanho.Height) / 2f;

            // ==========================================
            // DIREÇÃO ALEATÓRIA
            // ==========================================

            double angulo =
                random.NextDouble() * Math.PI * 2;

            float velocidade = 5.0f;

            dx = (float)Math.Cos(angulo) * velocidade;

            dy = (float)Math.Sin(angulo) * velocidade;

            // Inicia a animação
            timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            SizeF tamanho =
                TextRenderer.MeasureText("Windows", fonte);

            // ==========================================
            // MOVIMENTAÇÃO
            // ==========================================

            x += dx;
            y += dy;

            bool encostou = false;

            // ==========================================
            // BORDA ESQUERDA
            // ==========================================

            if (x <= 0)
            {
                x = 0;

                dx = Math.Abs(dx);

                encostou = true;
            }

            // ==========================================
            // BORDA DIREITA
            // ==========================================

            else if (x + tamanho.Width >= ClientSize.Width)
            {
                x = ClientSize.Width - tamanho.Width;

                dx = -Math.Abs(dx);

                encostou = true;
            }

            // ==========================================
            // BORDA SUPERIOR
            // ==========================================

            if (y <= 0)
            {
                y = 0;

                dy = Math.Abs(dy);

                encostou = true;
            }

            // ==========================================
            // BORDA INFERIOR
            // ==========================================

            else if (y + tamanho.Height >= ClientSize.Height)
            {
                y = ClientSize.Height - tamanho.Height;

                dy = -Math.Abs(dy);

                encostou = true;
            }

            // ==========================================
            // TROCA A COR AO TOCAR NA BORDA
            // ==========================================

            if (encostou)
            {
                corTexto = CorAleatoria();
            }

            // Solicita uma nova pintura
            Invalidate();
        }

        private Color CorAleatoria()
        {
            return Color.FromArgb(
                random.Next(50, 256),
                random.Next(50, 256),
                random.Next(50, 256)
            );
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Fundo preto
            e.Graphics.Clear(Color.Black);

            // Texto suavizado
            e.Graphics.TextRenderingHint =
                System.Drawing.Text.TextRenderingHint.AntiAlias;

            using (SolidBrush pincel =
                   new SolidBrush(corTexto))
            {
                e.Graphics.DrawString(
                    "Windows",
                    fonte,
                    pincel,
                    x,
                    y
                );
            }
        }

        // ==============================================
        // ESC FECHA O SCREENSAVER
        // ==============================================

        private void Form1_KeyDown(
            object? sender,
            KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        }

        // ==============================================
        // MOVIMENTO DO MOUSE FECHA O SCREENSAVER
        // ==============================================

        private void Form1_MouseMove(
            object? sender,
            MouseEventArgs e)
        {
            Point atual = Cursor.Position;

            int distanciaX =
                Math.Abs(
                    atual.X -
                    posicaoInicialMouse.X
                );

            int distanciaY =
                Math.Abs(
                    atual.Y -
                    posicaoInicialMouse.Y
                );

            if (distanciaX > 8 ||
                distanciaY > 8)
            {
                Close();
            }
        }

        // ==============================================
        // LIMPEZA
        // ==============================================

        protected override void OnFormClosed(
            FormClosedEventArgs e)
        {
            timer.Stop();

            timer.Dispose();

            fonte.Dispose();

            base.OnFormClosed(e);
        }
    }
}