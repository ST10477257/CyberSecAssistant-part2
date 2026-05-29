using System.Media;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CyberSecAssistant
{
    public partial class MainForm : Form

    {
        ChatBot bot = new ChatBot();

        public MainForm()
        {
            InitializeComponent();

            btnClear.Click += btnClear_Click;
            btnExit.Click += btnExit_Click;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void rtbChat_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            string userMessage = txtUserInput.Text;

            if (string.IsNullOrWhiteSpace(userMessage))
            {
                MessageBox.Show("Please enter a message.");
                return;
            }

            string time = DateTime.Now.ToString("HH:mm");

            rtbChat.SelectionColor = Color.Blue;
            rtbChat.AppendText("[" + time + "] You: " + userMessage + "\n");

            string response = bot.GetResponse(userMessage);

            rtbChat.SelectionColor = Color.DarkGreen;
            rtbChat.AppendText("[" + time + "] Bot: " + response + "\n\n");

            rtbChat.SelectionColor = Color.Black;

            txtUserInput.Clear();

        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            rtbChat.Clear();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                SoundPlayer player = new SoundPlayer("greeting.wav");
                player.Play();

                rtbChat.AppendText("Bot: Welcome to the Cyber Security Awareness Bot.\n");
                rtbChat.AppendText("Bot: Ask me about passwords, scams, phishing, privacy and more.\n\n");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sound Error: " + ex.Message);
            }
        }

        private void txtUserInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSend.PerformClick();

                e.SuppressKeyPress = true;
            }
        }

        private void btnHelp_Click(object sender, EventArgs e)

        {
            MessageBox.Show(
    "You can ask about:\n\n" +
    "- Passwords\n" +
    "- Phishing\n" +
    "- Privacy\n" +
    "- Malware\n" +
    "- VPN\n" +
    "- 2FA\n" +
    "- Scams\n\n" +
    "You can also:\n" +
    "- Tell the bot your name\n" +
    "- Say how you feel\n" +
    "- Ask for more information",
    "Cyber Security Help"
);

        }
    }
}
