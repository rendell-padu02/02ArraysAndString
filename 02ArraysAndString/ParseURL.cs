using System;
using System.Collections.Generic;
using System.Text;

namespace _02ArraysAndString
{
    internal class ParseURL
    {
        public static void Run()
        {
            Console.Write("Enter URL: ");
            string url = Console.ReadLine();

            Parse(url);
        }

        private static void Parse(string url)
        {
            string protocol = "";
            string server = "";
            string resource = "";

            // Step 1: Extract protocol
            int protocolIndex = url.IndexOf("://");

            if (protocolIndex != -1)
            {
                protocol = url.Substring(0, protocolIndex);
                url = url.Substring(protocolIndex + 3);
            }

            // Step 2: Extract server and resource
            int slashIndex = url.IndexOf('/');

            if (slashIndex != -1)
            {
                server = url.Substring(0, slashIndex);
                resource = url.Substring(slashIndex + 1);
            }
            else
            {
                server = url;
            }

            // Output
            Console.WriteLine("\nParsed URL:");
            Console.WriteLine($"[protocol] = \"{protocol}\"");
            Console.WriteLine($"[server] = \"{server}\"");
            Console.WriteLine($"[resource] = \"{resource}\"");
        }
    }
}