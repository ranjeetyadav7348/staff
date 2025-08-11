using System;
using System.Collections.Generic;

namespace KeysModule.Models
{
    public interface IKeyRepository
    {
        IEnumerable<Key> Get(int[] groupIds);
        Key Add(int groupId);
    }
}
