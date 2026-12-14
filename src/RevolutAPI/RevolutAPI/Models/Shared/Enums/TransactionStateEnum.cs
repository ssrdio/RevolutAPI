using System;
using System.Collections.Generic;
using System.Text;

namespace RevolutAPI.Models.Shared.Enums
{
    public enum TransactionStateEnum
    {
        CREATED, PENDING, COMPLETED, DECLINED, FAILED, REVERTED
    }
}
