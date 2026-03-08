using System;
using System.Collections.Generic;
using System.Text;
using ZooAssignment.Definition;

namespace ZooAssignment.Models
{
    public class FeedingCost
    {
        public string Species { get; set; }
        public string Name { get; set; }
        public double Weight { get; set; }
        public double Cost { get; set; }
    }
}