using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace UIScripts.SystemUI
{
    /// <summary>
    /// Hàng đợi thực thi các hành động (delay, tween, task) theo thứ tự với khả năng huỷ và chờ bất đồng bộ.
    /// </summary>
    public class UIDelayFlowQueue
    {
        private readonly Queue<Func<UniTask>> _queue = new();
        private readonly MonoBehaviour _context;
        private CancellationTokenSource _cts = new();
        private bool _isRunning;

        /// <summary>
        /// Khởi tạo hàng đợi flow có tham chiếu đến MonoBehaviour để dùng cho UniTask.
        /// </summary>
        /// <param name="context">MonoBehaviour để liên kết với vòng đời coroutine/task.</param>
        public UIDelayFlowQueue(MonoBehaviour context)
        {
            _context = context;
        }

        /// <summary>
        /// Thêm một hành động có độ trễ trước khi thực thi.
        /// </summary>
        /// <param name="delayInSeconds">Thời gian delay tính bằng giây.</param>
        /// <param name="action">Hành động sẽ được gọi sau delay.</param>
        /// <returns>Trả về chính hàng đợi để có thể chain tiếp tục.</returns>
        public UIDelayFlowQueue Enqueue(float delayInSeconds, Action action)
        {
            _queue.Enqueue(async () =>
            {
                await UniTask.Delay(TimeSpan.FromSeconds(delayInSeconds), DelayType.DeltaTime, PlayerLoopTiming.Update, _cts.Token);
                action?.Invoke();
            });
            return this;
        }

        /// <summary>
        /// Thêm một hiệu ứng Tween (DOTween) vào hàng đợi.
        /// </summary>
        /// <param name="tween">Tween cần thực thi.</param>
        /// <returns>Trả về chính hàng đợi để có thể chain tiếp tục.</returns>
        public UIDelayFlowQueue EnqueueTween(Tween tween)
        {
            _queue.Enqueue(async () =>
            {
                var tcs = new UniTaskCompletionSource();
                var token = _cts.Token;

                tween.OnComplete(() => tcs.TrySetResult());
                token.Register(() =>
                {
                    tween.Kill();
                    tcs.TrySetCanceled();
                });

                await tcs.Task;
            });
            return this;
        }


        /// <summary>
        /// Thêm một UniTask tùy chỉnh vào hàng đợi.
        /// </summary>
        /// <param name="taskFunc">Hàm trả về UniTask để thực hiện.</param>
        /// <returns>Trả về chính hàng đợi để có thể chain tiếp tục.</returns>
        public UIDelayFlowQueue EnqueueTask(Func<UniTask> taskFunc)
        {
            _queue.Enqueue(taskFunc);
            return this;
        }

        /// <summary>
        /// Thực hiện tất cả hành động trong hàng đợi một cách tuần tự. Có thể chờ cho đến khi hoàn tất.
        /// </summary>
        /// <returns>UniTask đại diện cho toàn bộ quá trình thực thi.</returns>
        public async UniTask AwaitAllDone()
        {
            if (_isRunning || _queue.Count == 0) return;

            _isRunning = true;

            try
            {
                while (_queue.Count > 0)
                {
                    var task = _queue.Dequeue();
                    await task();
                }
            }
            catch (OperationCanceledException)
            {
                Debug.Log("UIDelayFlowQueue bị hủy.");
            }

            _isRunning = false;
        }

        /// <summary>
        /// Bắt đầu thực hiện hàng đợi mà không cần chờ kết quả (fire and forget).
        /// </summary>
        public void Start()
        {
            AwaitAllDone().Forget();
        }

        /// <summary>
        /// Hủy mọi task đang chạy và xóa toàn bộ hàng đợi.
        /// </summary>
        public void Cancel()
        {
            if (_isRunning)
            {
                _cts.Cancel();
                _cts.Dispose();
                _cts = new CancellationTokenSource();
                _isRunning = false;
                _queue.Clear();
            }
        }

        /// <summary>
        /// Xóa hàng đợi nhưng giữ nguyên task hiện tại nếu đang chạy.
        /// </summary>
        public void ClearQueue()
        {
            _queue.Clear();
        }
    }
}
