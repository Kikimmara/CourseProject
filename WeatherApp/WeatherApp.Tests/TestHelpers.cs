using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Threading.Tasks;

namespace WeatherApp.Tests
{
    internal class TestHelpers
    {
        public static async Task WaitUntil(Func<bool> condition, int timeoutMs = 2000)
        {
            int waited = 0;
            while (!condition() && waited < timeoutMs)
            {
                await Task.Delay(20);
                waited += 20;
            }
        }
    }
}
