using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Antique_shop_forms;

namespace Antique_shop_forms
{
    public partial class Autorization : Form
    {
        private readonly AuthService _authService;
        public Autorization()
        {
            InitializeComponent();
        }
    }
}
