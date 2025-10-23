using System;
using System.Drawing;
using System.Windows.Forms;

namespace SuperMarioClon
{
    public partial class Form1 : Form
    {
        // Variables del Jugador
        private Rectangle player;
        private int playerSpeed = 5;
        private int jumpSpeed = 12;
        private int gravity = 1;
        private int verticalVelocity = 0; // Velocidad vertical actual del jugador
        private bool isJumping = false;

        // Variables de Control
        private bool moveLeft = false;
        private bool moveRight = false;

        // Variables del Entorno
        private Rectangle ground;

        public Form1()
        {
            InitializeComponent();
            SetupGame();
        }

        private void SetupGame()
        {
            // Configura el formulario
            this.Text = "Super Mario Clon";
            this.Size = new Size(800, 600);
            this.BackColor = Color.CornflowerBlue;

            // ¡MUY IMPORTANTE para evitar parpadeo!
            this.DoubleBuffered = true;

            // Inicializa al jugador (un cuadrado rojo)
            player = new Rectangle(100, 400, 30, 30);

            // Inicializa el suelo (un rectángulo verde)
            ground = new Rectangle(0, 500, this.Width, 100);

            // Configura los eventos de teclado
            this.KeyDown += new KeyEventHandler(Form1_KeyDown);
            this.KeyUp += new KeyEventHandler(Form1_KeyUp);

            // Configura el evento Tick del Timer (el Game Loop)
            timer1.Interval = 20; // 50 FPS (1000ms / 20ms)
            timer1.Tick += new EventHandler(Timer1_Tick);
            timer1.Start();
        }

        // --- MANEJO DE CONTROLES ---

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                moveLeft = true;
            }
            if (e.KeyCode == Keys.Right)
            {
                moveRight = true;
            }
            if (e.KeyCode == Keys.Space && !isJumping)
            {
                isJumping = true;
                verticalVelocity = -jumpSpeed; // Impulso hacia arriba
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                moveLeft = false;
            }
            if (e.KeyCode == Keys.Right)
            {
                moveRight = false;
            }
        }

        // --- BUCLE PRINCIPAL DEL JUEGO ---

        private void Timer1_Tick(object sender, EventArgs e)
        {
            // 1. Actualizar la lógica (Físicas y Movimiento)
            UpdateLogic();

            // 2. Volver a dibujar la pantalla
            this.Invalidate();
        }

        private void UpdateLogic()
        {
            // Movimiento horizontal
            if (moveLeft)
            {
                player.X -= playerSpeed;
            }
            if (moveRight)
            {
                player.X += playerSpeed;
            }

            // Aplicar gravedad
            verticalVelocity += gravity;
            player.Y += verticalVelocity;

            // Detección de colisión simple con el suelo
            // --- ESTA ES LA LÍNEA CORREGIDA ---
            if (player.IntersectsWith(ground))
            {
                // Si colisiona, detiene la caída y lo posiciona justo sobre el suelo
                player.Y = ground.Y - player.Height;
                verticalVelocity = 0;
                isJumping = false;
            }
        }

        // --- RENDERIZADO (DIBUJO) ---

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Dibuja el suelo
            e.Graphics.FillRectangle(Brushes.Green, ground);

            // Dibuja al jugador
            e.Graphics.FillRectangle(Brushes.Red, player);
        }
    }
}