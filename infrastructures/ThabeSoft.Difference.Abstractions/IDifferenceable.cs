using ThabeSoft.Difference.Entries;

namespace ThabeSoft.Difference;


public interface IDifferenceable<T>
{
    IEnumerable<IDiffEntry> Difference(T newValue);
}


public static class DifferenceableExtensions
{
    extension<T>(IEnumerable<T> oldValues)
        where T : IDifferenceable<T>
    {
        public IEnumerable<IDiffEntry> Difference<TKey>(IEnumerable<T> newValues, Func<T, TKey> keySelector)
            where TKey : notnull
        {
            var oldDict = oldValues.ToDictionary(keySelector);
            var newDict = newValues.ToDictionary(keySelector);

            // 找出被删除的 ID (旧 - 新)
            foreach (var key in oldDict.Keys.Except(newDict.Keys))
                yield return DiffEntry.Remove(oldDict[key]);

            // 找出新增的 ID (新 - 旧)
            foreach (var key in newDict.Keys.Except(oldDict.Keys))
                yield return DiffEntry.Add(newDict[key]);

            // 找出修改的 ID (交集)
            foreach (var key in oldDict.Keys.Intersect(newDict.Keys))
            {
                foreach (var diff in oldDict[key].Difference(newDict[key]))
                {
                    yield return diff;
                }
            }
        }
    }

    extension(IEnumerable<IDiffEntry> entries)
    {
        public IEnumerable<IDiffEntry> Parent(object parent)
        {
            foreach (var entry in entries)
                yield return entry.WithAncestor(parent);
        }
    }
}