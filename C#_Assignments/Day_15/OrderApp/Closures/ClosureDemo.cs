using System;

namespace OrderApp.Closures;

   public class ClosureDemo
   {
        public static void ShowClosureProblem()
        {
            List<Action> actions = new List<Action>();

            // Incorrect closure capture
            for (int i = 0; i < 5; i++)
            {
                actions.Add(() =>
                {
                    Console.WriteLine(i);
                });
            }

            Console.WriteLine("Incorrect Output:");

            foreach (Action action in actions)
            {
                action();
            }

            // Correct closure capture
            List<Action> fixedActions = new List<Action>();

            for (int i = 0; i < 5; i++)
            {
                int capturedIndex = i;

                fixedActions.Add(() =>
                {
                    Console.WriteLine(capturedIndex);
                });
            }

            Console.WriteLine("\nCorrect Output:");

            foreach (Action action in fixedActions)
            {
                action();
            }
        }
}
