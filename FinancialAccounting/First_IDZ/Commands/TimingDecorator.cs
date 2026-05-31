using System;
using System.Diagnostics;

namespace FinanceApp.Commands
{
    public class TimingDecorator
    {
        private readonly dynamic _command;

        public TimingDecorator(dynamic command)
        {
            _command = command;
        }

        public void Execute()
        {
            var stopwatch = Stopwatch.StartNew();
            try
            {
                _command.Execute();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при выполнении команды: " + ex.Message);
                throw;
            }
            finally
            {
                stopwatch.Stop();
                Console.WriteLine("Время выполнения: " + stopwatch.ElapsedMilliseconds + " ms");
            }
        }
    }
}