using System;
using System.Collections.Generic;

namespace PilhaLIFO
{
    public class LIFOControlador
    {
        private Stack<string> _stack = new Stack<string>();

        public void Insert(string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                _stack.Push(value);
            }
        }

        public void Undo()
        {
            if (_stack.TryPop(out string result))
            {
                Console.WriteLine($"[AVISO] Desfeito/Removido: {result}");
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("[AVISO] Nada para desfazer (Pilha vazia).");
                Console.ReadKey();
            }
        }

        public void PrintStack()
        {
            Console.WriteLine("\n--- Conteúdo da Pilha (LIFO) ---");
            if (_stack.Count == 0)
            {
                Console.WriteLine("(Vazio)");
            }
            else
            {
                foreach (var item in _stack)
                {
                    Console.WriteLine(item);
                }
            }
            Console.WriteLine("--------------------------------\n");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            LifoManager cmdZ = new LifoManager();
            bool running = true;

            while (running)
            {
                Console.Clear();
                cmdZ.PrintStack();

                Console.WriteLine("Digite um texto para adicionar.");
                Console.WriteLine("Ou use comandos: '/tirar' para desfazer, '/sair' para fechar.");
                Console.Write("Entrada: ");

                string input = Console.ReadLine();

                switch (input?.Trim().ToLower())
                {
                    case "/undo":
                        cmdZ.Undo();
                        break;

                    case "/sair":
                        running = false;
                        break;

                    default:
                        cmdZ.Insert(input);
                        break;
                }
            }
        }
    }
}