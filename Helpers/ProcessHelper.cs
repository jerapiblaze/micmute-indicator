using System.Diagnostics;
using System.Threading;

namespace micmute_indicator.Helpers
{
    internal class ProcessHelper
    {
        private static Mutex? _singleInstanceMutex;

        public static void CheckAlreadyRunning()
        {
            _singleInstanceMutex = new Mutex(true, "Global\\micmute-indicator-singleton", out bool createdNew);

            if (!createdNew)
            {
                Application.Exit();
                Environment.Exit(0);
            }
        }
    }
}
