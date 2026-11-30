// using System;
// delegate void MyEventHandler();

// class MyEvent
// {
//     public event MyEventHandler SomeEvent;
    
//     public void onSomeEvenet()
//     {
//         if (SomeEvent != null)
//         SomeEvent();
//     }
// }

// class EventDemo
// {
//     static void handler()
//     {
//         Console.WriteLine("Event occoured");
//     }

//     public static void Main(string[] args)
//     {
//         MyEvent evt = new MyEvent();

//         evt.SomeEvent += new MyEventHandler(handler);
//         evt.onSomeEvenet();
//     }
// }