using System.Media;

namespace WinFormsApp1
{

    //Christopher Kolder
    //3.C
    //PVA závěrečný projekt
    //The last duel

    public partial class Form1 : Form
    {
        int poziceCarky = 0;
        int rychlostAkce = 12;
        bool pohybDoprava = true;

        int hracHP = 3;
        int bossHP = 10;
        int bossMaxHp = 10;

        bool attackPhase = true;
        bool parryPhase = false;

        int pocetParry = 0;

        int pocetParryProKolo = 3;

        int poziceParryOkna = 150;

        Random r = new Random();

        SoundPlayer parrySound =
    new SoundPlayer("parry.wav");

        SoundPlayer missSound =
            new SoundPlayer("miss1.wav");

        SoundPlayer parryMissSound =
    new SoundPlayer("parrymiss.wav");

        SoundPlayer hitSound =
            new SoundPlayer("hit1.wav");

        SoundPlayer phase2 =
            new SoundPlayer("phasesound.wav");

        Image mrtvyBoss =
            Image.FromFile("mrtvysamurai.png");

        Image druhaFaze =
            Image.FromFile("druhafaze.png");

        public Form1()
        {
            InitializeComponent();

            this.KeyPreview = true;

            timer1.Interval = 16;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (pohybDoprava)
            {
                poziceCarky += rychlostAkce;

                if (poziceCarky >= panel1.Width - 10)
                    pohybDoprava = false;
            }
            else
            {
                poziceCarky -= rychlostAkce;

                if (poziceCarky <= 0)
                    pohybDoprava = true;
            }

            if (hracHP <= 0)
            {
                timer1.Stop();
                label3.Text = "DEFEAT";
            }

            if (bossHP <= 0)
            {
                timer1.Stop();
                label2.Text = "VICTORY";


                pictureBox1.Image = mrtvyBoss;
            }

            panel1.Invalidate();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.Clear(Color.Black);

            // Parry + Attack
            if (attackPhase)
            {
                g.FillRectangle(Brushes.Red, 333, 0, 46, 80);
            }

            if (parryPhase)
            {
                g.FillRectangle(Brushes.Blue, poziceParryOkna, 0, 50, 80);
            }

            // HitCara
            g.FillRectangle(Brushes.White, poziceCarky, 0, 10, 80);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {

            if (label4.Visible)
            {
                label4.Visible = false;
            }

            if (label5.Visible)
            {
                label5 .Visible = false;
            }

            if (e.KeyCode == Keys.Space)
            {
                if (attackPhase)
                {
                    hitBosse();
                }
                else if (parryPhase)
                {
                    ParryControl();
                }
            }
        }

        private void hitBosse()
        {
            int hitboxAttack = 349;
            int hitboxCarky = poziceCarky + 5;

            int distance = Math.Abs(hitboxAttack - hitboxCarky);

            int damage;

            if (distance < 50)
            {
                damage = 1;
                hitSound.Play();
            }

            else
            {
                damage = 0;
                missSound.Play();
            }

            label1.Text = "Damage: " + damage;

            bossHP -= damage;

            enemyLabel.Text = "BOSS: " + bossHP + " HP";

            attackPhase = false;
            parryPhase = true;

            StartParry();
        }
        private void StartParry()
        {
            pocetParry = 0;

            if (bossHP > bossMaxHp / 2)
            {
                pocetParryProKolo = r.Next(1, 5);
            }
            else
            {
                pocetParryProKolo = r.Next(5, 8);
                pictureBox1.Image = druhaFaze;
            }

            if (bossHP == bossMaxHp / 2)
            { phase2.Play(); }

            poziceParryOkna = r.Next(50, 650);

            label1.Text = "PARRY!";
        }

        private void ParryControl()
        {
            int barCenter = poziceCarky + 5;

            int hitboxParry = poziceParryOkna + 30;

            int distance = Math.Abs(barCenter - hitboxParry);

            if (distance < 25)
            {
                label1.Text = "PARRY OK";
                parrySound.Play();
            }
            else
            {
                hracHP--;

                playerLabel.Text =
                    "YOU: " + hracHP + " HP";

                label1.Text = "MISS";
                parryMissSound.Play();

                if (hracHP < 0)
                {
                    Application.Exit();
                }
            }

            pocetParry++;

            if (pocetParry >= pocetParryProKolo)
            {
                parryPhase = false;
                attackPhase = true;

                label1.Text = "ATTACK!";
            }
            else
            {
                poziceParryOkna =
                    r.Next(50, 650);
            }
        }
    }

}