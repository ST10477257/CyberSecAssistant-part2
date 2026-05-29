
using System;
using System.Collections.Generic;

namespace CyberSecAssistant
{
    public class ChatBot
    {
        // Random object used to generate random responses
        Random random = new Random();

        // Stores the current cybersecurity topic
        private string currentTopic = "";

        // Stores the user's name
        private string userName = "";

        // Stores the user's favourite topic
        private string favouriteTopic = "";

        // Dictionary containing cybersecurity keywords and responses
        private Dictionary<string, List<string>> keywordResponses =
            new Dictionary<string, List<string>>()
        {
            {
                "password",
                new List<string>()
                {
                    "Use strong passwords with symbols and numbers.",
                    "Avoid using personal information in passwords.",
                    "Change your passwords regularly."
                }
            },

            {
                "phishing",
                new List<string>()
                {
                    "Do not click suspicious links.",
                    "Verify email addresses carefully.",
                    "Phishing scams often pretend to be trusted companies."
                }
            },

            {
                "privacy",
                new List<string>()
                {
                    "Review your privacy settings regularly.",
                    "Avoid sharing personal information publicly.",
                    "Use two-factor authentication for better protection."
                }
            },

            {
                "scam",
                new List<string>()
                {
                    "Be careful of urgent requests for money.",
                    "Scammers often create fake emergencies.",
                    "Never share banking details with strangers."
                }
            },

            {
                "malware",
                new List<string>()
                {
                    "Install antivirus software to protect your computer.",
                    "Avoid downloading files from unknown websites.",
                    "Keep your software updated to reduce malware risks."
                }
            },

            {
                "vpn",
                new List<string>()
                {
                    "A VPN helps protect your online privacy.",
                    "VPNs encrypt your internet connection.",
                    "Public Wi-Fi is safer when using a VPN."
                }
            },

            {
                "2fa",
                new List<string>()
                {
                    "Two-factor authentication improves account security.",
                    "2FA adds an extra layer of protection.",
                    "Authenticator apps are safer than SMS verification."
                }
            },

            {
                "hacker",
                new List<string>()
                {
                    "Ethical hackers help improve cybersecurity systems.",
                    "Hackers often target weak passwords.",
                    "Strong security practices help prevent hacking attempts."
                }
            }
        };

        // Main chatbot response method
        public string GetResponse(string userMessage)
        {
            // Converts the message to lowercase for easier matching
            userMessage = userMessage.ToLower();

            // Stores the user's name
            if (userMessage.Contains("my name is"))
            {
                userName = userMessage.Replace("my name is", "").Trim();

                return "Nice to meet you " + userName + ".";
            }

            // Stores the user's favourite topic
            if (userMessage.Contains("i like"))
            {
                favouriteTopic = userMessage.Replace("i like", "").Trim();

                return "I will remember that you like " + favouriteTopic + ".";
            }

            // Greeting responses
            if (userMessage.Contains("hello") ||
                userMessage.Contains("hi"))
            {
                // Personalized greeting if name exists
                if (userName != "")
                {
                    return "Hello again " + userName + ".";
                }

                return "Hello. How can I help you with cybersecurity today?";
            }

            // Sentiment detection for worried or scared users
            if (userMessage.Contains("worried") ||
                userMessage.Contains("scared"))
            {
                return "I understand your concern. Cybersecurity threats can feel overwhelming sometimes.";
            }

            // Sentiment detection for sadness
            if (userMessage.Contains("sad"))
            {
                return "I am sorry you are feeling sad. Staying informed about cybersecurity can help you feel more confident online.";
            }

            // Sentiment detection for anger
            if (userMessage.Contains("angry"))
            {
                return "I understand your frustration. Cyber threats and scams can be very stressful.";
            }

            // Sentiment detection for happiness
            if (userMessage.Contains("happy"))
            {
                return "That is great to hear. Staying safe online helps create a better digital experience.";
            }

            // Sentiment detection for excitement
            if (userMessage.Contains("excited"))
            {
                return "It is great that you are excited to learn more about cybersecurity.";
            }

            // Sentiment detection for confusion
            if (userMessage.Contains("confused"))
            {
                return "That is okay. Cybersecurity can be complicated at first.";
            }

            // Sentiment detection for frustration
            if (userMessage.Contains("frustrated"))
            {
                return "I understand your frustration. Online safety can sometimes feel difficult.";
            }

            // Sentiment detection for curiosity
            if (userMessage.Contains("curious"))
            {
                return "Curiosity is great when learning about cybersecurity.";
            }

            // Keyword recognition system
            foreach (var keyword in keywordResponses.Keys)
            {
                // Checks if the user's message contains a keyword
                if (userMessage.Contains(keyword))
                {
                    // Stores the current topic
                    currentTopic = keyword;

                    // Retrieves responses linked to the keyword
                    List<string> responses = keywordResponses[keyword];

                    // Generates a random response
                    int index = random.Next(responses.Count);

                    return responses[index];
                }
            }

            // Allows continuation of previous conversations
            if (userMessage.Contains("tell me more") ||
                userMessage.Contains("explain more"))
            {
                // Checks if a previous topic exists
                if (currentTopic != "")
                {
                    List<string> responses = keywordResponses[currentTopic];

                    int index = random.Next(responses.Count);

                    return "More about " + currentTopic + ": " + responses[index];
                }

                return "Please tell me which cybersecurity topic you want to learn more about.";
            }

            // Recalls the user's favourite topic
            if (userMessage.Contains("what do i like"))
            {
                if (favouriteTopic != "")
                {
                    return "You told me that you like " + favouriteTopic + ".";
                }

                return "You have not told me your favourite topic yet.";
            }

            // Default response if no keywords are detected
            return "I am not sure I understand. Can you rephrase your question?";
        }
    }
}

