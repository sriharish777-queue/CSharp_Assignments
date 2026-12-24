using System;
using OrderApp.Models;

namespace OrderApp.Events{

public class OrderEventArgs:EventArgs
{
    public Order Order { get; }

    public OrderEventArgs(Order order)
    {
        Order = order;
    }
}

}
