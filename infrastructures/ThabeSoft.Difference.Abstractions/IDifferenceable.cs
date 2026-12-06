using ThabeSoft.Difference.Entries;

namespace ThabeSoft.Difference;


public interface IDifferenceable<T>
{
    IEnumerable<DiffEntry> Difference(T newValue);
}


public static class DifferenceableExtensions
{
    extension<T>(IEnumerable<T> oldValues)
        where T : IDifferenceable<T>
    {
        public IEnumerable<DiffEntry> Difference<TKey>(IEnumerable<T> newValues, Func<T, TKey> keySelector)
            where TKey : notnull
        {
            var oldDict = oldValues.ToDictionary(keySelector);
            var newDict = newValues.ToDictionary(keySelector);

            // 找出被删除的 ID (旧 - 新)
            foreach (var id in oldDict.Keys.Except(newDict.Keys))
                yield return DiffEntry.Remove(id);

            // 找出新增的 ID (新 - 旧)
            foreach (var id in newDict.Keys.Except(oldDict.Keys))
                yield return DiffEntry.Add(id);

            // 找出修改的 ID (交集)
            foreach (var id in oldDict.Keys.Intersect(newDict.Keys))
            {
                foreach (var diff in oldDict[id].Difference(newDict[id]))
                {
                    yield return diff;
                }
            }
        }
    }
}