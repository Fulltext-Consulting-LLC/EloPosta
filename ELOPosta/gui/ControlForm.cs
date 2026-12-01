// ControlForm.cs
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ELOPosta.gui
{
    /// <summary>
    /// Ellenőrző dialógus
    /// </summary>
    /// <remarks>
    /// Ezzel lehet ellenőrizni, hogy a postázandó irat tényleg fizikailag megvan-e
    /// Egyidejűleg a Ragszámot is rá lehet tenni a borítékra, ahol a kiküldés módja ezt megköveteli
    /// </remarks>
    public partial class ControlForm : Form
    {
        private controlFoundItemType triggerItem;
        private String field2;
        // Create a logger for use in this class
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Új ellenőrző dialógus
        /// </summary>
        /// <param name="cfi">controlFoundItemType eldönteni, kell e Ragszám avagy sem</param>
        /// <param name="fieldName">Vonalkód mező</param>
        /// <param name="field2Name">Ragszám mező</param>
        public ControlForm(controlFoundItemType cfi, String fieldName, String field2Name)
        {
            InitializeComponent();
            label1.Text = fieldName;
            triggerItem = cfi;
            field2 = field2Name;
        }

        /// <summary>
        /// Beviteli mező KeyPress esemény
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                log.Debug("ControlForm.textbox3.Enter");                
                textBox3.SelectAll();
                if ((textBox3.Text.StartsWith("RL") || 
                        textBox3.Text.StartsWith("EL") || 
                        textBox3.Text.StartsWith("RR") ||
                        textBox3.Text.StartsWith("VV") ||
                        textBox3.Text.StartsWith("KR") || 
                        textBox3.Text.StartsWith("RB") || 
                        textBox3.Text.StartsWith("RU")) 
                        && (textBox3.Text.Length == 16 || textBox3.Text.Length == 13)
                        // mantis/view.php?id=3057
                        // && textBox1.Text != String.Empty
                        && !string.IsNullOrEmpty(textBox1.Text))
                {
                    textBox2.Text = textBox3.Text;
                }
                else
                {
                    textBox2.Text = "";
                    textBox1.Text = textBox3.Text;
                }
            }
        }

        /// <summary>
        /// Vonalkód mező megváltozott esemény
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(textBox1.Text)) return;
            log.Debug("ControlForm.textbox1.textchanged");
            if (!triggerItem(textBox1.Text,""))
            {
                log.Debug("ControlForm.textbox1.textchanged: Nincs ilyen postázandó elem!");
                MessageBox.Show("Nincs ilyen postázandó elem!");
            }
            log.Debug("ControlForm.textbox1.textchanged DONE");
        }

        /// <summary>
        /// Ragszám mező megváltozott esemény
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(textBox2.Text)) return;
            if (!triggerItem(textBox1.Text, textBox2.Text))
            {
                MessageBox.Show("Nincs ilyen postázandó elem!");
            }
        }
    }
}
