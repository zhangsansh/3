using System;
using System.Collections.Generic;

namespace WindowsFormsApp1.Framework
{
    /// <summary>
    /// 进程内轻量消息总线：页面之间不需要互相持有引用即可通信。
    /// 订阅方记得在 OnPageClosed 中 Unsubscribe，避免已销毁页面被回调。
    /// </summary>
    public static class MessageBus
    {
        private static readonly object SyncRoot = new object();
        private static readonly Dictionary<Type, List<Delegate>> Handlers = new Dictionary<Type, List<Delegate>>();

        public static void Subscribe<T>(Action<T> handler)
        {
            if (handler == null) return;
            lock (SyncRoot)
            {
                List<Delegate> list;
                if (!Handlers.TryGetValue(typeof(T), out list))
                {
                    list = new List<Delegate>();
                    Handlers[typeof(T)] = list;
                }
                if (!list.Contains(handler)) list.Add(handler);
            }
        }

        public static void Unsubscribe<T>(Action<T> handler)
        {
            if (handler == null) return;
            lock (SyncRoot)
            {
                List<Delegate> list;
                if (!Handlers.TryGetValue(typeof(T), out list)) return;
                list.Remove(handler);
                if (list.Count == 0) Handlers.Remove(typeof(T));
            }
        }

        /// <summary>发布消息，同步回调所有订阅者（异常不会影响其他订阅者）。</summary>
        public static void Publish<T>(T message)
        {
            Action<T>[] targets;
            lock (SyncRoot)
            {
                List<Delegate> list;
                if (!Handlers.TryGetValue(typeof(T), out list) || list.Count == 0) return;
                targets = new Action<T>[list.Count];
                for (int i = 0; i < list.Count; i++) targets[i] = (Action<T>)list[i];
            }

            for (int i = 0; i < targets.Length; i++)
            {
                try
                {
                    targets[i](message);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("[MessageBus] " + ex);
                }
            }
        }
    }
}