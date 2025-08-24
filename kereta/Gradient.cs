using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kereta
{
    public class Gradient : Panel
    {
        public Color gradientTop { get; set; } 
        public Color gradientBottom { get; set; }

        public Gradient()
        {
           this.Resize += Gradient_Resize;
        }

        public void Gradient_Resize(object sender, EventArgs e)
        {
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {

            LinearGradientBrush linear = new LinearGradientBrush(
                this.ClientRectangle,
                gradientTop,
                gradientBottom,
                90F
                );

            Graphics g = e.Graphics;

            g.FillRectangle(linear, this.ClientRectangle);

            base.OnPaint(e);
        }
    }
}
