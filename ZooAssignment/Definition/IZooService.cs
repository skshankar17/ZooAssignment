using System;
using System.Collections.Generic;
using System.Text;
using ZooAssignment.Models;

namespace ZooAssignment.Definition
{
    internal interface IZooService
    {
        IEnumerable<FeedingCost> FindAnimalFeedingCost();

    }
}
