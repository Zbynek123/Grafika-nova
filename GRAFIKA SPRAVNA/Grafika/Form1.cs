using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Grafika
{
    public partial class Form1 : Form
    {
        Graphics mobjGrafika;

        enum enStavRukou {nahoru, dolu};
        enStavRukou menStav;


        //------------------------------------------------------------------------
        //kontruktor
        //------------------------------------------------------------------------
        public Form1()
        {
            InitializeComponent();
            //start timeru
            
            tmrCas.Interval = 1000;
            tmrCas.Start();
        }

        //stisk testovaciho tlacitka
        private void button1_Click(object sender, EventArgs e)
        {
         
            //chci, aby pero nebylo tenke ale tlustsi
            Pen MojePero;
            MojePero = new Pen(Color.Blue, 2);


            //---------------------------------------------------
            //kresleni panacka
            //---------------------------------------------------

            //hlava
            mobjGrafika.DrawEllipse(MojePero, 250, 30, 60, 60);

            //telo
            mobjGrafika.DrawLine(MojePero, 280, 90, 280, 200);

            //nohy
            mobjGrafika.DrawLine(MojePero, 280, 200, 250, 250);
            mobjGrafika.DrawLine(MojePero, 280, 200, 310, 250);

            //ruce
            mobjGrafika.DrawLine(MojePero, 280, 110, 240, 180);
            mobjGrafika.DrawLine(MojePero, 280, 110, 320, 180);

        }

        private void tmrCas_Tick(object sender, EventArgs e)
        {
            //promenna
            string lstrCas;
            //naplnim promennou casem

            lstrCas = DateTime.Now.Hour.ToString() + ":"; 
            lstrCas += DateTime.Now.Minute.ToString() + ":";
            lstrCas += DateTime.Now.Second.ToString();

            //vypisu na display
            txtDisplay.Text = lstrCas;

            //musim sdelit timeru aby tikal, v kontruktoru

            //-------------------------------------------------------
            //zmeny rukou
            //-------------------------------------------------------

            //vykreslit stavajici ruce bilou barvou


            //zmenit stav rukou
            if (menStav == enStavRukou.dolu)
            {
                menStav = enStavRukou.nahoru;
            }
            else
            {
                menStav = enStavRukou.dolu;
            }

            //vykreslit nove ruce nejakou barvou


            // kod na zvedani rukou
            Pen MojePero;
            MojePero = new Pen(Color.Blue, 2);

            if (menStav == enStavRukou.dolu)
            {
                MojePero = new Pen(Color.White, 2);
                mobjGrafika.DrawLine(MojePero, 280, 110, 240, 180);
                mobjGrafika.DrawLine(MojePero, 280, 110, 320, 180);

                MojePero = new Pen(Color.Blue, 2);
                mobjGrafika.DrawLine(MojePero, 280, 110, 330, 70);
                mobjGrafika.DrawLine(MojePero, 280, 110, 230, 70);
            }
            if (menStav == enStavRukou.nahoru)
            {
                MojePero = new Pen(Color.White, 2);
                mobjGrafika.DrawLine(MojePero, 280, 110, 330, 70);
                mobjGrafika.DrawLine(MojePero, 280, 110, 230, 70);

                MojePero = new Pen(Color.Blue, 2);
                mobjGrafika.DrawLine(MojePero, 280, 110, 240, 180);
                mobjGrafika.DrawLine(MojePero, 280, 110, 320, 180);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //vytvorim si grafiku - pripojeni na platno
            mobjGrafika = pbPlatno.CreateGraphics();

            //pocatecni stav
            menStav = enStavRukou.dolu;

        }

        private void pbPlatno_Click(object sender, EventArgs e)
        {

        }
    }
}
