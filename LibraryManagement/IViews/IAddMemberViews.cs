using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.IViews
{
    public interface IAddMemberViews
    {
        string MemberName { get; }
        string MemberType { get; }

        void ShowMessage(string message);
    }
}
