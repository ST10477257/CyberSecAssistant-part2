using System;
using System.IO;
using System.Media;

namespace CyberSecAssistant
{
    public class StartupService
    {
        public StartupService()
        {
            PlayAudio();
            ShowLogo();
        }

        private void PlayAudio()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "greeting.wav");

                if (File.Exists(path))
                {
                    SoundPlayer player = new SoundPlayer(path);
                    player.Load();
                    player.PlaySync();
                }
                else
                {
                    Console.WriteLine("Audio file not found.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        private void ShowLogo()
        {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine(@"

   ██████╗██╗  ██╗ █████╗ ████████╗██████╗  ██████╗ ████████╗
  ██╔════╝██║  ██║██╔══██╗╚══██╔══╝██╔══██╗██╔═══██╗╚══██╔══╝
  ██║     ███████║███████║   ██║   ██████╔╝██║   ██║   ██║   
  ██║     ██╔══██║██╔══██║   ██║   ██╔══██╗██║   ██║   ██║   
  ╚██████╗██║  ██║██║  ██║   ██║   ██████╔╝╚██████╔╝   ██║   
   ╚═════╝╚═╝  ╚═╝╚═╝  ╚═╝   ╚═╝   ╚═════╝  ╚═════╝    ╚═╝   

                 🤖 CHATBOT 🤖
");

            Console.ResetColor();
        }
    }

}