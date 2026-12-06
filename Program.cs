using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Project_in_c_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Movie_Management_System m1 = new Movie_Management_System();
            //m1.Start();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LandingPage());

        }
    }
}
