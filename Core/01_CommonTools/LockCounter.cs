using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace PahlUnity
{
    public class LockCounter
    {
        int mCounter = 0;
        public bool IsLocked => mCounter > 0;
        public void Lock() { mCounter++; }
        public void Unlock() { mCounter--; mCounter.ExSetMinimum(0); }
        public void Reset() { mCounter = 0; }

        public void Lock(float durationSec, CancellationToken cancelToken = default)
        {
            Lock();
            UnlockAfterAsync(durationSec, cancelToken).Forget();
        }
        async UniTaskVoid UnlockAfterAsync(float durationSec, CancellationToken cancelToken)
        {
            bool canceled = await UniTask.Delay(
                System.TimeSpan.FromSeconds(durationSec),
                cancellationToken: cancelToken)
                .SuppressCancellationThrow();

            if (canceled)
                return;

            Unlock();
        }
    }
}