using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace My_Medical_Database
{
    public partial class Form7 : Form
    {

        public int? _recordId;
        public int? _databaseid;
        public string? _databasename;
        public Form7(int? databaseid, string? databasename)
        {
            InitializeComponent();
            _recordId = databaseid;
            _databasename = databasename;
        }
    }
}
