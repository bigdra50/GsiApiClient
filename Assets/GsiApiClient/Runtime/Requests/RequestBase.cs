using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace GsiApiClient.Runtime.Requests
{
    public abstract class RequestBase
    {
        private readonly int _requestCapacity;
        private readonly int _requestInterval;
        private int _requestCount;

        /// <summary>
        /// リクエスト数の制限なし
        /// </summary>
        protected RequestBase() : this(0, 0)
        {
        }

        /// <param name="requestCapacity">同時に数えるリクエストの上限。0以下なら制限しない</param>
        /// <param name="requestInterval">1件のリクエストを上限の数から外すまでの秒数</param>
        protected RequestBase(int requestCapacity, int requestInterval)
        {
            _requestCapacity = requestCapacity;
            _requestInterval = requestInterval;
        }

        private bool HasLimit => _requestCapacity > 0;

        protected async UniTask<(bool ok, string json)> RequestGetAsync(
            string url,
            int retryLimit = 0,
            int retryInterval = 0,
            CancellationToken ct = default)
        {
            for (var i = 0; i <= retryLimit; i++)
            {
                if (HasLimit)
                {
                    // 上限が0のときにここで永久に待ち続けないよう、制限があるときだけ待つ
                    await UniTask.WaitUntil(() => _requestCount < _requestCapacity, cancellationToken: ct);
                }

                Interlocked.Increment(ref _requestCount);
                try
                {
                    // UnityWebRequest はネイティブのリソースを持つので必ず破棄する
                    using var request = UnityWebRequest.Get(url);
                    await request.SendWebRequest().WithCancellation(ct);
                    return (true, request.downloadHandler.text);
                }
                catch (UnityWebRequestException e)
                {
                    if (e.ResponseCode == 503L)
                    {
                        Debug.Log($"Retry Request {i + 1}");
                        await UniTask.Delay(TimeSpan.FromSeconds(retryInterval), cancellationToken: ct);
                    }
                }
                finally
                {
                    ReleaseAfterInterval();
                }
            }

            return (false, null);
        }

        private void ReleaseAfterInterval()
        {
            if (_requestInterval <= 0)
            {
                Interlocked.Decrement(ref _requestCount);
                return;
            }

            UniTask.Delay(TimeSpan.FromSeconds(_requestInterval), ignoreTimeScale: true)
                .ContinueWith(() => Interlocked.Decrement(ref _requestCount))
                .Forget();
        }
    }
}
