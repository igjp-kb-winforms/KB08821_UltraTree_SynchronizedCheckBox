using Infragistics.Win.UltraWinTree;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UltraTree_Checkbox_Sync
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            UltraTreeNode test1 = ultraTree1.Nodes.Add("test1", "Test1");
            UltraTreeNode test2 = ultraTree1.Nodes.Add("test2", "Test2");
            UltraTreeNode test3 = ultraTree1.Nodes.Add("test3", "Test3");

            test1.Nodes.Add("child1", "Child1");
            test1.Nodes.Add("child2", "Child2");
            test1.Nodes.Add("child3", "Child3");
            test1.Nodes.Add("child4", "Child4");
            test1.Nodes.Add("child5", "Child5");

            ultraTree1.Override.NodeStyle = NodeStyle.SynchronizedCheckBox;
        }
    }
}
