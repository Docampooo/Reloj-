using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Reloj
{
    public partial class reloj : UserControl
    {
        public reloj()
        {
            InitializeComponent();

            Width = 180;
            Height = 200;

            lblTiempo.Location = new Point(this.Width/2 - lblTiempo.Width / 2, this.Height - lblTiempo.Height);

            this.DoubleBuffered = true;

        }

        [Category("Propiedades")]
        [Description("Color del reloj")]
        public Color Color { set; get; } = Color.Black;

        [Category("Propiedades")]
        [Description("El tiempo completo del Label")]
        public string Texto
        {
            set
            {
                lblTiempo.Text = value;
            }

            get
            {
                return lblTiempo.Text;
            }
        }

        private int horas;
        [Category("Propiedades")]
        [Description("Horas del componente")]
        public int Horas
        {
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Las horas no pueden ser negativas");
                }
                else
                {
                    if (value > 11)
                    {
                        horas = value % 12;
                        onCambiaHora(this, EventArgs.Empty);
                    }
                    else
                    {
                        horas = value;
                    }

                    lblTiempo.Text = $"{horas:00}:{minutos:00}:{segundos:00}";
                    Refresh();
                }

            }

            get
            {
                return horas;
            }
        }

        private int minutos;
        [Category("Propiedades")]
        [Description("minutos del componente")]
        public int Minutos
        {
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Los minutos no pueden ser negativos");
                }
                else
                {
                    if (value > 59)
                    {
                        minutos = value % 60;
                        onCambiaMinuto(this, EventArgs.Empty);
                    }
                    else
                    {
                        minutos = value;
                    }

                    lblTiempo.Text = $"{horas:00}:{minutos:00}:{segundos:00}";
                    Refresh();
                }

            }

            get
            {
                return minutos;
            }
        }

        private int segundos;
        [Category("Propiedades")]
        [Description("segundos del componente")]
        public int Segundos
        {
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Los segundos no pueden ser negativos");
                }
                else
                {
                  //  if (value > 59)
                    {
                        segundos = value % 60;
                    }
                    //else
                    //{
                    //    segundos = value;
                    //}

                    lblTiempo.Text = $"{horas:00}:{minutos:00}:{segundos:00}";
                    Refresh();
                }

            }

            get
            {
                return segundos;
            }
        }

        [Category("eventos")]
        [Description("Funcion que se ejecuta al pasar un minuto")]
        public event System.EventHandler cambiaMinuto;

        protected virtual void onCambiaMinuto(object sender, System.EventArgs e)
        {
            if (cambiaMinuto != null)
            {
                cambiaMinuto.Invoke(this, e);
                Refresh();
            }
        }

        [Category("eventos")]
        [Description("Funcion que se ejecuta al pasar una hora")]
        public event System.EventHandler CambiaHora;

        protected virtual void onCambiaHora(object sender, System.EventArgs e)
        {
            CambiaHora?.Invoke(this, EventArgs.Empty);
            Refresh();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            //Angulos
            //360 / 60
            double anguloSegundos = segundos * 6;
            double anguloMinutos = minutos * 6;

            //360 / 12
            double anguloHoras = (horas % 12) * 30 + minutos * 0.5f;

            //Radianes
            double radSeg = Math.PI / 180 * (anguloSegundos - 90);
            double radMin = Math.PI / 180 * (anguloMinutos - 90);
            double radHora = Math.PI / 180 * (anguloHoras - 90);

            int radio = Math.Min(Width-10, Height-lblTiempo.Height) / 2 - 10;
            Point centro = new Point(Width / 2, (Height-lblTiempo.Height) / 2);

            using (Pen Marco = new Pen(Color, 5))
            using (Pen rotuAzul = new Pen(Color.Blue, 5))
            using (Pen rotuVerde = new Pen(Color.Green, 3))
            using (Pen rotuRojo = new Pen(Color.Red, 2))
            {
                //Circulo exterior del reloj
                g.DrawEllipse(Marco, 5, 5, Width - 10, Height - 5);

                Point pSegundo = new Point(centro.X + (int)(radio * 0.9 * Math.Cos(radSeg)), centro.Y + (int)(radio * 0.9 * Math.Sin(radSeg)));
                Point pMinuto = new Point(centro.X + (int)(radio * 0.9 * Math.Cos(radMin)), centro.Y + (int)(radio * 0.9 * Math.Sin(radMin)));
                Point pHora = new Point(centro.X + (int)(radio * 0.9 * Math.Cos(radHora)), centro.Y + (int)(radio * 0.9 * Math.Sin(radHora)));

                g.DrawLine(rotuRojo, centro, pSegundo);
                g.DrawLine(rotuVerde, centro, pMinuto);
                g.DrawLine(rotuAzul, centro, pHora);
            }
        }
    }
}
