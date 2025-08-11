using System;
using System.Collections.Generic;
using System.Linq;

namespace KeysModule.Models
{
    public class SQLKeyRepository : IKeyRepository
    {
        public AppDbContext context { get; }
        private static Random random = new Random();
        public SQLKeyRepository(AppDbContext context)
        {
            this.context = context;
        }

        public Key Add(int groupId)
        {
            var keys = context.Keys.Where(x => x.GroupId == groupId);
            if (keys != null) {
                if (keys.Count() > 0) {
                    return keys.First();
                }
            }
            var key = new Key()
            {
                GroupId = groupId,
                Hash = RandomToken.RandomString()
            };
            context.Keys.Add(key);
            context.SaveChanges();
            return key;
        }

        public IEnumerable<Key> Get(int[] groupIds)
        {
            var keys = context.Keys.Where(x => groupIds.Contains(x.GroupId));
            return keys;
        }
    }
}
