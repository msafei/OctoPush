// Infrastructure/ConnectivityMonitor.cs
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OctoPush.Infrastructure
{
    public sealed class ConnectivityMonitor : IDisposable
    {
        private readonly Func<Task<bool>> _checkCloud;
        private readonly Func<Task<bool>> _checkFtp;
        private readonly Timer _timer;

        public event Action<bool, bool> StatusChanged; // (cloudOk, ftpOk)

        public int IntervalMs
        {
            get => _timer.Interval;
            set => _timer.Interval = Math.Max(3000, value);
        }

        public ConnectivityMonitor(Func<Task<bool>> checkCloud, Func<Task<bool>> checkFtp, int intervalMs = 15000)
        {
            _checkCloud = checkCloud ?? (() => Task.FromResult(false));
            _checkFtp = checkFtp ?? (() => Task.FromResult(false));
            _timer = new Timer { Interval = Math.Max(3000, intervalMs) };
            _timer.Tick += async (s, e) => await PollAsync();
        }

        public void Start() => _timer.Start();
        public void Stop() => _timer.Stop();

        private async Task PollAsync()
        {
            bool cloudOk = await Safe(_checkCloud);
            bool ftpOk = await Safe(_checkFtp);
            StatusChanged?.Invoke(cloudOk, ftpOk);
        }

        private static async Task<bool> Safe(Func<Task<bool>> f)
        { try { return await f(); } catch { return false; } }

        public void Dispose() { try { _timer?.Stop(); _timer?.Dispose(); } catch { } }
    }
}
