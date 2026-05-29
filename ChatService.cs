using System;
using System.Threading;

namespace CyberSecAssistant
{
    public class ChatService
    {
        private void TypeText(string text)
        {
            foreach (char c in text)
            {
                Console.Write(c);
                Thread.Sleep(20); // typing effect speed
            }
            Console.WriteLine();
        }
        private string name;

        public void Run()
        {
            GetName();
            Menu();
            ChatLoop();
        }

        private void GetName()
        {
            Console.Write("\nEnter your name: ");
            name = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(name))
            {
                Console.Write("❌ Enter valid name: ");
                name = Console.ReadLine();
            }

            Console.WriteLine($"\n👋 Welcome {name}!");
        }

        private void Menu()
        {
            Console.WriteLine("\nAsk about:");
            Console.WriteLine("password, phishing, malware, vpn, safe browsing, social media, exit");
        }

        private void ChatLoop()
        {
            while (true)
            {
                Console.Write("\nYou: ");
                string input = Console.ReadLine()?.ToLower();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("⚠️ Type something...");
                    continue;
                }

                if (input == "exit")
                {
                    TypeText("Goodbye 👋");
                    break;
                }

                Respond(input);
            }
        }


        private void Respond(string input)
        {
            switch (input)
            {
                case "password":
                    TypeText("A strong password is essential for protecting your accounts. You should use a combination of uppercase letters, lowercase letters, numbers, and special characters. Avoid using personal information like your name or birthdate, as these can be easily guessed by attackers.");
                    break;

                case "phishing":
                    TypeText("Phishing is a cyber attack where criminals try to trick you into revealing sensitive information such as passwords or banking details. This is usually done through fake emails, messages, or websites that look legitimate. Always verify links before clicking and avoid sharing personal information.");
                    break;

                case "malware":
                    TypeText("Malware refers to malicious software designed to harm or exploit your device. It can come in the form of viruses, spyware, or ransomware. To stay safe, avoid downloading files from untrusted sources and always keep your antivirus software updated.");
                    break;

                case "vpn":
                    TypeText("A VPN, or Virtual Private Network, helps protect your online privacy by encrypting your internet connection. This makes it harder for hackers or third parties to track your activity or access your personal information, especially when using public Wi-Fi.");
                    break;

                case "safe browsing":
                    TypeText("Safe browsing means being cautious while using the internet. Always check that websites use HTTPS, avoid clicking on suspicious links, and do not download unknown files. These practices help reduce the risk of cyber threats.");
                    break;

                case "social media":
                    TypeText("When using social media, it is important to protect your personal information. Avoid sharing sensitive details such as your location, phone number, or passwords. Adjust your privacy settings to control who can see your content.");
                    break;

                default:
                    TypeText("I did not understand that input. Please try again using one of the available cybersecurity topics.");
                    break;
            }
        }

    }
}
