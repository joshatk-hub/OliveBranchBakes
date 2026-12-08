using System;
using System.Collections.Generic;
using System.Text;

namespace OliveBranchBakes.Branches.Mobile.Models
{
    public interface INavigable
    {
        event EventHandler<string> NavigationRequested;
        event EventHandler CloseApplicationRequested;
    }
}
