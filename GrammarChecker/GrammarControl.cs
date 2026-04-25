using Microsoft.Office.Interop.Word;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GrammarChecker
{
    public partial class GrammarControl : UserControl
    {
        public GrammarControl()
        {
            InitializeComponent();
        }

        private void GrammarControl_Load(object sender, EventArgs e)
        {

        }

        private async void FindErrorButtonClick(object sender, EventArgs e)
        {
            Document doc = Globals.ThisAddIn.Application.ActiveDocument;
            // Get all text or just the selection
            string text = doc.Content.Text;

            // Call your API (pseudo-code)
            var errors = await GrammarService.Check(text);

            foreach (var error in errors)
            {
                errorListBox.Items.Add(error.Message);
            }
        }

        private void ErrorListBoxSelectedIndexChanged(object sender, EventArgs e)
        {
            Document doc = Globals.ThisAddIn.Application.ActiveDocument;
            Range range = doc.Content;

            // Locate the exact position of the error using error.Offset and error.Length
            var error = (GrammarError)errorListBox.Items[errorListBox.SelectedIndex];
            range.SetRange(error.Offset, error.Offset + error.Length);
        }
    }
}
