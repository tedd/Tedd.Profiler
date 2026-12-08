using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Tedd.ProfilerTests
{
    public class ProfilerCounterTest
    {


        [Fact]
        public void CounterTest()
        {
            var profiler = new Profiler(new ProfilerOptions(ProfilerType.Counter), nameof(CounterTest));
            Assert.Equal(0, profiler.Counter);
            profiler.Inc();
            Assert.Equal(1, profiler.Counter);
            Assert.Equal(1, profiler.GetValue());
            profiler.Inc(10);
            Assert.Equal(11, profiler.Counter);
            Assert.Equal(11, profiler.GetValue());
            profiler.Dec();
            Assert.Equal(10, profiler.Counter);
            Assert.Equal(10, profiler.GetValue());
            profiler.Dec(5);
            Assert.Equal(5, profiler.Counter);
            Assert.Equal(5, profiler.GetValue());

            profiler.Set(3);
            Assert.Equal(3, profiler.Counter);
            profiler.Set(0);
            Assert.Equal(0, profiler.Counter);
            profiler.AtomicInc();
            Assert.Equal(1, profiler.Counter);
            profiler.AtomicInc(10);
            Assert.Equal(11, profiler.Counter);
            profiler.AtomicDec();
            Assert.Equal(10, profiler.Counter);
            profiler.AtomicDec(5);
            Assert.Equal(5, profiler.Counter);
            Assert.Equal(5, profiler.GetValue());

        }

        [Fact]
        public void CounterParallelTest()
        {
            var profiler = new Profiler(new ProfilerOptions(ProfilerType.Counter), nameof(CounterParallelTest));
            Int64 sum = 0;
            Task.WaitAll(new[]
                {
                Task.Run(() => AtomicAddLoop(profiler, ref sum)),
                Task.Run(() => AtomicAddLoop(profiler, ref sum)),
                Task.Run(() => AtomicAddLoop(profiler, ref sum)),
                Task.Run(() => AtomicAddLoop(profiler, ref sum)),
                Task.Run(() => AtomicAddLoop(profiler, ref sum)),
                Task.Run(() => AtomicAddLoop(profiler, ref sum)),
                Task.Run(() => AtomicAddLoop(profiler, ref sum)),
                Task.Run(() => AtomicAddLoop(profiler, ref sum)),
                Task.Run(() => AtomicAddLoop(profiler, ref sum)),
                Task.Run(() => AtomicAddLoop(profiler, ref sum))
                }
            );
            Assert.Equal(sum, profiler.Counter);
        }

        private void AtomicAddLoop(Profiler profiler, ref Int64 sum)
        {
            var s = 0;
            var rnd = new Random();
            for (var i = 0; i < 1_000_000; i++)
            {
                var r = rnd.NextInt16();
                s += r;
                profiler.AtomicInc(r);
            }

            Interlocked.Add(ref sum, s);
        }

        [Fact]
        public void CounterParallelWithExternalSynchronizationTest()
        {
            var profiler = new Profiler(new ProfilerOptions(ProfilerType.Counter), nameof(CounterParallelWithExternalSynchronizationTest));
            var gate = new object();
            // Non-atomic increments require external synchronization; an actual
            // race is not guaranteed to lose updates on any particular schedule.
            Parallel.For(0, 10, _ =>
            {
                for (var i = 0; i < 10_000; i++)
                {
                    lock (gate)
                        profiler.Inc();
                }
            });
            Assert.Equal(100_000, profiler.Counter);
        }
    }
}
