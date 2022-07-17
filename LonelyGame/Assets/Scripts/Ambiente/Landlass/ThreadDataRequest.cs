using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Threading;

public class ThreadDataRequest : MonoBehaviour
{
   static ThreadDataRequest instance;
   Queue<ThreadInfo> DataQueue = new Queue<ThreadInfo>();

   void Awake() {
      instance = FindObjectOfType<ThreadDataRequest>();
   }

   public static void RequestData(Func<object> generaData, Action<object> callback)
   {
      ThreadStart threadStart = delegate
      {
         instance.DataThread(generaData, callback);
      };

      new Thread(threadStart).Start();
   }

   void DataThread(Func<object> generaData, Action<object> callback)
   {
      object data = generaData();

      lock (DataQueue)
      {
         DataQueue.Enqueue(new ThreadInfo(callback, data));
      }
   }

   void Update()
   {
      if (DataQueue.Count > 0)
      {
        for (int i = 0; i < DataQueue.Count; i++)
        {
            ThreadInfo threadInfo = DataQueue.Dequeue();
            threadInfo.callback(threadInfo.parameter);
        }
      }
   }

   struct ThreadInfo
   {
      public readonly Action<object> callback;
      public readonly object parameter;

      public ThreadInfo(Action<object> callback, object parameter)
      {
         this.callback = callback;
         this.parameter = parameter;
      }
   }

}
