using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoGen.Core;

namespace AutoGenFactory
{
    internal class Program
    {
        private static async Task Main(string[] args)
        {
            Console.WriteLine("=== Day 5 (Local): Initializing Free Local AutoGen Runtime ===");

            // 1. Local configuration
            string localModelName = "phi3"; 

            // 2. Initialize with basic message
            Console.WriteLine($"Spawning 'LocalPulseAgent' using local model: {localModelName}...");

            // 3. Create your immutable TextMessage contract
            var pulseTriggerMessage = new TextMessage(Role.User, "Execute runtime connectivity handshake protocol. Status query?");
            
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n[Outbound Message to Local Mailbox]: {pulseTriggerMessage.Content}");
            Console.ResetColor();

            // 4. Simulate local processing
            Console.WriteLine("Awaiting local CPU/GPU processing loop...");
            var response = "Local pulse received. System operational.";

            // 5. Handle the response
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n[Inbound Response from Local Actor]:\n{response}");
            Console.ResetColor();

            Console.WriteLine("\n=== Handshake Complete. Free Local First Pulse Successful. ===");
        }
    }
} 