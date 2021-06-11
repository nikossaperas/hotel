using System;
using System.Collections.Generic;
using System.Threading;

namespace Framework.Helpers
{
    //https://forums.xamarin.com/discussion/139723/how-to-prevent-multiple-clicks-on-a-button
    public class ClickRegulator : IDisposable
    {
        public Dictionary<string, ThreadSafeBool> ClickStatus = new Dictionary<string, ThreadSafeBool>();
        private ThreadSafeBool PreventOtherClicks = new ThreadSafeBool(false);

        /// <summary>
        ///  You can prevent the double click of that single button, or,
        ///  if you pass "true" to the SetClicked method you can also prevent clicks of other buttons(under the control of that click regulator).
        /// </summary>
        /// <param name="name"></param>
        /// <param name="preventOtherClicks"></param>
        /// <returns> Returns false if safe to execute, true means cannot execute</returns>
        public bool GetAndSet(string name, bool preventOtherClicks = false)
        {
            if (PreventOtherClicks.Get()) return true;

            if (ClickStatus.ContainsKey(name))
            {
                var alreadyClicked = ClickStatus[name].Get();
                if (alreadyClicked) return true;
                ClickStatus[name].Set(true);
                if (preventOtherClicks) PreventOtherClicks.Set(true);
                return false;
            }

            ClickStatus.Add(name, new ThreadSafeBool(true));
            if (preventOtherClicks) PreventOtherClicks.Set(true);
            return false;
        }

        public void Reset(string name)
        {
			if (ClickStatus.ContainsKey(name))
			{
                ClickStatus[name].Set(false);
                PreventOtherClicks.Set(false);
			}            
        }

        public void Dispose()
        {
            ClickStatus.Clear();
            ClickStatus = null;
            PreventOtherClicks = null;
        }
    }

    public class ThreadSafeBool
    {
        private long _backing;

        public ThreadSafeBool(bool initValue)
        {
            _backing = initValue ? 1L : 0L;
        }

        public bool Get() => Interlocked.Read(ref _backing) == 1L;

        public void Set(bool value)
        {
            if (value) Interlocked.CompareExchange(ref _backing, 1L, 0L);
            else Interlocked.CompareExchange(ref _backing, 0L, 1L);
        }
    }
}
